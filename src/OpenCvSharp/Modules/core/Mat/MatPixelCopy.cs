using OpenCvSharp.Internal;

namespace OpenCvSharp;

public partial class Mat
{
    /// <summary>
    /// Copies a 2-D pixel buffer into independent, contiguous OpenCV storage.
    /// The array is pinned only during the copy and can be reused immediately afterwards.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Pixel type, including channel count.</param>
    /// <param name="data">Pinnable array containing raw pixel bytes in the specified layout.</param>
    /// <param name="step">Source row stride in bytes, or zero for tightly packed rows.</param>
    /// <returns>A copy of the pixels without padding or format conversion.</returns>
    public static Mat CopyFromPixelData(int rows, int cols, MatType type, Array data, long step = 0)
        => new(CopyPixelBuffer(CopyLayout(rows, cols, step), type, data));

    /// <summary>
    /// Copies a 2-D pixel buffer into independent, contiguous OpenCV storage.
    /// The caller owns the buffer and must keep it readable until this method returns.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Pixel type, including channel count.</param>
    /// <param name="data">Address of the first pixel. The caller must supply enough bytes for the specified layout.</param>
    /// <param name="step">Source row stride in bytes, or zero for tightly packed rows.</param>
    /// <returns>A copy of the pixels without padding or format conversion.</returns>
    public static Mat CopyFromPixelData(int rows, int cols, MatType type, IntPtr data, long step = 0)
        => new(CopyPixelBuffer(CopyLayout(rows, cols, step), type, data));

    /// <summary>
    /// Copies an N-dimensional pixel buffer into independent, contiguous OpenCV storage.
    /// The array is pinned only during the copy and can be reused immediately afterwards.
    /// </summary>
    /// <param name="sizes">Positive size of each dimension, or an empty sequence for a scalar.</param>
    /// <param name="type">Pixel type, including channel count.</param>
    /// <param name="data">Pinnable array containing raw pixel bytes in the specified layout.</param>
    /// <param name="steps">Byte strides for all dimensions except the last. Omit for dense storage.</param>
    /// <returns>A copy of the pixels without padding or format conversion.</returns>
    public static Mat CopyFromPixelData(IEnumerable<int> sizes, MatType type, Array data, IEnumerable<long>? steps = null)
        => new(CopyPixelBuffer(CopyLayout(sizes, steps), type, data));

    /// <summary>
    /// Copies an N-dimensional pixel buffer into independent, contiguous OpenCV storage.
    /// The caller owns the buffer and must keep it readable until this method returns.
    /// </summary>
    /// <param name="sizes">Positive size of each dimension, or an empty sequence for a scalar.</param>
    /// <param name="type">Pixel type, including channel count.</param>
    /// <param name="data">Address of the first pixel. The caller must supply enough bytes for the specified layout.</param>
    /// <param name="steps">Byte strides for all dimensions except the last. Omit for dense storage.</param>
    /// <returns>A copy of the pixels without padding or format conversion.</returns>
    public static Mat CopyFromPixelData(IEnumerable<int> sizes, MatType type, IntPtr data, IEnumerable<long>? steps = null)
        => new(CopyPixelBuffer(CopyLayout(sizes, steps), type, data));

    private protected static (int[] Sizes, nint[]? Strides) CopyLayout(int rows, int cols, long step)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cols);
        ArgumentOutOfRangeException.ThrowIfNegative(step);
        return ([rows, cols], step == 0 ? null : [checked((nint)step)]);
    }

    private protected static (int[] Sizes, nint[]? Strides) CopyLayout(IEnumerable<int> sizes, IEnumerable<long>? steps)
    {
        ArgumentNullException.ThrowIfNull(sizes);
        var shape = sizes.ToArray();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(shape.Length, 10, nameof(sizes)); // cv::MatShape::MAX_DIMS
        foreach (var size in shape)
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size, nameof(sizes));
        return (shape, GetPixelSteps(shape, steps));
    }

    private protected static IntPtr CopyPixelBuffer((int[] Sizes, nint[]? Strides) layout, MatType type, Array data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var bytes = ValidateCopyLayout(layout.Sizes, type, layout.Strides);
        using var pin = new ArrayPinningLifetime(data, bytes);
        return ClonePixelBuffer(layout.Sizes, type, pin.DataPtr, layout.Strides);
    }

    private protected static IntPtr CopyPixelBuffer((int[] Sizes, nint[]? Strides) layout, MatType type, IntPtr data)
    {
        if (data == IntPtr.Zero)
            throw new ArgumentNullException(nameof(data));
        ValidateCopyLayout(layout.Sizes, type, layout.Strides);
        return ClonePixelBuffer(layout.Sizes, type, data, layout.Strides);
    }

    private static long ValidateCopyLayout(int[] sizes, MatType type, nint[]? strides)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(type.Channels, 128, nameof(type));
        var bytes = RequiredBytes(sizes, type, strides);
        // OpenCV computes datalimit from the full outer stride, including trailing padding.
        // The copy itself needs only the logical bytes of the final row.
        _ = checked((nint)(strides is { Length: > 0 } ? (long)strides[0] * sizes[0] : bytes));
        return bytes;
    }

    private static IntPtr ClonePixelBuffer(int[] sizes, MatType type, IntPtr data, nint[]? strides)
    {
        using var view = new Mat(CreatePixelHeader(sizes, type, data, strides));
        NativeMethods.HandleException(NativeMethods.core_Mat_clone(view.Handle, out var copy));
        return copy;
    }
}
