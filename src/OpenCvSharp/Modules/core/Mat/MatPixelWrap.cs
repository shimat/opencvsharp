namespace OpenCvSharp;

public partial class Mat
{
    internal const string PixelDataDiagnosticId = "OCVS005";
    internal const string PixelDataMigrationUrl =
        "https://shimat.github.io/opencvsharp/articles/guides/mat-basics.html#migrate-from-frompixeldata-ocvs005";
    internal const string SharedPixelDataMessage =
        "Use WrapPixelData to keep sharing writes with the array. Include padding after the last row. " +
        "Use CopyFromPixelData only for an independent copy.";
    internal const string BorrowedPixelDataMessage =
        "Use WrapPixelData to borrow the pointer. Keep the buffer alive for all views and include padding after the last row. " +
        "Use CopyFromPixelData only for an independent copy.";

    /// <summary>
    /// Pins an array and shares pixel writes in both directions without copying.
    /// </summary>
    /// <remarks>
    /// Do not reuse or pool the array while views are active. Keep the Mat alive while native code
    /// retains untracked aliases. Reallocating a Mat detaches it from the array.
    /// Provide the full row stride for every row, including padding after the last row.
    /// </remarks>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Pixel type, including channel count.</param>
    /// <param name="data">Pinnable array containing the pixel buffer.</param>
    /// <param name="step">Row stride in bytes, or zero for tightly packed rows.</param>
    public static Mat WrapPixelData(int rows, int cols, MatType type, Array data, long step = 0)
        => new(PixelLayout(rows, cols, step), type, data);

    /// <summary>
    /// Borrows a pixel buffer without copying or freeing it.
    /// </summary>
    /// <remarks>
    /// Keep the storage valid through every view and pending operation. Pin managed storage yourself.
    /// Provide the full row stride for every row, including padding after the last row.
    /// </remarks>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Pixel type, including channel count.</param>
    /// <param name="data">Address of caller-owned storage with sufficient capacity.</param>
    /// <param name="step">Row stride in bytes, or zero for tightly packed rows.</param>
    public static Mat WrapPixelData(int rows, int cols, MatType type, IntPtr data, long step = 0)
        => new(BorrowPixelBuffer(PixelLayout(rows, cols, step), type, data));

    /// <summary>
    /// Pins an array and shares pixel writes in both directions without copying.
    /// </summary>
    /// <remarks>
    /// Do not reuse or pool the array while views are active. Keep the Mat alive while native code
    /// retains untracked aliases. Reallocating a Mat detaches it from the array.
    /// Provide complete strides, including padding after the last row and plane.
    /// </remarks>
    /// <param name="sizes">Dimension sizes, or an empty sequence for a scalar.</param>
    /// <param name="type">Pixel type, including channel count.</param>
    /// <param name="data">Pinnable array containing the pixel buffer.</param>
    /// <param name="steps">Byte strides for all dimensions except the last. Omit for dense storage.</param>
    public static Mat WrapPixelData(IEnumerable<int> sizes, MatType type, Array data, IEnumerable<long>? steps = null)
        => new(PixelLayout(sizes, steps), type, data);

    /// <summary>
    /// Borrows a pixel buffer without copying or freeing it.
    /// </summary>
    /// <remarks>
    /// Keep the storage valid through every view and pending operation. Pin managed storage yourself.
    /// Provide complete strides, including padding after the last row and plane.
    /// </remarks>
    /// <param name="sizes">Dimension sizes, or an empty sequence for a scalar.</param>
    /// <param name="type">Pixel type, including channel count.</param>
    /// <param name="data">Address of caller-owned storage with sufficient capacity.</param>
    /// <param name="steps">Byte strides for all dimensions except the last. Omit for dense storage.</param>
    public static Mat WrapPixelData(IEnumerable<int> sizes, MatType type, IntPtr data, IEnumerable<long>? steps = null)
        => new(BorrowPixelBuffer(PixelLayout(sizes, steps), type, data));

    private static long WrapStorageBytes(int[] sizes, MatType type, nint[]? steps)
    {
        // An explicit outer stride can require storage even when an inner axis is empty.
        var storageBytes = ValidatePixelLayout(sizes, type, steps).StorageBytes;

        // Mat::getUMat can pass the full padded layout to the allocator.
        // Every plane must contain all its rows, including the final row's padding.
        if (steps is not null)
        {
            for (var i = 1; i < steps.Length; i++)
            {
                if (sizes[i] > 0 && steps[i - 1] / sizes[i] < steps[i])
                    throw new ArgumentException("Each outer step must cover the full inner strides.", nameof(steps));
            }
        }
        return storageBytes;
    }

    private protected Mat((int[] Sizes, nint[]? Strides) layout, MatType type, Array data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var bytes = WrapStorageBytes(layout.Sizes, type, layout.Strides);
        using var pin = new ArrayPinningLifetime(data, bytes);
        InitSafeHandle(CreatePixelHeader(layout.Sizes, type, pin.DataPtr, layout.Strides));
        HeaderPin.Set(ref headerPin, Handle, pin);
    }

    private protected static IntPtr BorrowPixelBuffer((int[] Sizes, nint[]? Strides) layout, MatType type, IntPtr data)
    {
        if (data == IntPtr.Zero)
            throw new ArgumentNullException(nameof(data));
        WrapStorageBytes(layout.Sizes, type, layout.Strides);
        return CreatePixelHeader(layout.Sizes, type, data, layout.Strides);
    }
}
