using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using OpenCvSharp.Internal;

namespace OpenCvSharp;

/// <summary>
/// OpenCV C++ n-dimensional dense array class (cv::Mat)
/// </summary>
public partial class Mat : CvObject
{
    // A base reference must preserve the element type required by Mat<T>.
    internal virtual MatType? ExpectedType => null;

    internal OutputArrayProxy OutputProxy => new() { Handle = CvPtr, Kind = OutputProxyKind };
    internal virtual int OutputProxyKind => (int)ArrayProxyKind.Mat;

    internal static void CheckOutputType(MatType expected, MatType actual)
    {
        if (expected != actual)
            throw new OpenCvSharpException($"Output requires {expected}, but the operation produces {actual}.");
    }

    private void CheckDestination(Mat destination, MatType depth)
    {
        destination.ThrowIfDisposed();
        if (destination.ExpectedType is { } expected)
            CheckOutputType(expected, depth.Value < 0 ? Type() : MatType.MakeType(depth.Depth, Channels()));
    }

    #region Init & Disposal

    /// <summary>
    /// typeof(T) -> MatType
    /// </summary>
    protected static readonly IReadOnlyDictionary<Type, MatType> TypeMap = Internal.Util.MatTypeMap.Map;

    /// <summary>
    /// Creates from native cv::Mat* pointer
    /// </summary>
    /// <param name="ptr"></param>
    internal Mat(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero)
            throw new OpenCvSharpException("Native object address is NULL");
        InitSafeHandle(ptr);
    }

    /// <summary>
    /// Optional object whose native lifetime backs this Mat's pointer (e.g. the object that
    /// owns the cv::Mat field this is a view into). Held only to keep that owner — and thus
    /// the native memory — reachable for as long as this view is, so it cannot be
    /// garbage-collected out from under the view.
    /// </summary>
    private readonly object? viewOwner;

    /// <summary>
    /// Creates a wrapper around an existing native cv::Mat* pointer.
    /// </summary>
    /// <param name="ptr">Native cv::Mat* pointer.</param>
    /// <param name="ownsHandle">
    /// <c>true</c> to delete the native Mat on disposal; <c>false</c> for a borrowed view that
    /// must not be deleted (e.g. a cv::Mat field owned by another OpenCV object).
    /// </param>
    /// <param name="owner">
    /// Optional owner of the native memory this view points into. Holding it keeps the owner
    /// alive while this view is reachable (guards against GC, not against the owner being
    /// explicitly disposed — that remains a use-after-dispose error).
    /// </param>
    internal Mat(IntPtr ptr, bool ownsHandle, object? owner = null)
    {
        if (ptr == IntPtr.Zero)
            throw new OpenCvSharpException("Native object address is NULL");
        viewOwner = owner;
        InitSafeHandle(ptr, ownsHandle);
    }

    // A caller may replace or release this header. Share only the pixels with the
    // native field or const callback input, never the header itself.
    internal static Mat FromBorrowedHeader(IntPtr source)
    {
        if (source == IntPtr.Zero)
            throw new OpenCvSharpException("Native object address is NULL");
        NativeMethods.HandleException(NativeMethods.core_Mat_new12(source, out var copy));
        return new Mat(copy);
    }

    /// <summary>
    /// Creates from native cv::Mat* pointer
    /// </summary>
    /// <param name="ptr"></param>
    public static Mat FromNativePointer(IntPtr ptr) 
        => new (ptr);

    /// <summary>
    /// Creates empty Mat
    /// </summary>
    public Mat()
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new1(out var p));
        InitSafeHandle(p);
    }

    /// <inheritdoc />
    /// <summary>
    /// </summary>
    /// <param name="m"></param>
    internal Mat(Mat m)
    {
        ArgumentNullException.ThrowIfNull(m);
        m.ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_Mat_new12(m.ptr, out var p));
        if (p == IntPtr.Zero)
            throw new OpenCvSharpException("imread failed.");
        InitSafeHandle(p);
        HeaderPin.Set(ref headerPin, Handle, m.Pin);
    }

    /// <summary>
    /// Loads an image from a file. (cv::imread)
    /// </summary>
    /// <param name="fileName">Name of file to be loaded.</param>
    /// <param name="flags">Specifies color type of the loaded image</param>
    public Mat(string fileName, ImreadModes flags = ImreadModes.Color)
    {
        if (string.IsNullOrEmpty(fileName))
            throw new ArgumentNullException(nameof(fileName));

        NativeMethods.HandleException(
            NativeMethods.imgcodecs_imread(fileName, (int) flags, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// constructs 2D matrix of the specified size and type
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    public Mat(int rows, int cols, MatType type)
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new2(rows, cols, type, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// constructs 2D matrix of the specified size and type
    /// </summary>
    /// <param name="size">2D array size: Size(cols, rows) . In the Size() constructor, 
    /// the number of rows and the number of columns go in the reverse order.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType.CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    public Mat(Size size, MatType type)
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new2(size.Height, size.Width, type, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// constructs 2D matrix and fills it with the specified Scalar value.
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="s">An optional value to initialize each matrix element with. 
    /// To set all the matrix elements to the particular value after the construction, use SetTo(Scalar s) method .</param>
    public Mat(int rows, int cols, MatType type, Scalar s)
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new3(rows, cols, type, s, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// constructs 2D matrix and fills it with the specified Scalar value.
    /// </summary>
    /// <param name="size">2D array size: Size(cols, rows) . In the Size() constructor, 
    /// the number of rows and the number of columns go in the reverse order.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or CV_8UC(n), ..., CV_64FC(n) to create multi-channel (up to CV_CN_MAX channels) matrices.</param>
    /// <param name="s">An optional value to initialize each matrix element with. 
    /// To set all the matrix elements to the particular value after the construction, use SetTo(Scalar s) method .</param>
    public Mat(Size size, MatType type, Scalar s)
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new3(size.Height, size.Width, type, s, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// creates a matrix header for a part of the bigger matrix
    /// </summary>
    /// <param name="m">Array that (as a whole or partly) is assigned to the constructed matrix. 
    /// No data is copied by these constructors. Instead, the header pointing to m data or its sub-array 
    /// is constructed and associated with it. The reference counter, if any, is incremented. 
    /// So, when you modify the matrix formed using such a constructor, you also modify the corresponding elements of m . 
    /// If you want to have an independent copy of the sub-array, use Mat::clone() .</param>
    /// <param name="rowRange">Range of the m rows to take. As usual, the range start is inclusive and the range end is exclusive. 
    /// Use Range.All to take all the rows.</param>
    /// <param name="colRange">Range of the m columns to take. Use Range.All to take all the columns.</param>
    public Mat(Mat m, Range rowRange, Range? colRange = null)
    {
        ArgumentNullException.ThrowIfNull(m);
        m.ThrowIfDisposed();

        IntPtr p;
        if (colRange.HasValue)
            NativeMethods.HandleException(NativeMethods.core_Mat_new4(m.ptr, rowRange, colRange.Value, out p));
        else
            NativeMethods.HandleException(NativeMethods.core_Mat_new5(m.ptr, rowRange, out p));
        InitSafeHandle(p);
        HeaderPin.Set(ref headerPin, Handle, m.Pin);
        GC.KeepAlive(m);
    }

    /// <summary>
    /// creates a matrix header for a part of the bigger matrix
    /// </summary>
    /// <param name="m">Array that (as a whole or partly) is assigned to the constructed matrix. 
    /// No data is copied by these constructors. Instead, the header pointing to m data or its sub-array 
    /// is constructed and associated with it. The reference counter, if any, is incremented. 
    /// So, when you modify the matrix formed using such a constructor, you also modify the corresponding elements of m . 
    /// If you want to have an independent copy of the sub-array, use Mat.Clone() .</param>
    /// <param name="ranges">Array of selected ranges of m along each dimensionality.</param>
    public Mat(Mat m, Range[] ranges)
    {
        ArgumentNullException.ThrowIfNull(m);
        ArgumentNullException.ThrowIfNull(ranges);
        m.ThrowIfDisposed();
        if (ranges.Length == 0 || ranges.Length != m.Dims)
            throw new ArgumentException("Expected one range per dimension.", nameof(ranges));

        NativeMethods.HandleException(
            NativeMethods.core_Mat_new6(m.ptr, ranges, out var p));
        InitSafeHandle(p);
        HeaderPin.Set(ref headerPin, Handle, m.Pin);
        GC.KeepAlive(m);
    }

    /// <summary>
    /// creates a matrix header for a part of the bigger matrix
    /// </summary>
    /// <param name="m">Array that (as a whole or partly) is assigned to the constructed matrix. 
    /// No data is copied by these constructors. Instead, the header pointing to m data or its sub-array 
    /// is constructed and associated with it. The reference counter, if any, is incremented. 
    /// So, when you modify the matrix formed using such a constructor, you also modify the corresponding elements of m . 
    /// If you want to have an independent copy of the sub-array, use Mat.Clone() .</param>
    /// <param name="roi">Region of interest.</param>
    public Mat(Mat m, Rect roi)
    {
        ArgumentNullException.ThrowIfNull(m);
        m.ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_Mat_new7(m.ptr, roi, out var p));
        InitSafeHandle(p);
        HeaderPin.Set(ref headerPin, Handle, m.Pin);
        GC.KeepAlive(m);
    }

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="step">Number of bytes each matrix row occupies. The value should include the padding bytes at the end of each row, if any.
    /// If the parameter is missing (set to AUTO_STEP ), no padding is assumed and the actual step is calculated as cols*elemSize() .</param>
    [Obsolete("Use Mat.WrapPixelData for borrowed storage or Mat.CopyFromPixelData for a copy. This constructor has been deprecated because the introduction of 'nint' made overload resolution confusing.", true)]
    public Mat(int rows, int cols, MatType type, IntPtr data, long step = 0)
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new8(rows, cols, type, data, new IntPtr(step), out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="step">Number of bytes each matrix row occupies. The value should include the padding bytes at the end of each row, if any.
    /// If the parameter is missing (set to AUTO_STEP ), no padding is assumed and the actual step is calculated as cols*elemSize() .</param>
    [Obsolete(BorrowedPixelDataMessage, DiagnosticId = PixelDataDiagnosticId, UrlFormat = PixelDataMigrationUrl)]
    public static Mat FromPixelData(int rows, int cols, MatType type, IntPtr data, long step = 0)
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new8(rows, cols, type, data, new IntPtr(step), out var ptr));
        return new Mat(ptr);
    }

    /// <summary>
    /// Constructor for matrix headers pointing to user-allocated data.
    /// **Do not use this constructor directly.** Please use <see cref="WrapPixelData(int, int, MatType, Array, long)"/> instead.
    /// This constructor was removed from the public API because the introduction of <c>nint</c> in .NET caused overload resolution confusion.
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="step">Number of bytes each matrix row occupies. The value should include the padding bytes at the end of each row, if any.
    /// If the parameter is missing (set to AUTO_STEP ), no padding is assumed and the actual step is calculated as cols*elemSize() .</param>
    protected Mat(int rows, int cols, MatType type, Array data, long step = 0)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentOutOfRangeException.ThrowIfNegative(step);
        var bytes = RequiredBytes([rows, cols], type, step == 0 ? [] : [checked((nint)step)]);
        using var pinLifetime = new ArrayPinningLifetime(data, bytes);
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new8(rows, cols, type, pinLifetime.DataPtr, new IntPtr(step), out var p));
        InitSafeHandle(p);
        HeaderPin.Set(ref headerPin, Handle, pinLifetime);
    }

    /// <summary>
    /// Constructor for matrix headers pointing to user-allocated data.
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="step">Number of bytes each matrix row occupies. The value should include the padding bytes at the end of each row, if any.
    /// If the parameter is missing (set to AUTO_STEP ), no padding is assumed and the actual step is calculated as cols*elemSize() .</param>
    [Obsolete(SharedPixelDataMessage, DiagnosticId = PixelDataDiagnosticId, UrlFormat = PixelDataMigrationUrl)]
    public static Mat FromPixelData(int rows, int cols, MatType type, Array data, long step = 0)
        => new (rows, cols, type, data, step);

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="steps">Array of ndims-1 steps in case of a multi-dimensional array (the last step is always set to the element size). 
    /// If not specified, the matrix is assumed to be continuous.</param>
    [Obsolete(BorrowedPixelDataMessage, DiagnosticId = PixelDataDiagnosticId, UrlFormat = PixelDataMigrationUrl)]
    public static Mat FromPixelData(IEnumerable<int> sizes, MatType type, IntPtr data, IEnumerable<long>? steps = null)
        => new(CreatePixelHeader(sizes, type, data, steps));

    internal static IntPtr CreatePixelHeader(IEnumerable<int> sizes, MatType type, IntPtr data, IEnumerable<long>? steps)
    {
        ArgumentNullException.ThrowIfNull(sizes);
        if (data == IntPtr.Zero)
            throw new ArgumentNullException(nameof(data));
        var shape = sizes.ToArray();
        var strides = GetPixelSteps(shape, steps);
        RequiredBytes(shape, type, strides);
        return CreatePixelHeader(shape, type, data, strides);
    }

    private static IntPtr CreatePixelHeader(int[] shape, MatType type, IntPtr data, IntPtr[]? strides)
    {
        IntPtr p;
        if (strides is null)
            NativeMethods.HandleException(NativeMethods.core_Mat_new9(shape.Length, shape, type, data, IntPtr.Zero, out p));
        else
            NativeMethods.HandleException(NativeMethods.core_Mat_new9(shape.Length, shape, type, data, strides, out p));
        return p;
    }

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="steps">Array of ndims-1 steps in case of a multi-dimensional array (the last step is always set to the element size). 
    /// If not specified, the matrix is assumed to be continuous.</param>
    protected Mat(IEnumerable<int> sizes, MatType type, Array data, IEnumerable<long>? steps = null)
    {
        ArgumentNullException.ThrowIfNull(sizes);
        ArgumentNullException.ThrowIfNull(data);

        var shape = sizes.ToArray();
        var strides = GetPixelSteps(shape, steps);
        using var pinLifetime = new ArrayPinningLifetime(data, RequiredBytes(shape, type, strides));
        InitSafeHandle(CreatePixelHeader(shape, type, pinLifetime.DataPtr, strides));
        HeaderPin.Set(ref headerPin, Handle, pinLifetime);
    }

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="steps">Array of ndims-1 steps in case of a multi-dimensional array (the last step is always set to the element size). 
    /// If not specified, the matrix is assumed to be continuous.</param>
    [Obsolete(SharedPixelDataMessage, DiagnosticId = PixelDataDiagnosticId, UrlFormat = PixelDataMigrationUrl)]
    public static Mat FromPixelData(IEnumerable<int> sizes, MatType type, Array data, IEnumerable<long>? steps = null)
        => new (sizes, type, data, steps);

    /// <summary>
    /// constructs n-dimensional matrix
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.
    /// An empty array creates a 0-dimensional scalar (one element), a single size creates a 1-dimensional matrix,
    /// and a zero size creates an empty matrix.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices,
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <exception cref="ArgumentNullException"><paramref name="sizes"/> is null.
    /// Use <see cref="MatShape.Empty"/> to construct an empty matrix from a shape.</exception>
    public Mat(int[] sizes, MatType type)
        : this((IEnumerable<int>)sizes, type)
    {
        // Without this overload an int[] argument is ambiguous between IEnumerable<int> and MatShape.
    }

    /// <summary>
    /// constructs n-dimensional matrix
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.
    /// An empty array creates a 0-dimensional scalar (one element), a single size creates a 1-dimensional matrix,
    /// and a zero size creates an empty matrix.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices,
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="s">Value to initialize each element with.</param>
    /// <exception cref="ArgumentNullException"><paramref name="sizes"/> is null.
    /// Use <see cref="MatShape.Empty"/> to construct an empty matrix from a shape.</exception>
    public Mat(int[] sizes, MatType type, Scalar s)
        : this((IEnumerable<int>)sizes, type, s)
    {
    }

    /// <summary>
    /// constructs n-dimensional matrix
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices,
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    public Mat(IEnumerable<int> sizes, MatType type)
    {
        ArgumentNullException.ThrowIfNull(sizes);

#pragma warning disable CA1508
        var sizesArray = sizes as int[] ?? sizes.ToArray();
#pragma warning restore CA1508
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new10(sizesArray.Length, sizesArray, type, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// constructs n-dimensional matrix
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="s">An optional value to initialize each matrix element with. 
    /// To set all the matrix elements to the particular value after the construction, use SetTo(Scalar s) method .</param>
    public Mat(IEnumerable<int> sizes, MatType type, Scalar s)
    {
        ArgumentNullException.ThrowIfNull(sizes);
#pragma warning disable CA1508
        var sizesArray = sizes as int[] ?? sizes.ToArray();
#pragma warning restore CA1508
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new11(sizesArray.Length, sizesArray, type, s, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// Constructs a matrix of the given shape (OpenCV 5). The shape may be N-D, a 0-D scalar or empty,
    /// and can carry a data layout and channel count.
    /// </summary>
    /// <param name="shape">Matrix shape.</param>
    /// <param name="type">Array type.</param>
    public Mat(MatShape shape, MatType type)
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_newFromMatShape(
                shape.NativeDims, shape.NativeSizes, (int)shape.Layout, shape.Channels, type, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// Constructs a matrix of the given shape (OpenCV 5), initialized with the given value.
    /// </summary>
    /// <param name="shape">Matrix shape.</param>
    /// <param name="type">Array type.</param>
    /// <param name="s">Value to initialize each element with.</param>
    public Mat(MatShape shape, MatType type, Scalar s)
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_newFromMatShapeScalar(
                shape.NativeDims, shape.NativeSizes, (int)shape.Layout, shape.Channels, type, s, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// Releases this header's reference to the pixel data and leaves the matrix empty and reusable.
    /// Independent headers retain their references. Finish using borrowed pixel references and spans
    /// before calling this method. Use <c>Dispose()</c> or a using declaration for final cleanup.
    /// </summary>
    public void Release()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(NativeMethods.core_Mat_release(Handle));
        HeaderPin.Set(ref headerPin, Handle, null);
    }

    /// <summary>
    /// Wraps a native cv::Mat* pointer in a SafeHandle.
    /// </summary>
    /// <param name="handle">Native cv::Mat* pointer.</param>
    /// <param name="ownsHandle">
    /// <c>true</c> (default) to delete the native Mat when this instance is disposed/finalized;
    /// <c>false</c> for a borrowed view that must not be deleted (e.g. a sub-object owned by
    /// another OpenCV object).
    /// </param>
    private void InitSafeHandle(IntPtr handle, bool ownsHandle = true)
        => SetSafeHandle(new OpenCvPtrSafeHandle(
            handle, ownsHandle, static h => { NativeMethods.core_Mat_delete(h); }));

    #region Static Initializers

    /// <summary>
    /// Creates the Mat instance from System.IO.Stream
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="mode"></param>
    /// <returns></returns>
    public static Mat FromStream(Stream stream, ImreadModes mode)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (stream.Length > int.MaxValue)
            throw new ArgumentException("Not supported stream (too long)");

        var data = StreamBuffer.ReadRemaining(stream);
        return data.IsEmpty ? ImDecode(Array.Empty<byte>(), mode) : ImDecode(data, mode);
    }

    /// <summary>
    /// Creates the Mat instance from image data (using cv::decode) 
    /// </summary>
    /// <param name="imageBytes"></param>
    /// <param name="mode"></param>
    /// <returns></returns>
    public static Mat ImDecode(byte[] imageBytes, ImreadModes mode = ImreadModes.Color)
    {
        ArgumentNullException.ThrowIfNull(imageBytes);
        return Cv2.ImDecode(imageBytes, mode);
    }

    /// <summary>
    /// Reads image from the specified buffer in memory.
    /// </summary>
    /// <param name="span">The input slice of bytes.</param>
    /// <param name="mode">The same flags as in imread</param>
    /// <returns></returns>
    public static Mat ImDecode(ReadOnlySpan<byte> span, ImreadModes mode = ImreadModes.Color) 
        => Cv2.ImDecode(span, mode);

    /// <summary>
    /// Creates the Mat instance from image data (using cv::decode) 
    /// </summary>
    /// <param name="imageBytes"></param>
    /// <param name="mode"></param>
    /// <returns></returns>
    [Obsolete("Use Mat.ImDecode() instead.")]
    public static Mat FromImageData(byte[] imageBytes, ImreadModes mode = ImreadModes.Color)
        => ImDecode(imageBytes, mode);

    /// <summary>
    /// Reads image from the specified buffer in memory.
    /// </summary>
    /// <param name="span">The input slice of bytes.</param>
    /// <param name="mode">The same flags as in imread</param>
    /// <returns></returns>
    [Obsolete("Use Mat.ImDecode() instead.")]
    public static Mat FromImageData(ReadOnlySpan<byte> span, ImreadModes mode = ImreadModes.Color)
        => ImDecode(span, mode);

    #endregion

    #endregion

    #region Static

    /// <summary>
    /// Extracts a diagonal from a matrix, or creates a diagonal matrix.
    /// </summary>
    /// <param name="d">One-dimensional matrix that represents the main diagonal.</param>
    /// <returns></returns>
    public static Mat Diag(Mat d)
    {
        ArgumentNullException.ThrowIfNull(d);            

        NativeMethods.HandleException(
            NativeMethods.core_Mat_diag_static(d.CvPtr, out var ret));
        GC.KeepAlive(d);
        var retVal = new Mat(ret);
        return retVal;
    }
        
    /// <summary>
    /// Returns a zero array of the specified size and type.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static MatExpr Zeros(int rows, int cols, MatType type)
        => MatExpr.FromExpr(() =>
        {
            NativeMethods.HandleException(
                NativeMethods.core_Mat_zeros1(rows, cols, type, out var ret));
            return new NativeMatExpr(ret);
        });

    /// <summary>
    /// Returns a zero array of the specified size and type.
    /// </summary>
    /// <param name="size">Alternative to the matrix size specification Size(cols, rows) .</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static MatExpr Zeros(Size size, MatType type)
        => Zeros(size.Height, size.Width, type);

    /// <summary>
    /// Returns a zero array of the specified size and type.
    /// </summary>
    /// <param name="type">Created matrix type.</param>
    /// <param name="sizes"></param>
    /// <returns></returns>
    public static MatExpr Zeros(MatType type, params int[] sizes)
    {
        ArgumentNullException.ThrowIfNull(sizes);

        return MatExpr.FromExpr(() =>
        {
            NativeMethods.HandleException(
                NativeMethods.core_Mat_zeros2(sizes.Length, sizes, type, out var ret));
            return new NativeMatExpr(ret);
        });
    }

    /// <summary>
    /// Returns a zero array of the specified shape and type (OpenCV 5, <see cref="MatShape"/>).
    /// </summary>
    /// <param name="shape">Created matrix shape.</param>
    /// <param name="type">Created matrix type.</param>
    public static MatExpr Zeros(MatShape shape, MatType type)
        => MatExpr.FromExpr(() =>
        {
            NativeMethods.HandleException(
                NativeMethods.core_Mat_zeros_MatShape(
                    shape.NativeDims, shape.NativeSizes, (int)shape.Layout, shape.Channels, type, out var ret));
            return new NativeMatExpr(ret);
        });

    /// <summary>
    /// Returns an array of all 1’s of the specified size and type.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static MatExpr Ones(int rows, int cols, MatType type)
        => MatExpr.FromExpr(() =>
        {
            NativeMethods.HandleException(
                NativeMethods.core_Mat_ones1(rows, cols, type, out var ret));
            return new NativeMatExpr(ret);
        });

    /// <summary>
    /// Returns an array of all 1’s of the specified size and type.
    /// </summary>
    /// <param name="size">Alternative to the matrix size specification Size(cols, rows) .</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static MatExpr Ones(Size size, MatType type)
        => Ones(size.Height, size.Width, type);

    /// <summary>
    /// Returns an array of all 1’s of the specified size and type.
    /// </summary>
    /// <param name="type">Created matrix type.</param>
    /// <param name="sizes">Array of integers specifying the array shape.</param>
    /// <returns></returns>
    public static MatExpr Ones(MatType type, params int[] sizes)
    {
        ArgumentNullException.ThrowIfNull(sizes);

        return MatExpr.FromExpr(() =>
        {
            NativeMethods.HandleException(
                NativeMethods.core_Mat_ones2(sizes.Length, sizes, type, out var ret));
            return new NativeMatExpr(ret);
        });
    }

    /// <summary>
    /// Returns an array of all 1's of the specified shape and type (OpenCV 5, <see cref="MatShape"/>).
    /// </summary>
    /// <param name="shape">Created matrix shape.</param>
    /// <param name="type">Created matrix type.</param>
    public static MatExpr Ones(MatShape shape, MatType type)
        => MatExpr.FromExpr(() =>
        {
            NativeMethods.HandleException(
                NativeMethods.core_Mat_ones_MatShape(
                    shape.NativeDims, shape.NativeSizes, (int)shape.Layout, shape.Channels, type, out var ret));
            return new NativeMatExpr(ret);
        });

    /// <summary>
    /// Returns an identity matrix of the specified size and type.
    /// </summary>
    /// <param name="size">Alternative to the matrix size specification Size(cols, rows) .</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static MatExpr Eye(Size size, MatType type)
        => Eye(size.Height, size.Width, type);

    /// <summary>
    /// Returns an identity matrix of the specified size and type.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static MatExpr Eye(int rows, int cols, MatType type)
        => MatExpr.FromExpr(() =>
        {
            NativeMethods.HandleException(
                NativeMethods.core_Mat_eye(rows, cols, type, out var ret));
            return new NativeMatExpr(ret);
        });

    /// <summary>
    /// Returns a zero array of the specified size and type as <see cref="Mat"/>.
    /// Unlike <see cref="Zeros(int,int,MatType)"/>, this method returns a <see cref="Mat"/> directly,
    /// so a single <c>using</c> statement is sufficient to manage its lifetime.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static Mat ZerosMat(int rows, int cols, MatType type)
        => Zeros(rows, cols, type);

    /// <summary>
    /// Returns a zero array of the specified size and type as <see cref="Mat"/>.
    /// Unlike <see cref="Zeros(Size,MatType)"/>, this method returns a <see cref="Mat"/> directly,
    /// so a single <c>using</c> statement is sufficient to manage its lifetime.
    /// </summary>
    /// <param name="size">Alternative to the matrix size specification Size(cols, rows).</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static Mat ZerosMat(Size size, MatType type)
        => ZerosMat(size.Height, size.Width, type);

    /// <summary>
    /// Returns an array of all 1's of the specified size and type as <see cref="Mat"/>.
    /// Unlike <see cref="Ones(int,int,MatType)"/>, this method returns a <see cref="Mat"/> directly,
    /// so a single <c>using</c> statement is sufficient to manage its lifetime.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static Mat OnesMat(int rows, int cols, MatType type)
        => Ones(rows, cols, type);

    /// <summary>
    /// Returns an array of all 1's of the specified size and type as <see cref="Mat"/>.
    /// Unlike <see cref="Ones(Size,MatType)"/>, this method returns a <see cref="Mat"/> directly,
    /// so a single <c>using</c> statement is sufficient to manage its lifetime.
    /// </summary>
    /// <param name="size">Alternative to the matrix size specification Size(cols, rows).</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static Mat OnesMat(Size size, MatType type)
        => OnesMat(size.Height, size.Width, type);

    /// <summary>
    /// Returns an identity matrix of the specified size and type as <see cref="Mat"/>.
    /// Unlike <see cref="Eye(int,int,MatType)"/>, this method returns a <see cref="Mat"/> directly,
    /// so a single <c>using</c> statement is sufficient to manage its lifetime.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static Mat EyeMat(int rows, int cols, MatType type)
        => Eye(rows, cols, type);

    /// <summary>
    /// Returns an identity matrix of the specified size and type as <see cref="Mat"/>.
    /// Unlike <see cref="Eye(Size,MatType)"/>, this method returns a <see cref="Mat"/> directly,
    /// so a single <c>using</c> statement is sufficient to manage its lifetime.
    /// </summary>
    /// <param name="size">Alternative to the matrix size specification Size(cols, rows).</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static Mat EyeMat(Size size, MatType type)
        => EyeMat(size.Height, size.Width, type);

    #region FromArray

    /// <summary>
    /// Initializes as N x 1 matrix and copies array data to this
    /// </summary>
    /// <param name="arr">Source array data to be copied to this</param>
    public static Mat<TElem> FromArray<TElem>(params TElem[] arr)
        where TElem : unmanaged
    {
        ArgumentNullException.ThrowIfNull(arr);
        if (arr.Length == 0)
            throw new ArgumentException("arr.Length == 0");

        var numElems = arr.Length /* / ThisChannels*/;
        var mat = new Mat<TElem>(numElems, 1);
        if (!mat.SetArray(arr))
            throw new OpenCvSharpException("Failed to copy pixel data into cv::Mat");
        return mat;
    }

    /// <summary>
    /// Initializes as M x N matrix and copies array data to this
    /// </summary>
    /// <param name="arr">Source array data to be copied to this</param>
    public static Mat<TElem> FromArray<TElem>(TElem[,] arr)
        where TElem : unmanaged
    {
        ArgumentNullException.ThrowIfNull(arr);
        if (arr.Length == 0)
            throw new ArgumentException("arr.Length == 0");

        var rows = arr.GetLength(0);
        var cols = arr.GetLength(1);
        var mat = new Mat<TElem>(rows, cols);
        if (!mat.SetRectangularArray(arr))
            throw new OpenCvSharpException("Failed to copy pixel data into cv::Mat");
        return mat;
    }

    /// <summary>
    /// Initializes as N x 1 matrix and copies array data to this
    /// </summary>
    /// <param name="enumerable">Source array data to be copied to this</param>
    public static Mat<TElem> FromArray<TElem>(IEnumerable<TElem> enumerable)
        where TElem : unmanaged =>
        FromArray(enumerable.ToArray());

    #endregion

    #endregion

    #region Operators

#pragma warning disable 1591

    public static Mat operator +(Mat mat) => mat;

    public MatExpr Plus() => MatExpr.From(this);

    public static MatExpr operator -(Mat mat) => -MatExpr.From(mat);

    public MatExpr Negate() => -this;

    public static MatExpr operator +(Mat a, Mat b) => MatExpr.From(a) + MatExpr.From(b);
    public static MatExpr operator +(Mat a, Scalar s) => MatExpr.From(a) + s;
    public static MatExpr operator +(Scalar s, Mat a) => s + MatExpr.From(a);

    public MatExpr Add(Mat m) => this + m;
    public MatExpr Add(Scalar s) => this + s;

    public static MatExpr operator -(Mat a, Mat b) => MatExpr.From(a) - MatExpr.From(b);
    public static MatExpr operator -(Mat a, Scalar s) => MatExpr.From(a) - s;
    public static MatExpr operator -(Scalar s, Mat a) => s - MatExpr.From(a);

    public MatExpr Subtract(Mat m) => this - m;
    public MatExpr Subtract(Scalar s) => this - s;

    public static MatExpr operator *(Mat a, Mat b) => MatExpr.From(a) * MatExpr.From(b);
    public static MatExpr operator *(Mat a, double s) => MatExpr.From(a) * s;
    public static MatExpr operator *(double s, Mat a) => s * MatExpr.From(a);

    public MatExpr Multiply(Mat m) => this * m;
    public MatExpr Multiply(double s) => this * s;

    public static MatExpr operator /(Mat a, Mat b) => MatExpr.From(a) / MatExpr.From(b);
    public static MatExpr operator /(Mat a, double s) => MatExpr.From(a) / s;
    public static MatExpr operator /(double s, Mat a) => s / MatExpr.From(a);

    public MatExpr Divide(Mat m) => this / m;
    public MatExpr Divide(double s) => this / s;

    public static MatExpr operator &(Mat a, Mat b) => MatExpr.From(a) & MatExpr.From(b);
    public static MatExpr operator &(Mat a, double s) => MatExpr.From(a) & s;
    public static MatExpr operator &(double s, Mat a) => s & MatExpr.From(a);

    public MatExpr BitwiseAnd(Mat m) => this & m;
    public MatExpr BitwiseAnd(double s) => this & s;

    public static MatExpr operator |(Mat a, Mat b) => MatExpr.From(a) | MatExpr.From(b);
    public static MatExpr operator |(Mat a, double s) => MatExpr.From(a) | s;
    public static MatExpr operator |(double s, Mat a) => s | MatExpr.From(a);

    public MatExpr BitwiseOr(Mat m) => this | m;
    public MatExpr BitwiseOr(double s) => this | s;

    public static MatExpr operator ^(Mat a, Mat b) => MatExpr.From(a) ^ MatExpr.From(b);
    public static MatExpr operator ^(Mat a, double s) => MatExpr.From(a) ^ s;
    public static MatExpr operator ^(double s, Mat a) => s ^ MatExpr.From(a);

    public MatExpr Xor(Mat m) => this ^ m;
    public MatExpr Xor(double s) => this ^ s;

    public static MatExpr operator ~(Mat m) => ~MatExpr.From(m);

    public MatExpr OnesComplement() => ~this;

#pragma warning restore 1591
    #endregion

    #region Comparison

    /// <summary>
    /// operator &lt;
    /// </summary>
    public MatExpr LessThan(Mat m) => MatExpr.From(this).LessThan(m);

    /// <summary>
    /// operator &lt;
    /// </summary>
    public MatExpr LessThan(double d) => MatExpr.From(this).LessThan(d);

    /// <summary>
    /// operator &lt;=
    /// </summary>
    public MatExpr LessThanOrEqual(Mat m) => MatExpr.From(this).LessThanOrEqual(m);

    /// <summary>
    /// operator &lt;=
    /// </summary>
    public MatExpr LessThanOrEqual(double d) => MatExpr.From(this).LessThanOrEqual(d);

    /// <summary>
    /// operator ==
    /// </summary>
    public MatExpr Equals(Mat m) => MatExpr.From(this).Equal(m);

    /// <summary>
    /// operator ==
    /// </summary>
    public MatExpr Equals(double d) => MatExpr.From(this).Equal(d);

    /// <summary>
    /// operator !=
    /// </summary>
    public MatExpr NotEquals(Mat m) => MatExpr.From(this).NotEqual(m);

    /// <summary>
    /// operator !=
    /// </summary>
    public MatExpr NotEquals(double d) => MatExpr.From(this).NotEqual(d);

    /// <summary>
    /// operator &gt;
    /// </summary>
    public MatExpr GreaterThan(Mat m) => MatExpr.From(this).GreaterThan(m);

    /// <summary>
    /// operator &gt;
    /// </summary>
    public MatExpr GreaterThan(double d) => MatExpr.From(this).GreaterThan(d);

    /// <summary>
    /// operator &gt;=
    /// </summary>
    public MatExpr GreaterThanOrEqual(Mat m) => MatExpr.From(this).GreaterThanOrEqual(m);

    /// <summary>
    /// operator &gt;=
    /// </summary>
    public MatExpr GreaterThanOrEqual(double d) => MatExpr.From(this).GreaterThanOrEqual(d);

    #endregion

    #region Public Methods

    #region Mat Indexers

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowStart">Start row of the extracted submatrix. The upper boundary is not included.</param>
    /// <param name="rowEnd">End row of the extracted submatrix. The upper boundary is not included.</param>
    /// <param name="colStart">Start column of the extracted submatrix. The upper boundary is not included.</param>
    /// <param name="colEnd">End column of the extracted submatrix. The upper boundary is not included.</param>
    /// <returns></returns>
    public Mat this[int rowStart, int rowEnd, int colStart, int colEnd]
    {
        get => SubMat(rowStart, rowEnd, colStart, colEnd);
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            value.ThrowIfDisposed();
            //if (Type() != value.Type())
            //    throw new ArgumentException("Mat type mismatch");
            if (Dims != value.Dims)
                throw new ArgumentException("Dimension mismatch");

            using var sub = SubMat(rowStart, rowEnd, colStart, colEnd);
            if (sub.Size() != value.Size())
                throw new ArgumentException("Specified ROI != mat.Size()");
            value.CopyTo(sub);
        }
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowRange">Start and end row of the extracted submatrix. The upper boundary is not included.
    /// To select all the rows, use Range.All().</param>
    /// <param name="colRange">Start and end column of the extracted submatrix.
    /// The upper boundary is not included. To select all the columns, use Range.All().</param>
    /// <returns></returns>
    public Mat this[System.Range rowRange, System.Range colRange]
    {
        get => SubMat(rowRange, colRange);
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            value.ThrowIfDisposed();
            //if (Type() != value.Type())
            //    throw new ArgumentException("Mat type mismatch");
            if (Dims != value.Dims)
                throw new ArgumentException("Dimension mismatch");

            using var sub = SubMat(rowRange, colRange);
            if (sub.Size() != value.Size())
                throw new ArgumentException("Specified ROI != mat.Size()");
            value.CopyTo(sub);
        }
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowRange">Start and end row of the extracted submatrix. The upper boundary is not included. 
    /// To select all the rows, use Range.All().</param>
    /// <param name="colRange">Start and end column of the extracted submatrix. 
    /// The upper boundary is not included. To select all the columns, use Range.All().</param>
    /// <returns></returns>
    public Mat this[Range rowRange, Range colRange]
    {
        get => SubMat(rowRange, colRange);
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            value.ThrowIfDisposed();
            //if (Type() != value.Type())
            //    throw new ArgumentException("Mat type mismatch");
            if (Dims != value.Dims)
                throw new ArgumentException("Dimension mismatch");

            using var sub = SubMat(rowRange, colRange);
            if (sub.Size() != value.Size())
                throw new ArgumentException("Specified ROI != mat.Size()");
            value.CopyTo(sub);
        }
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="roi">Extracted submatrix specified as a rectangle.</param>
    /// <returns></returns>
    [SuppressMessage("Microsoft.Design", "CA1043: Use integral or string argument for indexers")]
    public Mat this[Rect roi]
    {
        get => SubMat(roi);
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            value.ThrowIfDisposed();
            //if (Type() != value.Type())
            //    throw new ArgumentException("Mat type mismatch");
            if (Dims != value.Dims)
                throw new ArgumentException("Dimension mismatch");

            if (roi.Size != value.Size())
                throw new ArgumentException("Specified ROI != mat.Size()");
            using var sub = SubMat(roi);
            value.CopyTo(sub);
        }
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="ranges">Array of selected ranges along each array dimension.</param>
    /// <returns></returns>
    [SuppressMessage("Microsoft.Design", "CA1043: Use integral or string argument for indexers")]
    public Mat this[params Range[] ranges]
    {
        get => SubMat(ranges);
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            value.ThrowIfDisposed();
            //if (Type() != value.Type())
            //    throw new ArgumentException("Mat type mismatch");

            using var sub = SubMat(ranges);

            var dims = Dims;
            if (dims != value.Dims)
                throw new ArgumentException("Dimension mismatch");
            for (var i = 0; i < dims; i++)
            {
                if (sub.Size(i) != value.Size(i))
                    throw new ArgumentException("Size mismatch at dimension " + i);
            }

            value.CopyTo(sub);
        }
    }

    #endregion

    /// <summary>
    /// Retrieve UMat from Mat
    /// </summary>
    /// <param name="accessFlags"></param>
    /// <param name="usageFlags"></param>
    /// <returns></returns>
    [UnsupportedOSPlatform("browser")]
    public UMat GetUMat(AccessFlag accessFlags, UMatUsageFlags usageFlags)
    {
        ThrowIfDisposed();
        var hostDataStart = DataStart;
        NativeMethods.HandleException(
            NativeMethods.core_Mat_getUMat(Handle, (int)accessFlags, (int)usageFlags, out var matPtr));
        return new UMat(matPtr, Pin, hostDataStart);
    }

    /// <summary>
    /// Creates a matrix header for the specified matrix column.
    /// </summary>
    /// <param name="x">A 0-based column index.</param>
    /// <returns></returns>
    public virtual Mat Col(int x)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_col(Handle, x, out var matPtr));
        return CreateSlice(matPtr);
    }

    /// <summary>
    /// Creates a matrix header for the specified column span.
    /// </summary>
    /// <param name="startCol">An inclusive 0-based start index of the column span.</param>
    /// <param name="endCol"> An exclusive 0-based ending index of the column span.</param>
    /// <returns></returns>
    public virtual Mat ColRange(int startCol, int endCol)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_colRange(Handle, startCol, endCol, out var matPtr));
        return CreateSlice(matPtr);
    }

    /// <summary>
    /// Creates a matrix header for the specified column span.
    /// </summary>
    /// <param name="range"></param>
    /// <returns></returns>
    public virtual Mat ColRange(Range range)
        => ColRange(range.Start, range.End);

    /// <summary>
    /// Creates a matrix header for the specified column span.
    /// </summary>
    /// <param name="range"></param>
    /// <returns></returns>
    public virtual Mat ColRange(System.Range range)
    {
        var (colStart, colLength) = range.GetOffsetAndLength(Cols);
        return ColRange(colStart, colStart + colLength);
    }

    /// <summary>
    /// Creates a matrix header for the specified matrix row.
    /// </summary>
    /// <param name="y">A 0-based row index.</param>
    /// <returns></returns>
    public virtual Mat Row(int y)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_row(Handle, y, out var matPtr));
        return CreateSlice(matPtr);
    }

    /// <summary>
    /// Creates a matrix header for the specified row span.
    /// </summary>
    /// <param name="startRow"></param>
    /// <param name="endRow"></param>
    /// <returns></returns>
    public virtual Mat RowRange(int startRow, int endRow)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_rowRange(Handle, startRow, endRow, out var matPtr));
        return CreateSlice(matPtr);
    }

    /// <summary>
    ///  Creates a matrix header for the specified row span.
    /// </summary>
    /// <param name="range"></param>
    /// <returns></returns>
    public virtual Mat RowRange(Range range)
        => RowRange(range.Start, range.End);

    /// <summary>
    ///  Creates a matrix header for the specified row span.
    /// </summary>
    /// <param name="range"></param>
    /// <returns></returns>
    public virtual Mat RowRange(System.Range range)
    {
        var (rowStart, rowLength) = range.GetOffsetAndLength(Rows);
        return RowRange(rowStart, rowStart + rowLength);
    }

    /// <summary>
    /// Single-column matrix that forms a diagonal matrix or index of the diagonal, with the following values:
    /// </summary>
    /// <param name="d">Single-column matrix that forms a diagonal matrix or index of the diagonal, with the following values:</param>
    /// <returns></returns>
    public Mat Diag(MatDiagType d = MatDiagType.Main)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_diag(Handle, (int)d, out var ret));
        return CreateView(ret);
    }

    /// <summary>
    /// Creates a full copy of the matrix.
    /// </summary>
    /// <returns></returns>
    public virtual Mat Clone()
    {
        ThrowIfDisposed();
            
        if (Empty())            
            return new Mat(Size(), Type());     

        NativeMethods.HandleException(
            NativeMethods.core_Mat_clone(Handle, out var ret));
        var retVal = new Mat(ret);
        return retVal;
    }

    /// <summary>
    /// Returns the partial Mat of the specified Mat
    /// </summary>
    /// <param name="roi"></param>
    /// <returns></returns>
    public virtual Mat Clone(Rect roi)
    {
        using var part = new Mat(this, roi);
        return part.Clone();
    }

    /// <summary>
    /// Copies the matrix to another one.
    /// </summary>
    /// <param name="m">Destination matrix. OpenCV may convert the depth for a fixed-type output.</param>
    /// <param name="mask">Operation mask. Its non-zero elements indicate which matrix elements need to be copied.</param>
    public void CopyTo(OutputArray m, InputArray mask = default)
    {
        ThrowIfDisposed();
        Cv2.CopyTo(this, m, mask);
    }

    /// <summary>
    /// Copies the matrix to another one.
    /// </summary>
    /// <param name="m">Destination matrix. OpenCV may convert the depth for a fixed-type output.</param>
    /// <param name="mask">Operation mask. Its non-zero elements indicate which matrix elements need to be copied.</param>
    public void CopyTo(Mat m, InputArray mask = default)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(m);
        m.ThrowIfDisposed();
        CopyTo((OutputArray)m, mask);
    }

    /// <summary>
    /// Converts an array to another data type with optional scaling.
    /// </summary>
    /// <param name="m">Output matrix. A typed Mat must match the requested depth and the source channel count.</param>
    /// <param name="rtype">desired output matrix type or, rather, the depth since the number of channels are the same as the input has; 
    /// if rtype is negative, the output matrix will have the same type as the input.</param>
    /// <param name="alpha">optional scale factor.</param>
    /// <param name="beta">optional delta added to the scaled values.</param>
    /// <exception cref="OpenCvSharpException">The requested output type conflicts with the typed destination.</exception>
    public void ConvertTo(OutputArray m, MatType rtype, double alpha = 1, double beta = 0)
    {
        ThrowIfDisposed();
        if (m.Source is Mat destination)
            CheckDestination(destination, rtype);

        NativeMethods.HandleException(
            NativeMethods.core_Mat_convertTo(Handle, m.Proxy, rtype, alpha, beta));

        GC.KeepAlive(m.Source);
    }
        
    /// <summary>
    /// Provides a functional form of convertTo.
    /// </summary>
    /// <param name="m">Destination array.</param>
    /// <param name="type">Desired destination array depth (or -1 if it should be the same as the source type).</param>
    /// <exception cref="OpenCvSharpException">The assigned element type conflicts with the typed destination.</exception>
    public void AssignTo(Mat m, MatType? type = null)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(m);

        var depth = type?.Value ?? -1;
        CheckDestination(m, depth);
        // A borrowed header can alias the destination without carrying its own pin.
        var replacePin = depth < 0 && !ReferenceEquals(this, m) &&
            (Pin is not null || (m.Pin is not null && DataStart != m.DataStart));
        NativeMethods.HandleException(
            NativeMethods.core_Mat_assignTo(Handle, m.CvPtr, depth));
        if (replacePin)
            HeaderPin.Set(ref m.headerPin, m.Handle, Pin);

        GC.KeepAlive(m);
    }
        
    /// <summary>
    /// Sets all or some of the array elements to the specified value.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="mask"></param>
    /// <returns></returns>
    public Mat SetTo(Scalar value, Mat? mask = null)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_Mat_setTo_Scalar(Handle, value, mask?.Handle ?? OpenCvSafeHandle.Null));

        return this;
    }

    /// <summary>
    /// Sets all or some of the array elements to the specified value.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="mask"></param>
    /// <returns></returns>
    public Mat SetTo(InputArray value, Mat? mask = null)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_Mat_setTo_InputArray(Handle, value.Proxy, mask?.Handle ?? OpenCvSafeHandle.Null));

        GC.KeepAlive(value.Source);
        return this;
    }
        
    /// <summary>Returns a shared 2-D view with the requested positive row count, preserving channels.</summary>
    public virtual Mat ReshapeRows(int rows)
    {
        var channels = Channels();
        return ReshapeCore(MatReshape.Rows(Total(), channels, channels, rows), channels);
    }

    /// <summary>
    /// Regroups scalar components without copying. By default only the last axis changes.
    /// Specify a positive row count to obtain a 2-D view with new row boundaries.
    /// </summary>
    public Mat ReshapeChannels(int channels, int? rows = null)
    {
        var sourceChannels = Channels();
        var sizes = rows is { } count
            ? MatReshape.Rows(Total(), sourceChannels, channels, count)
            : MatReshape.Channels(Enumerable.Range(0, Dims).Select(Size).ToArray(), sourceChannels, channels);
        return ReshapeCore(sizes, channels, regroupChannels: rows is null);
    }

    /// <summary>
    /// Returns a shared view with the exact target dimensions and unchanged channels.
    /// Use positive axis lengths or a scalar shape. Inferred dimensions and layout metadata are unsupported.
    /// </summary>
    public virtual Mat Reshape(MatShape shape)
        => ReshapeCore(MatReshape.Dimensions(shape), Channels());

    private Mat ReshapeCore(int[] sizes, int channels, bool regroupChannels = false)
    {
        var sourceChannels = Channels();
        var dims = Dims;
        var continuous = IsContinuous();
        var preserveStrides = regroupChannels && dims > 2 && !continuous;
        MatReshape.Validate(sizes, channels, Total(), sourceChannels, dims, Rows, continuous, preserveStrides);
        // Only reshape(cn, 0) preserves the outer strides of a non-contiguous tensor.
        NativeMethods.HandleException(
            preserveStrides
                ? NativeMethods.core_Mat_reshape1(Handle, channels, 0, out var ret)
                : NativeMethods.core_Mat_reshape2(Handle, channels, sizes.Length, sizes, out ret));
        return channels == sourceChannels ? CreateSlice(ret) : CreateView(ret);
    }

    /// <summary>
    /// Builds a deferred transpose expression. Keep the source undisposed until evaluation.
    /// Use <c>T().ToMat()</c> or <c>T().ToMat&lt;TElement&gt;()</c> for immediate evaluation.
    /// </summary>
    public MatExpr T() => MatExpr.From(this).T();

    /// <summary>
    /// Inverses a matrix.
    /// </summary>
    /// <param name="method">Matrix inversion method</param>
    /// <returns></returns>
    public MatExpr Inv(DecompTypes method = DecompTypes.LU) => MatExpr.From(this).Inv(method);

    /// <summary>
    /// Performs an element-wise multiplication or division of the two matrices.
    /// </summary>
    /// <param name="m"></param>
    /// <param name="scale"></param>
    /// <returns></returns>
    public MatExpr Mul(InputArray m, double scale = 1)
    {
        // MatExpr.FromExpr defers evaluation via a captured delegate, and ref structs cannot be
        // captured by a closure — so the proxy and its keepalive source are captured by value instead.
        var proxy = m.Proxy;
        var source = m.Source;

        return MatExpr.FromExpr(() =>
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.core_Mat_mul(Handle, proxy, scale, out var ret));
            GC.KeepAlive(source);
            return new NativeMatExpr(ret);
        });
    }

    /// <summary>
    /// Computes a cross-product of two 3-element vectors.
    /// </summary>
    /// <param name="m">Another cross-product operand.</param>
    /// <returns></returns>
    public Mat Cross(InputArray m)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_Mat_cross(Handle, m.Proxy, out var ret));

        GC.KeepAlive(m.Source);
        var retVal = new Mat(ret);
        return retVal;
    }
        
    /// <summary>
    /// Computes a dot-product of two vectors.
    /// </summary>
    /// <param name="m">another dot-product operand.</param>
    /// <returns></returns>
    public double Dot(InputArray m)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_Mat_dot(Handle, m.Proxy, out var ret));

        GC.KeepAlive(m.Source);
        return ret;
    }
        
    /// <summary>
    /// Allocates new array data if needed.
    /// </summary>
    /// <param name="rows">New number of rows.</param>
    /// <param name="cols">New number of columns.</param>
    /// <param name="type">New matrix type.</param>
    public void Create(int rows, int cols, MatType type)
    {
        ThrowIfDisposed();
        if (ExpectedType is { } expected)
            CheckOutputType(expected, type);
        using var change = new StorageChange(this);
        NativeMethods.HandleException(
            NativeMethods.core_Mat_create1(Handle, rows, cols, type));
    }

    /// <summary>
    /// Allocates new array data if needed.
    /// </summary>
    /// <param name="size">Alternative new matrix size specification: Size(cols, rows)</param>
    /// <param name="type">New matrix type.</param>
    public void Create(Size size, MatType type) 
        => Create(size.Height, size.Width, type);

    /// <summary>
    /// Allocates new array data if needed.
    /// </summary>
    /// <param name="sizes">Array of integers specifying a new array shape.</param>
    /// <param name="type">New matrix type.</param>
    public void Create(MatType type, params int[] sizes)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(sizes);
        if (sizes.Length < 2)
            throw new ArgumentException("sizes.Length < 2");
        if (ExpectedType is { } expected)
            CheckOutputType(expected, type);
        using var change = new StorageChange(this);
        NativeMethods.HandleException(
            NativeMethods.core_Mat_create2(Handle, sizes.Length, sizes, type));
    }

    // OpenCV 5 implements growth through rowRange, which cannot copy a true
    // one-dimensional vector reliably. A column matrix is safe.
    private void RequireRowAxis()
    {
        if (Dims < 2)
            throw new InvalidOperationException("Row operations require at least two dimensions. Use an N x 1 matrix for a vector.");
    }

    private bool NeedsRowOperation(int sz)
    {
        ThrowIfDisposed();
        ArgumentOutOfRangeException.ThrowIfNegative(sz);
        // Empty() is also true for a 5 x 0 matrix, which still has rows to remove.
        if (sz == 0 && Empty() && (Dims == 0 || Size(0) == 0))
            return false;
        RequireRowAxis();
        if (sz > 0 && Total(1) == 0)
            throw new InvalidOperationException("A non-empty row shape is required. Specify the column count or use PushBack(Mat) first.");
        return true;
    }
        
    /// <summary>
    /// Reserves capacity along the first dimension, preserving the shape and pixels.
    /// Reallocation invalidates borrowed pixel references and spans.
    /// </summary>
    /// <param name="sz">Number of rows.</param>
    public void Reserve(int sz)
    {
        if (!NeedsRowOperation(sz) || sz == 0)
            return;
        using var change = new StorageChange(this);
        NativeMethods.HandleException(
            NativeMethods.core_Mat_reserve(Handle, new IntPtr(sz)));
    }

    /// <summary>
    /// Reserves byte storage. The shape and contents may change. For an empty typed
    /// matrix, allocates one row rounded up to a whole number of pixels.
    /// </summary>
    /// <param name="sz">Number of bytes.</param>
    public void ReserveBuffer(int sz)
    {
        ThrowIfDisposed();
        ArgumentOutOfRangeException.ThrowIfNegative(sz);
        if (sz == 0)
            return;
        // Native reserveBuffer defaults to CV_8UC1 for every empty header.
        if (ExpectedType is { } expected && Empty())
        {
            var bytes = RequiredBytes([], expected, []);
            Create(1, checked((int)((sz - 1) / bytes + 1)), expected);
            return;
        }
        using var change = new StorageChange(this);
        NativeMethods.HandleException(
            NativeMethods.core_Mat_reserveBuffer(Handle, new IntPtr(sz)));
    }
        
    /// <summary>
    /// Changes the number of matrix rows.
    /// </summary>
    /// <param name="sz">New number of rows.</param>
    public void Resize(int sz)
    {
        if (!NeedsRowOperation(sz))
            return;
        using var change = new StorageChange(this);
        NativeMethods.HandleException(
            NativeMethods.core_Mat_resize1(Handle, new IntPtr(sz)));
    }

    /// <summary>
    /// Changes the number of matrix rows.
    /// </summary>
    /// <param name="sz">New number of rows.</param>
    /// <param name="s">Value assigned to the newly added elements.</param>
    public void Resize(int sz, Scalar s)
    {
        if (!NeedsRowOperation(sz))
            return;
        using var change = new StorageChange(this);
        NativeMethods.HandleException(
            NativeMethods.core_Mat_resize2(Handle, new IntPtr(sz), s));
    }
        
    /// <summary>
    /// Removes trailing rows (hyperplanes along the first dimension).
    /// </summary>
    /// <param name="nElems">Number of rows to remove.</param>
    public void PopBack(int nElems = 1)
    {
        ThrowIfDisposed();
        ArgumentOutOfRangeException.ThrowIfNegative(nElems);
        if (nElems == 0)
            return;
        RequireRowAxis();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(nElems, Size(0));
        using var change = new StorageChange(this);
        NativeMethods.HandleException(
            NativeMethods.core_Mat_pop_back(Handle, new IntPtr(nElems)));
    }
        
    #region PushBack

    /// <summary>
    /// Adds elements to the bottom of the matrix. (Mat.push_back)
    /// </summary>
    /// <param name="m">Added line(s)</param>
    public void PushBack(Mat m)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(m);
        m.ThrowIfDisposed();
        if (ExpectedType is { } expected)
            CheckOutputType(expected, m.Type());
        if (m.Empty())
            return;
        m.RequireRowAxis();
        if (!Empty())
            RequireRowAxis();
        using var change = new StorageChange(this);
        NativeMethods.HandleException(
            NativeMethods.core_Mat_push_back_Mat(Handle, m.CvPtr));
        GC.KeepAlive(m);
    }
        
    #endregion

    /// <summary>
    /// Locates the matrix header within a parent matrix.
    /// </summary>
    /// <param name="wholeSize">Output parameter that contains the size of the whole matrix containing *this as a part.</param>
    /// <param name="ofs">Output parameter that contains an offset of *this inside the whole matrix.</param>
    // ReSharper disable once InconsistentNaming
    public void LocateROI(out Size wholeSize, out Point ofs)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_locateROI(Handle, out wholeSize, out ofs));
    }

    /// <summary>
    /// Adjusts a submatrix size and position within the parent matrix.
    /// </summary>
    /// <param name="dtop">Shift of the top submatrix boundary upwards.</param>
    /// <param name="dbottom">Shift of the bottom submatrix boundary downwards.</param>
    /// <param name="dleft">Shift of the left submatrix boundary to the left.</param>
    /// <param name="dright">Shift of the right submatrix boundary to the right.</param>
    /// <returns></returns>
    // ReSharper disable once InconsistentNaming
    public Mat AdjustROI(int dtop, int dbottom, int dleft, int dright)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_adjustROI(Handle, dtop, dbottom, dleft, dright, out var ret));
        return CreateView(ret);
    }
        
    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowStart"></param>
    /// <param name="rowEnd"></param>
    /// <param name="colStart"></param>
    /// <param name="colEnd"></param>
    /// <returns></returns>
    public virtual Mat SubMat(int rowStart, int rowEnd, int colStart, int colEnd)
    {
        if (rowStart >= rowEnd)
            throw new ArgumentException("rowStart >= rowEnd");
        if (colStart >= colEnd)
            throw new ArgumentException("colStart >= colEnd");

        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_subMat1(Handle, rowStart, rowEnd, colStart, colEnd, out var ret));
        return CreateSlice(ret);
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowRange">Start and end row of the extracted submatrix. The upper boundary is not included.
    /// To select all the rows, use Range::all().</param>
    /// <param name="colRange">Start and end column of the extracted submatrix. The upper boundary is not included.
    /// To select all the columns, use Range::all().</param>
    /// <returns></returns>
    public virtual Mat SubMat(Range rowRange, Range colRange)
        => SubMat(rowRange.Start, rowRange.End, colRange.Start, colRange.End);

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowRange">Start and end row of the extracted submatrix. The upper boundary is not included.
    /// To select all the rows, use Range::all().</param>
    /// <param name="colRange">Start and end column of the extracted submatrix. The upper boundary is not included.
    /// To select all the columns, use Range::all().</param>
    /// <returns></returns>
    public virtual Mat SubMat(System.Range rowRange, System.Range colRange)
    {
        var (rowStart, rowLength) = rowRange.GetOffsetAndLength(Rows);
        var (colStart, colLength) = colRange.GetOffsetAndLength(Cols);
        return SubMat(rowStart, rowStart + rowLength, colStart, colStart + colLength);
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="roi">Extracted submatrix specified as a rectangle.</param>
    /// <returns></returns>
    public virtual Mat SubMat(Rect roi)
        => SubMat(roi.Y, roi.Y + roi.Height, roi.X, roi.X + roi.Width);

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="ranges">Array of selected ranges along each array dimension.</param>
    /// <returns></returns>
    public virtual Mat SubMat(Range[] ranges)
    {
        ArgumentNullException.ThrowIfNull(ranges);
        ThrowIfDisposed();
        if (ranges.Length == 0 || ranges.Length != Dims)
            throw new ArgumentException("Expected one range per dimension.", nameof(ranges));

        NativeMethods.HandleException(
            NativeMethods.core_Mat_subMat2(Handle, ranges.Length, ranges, out var ret));
        return CreateSlice(ret);
    }

    /// <summary>
    /// Reports whether the matrix is continuous or not.
    /// </summary>
    /// <returns></returns>
    public bool IsContinuous()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_isContinuous(Handle, out var ret));
        return ret != 0;
    }
        
    /// <summary>
    /// Returns whether this matrix is a part of other matrix or not.
    /// </summary>
    /// <returns></returns>
    public bool IsSubmatrix()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_isSubmatrix(Handle, out var ret));
        return ret != 0;
    }

    /// <summary>
    /// Returns the matrix element size in bytes.
    /// </summary>
    /// <returns></returns>
    public int ElemSize()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_elemSize(Handle, out var ret));
        return ret.ToInt32();
    }

    /// <summary>
    /// Returns the size of each matrix element channel in bytes.
    /// </summary>
    /// <returns></returns>
    public int ElemSize1()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_elemSize1(Handle, out var ret));
        return ret.ToInt32();
    }
        
    /// <summary>
    /// Returns the type of a matrix element.
    /// </summary>
    /// <returns></returns>
    public MatType Type()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_type(Handle, out var ret));
        return ret;
    }

    /// <summary>
    /// Returns the depth of a matrix element.
    /// </summary>
    /// <returns></returns>
    public int Depth()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_depth(Handle, out var ret));
        return ret;
    }

    /// <summary>
    /// Returns the number of matrix channels.
    /// </summary>
    /// <returns></returns>
    public int Channels()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_channels(Handle, out var ret));
        return ret;
    }
        
    /// <summary>
    /// Returns a normalized step.
    /// </summary>
    /// <param name="i"></param>
    /// <returns></returns>
    public long Step1(int i = 0)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_step1(Handle, i, out var ret));
        return ret.ToInt64();
    }
        
    /// <summary>
    /// Returns true if the array has no elements.
    /// </summary>
    /// <returns></returns>
    public bool Empty()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_empty(Handle, out var ret));
        return ret != 0;
    }
        
    /// <summary>
    /// Returns the total number of array elements.
    /// </summary>
    /// <returns></returns>
    public long Total()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_total1(Handle, out var ret));
        return ret.ToInt64();
    }

    /// <summary>
    /// Returns the total number of array elements.
    /// The method returns the number of elements within a certain sub-array slice with startDim &lt;= dim &lt; endDim
    /// </summary>
    /// <param name="startDim"></param>
    /// <param name="endDim"></param>
    /// <returns></returns>
    public long Total(int startDim, int endDim = int.MaxValue)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_total2(Handle, startDim, endDim, out var ret));
        return ret.ToInt64();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="elemChannels">Number of channels or number of columns the matrix should have.
    /// For a 2-D matrix, when the matrix has only 1 column, then it should have
    /// elemChannels channels; When the matrix has only 1 channel,
    /// then it should have elemChannels columns. For a 3-D matrix, it should have only one channel.
    /// Furthermore, if the number of planes is not one, then the number of rows within every
    /// plane has to be 1; if the number of rows within every plane is not 1,
    /// then the number of planes has to be 1.</param>
    /// <param name="depth">The depth the matrix should have. Set it to -1 when any depth is fine.</param>
    /// <param name="requireContinuous">Set it to true to require the matrix to be continuous</param>
    /// <returns>-1 if the requirement is not satisfied.
    /// Otherwise, it returns the number of elements in the matrix. Note that an element may have multiple channels.</returns>
    public int CheckVector(int elemChannels, int depth = -1, bool requireContinuous = true)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_checkVector(
                Handle, elemChannels, depth, requireContinuous ? 1 : 0, out var ret));
        return ret;
    }

#pragma warning disable CA1720 // Identifiers should not contain type names

    /// <summary>
    /// Returns a pointer to the specified matrix row.
    /// </summary>
    /// <param name="i0">Index along the dimension 0</param>
    /// <returns></returns>
    public IntPtr Ptr(int i0)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_ptr1d(Handle, i0, out var ret));
        // Returns an interior pointer into this Mat; keep it alive for the caller's dereference.
        GC.KeepAlive(this);
        return ret;
    }

    /// <summary>
    /// Returns a pointer to the specified matrix element.
    /// </summary>
    /// <param name="i0">Index along the dimension 0</param>
    /// <param name="i1">Index along the dimension 1</param>
    /// <returns></returns>
    public IntPtr Ptr(int i0, int i1)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_ptr2d(Handle, i0, i1, out var ret));
        // Returns an interior pointer into this Mat; keep it alive for the caller's dereference.
        GC.KeepAlive(this);
        return ret;
    }

    /// <summary>
    /// Returns a pointer to the specified matrix element.
    /// </summary>
    /// <param name="i0">Index along the dimension 0</param>
    /// <param name="i1">Index along the dimension 1</param>
    /// <param name="i2">Index along the dimension 2</param>
    /// <returns></returns>
    public IntPtr Ptr(int i0, int i1, int i2)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_ptr3d(Handle, i0, i1, i2, out var ret));
        // Returns an interior pointer into this Mat; keep it alive for the caller's dereference.
        GC.KeepAlive(this);
        return ret;
    }

    /// <summary>
    /// Returns a pointer to the specified matrix element.
    /// </summary>
    /// <param name="idx">Array of Mat::dims indices.</param>
    /// <returns></returns>
    public IntPtr Ptr(params int[] idx)
    {
        ArgumentNullException.ThrowIfNull(idx);
        ThrowIfDisposed();
        // cv::Mat::ptr(const int*) reads Dims many ints from idx regardless of the array's
        // actual length, so a shorter array here would be an out-of-bounds native read.
        var dims = Dims;
        if (idx.Length < dims)
            throw new ArgumentException($"idx.Length ({idx.Length}) must be at least Dims ({dims})", nameof(idx));
        NativeMethods.HandleException(
            NativeMethods.core_Mat_ptrnd(Handle, idx, out var ret));
        // Returns an interior pointer into this Mat; keep it alive for the caller's dereference.
        GC.KeepAlive(this);
        return ret;
    }
        
#pragma warning restore CA1720 // Identifiers should not contain type names

    /// <summary>
    /// includes several bit-fields:
    /// - the magic signature
    /// - continuity flag
    /// - depth
    /// - number of channels
    /// </summary>
    public int Flags
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.core_Mat_flags(Handle, out var ret));
            return ret;
        }
    }

    /// <summary>
    /// The array dimensionality. In OpenCV 5 this can also be 0 (a scalar; rows == cols == total() == 1)
    /// or 1 (a 1D array; dims == rows == 1, cols == total() == N); use <see cref="Empty"/> to tell an
    /// empty matrix apart from a 0D scalar.
    /// </summary>
    public int Dims
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.core_Mat_dims(Handle, out var ret));
            return ret;
        }
    }

    /// <summary>
    /// Returns the shape of the matrix as a <see cref="MatShape"/> (OpenCV 5), including its data
    /// layout and channel count, and distinguishing an empty matrix from a 0-D scalar.
    /// </summary>
    public MatShape Shape()
    {
        ThrowIfDisposed();
        var sizes = new int[10]; // cv::MatShape::MAX_DIMS
        NativeMethods.HandleException(
            NativeMethods.core_Mat_shape(Handle, sizes, out var ndims, out var layout, out var channels, out var empty));

        if (empty != 0)
            return MatShape.Empty;
        if (ndims <= 0)
            return MatShape.Scalar((DataLayout)layout);
        var dims = new int[ndims];
        Array.Copy(sizes, dims, ndims);
        return new MatShape(dims, (DataLayout)layout, channels);
    }

    /// <summary>
    /// the number of rows or -1 when the array has more than 2 dimensions
    /// </summary>
    public int Rows
    {
        get
        {
            NativeMethods.HandleException(
                NativeMethods.core_Mat_rows(Handle, out var ret));
            return ret;
        }
    }

    /// <summary>
    /// the number of rows or -1 when the array has more than 2 dimensions
    /// </summary>
    /// <returns></returns>
    public int Height => Rows;

    /// <summary>
    /// the number of columns or -1 when the array has more than 2 dimensions
    /// </summary>
    /// <returns></returns>
    public int Cols
    {
        get
        {
            NativeMethods.HandleException(
                NativeMethods.core_Mat_cols(Handle, out var ret));
            return ret;
        }
    }

    /// <summary>
    /// the number of columns or -1 when the array has more than 2 dimensions
    /// </summary>
    /// <returns></returns>
    public int Width => Cols;

    /// <summary>
    /// pointer to the data
    /// </summary>
    public IntPtr Data
    {
        get
        {
            unsafe
            {
                return new IntPtr(DataPointer);
            }
        }
    }

    /// <summary>
    /// unsafe pointer to the data
    /// </summary>
    public unsafe byte* DataPointer
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.core_Mat_data(Handle, out var ret));
            // Returns an interior pointer into this Mat; keep it alive for the caller's dereference.
            GC.KeepAlive(this);
            return ret;
        }
    }

    /// <summary>
    /// The pointer that is possible to compute a relative sub-array position in the main container array using locateROI()
    /// </summary>
    public IntPtr DataStart
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.core_Mat_datastart(Handle, out var ret));
            // Returns an interior pointer into this Mat; keep it alive for the caller's dereference.
            GC.KeepAlive(this);
            return ret;
        }
    }

    /// <summary>
    /// The pointer that is possible to compute a relative sub-array position in the main container array using locateROI()
    /// </summary>
    public IntPtr DataEnd
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.core_Mat_dataend(Handle, out var ret));
            // Returns an interior pointer into this Mat; keep it alive for the caller's dereference.
            GC.KeepAlive(this);
            return ret;
        }
    }

    /// <summary>
    /// The pointer that is possible to compute a relative sub-array position in the main container array using locateROI()
    /// </summary>
    public IntPtr DataLimit
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.core_Mat_datalimit(Handle, out var ret));
            // Returns an interior pointer into this Mat; keep it alive for the caller's dereference.
            GC.KeepAlive(this);
            return ret;
        }
    }

    /// <summary>
    /// Returns a matrix size.
    /// </summary>
    /// <returns></returns>
    public Size Size()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_size(Handle, out var ret));
        return ret;
    }

    /// <summary>
    /// Returns a matrix size.
    /// </summary>
    /// <param name="dim"></param>
    /// <returns></returns>
    public int Size(int dim)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_sizeAt(Handle, dim, out var ret));
        return ret;
    }
        
    /// <summary>
    /// Returns number of bytes each matrix row occupies.
    /// </summary>
    /// <returns></returns>
    public long Step()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_step(Handle, out var ret));
        return ret.ToInt64();
    }

    /// <summary>
    /// Returns number of bytes each matrix row occupies.
    /// </summary>
    /// <param name="i"></param>
    /// <returns></returns>
    public long Step(int i)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_Mat_stepAt(Handle, i, out var ret));
        return ret.ToInt64();
    }

    #region ToString

    /// <summary>
    /// Returns a string that represents this Mat.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        if (IsDisposed)
            return "Mat [disposed]";

        return "Mat [ " +
               Rows + "*" + Cols + "*" + Type().ToString() +
               ", IsContinuous=" + IsContinuous() + ", IsSubmatrix=" + IsSubmatrix() +
               ", Ptr=0x" + Convert.ToString(ptr.ToInt64(), 16) +
               ", Data=0x" + Convert.ToString(Data.ToInt64(), 16) +
               " ]";
    }

    #endregion

    #region Dump

    /// <summary>
    /// Returns a string that represents each element value of Mat.
    /// This method corresponds to std::ostream &lt;&lt; Mat
    /// </summary>
    /// <param name="format"></param>
    /// <returns></returns>
    public string Dump(FormatType format = FormatType.Default)
    {
        ThrowIfDisposed();
        return Cv2.Format(this, format);
    }

    #endregion

    #region EmptyClone

    /// <summary>
    /// Makes a Mat that have the same size, depth and channels as this image
    /// </summary>
    /// <returns></returns>
    public Mat EmptyClone()
    {
        ThrowIfDisposed();
        return new Mat(Size(), Type());
    }

    #endregion
        
    #region Element Indexer

    /// <summary>
    /// Gets a type-specific indexer. The indexer has getters/setters to access each matrix element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    [Obsolete("Use At<T>(row, col) for occasional access, or AsView<T>() and view.AsRows() for pixel loops. " +
              "GetGenericIndexer uses Marshal.PtrToStructure which is slower than both alternatives.")]
    public Indexer<T> GetGenericIndexer<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] T>()
        where T : struct
    {
        return new Indexer<T>(this);
    }

    /// <summary>
    /// Gets a type-specific unsafe indexer. The indexer has getters/setters to access each matrix element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public UnsafeIndexer<T> GetUnsafeGenericIndexer<T>() where T : unmanaged 
        => new(this);

#pragma warning disable CA1034
    /// <summary>
    /// Mat Indexer
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [Obsolete("Use At<T>(row, col) for occasional access, or AsView<T>() and view.AsRows() for pixel loops. " +
              "This class uses Marshal.PtrToStructure which is slower than both alternatives.")]
    public sealed class Indexer<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] T>
        : MatIndexer<T> where T : struct
    {
        private readonly long ptrVal;

        internal Indexer(Mat parent)
            : base(parent)
        {
            ptrVal = parent.Data.ToInt64();
        }

        /// <summary>
        /// 1-dimensional indexer
        /// </summary>
        /// <param name="i0">Index along the dimension 0</param>
        /// <returns>A value to the specified array element.</returns>
        public override T this[int i0]
        {
            get
            {
                var p = new IntPtr(ptrVal + (Steps[0] * i0));
                return Marshal.PtrToStructure<T>(p);
            }
            set
            {
                var p = new IntPtr(ptrVal + (Steps[0] * i0));
                Marshal.StructureToPtr(value, p, false);
            }
        }

        /// <summary>
        /// 2-dimensional indexer
        /// </summary>
        /// <param name="i0">Index along the dimension 0</param>
        /// <param name="i1">Index along the dimension 1</param>
        /// <returns>A value to the specified array element.</returns>
        public override T this[int i0, int i1]
        {
            get
            {
                var p = new IntPtr(ptrVal + (Steps[0] * i0) + (Steps[1] * i1));
                return Marshal.PtrToStructure<T>(p);
            }
            set
            {
                var p = new IntPtr(ptrVal + (Steps[0] * i0) + (Steps[1] * i1));
                Marshal.StructureToPtr(value, p, false);
            }
        }

        /// <summary>
        /// 3-dimensional indexer
        /// </summary>
        /// <param name="i0">Index along the dimension 0</param>
        /// <param name="i1">Index along the dimension 1</param>
        /// <param name="i2"> Index along the dimension 2</param>
        /// <returns>A value to the specified array element.</returns>
        public override T this[int i0, int i1, int i2]
        {
            get
            {
                var p = new IntPtr(ptrVal + (Steps[0] * i0) + (Steps[1] * i1) + (Steps[2] * i2));
                return Marshal.PtrToStructure<T>(p);
            }
            set
            {
                var p = new IntPtr(ptrVal + (Steps[0] * i0) + (Steps[1] * i1) + (Steps[2] * i2));
                Marshal.StructureToPtr(value, p, false);
            }
        }

        /// <summary>
        /// n-dimensional indexer
        /// </summary>
        /// <param name="idx">Array of Mat::dims indices.</param>
        /// <returns>A value to the specified array element.</returns>
        public override T this[params int[] idx]
        {
            get
            {
                long offset = 0;
                for (var i = 0; i < idx.Length; i++)
                {
                    offset += Steps[i] * idx[i];
                }

                var p = new IntPtr(ptrVal + offset);
                return Marshal.PtrToStructure<T>(p);
            }
            set
            {
                long offset = 0;
                for (var i = 0; i < idx.Length; i++)
                {
                    offset += Steps[i] * idx[i];
                }

                var p = new IntPtr(ptrVal + offset);
                Marshal.StructureToPtr(value, p, false);
            }
        }
    }

#pragma warning disable CA1034
    /// <summary>
    /// Mat Indexer
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed class UnsafeIndexer<T> : MatIndexer<T> where T : unmanaged
    {
        private readonly long ptrVal;

        internal UnsafeIndexer(Mat parent)
            : base(parent)
        {
            ptrVal = parent.Data.ToInt64();
        }

        /// <summary>
        /// 1-dimensional indexer
        /// </summary>
        /// <param name="i0">Index along the dimension 0</param>
        /// <returns>A value to the specified array element.</returns>
        public override unsafe T this[int i0]
        {
            get
            {
                var p = (T*) (ptrVal + (Steps[0] * i0));
                return *p;
            }
            set
            {
                var p = (T*) (ptrVal + (Steps[0] * i0));
                *p = value;
            }
        }

        /// <summary>
        /// 2-dimensional indexer
        /// </summary>
        /// <param name="i0">Index along the dimension 0</param>
        /// <param name="i1">Index along the dimension 1</param>
        /// <returns>A value to the specified array element.</returns>
        public override unsafe T this[int i0, int i1]
        {
            get
            {
                var p = (T*) (ptrVal + (Steps[0] * i0) + (Steps[1] * i1));
                return *p;
            }
            set
            {
                var p = (T*) (ptrVal + (Steps[0] * i0) + (Steps[1] * i1));
                *p = value;
            }
        }

        /// <summary>
        /// 3-dimensional indexer
        /// </summary>
        /// <param name="i0">Index along the dimension 0</param>
        /// <param name="i1">Index along the dimension 1</param>
        /// <param name="i2"> Index along the dimension 2</param>
        /// <returns>A value to the specified array element.</returns>
        public override unsafe T this[int i0, int i1, int i2]
        {
            get
            {
                var p = (T*) (ptrVal + (Steps[0] * i0) + (Steps[1] * i1) + (Steps[2] * i2));
                return *p;
            }
            set
            {
                var p = (T*) (ptrVal + (Steps[0] * i0) + (Steps[1] * i1) + (Steps[2] * i2));
                *p = value;
            }
        }

        /// <summary>
        /// n-dimensional indexer
        /// </summary>
        /// <param name="idx">Array of Mat::dims indices.</param>
        /// <returns>A value to the specified array element.</returns>
        public override unsafe T this[params int[] idx]
        {
            get
            {
                long offset = 0;
                for (var i = 0; i < idx.Length; i++)
                {
                    offset += Steps[i] * idx[i];
                }

                var p = (T*) (ptrVal + offset);
                return *p;
            }
            set
            {
                long offset = 0;
                for (var i = 0; i < idx.Length; i++)
                {
                    offset += Steps[i] * idx[i];
                }

                var p = (T*) (ptrVal + offset);
                *p = value;
            }
        }
    }

    #endregion

    #region Get/Set

    /// <summary>
    /// Returns a value to the specified array element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="i0">Index along the dimension 0</param>
    /// <returns>A value to the specified array element.</returns>
    public T Get<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] T>(int i0)
        where T : struct
    {
        var p = Ptr(i0);
        return Marshal.PtrToStructure<T>(p);
    }

    /// <summary>
    /// Returns a value to the specified array element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="i0">Index along the dimension 0</param>
    /// <param name="i1">Index along the dimension 1</param>
    /// <returns>A value to the specified array element.</returns>
    public T Get<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] T>(int i0, int i1)
        where T : struct
    {
        var p = Ptr(i0, i1);
        return Marshal.PtrToStructure<T>(p);
    }

    /// <summary>
    /// Returns a value to the specified array element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="i0">Index along the dimension 0</param>
    /// <param name="i1">Index along the dimension 1</param>
    /// <param name="i2">Index along the dimension 2</param>
    /// <returns>A value to the specified array element.</returns>
    public T Get<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] T>(int i0, int i1, int i2)
        where T : struct
    {
        var p = Ptr(i0, i1, i2);
        return Marshal.PtrToStructure<T>(p);
    }

    /// <summary>
    /// Returns a value to the specified array element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="idx">Array of Mat::dims indices.</param>
    /// <returns>A value to the specified array element.</returns>
    public T Get<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] T>(params int[] idx)
        where T : struct
    {
        var p = Ptr(idx);
        return Marshal.PtrToStructure<T>(p);
    }

    /// <summary>
    /// Returns a pixel reference in a 1D matrix or an N-by-1 column vector.
    /// For other shapes, specify all coordinates or use <see cref="AtLinear{T}"/>.
    /// </summary>
    public ref T At<T>(int i0) where T : unmanaged
        => ref AtCore<T>([i0]);

    /// <summary>
    /// Returns a pixel reference at the specified row and column of a 2D matrix.
    /// Keep the matrix alive and its storage unchanged while using the reference.
    /// For pixel loops, use <see cref="AsView{T}"/> and <see cref="MatView{T}.AsRows"/>.
    /// </summary>
    public unsafe ref T At<T>(int i0, int i1) where T : unmanaged
    {
        ThrowIfDisposed();
        if (Mat<T>.ElementType is { } expected)
        {
            var address = NativeMethods.core_Mat_tryAt2d(Handle, i0, i1, expected, sizeof(T));
            if (address != 0)
            {
                ref var pixel = ref Unsafe.AsRef<T>((void*)address);
                GC.KeepAlive(this);
                return ref pixel;
            }
        }

        // Use managed validation to report the specific error.
        return ref AtPixel<T>(GetViewLayout(), i0, i1);
    }

    /// <summary>Returns a pixel reference at the specified coordinates of a 3D matrix.</summary>
    public ref T At<T>(int i0, int i1, int i2) where T : unmanaged
        => ref AtCore<T>([i0, i1, i2]);

    /// <summary>
    /// Returns a reference to one whole pixel. Supply a coordinate for each axis, or no
    /// coordinates for a scalar. A column vector also accepts a single row index.
    /// </summary>
    public ref T At<T>(params int[] idx) where T : unmanaged
    {
        ArgumentNullException.ThrowIfNull(idx);
        return ref AtCore<T>(idx);
    }

    /// <summary>
    /// Returns a pixel reference by zero-based row-major index, skipping padding between
    /// rows and planes. The last axis varies fastest. Channels belong to a single pixel.
    /// Keep the matrix alive and its storage unchanged while using the reference.
    /// </summary>
    public ref T AtLinear<T>(long index) where T : unmanaged
        => ref AtCore<T>([], index);

    private static unsafe void CheckPixelType<T>(MatType actual, int elemSize) where T : unmanaged
    {
        var expected = Mat<T>.GetMatType();
        if (actual != expected || sizeof(T) != elemSize)
            throw new OpenCvSharpException($"Mat element type {actual} does not match {typeof(T)} ({expected}).");
    }

    private unsafe ref T AtPixel<T>(scoped in MatViewLayout layout, int row, int col) where T : unmanaged
    {
        if (layout.Dims != 2)
            throw new ArgumentException($"Expected {layout.Dims} coordinates, received 2.");
        if (layout.Data == 0)
            throw new InvalidOperationException("An empty matrix has no pixels.");
        CheckPixelType<T>(layout.Type, layout.ElemSize);
        CheckCoordinate(row, layout.Rows, 0);
        CheckCoordinate(col, layout.Cols, 1);
        var offset = checked(row * (nint)layout.Step + (nint)col * sizeof(T));
        ref var pixel = ref Unsafe.AsRef<T>((byte*)layout.Data + offset);
        GC.KeepAlive(this);
        return ref pixel;
    }

    private unsafe ref T AtCore<T>(scoped ReadOnlySpan<int> idx, long? index = null) where T : unmanaged
    {
        var layout = GetViewLayout();
        var column = layout.Dims == 2 && layout.Cols == 1 && idx.Length == 1;
        if (!index.HasValue && idx.Length != layout.Dims && !column)
            throw new ArgumentException($"Expected {layout.Dims} coordinates, received {idx.Length}. Use AtLinear for a flat index.", nameof(idx));

        if (layout.Dims == 2)
        {
            if (index is not long flat)
                return ref AtPixel<T>(layout, idx[0], column ? 0 : idx[1]);
            CheckLinearIndex(flat, (long)layout.Rows * layout.Cols);
            return ref AtPixel<T>(layout, (int)(flat / layout.Cols), (int)(flat % layout.Cols));
        }

        var data = Data;
        if (data == 0)
            throw new InvalidOperationException("An empty matrix has no pixels.");
        CheckPixelType<T>(Type(), ElemSize());
        if (index.HasValue)
            CheckLinearIndex(index.Value, Total());
        var offset = GetTensorOffset(layout.Dims, idx, index);
        ref var pixel = ref Unsafe.AsRef<T>((byte*)data + offset);
        GC.KeepAlive(this);
        return ref pixel;
    }

    private nint GetTensorOffset(int dims, ReadOnlySpan<int> idx, long? index)
    {
        // Decompose the flat index from the innermost axis to skip padding between planes.
        // A scalar has no axes and lives at byte offset zero.
        var remaining = index.GetValueOrDefault();
        nint offset = 0;
        for (var axis = dims - 1; axis >= 0; axis--)
        {
            var length = Size(axis);
            int coordinate;
            if (index.HasValue)
            {
                coordinate = (int)(remaining % length);
                remaining /= length;
            }
            else
            {
                coordinate = idx[axis];
                CheckCoordinate(coordinate, length, axis);
            }
            offset = checked(offset + (nint)Step(axis) * coordinate);
        }
        return offset;
    }

    private static void CheckCoordinate(int coordinate, int length, int axis)
    {
        if ((uint)coordinate >= (uint)length)
            throw new ArgumentOutOfRangeException(nameof(coordinate), coordinate, $"Index outside axis {axis} of length {length}.");
    }

    private static void CheckLinearIndex(long index, long total)
    {
        if ((ulong)index >= (ulong)total)
            throw new ArgumentOutOfRangeException(nameof(index), index, $"Expected a pixel index in [0, {total}).");
    }

    /// <summary>
    /// Set a value to the specified array element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="i0">Index along the dimension 0</param>
    /// <param name="value"></param>
    public void Set<T>(int i0, T value) where T : struct
    {
        var p = Ptr(i0);
        Marshal.StructureToPtr(value, p, false);
    }

    /// <summary>
    /// Set a value to the specified array element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="i0">Index along the dimension 0</param>
    /// <param name="i1">Index along the dimension 1</param>
    /// <param name="value"></param>
    public void Set<T>(int i0, int i1, T value) where T : struct
    {
        var p = Ptr(i0, i1);
        Marshal.StructureToPtr(value, p, false);
    }

    /// <summary>
    /// Set a value to the specified array element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="i0">Index along the dimension 0</param>
    /// <param name="i1">Index along the dimension 1</param>
    /// <param name="i2">Index along the dimension 2</param>
    /// <param name="value"></param>
    public void Set<T>(int i0, int i1, int i2, T value) where T : struct
    {
        var p = Ptr(i0, i1, i2);
        Marshal.StructureToPtr(value, p, false);
    }

    /// <summary>
    /// Set a value to the specified array element.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="idx">Array of Mat::dims indices.</param>
    /// <param name="value"></param>
    public void Set<T>(int[] idx, T value) where T : struct
    {
        var p = Ptr(idx);
        Marshal.StructureToPtr(value, p, false);
    }

    #endregion
        
    #region Get/SetArray

    private unsafe void CheckArrayType<T>() where T : unmanaged
    {
        ThrowIfDisposed();
        if (!TypeMap.TryGetValue(typeof(T), out var expected))
            throw new ArgumentException($"Type argument {typeof(T)} is not supported");

        var actual = Type();
        if (actual != expected || sizeof(T) != ElemSize())
            throw new OpenCvSharpException($"Array element type {typeof(T)} ({expected}) is incompatible with Mat type {actual}.");
    }

    private void RequireRectangularShape()
    {
        if (Dims != 2)
            throw new InvalidOperationException("Rectangular arrays require a two-dimensional Mat.");
    }

    private unsafe bool CopyFlatArray<T>(T[] data, bool write) where T : unmanaged
    {
        if (Empty())
            return true;

        fixed (T* buffer = data)
        {
            if (IsContinuous())
            {
                // Reads allocate an exact buffer (pixels or raw bytes). Writes may supply extra elements.
                var bytes = checked((write ? Total() : data.LongLength) * sizeof(T));
                var pixels = DataPointer;
                Buffer.MemoryCopy(write ? buffer : pixels, write ? pixels : buffer, bytes, bytes);
                GC.KeepAlive(this);
            }
            else
            {
                // Let OpenCV traverse the strides of a sliced N-dimensional matrix.
                using var packed = WrapPixelData(Shape().ToArray(), Type(), (IntPtr)buffer);
                if (write)
                    packed.CopyTo(this);
                else
                    CopyTo(packed);
            }
        }
        return true;
    }

    private unsafe void CheckSourceBufferSize<T>(Array data)
        where T : unmanaged
    {
        var requiredBytes = checked(Total() * ElemSize());
        var suppliedBytes = checked(data.LongLength * sizeof(T));
        if (suppliedBytes < requiredBytes)
        {
            throw new ArgumentException(
                $"The source array is too small. At least {requiredBytes} bytes are required, " +
                $"but only {suppliedBytes} bytes were provided.",
                nameof(data));
        }
    }

    /// <summary>
    /// Get the data of this matrix as array
    /// </summary>
    /// <typeparam name="T">Pixel type matching the matrix depth (including signedness) and channel count.</typeparam>
    /// <param name="data">Array of pixels to copy.</param>
    /// <returns>True if the copy succeeded.</returns>
    /// <example>
    /// using var m1 = new Mat(1, 1, MatType.CV_8UC1);
    /// m1.GetArray(out byte[] array);
    ///
    /// using var m2 = new Mat(1, 1, MatType.CV_32SC1);
    /// m2.GetArray(out int[] array);
    ///
    /// using var m3 = new Mat(1, 1, MatType.CV_8UC(6));
    /// m3.GetArray(out Vec6b[] array);
    ///
    /// using var m4 = new Mat(1, 1, MatType.CV_64FC4);
    /// m4.GetArray(out Vec4d[] array);
    /// </example>
    [Pure]
    public bool GetArray<T>(out T[] data)
        where T : unmanaged
    {
        CheckArrayType<T>();
        data = new T[Total()];
        return CopyFlatArray(data, write: false);
    }

    /// <summary>
    /// Get the data of this matrix as array
    /// </summary>
    /// <typeparam name="T">Pixel type matching the matrix depth (including signedness) and channel count.</typeparam>
    /// <param name="data">Array of pixels to copy.</param>
    /// <returns>True if the copy succeeded.</returns>
    /// <example>
    /// using var m1 = new Mat(1, 1, MatType.CV_8UC1);
    /// m1.GetRectangularArray(out byte[,] array);
    ///
    /// using var m2 = new Mat(1, 1, MatType.CV_32SC1);
    /// m2.GetRectangularArray(out int[,] array);
    ///
    /// using var m3 = new Mat(1, 1, MatType.CV_8UC(6));
    /// m3.GetRectangularArray(out Vec6b[,] array);
    ///
    /// using var m4 = new Mat(1, 1, MatType.CV_64FC4);
    /// m4.GetRectangularArray(out Vec4d[,] array);
    /// </example>
    [Pure]
    public bool GetRectangularArray<T>(out T[,] data)
        where T : unmanaged
    {
        RequireRectangularShape();
        CheckArrayType<T>();
        data = new T[Rows, Cols];
        if (data.Length == 0)
            return true;

        unsafe
        {
            fixed (T* pData = data)
            {
                NativeMethods.HandleException(
                    NativeMethods.core_Mat_getMatData(Handle, (byte*)pData, out var success));
                return success != 0;
            }
        }
    }

    /// <summary>
    /// Set the specified array data to this matrix
    /// </summary>
    /// <typeparam name="T">Pixel type matching the matrix depth (including signedness) and channel count.</typeparam>
    /// <param name="data">Array of pixels to copy.</param>
    /// <returns>True if the copy succeeded.</returns>
    public bool SetArray<T>(T[] data)
        where T : unmanaged
    {
        ArgumentNullException.ThrowIfNull(data);
        CheckArrayType<T>();
        CheckSourceBufferSize<T>(data);
        return CopyFlatArray(data, write: true);
    }

    /// <summary>
    /// Set the specified array data to this matrix
    /// </summary>
    /// <typeparam name="T">Pixel type matching the matrix depth (including signedness) and channel count.</typeparam>
    /// <param name="data">Array of pixels to copy.</param>
    /// <returns>True if the copy succeeded.</returns>
    public bool SetRectangularArray<T>(T[,] data)
        where T : unmanaged
    {
        ArgumentNullException.ThrowIfNull(data);
        RequireRectangularShape();
        CheckArrayType<T>();
        CheckSourceBufferSize<T>(data);
        if (Empty())
            return true;

        unsafe
        {
            fixed (T* pData = data)
            {
                NativeMethods.HandleException(
                    NativeMethods.core_Mat_setMatData(Handle, (byte*)pData, out var success));
                return success != 0;
            }
        }
    }

    #endregion

    #region To*

    /// <summary>
    /// Encodes the image as a file in memory. For unencoded pixels, use <see cref="ToRawBytes"/>.
    /// </summary>
    /// <param name="ext">File extension selecting the encoder. Defaults to PNG.</param>
    /// <param name="prms">Format-specific parameters.</param>
    public byte[] ImEncode(string ext = ".png", ImageEncodingParam[]? prms = null)
    {
        Cv2.ImEncode(ext, this, out var buf, prms);
        return buf;
    }

    /// <inheritdoc cref="ImEncode"/>
    [Obsolete("Use ImEncode() for encoded images or ToRawBytes() for unencoded pixels.")]
    public byte[] ToBytes(string ext = ".png", ImageEncodingParam[]? prms = null)
        => ImEncode(ext, prms);

    /// <summary>
    /// Copies the matrix elements into a packed byte array in row-major order, skipping padding.
    /// Preserves channel order and native byte order. The result contains no shape or type metadata.
    /// For an encoded image file, use <see cref="ImEncode"/>.
    /// </summary>
    public byte[] ToRawBytes()
    {
        if (Empty())
            return [];

        var data = new byte[checked(Total() * ElemSize())];
        CopyFlatArray(data, write: false);
        return data;
    }

    /// <summary>
    /// Converts Mat to System.IO.MemoryStream
    /// </summary>
    /// <param name="ext"></param>
    /// <param name="prms"></param>
    /// <returns></returns>
    public MemoryStream ToMemoryStream(string ext = ".png", ImageEncodingParam[]? prms = null)
    {
        var bytes = ImEncode(ext, prms);
        return new MemoryStream(bytes, 0, bytes.Length, writable: false, publiclyVisible: true);
    }

    /// <summary>
    /// Writes image data encoded from this Mat to System.IO.Stream
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="ext"></param>
    /// <param name="prms"></param>
    /// <returns></returns>
    public void WriteToStream(Stream stream, string ext = ".png", ImageEncodingParam[]? prms = null)
    {
        ArgumentNullException.ThrowIfNull(stream);
        Cv2.ImEncode(ext, this, stream, prms);
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <returns></returns>
    public Mat Alignment(int n = 4)
    {
        var newCols = Cv2.AlignSize(Cols, n);
        using var pMat = new Mat(Rows, newCols, Type());
#pragma warning disable CA2000
        var roiMat = new Mat(pMat, new Rect(0, 0, Cols, Rows));
#pragma warning restore CA2000
        CopyTo(roiMat);
        return roiMat;
    }

    /// <summary>
    /// Creates a separately disposable typed header that shares this matrix's pixels and strides.
    /// No pixels are copied or converted. An empty source initializes only the new header to the requested type.
    /// </summary>
    /// <remarks>
    /// Equivalent to <c>new Mat&lt;T&gt;(this)</c>. Pixel writes are shared until either header is
    /// rebound to different storage. The result retains OpenCV-owned storage and managed array pins.
    /// For externally owned pointers, the caller must keep the buffer alive for both headers.
    /// </remarks>
    /// <typeparam name="T">Pixel type matching the OpenCV depth and channel count.</typeparam>
    /// <returns>A new header owned by the caller, even if this matrix is already typed.</returns>
    /// <exception cref="OpenCvSharpException">The nonempty matrix has an incompatible element type.</exception>
    /// <exception cref="NotSupportedException">The requested type has no OpenCV mapping.</exception>
    public Mat<T> AsTyped<T>() where T : unmanaged => new(this);

    /// <summary>
    /// Creates a Mat subclass by invoking its public constructor through reflection.
    /// </summary>
    /// <typeparam name="TMat">A Mat type with a public constructor that accepts this matrix.</typeparam>
    [Obsolete("Use AsTyped<T>() for Mat<T>, or call the constructor of your Mat subclass directly.")]
    public TMat Cast<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TMat>()
        where TMat : Mat
    {
        var type = typeof(TMat);

        var obj = Activator.CreateInstance(type, this);
        if (obj is TMat mat)
            return mat;

        throw new NotSupportedException($"Failed to convert Mat to {typeof(TMat).Name}");
    }

    #region ForEach

// ReSharper disable InconsistentNaming

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsByte(MatForeachFunctionByte operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(
            NativeMethods.core_Mat_forEach_uchar(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec2b(MatForeachFunctionVec2b operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(
            NativeMethods.core_Mat_forEach_Vec2b(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec3b(MatForeachFunctionVec3b operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(
            NativeMethods.core_Mat_forEach_Vec3b(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec4b(MatForeachFunctionVec4b operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException( 
            NativeMethods.core_Mat_forEach_Vec4b(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec6b(MatForeachFunctionVec6b operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(
            NativeMethods.core_Mat_forEach_Vec6b(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsInt16(MatForeachFunctionInt16 operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException( 
            NativeMethods.core_Mat_forEach_short(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec2s(MatForeachFunctionVec2s operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException( 
            NativeMethods.core_Mat_forEach_Vec2s(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec3s(MatForeachFunctionVec3s operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(  
            NativeMethods.core_Mat_forEach_Vec3s(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec4s(MatForeachFunctionVec4s operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(   
            NativeMethods.core_Mat_forEach_Vec4s(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec6s(MatForeachFunctionVec6s operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(  
            NativeMethods.core_Mat_forEach_Vec6s(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsInt32(MatForeachFunctionInt32 operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(
            NativeMethods.core_Mat_forEach_int(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec2i(MatForeachFunctionVec2i operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException( 
            NativeMethods.core_Mat_forEach_Vec2i(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec3i(MatForeachFunctionVec3i operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(
            NativeMethods.core_Mat_forEach_Vec3i(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec4i(MatForeachFunctionVec4i operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException( 
            NativeMethods.core_Mat_forEach_Vec4i(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec6i(MatForeachFunctionVec6i operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(  
            NativeMethods.core_Mat_forEach_Vec6i(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsFloat(MatForeachFunctionFloat operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(  
            NativeMethods.core_Mat_forEach_float(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec2f(MatForeachFunctionVec2f operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException( 
            NativeMethods.core_Mat_forEach_Vec2f(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec3f(MatForeachFunctionVec3f operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(  
            NativeMethods.core_Mat_forEach_Vec3f(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec4f(MatForeachFunctionVec4f operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(  
            NativeMethods.core_Mat_forEach_Vec4f(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec6f(MatForeachFunctionVec6f operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException( 
            NativeMethods.core_Mat_forEach_Vec6f(Handle, operation));
        GC.KeepAlive(operation);
    }


    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsDouble(MatForeachFunctionDouble operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException( 
            NativeMethods.core_Mat_forEach_double(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec2d(MatForeachFunctionVec2d operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(  
            NativeMethods.core_Mat_forEach_Vec2d(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec3d(MatForeachFunctionVec3d operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(  
            NativeMethods.core_Mat_forEach_Vec3d(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec4d(MatForeachFunctionVec4d operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException( 
            NativeMethods.core_Mat_forEach_Vec4d(Handle, operation));
        GC.KeepAlive(operation);
    }

    /// <summary>
    /// Runs the given functor over all matrix elements in parallel.
    /// </summary>
    /// <param name="operation"></param>
    public void ForEachAsVec6d(MatForeachFunctionVec6d operation)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(operation);

        NativeMethods.HandleException(
            NativeMethods.core_Mat_forEach_Vec6d(Handle, operation));
        GC.KeepAlive(operation);
    }

// ReSharper restore InconsistentNaming

    #endregion

    /// <summary>
    /// Returns a <see cref="Span{T}"/> over a single row of this matrix without allocating a submatrix object.
    /// Padding bytes between rows are excluded from the span.
    /// For pixel loops, use <see cref="AsView{T}"/> and <see cref="MatView{T}.AsRows"/>.
    /// </summary>
    /// <typeparam name="T">Element type. Must match the matrix element type.</typeparam>
    /// <param name="row">Zero-based row index.</param>
    /// <returns>A span covering the <paramref name="row"/>-th row.</returns>
    public unsafe Span<T> RowSpan<T>(int row) where T : unmanaged
    {
        ThrowIfDisposed();
        if (Dims != 2)
            throw new InvalidOperationException("RowSpan is only supported for 2D matrices.");
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)row, (uint)Rows, nameof(row));
        var rowPtr = DataPointer + (nint)Step(0) * row;
        return new Span<T>(rowPtr, Cols * ElemSize() / sizeof(T));
    }

    /// <summary>
    /// Interprets the bytes of each 2D row as elements of <typeparamref name="T"/> without
    /// validating depth or channel count. For checked pixel access, use <see cref="AsView{T}"/>
    /// and <see cref="MatView{T}.AsRows"/>.
    /// </summary>
    /// <typeparam name="T">Raw element type. For example, byte exposes all three channels of CV_8UC3 separately.</typeparam>
    /// <returns>Complete elements in each row, excluding padding and any trailing partial element.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the matrix is not 2-dimensional.</exception>
    /// <remarks>
    /// Keep the matrix alive and its storage unchanged while using the accessor or its spans.
    /// Row indexing performs no native calls and cannot detect disposal or reallocation.
    /// </remarks>
    public unsafe MatRowAccessor<T> AsRawRows<T>() where T : unmanaged
    {
        ThrowIfDisposed();
        if (Dims != 2)
            throw new InvalidOperationException("AsRawRows is only supported for 2D matrices.");
        var elemCount = checked((int)((long)Cols * ElemSize() / sizeof(T)));
        return new MatRowAccessor<T>((nint)DataPointer, (nint)Step(0), Rows, elemCount);
    }

    /// <inheritdoc cref="AsRawRows{T}"/>
    [Obsolete("Use AsRawRows<T>() for raw access. For checked pixels, obtain a view with AsView<T>() and call view.AsRows().")]
    public MatRowAccessor<T> AsRows<T>() where T : unmanaged => AsRawRows<T>();

    /// <summary>
    /// Creates a new span over the Mat.
    /// The matrix must be continuous (<see cref="IsContinuous"/>); returns an empty span otherwise.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public unsafe Span<T> AsSpan<T>() where T : unmanaged
        => IsContinuous() ? new Span<T>(DataPointer, (int)Total() * ElemSize() / sizeof(T)) : [];

    #endregion
}
