using System.Runtime.InteropServices;
using OpenCvSharp.Internal;

namespace OpenCvSharp;

public partial class Mat
{
    private HeaderPin? headerPin;
    private ArrayPinningLifetime? Pin => headerPin?.Lifetime;

    // A resize can change the allocation without changing the shape (Reserve), or
    // change the shape without detaching. Only this header's old pin may be dropped.
    internal readonly ref struct StorageChange(Mat mat)
    {
        private readonly IntPtr start = mat.Pin is null ? IntPtr.Zero : mat.DataStart;

        public void Dispose()
        {
            if (start != IntPtr.Zero && mat.DataStart != start)
                HeaderPin.Set(ref mat.headerPin, mat.Handle, null);
        }
    }

    private static nint[]? GetPixelSteps(int[] shape, IEnumerable<long>? steps)
    {
        if (steps is null)
            return null;
        var strides = steps.Select(s => checked((nint)s)).ToArray();
        if (strides.Length != Math.Max(0, shape.Length - 1))
            throw new ArgumentException("Expected one step per dimension except the last.", nameof(steps));
        return strides;
    }

    // The final row needs only its pixels, even when earlier rows have trailing padding.
    private static long RequiredBytes(ReadOnlySpan<int> sizes, MatType type, ReadOnlySpan<nint> steps)
    {
        var channelBytes = type.Depth switch
        {
            MatType.CV_8U or MatType.CV_8S or MatType.CV_Bool or MatType.CV_8F_E4M3FN or MatType.CV_8F_E4M3FNUZ => 1,
            MatType.CV_16U or MatType.CV_16S or MatType.CV_16F or MatType.CV_16BF => 2,
            MatType.CV_32U or MatType.CV_32S or MatType.CV_32F => 4,
            MatType.CV_64U or MatType.CV_64S or MatType.CV_64F => 8,
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(type.Channels, nameof(type));

        foreach (var size in sizes)
            ArgumentOutOfRangeException.ThrowIfNegative(size, nameof(sizes));

        // A scalar has one element. A zero extent means no pixels, but explicit steps still need validation.
        if (steps.IsEmpty && sizes.Contains(0))
            return 0;

        long bytes = checked(channelBytes * type.Channels);
        for (var i = sizes.Length - 1; i >= 0; i--)
        {
            long stride = i < steps.Length ? steps[i] : bytes;
            if (stride < bytes || stride % channelBytes != 0)
                throw new ArgumentException("Steps must fit the inner dimensions and align to the channel size.", nameof(steps));
            bytes = sizes[i] == 0 || bytes == 0 ? 0 : checked(bytes + (sizes[i] - 1L) * stride);
        }
        return bytes;
    }

    private protected static (int[] Sizes, nint[]? Strides) PixelLayout(int rows, int cols, long step)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(step);
        return ([rows, cols], step == 0 ? null : [checked((nint)step)]);
    }

    private protected static (int[] Sizes, nint[]? Strides) PixelLayout(IEnumerable<int> sizes, IEnumerable<long>? steps)
    {
        ArgumentNullException.ThrowIfNull(sizes);
        var shape = sizes.ToArray();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(shape.Length, 10, nameof(sizes)); // cv::MatShape::MAX_DIMS
        return (shape, GetPixelSteps(shape, steps));
    }

    private static (long LogicalBytes, long StorageBytes) ValidatePixelLayout(int[] sizes, MatType type, nint[]? strides)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(type.Channels, 128, nameof(type));
        var bytes = RequiredBytes(sizes, type, strides);
        // OpenCV computes datalimit from the full outer stride, including trailing padding.
        // The copy itself needs only the logical bytes of the final row.
        var storage = checked((nint)(strides is { Length: > 0 } ? (long)strides[0] * sizes[0] : bytes));
        return (bytes, storage);
    }

    private Mat CreateView(IntPtr header) => new(header, Pin);

    // Only slices preserve the element type unconditionally. Reshape may change channels.
    internal virtual Mat CreateSlice(IntPtr header) => CreateView(header);

    internal Mat(IntPtr header, Mat source) : this(header, source.Pin) { }

    internal Mat(IntPtr header, ArrayPinningLifetime? pin) : this(header)
        => HeaderPin.Set(ref headerPin, Handle, pin);

    internal void SharePinIfAliased(Mat source)
    {
        if (source.Pin is { } pin && DataStart == source.DataStart)
            HeaderPin.Set(ref headerPin, Handle, pin);
    }

    // A shallow assignment can change the pin associated with a native header.
    // Keep a single mutable slot on its SafeHandle so native unmap/delete runs first,
    // including on the finalizer path and during an outstanding P/Invoke.
    internal sealed class HeaderPin
    {
        internal ArrayPinningLifetime? Lifetime { get; private set; }

        private HeaderPin(OpenCvSafeHandle handle) => handle.SetPostReleaseAction(Release);

        internal static void Set(ref HeaderPin? slot, OpenCvSafeHandle handle, ArrayPinningLifetime? next)
        {
            if (next is null && slot is null)
                return;
            slot ??= new HeaderPin(handle);
            var previous = slot.Lifetime;
            slot.Lifetime = next?.Ref();
            previous?.Dispose();
        }

        private void Release()
        {
            Lifetime?.Dispose();
            Lifetime = null;
        }
    }

    /// <inheritdoc/>
    protected override void DisposeManaged()
    {
        base.DisposeManaged();
        GC.KeepAlive(viewOwner);
    }

    /// <summary>
    /// Pins an array and unpins it when all references are released.
    /// </summary>
    internal sealed class ArrayPinningLifetime : IDisposable
    {
        private GCHandle handle;
        private int refCount = 1;
        private readonly ArrayPinningLifetime? parent;
        private readonly IntPtr mappingOwner;

        // A mapped Mat needs a live UMat header until its last view has unmapped.
        // Retain a shallow native copy independent of Dispose or reassignment of the source.
        internal ArrayPinningLifetime(ArrayPinningLifetime parent, IntPtr umat)
        {
            NativeMethods.HandleException(NativeMethods.core_UMat_new6(umat, out mappingOwner));
            this.parent = parent.Ref();
        }

        /// <summary>
        /// Creates an instance of the <see cref="ArrayPinningLifetime"/> class.
        /// </summary>
        /// <param name="data">The array to be pinned.</param>
        /// <param name="requiredBytes">Minimum pixel buffer size.</param>
        public ArrayPinningLifetime(Array data, long requiredBytes)
        {
            handle = GCHandle.Alloc(data, GCHandleType.Pinned);
            try
            {
                // Measure the managed stride, including for rectangular arrays and structs.
                // Only compute the address at index 1, never dereference it.
                long elementBytes = Marshal.UnsafeAddrOfPinnedArrayElement(data, 1) - DataPtr;
                if (checked(elementBytes * data.LongLength) < requiredBytes)
                    throw new ArgumentException($"Pixel buffer requires at least {requiredBytes} bytes.", nameof(data));
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        /// <summary>
        /// Gets the data pointer of the pinned <see cref="Array"/>.
        /// </summary>
        /// <exception cref="ObjectDisposedException">Thrown when the handle has been deallocated.</exception>
        public IntPtr DataPtr => handle.IsAllocated ? handle.AddrOfPinnedObject() : throw new ObjectDisposedException(nameof(ArrayPinningLifetime));

        /// <summary>Increments the reference count of the pinned array.</summary>
        /// <returns>Returns a reference to this <see cref="ArrayPinningLifetime"/> instance.</returns>
        public ArrayPinningLifetime Ref()
        {
            Interlocked.Increment(ref refCount);
            return this;
        }

        /// <summary>
        /// Decrements the reference count of the pinned array. If the reference count reaches zero, the array will be
        /// unpinned.
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Decrement(ref refCount) != 0)
                return;

            if (parent is not null)
            {
                NativeMethods.HandleException(NativeMethods.core_UMat_delete(mappingOwner));
                parent.Dispose();
            }
            else if (handle.IsAllocated)
                handle.Free();
        }
    }
}
