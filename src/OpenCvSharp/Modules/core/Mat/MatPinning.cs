using System.Runtime.InteropServices;
using OpenCvSharp.Internal;

namespace OpenCvSharp;

public partial class Mat
{
    private HeaderPin? headerPin;
    private ArrayPinningLifetime? Pin => headerPin?.Lifetime;

    private Mat CreateView(IntPtr header) => new(header, Pin);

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
        /// <param name="array">The array to be pinned.</param>
        public ArrayPinningLifetime(Array array)
        {
            handle = GCHandle.Alloc(array, GCHandleType.Pinned);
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
