using OpenCvSharp.Internal;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;

namespace OpenCvSharp;

/// <summary>
/// OpenCV C++ n-dimensional dense array class (cv::Mat)
/// </summary>
/// <remarks>
/// wasm has no OpenCL backend, so <see cref="Mat.GetUMat"/> falls back to plain CPU execution there
/// with no GPU acceleration benefit; UMat still works, but there is no reason to prefer it over Mat.
/// </remarks>
[UnsupportedOSPlatform("browser")]
public class UMat : CvObject
{
    #region Init & Disposal

    private Mat.HeaderPin? headerPin;
    private Mat.ArrayPinningLifetime? Pin => headerPin?.Lifetime;

    // Identity only. Never dereference this address or map a device buffer to compare it.
    private IntPtr hostDataStart;

    internal UMat(IntPtr header, Mat.ArrayPinningLifetime? pin, IntPtr hostDataStart) : this(header)
    {
        this.hostDataStart = hostDataStart;
        Mat.HeaderPin.Set(ref headerPin, Handle, pin);
    }

    private UMat CreateView(IntPtr header) => new(header, Pin, hostDataStart);

    private void ShareBacking(UMat source)
    {
        // A borrowed Mat can have produced a second UMat over the same host allocation.
        if (source.Pin is not null || hostDataStart == IntPtr.Zero || hostDataStart != source.hostDataStart)
            Mat.HeaderPin.Set(ref headerPin, Handle, source.Pin);
        hostDataStart = source.hostDataStart;
    }

    /// <summary>
    /// typeof(T) -> MatType
    /// </summary>
    protected static readonly IReadOnlyDictionary<Type, MatType> TypeMap = Internal.Util.MatTypeMap.Map;

    /// <summary>
    /// Creates from native cv::Mat* pointer
    /// </summary>
    /// <param name="ptr"></param>
    internal UMat(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero)
            throw new OpenCvSharpException("Native object address is NULL");
        InitSafeHandle(ptr);
    }

    /// <summary>
    /// Creates from native cv::UMat* pointer (non-owning).
    /// </summary>
    /// <param name="ptr">Native pointer.</param>
    /// <param name="ownsHandle"><c>true</c> to own the handle; <c>false</c> for borrowed pointers.</param>
    internal UMat(IntPtr ptr, bool ownsHandle)
    {
        if (ptr == IntPtr.Zero)
            throw new OpenCvSharpException("Native object address is NULL");
        InitSafeHandle(ptr, ownsHandle);
    }

    /// <summary>
    /// Creates from native cv::UMat* pointer
    /// </summary>
    /// <param name="ptr"></param>
    public static UMat FromNativePointer(IntPtr ptr)
        => new(ptr);

    /// <summary>
    /// Creates empty Mat
    /// </summary>
    public UMat(UMatUsageFlags usageFlags = UMatUsageFlags.None)
    {
        NativeMethods.HandleException(
            NativeMethods.core_UMat_new1((int)usageFlags, out var p));
        InitSafeHandle(p);
    }

    /// <inheritdoc />
    /// <summary>
    /// </summary>
    /// <param name="m"></param>
    protected UMat(UMat m)
    {
        ArgumentNullException.ThrowIfNull(m);
        m.ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_new6(m.ptr, out var p));
        if (p == IntPtr.Zero)
            throw new OpenCvSharpException("imread failed.");
        InitSafeHandle(p);
        ShareBacking(m);
    }

    /// <summary>
    /// constructs 2D matrix of the specified size and type
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="usageFlags">usage flags for allocator</param>
    public UMat(int rows, int cols, MatType type, UMatUsageFlags usageFlags = UMatUsageFlags.None)
    {
        NativeMethods.HandleException(
            NativeMethods.core_UMat_new2(rows, cols, type, (int)usageFlags, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// constructs 2D matrix of the specified size and type
    /// </summary>
    /// <param name="size">2D array size: Size(cols, rows) . In the Size() constructor, 
    /// the number of rows and the number of columns go in the reverse order.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType.CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    /// <param name="usageFlags">usage flags for allocator</param>
    public UMat(Size size, MatType type, UMatUsageFlags usageFlags = UMatUsageFlags.None)
    {
        NativeMethods.HandleException(
            NativeMethods.core_UMat_new2(size.Height, size.Width, type, (int)usageFlags, out var p));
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
    /// <param name="usageFlags">usage flags for allocator</param>
    public UMat(int rows, int cols, MatType type, Scalar s, UMatUsageFlags usageFlags = UMatUsageFlags.None)
    {
        NativeMethods.HandleException(
            NativeMethods.core_UMat_new3(rows, cols, type, s, (int)usageFlags, out var p));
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
    /// <param name="usageFlags">usage flags for allocator</param>
    public UMat(Size size, MatType type, Scalar s, UMatUsageFlags usageFlags = UMatUsageFlags.None)
    {
        NativeMethods.HandleException(
            NativeMethods.core_UMat_new3(size.Height, size.Width, type, s, (int)usageFlags, out var p));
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
    /// <param name="usageFlags">Must be None. A range shares the source allocation.</param>
    public UMat(UMat m, Range rowRange, Range colRange, UMatUsageFlags usageFlags = UMatUsageFlags.None)
    {
        ArgumentNullException.ThrowIfNull(m);
        m.ThrowIfDisposed();

        if (usageFlags != UMatUsageFlags.None)
            throw new ArgumentException("A UMat range shares the source allocation.", nameof(usageFlags));

        NativeMethods.HandleException(NativeMethods.core_UMat_new7(m.Handle, rowRange, colRange, out var p));
        InitSafeHandle(p);
        ShareBacking(m);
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
    public UMat(UMat m, Range[] ranges)
    {
        ArgumentNullException.ThrowIfNull(m);
        ArgumentNullException.ThrowIfNull(ranges);
        m.ThrowIfDisposed();
        if (ranges.Length == 0 || ranges.Length != m.Dims)
            throw new ArgumentException("Expected one range per dimension.", nameof(ranges));

        NativeMethods.HandleException(
            NativeMethods.core_UMat_new9(m.ptr, ranges, out var p));
        GC.KeepAlive(m);
        InitSafeHandle(p);
        ShareBacking(m);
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
    public UMat(UMat m, Rect roi)
    {
        ArgumentNullException.ThrowIfNull(m);
        m.ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_new8(m.ptr, roi, out var p));
        GC.KeepAlive(m);
        InitSafeHandle(p);
        ShareBacking(m);
    }

    /// <summary>
    /// constructs n-dimensional matrix
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    /// <param name="type">Array type. Use MatType.CV_8UC1, ..., CV_64FC4 to create 1-4 channel matrices, 
    /// or MatType. CV_8UC(n), ..., CV_64FC(n) to create multi-channel matrices.</param>
    public UMat(IEnumerable<int> sizes, MatType type)
    {
        ArgumentNullException.ThrowIfNull(sizes);

        var sizesArray = sizes.ToArray();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_new4(sizesArray.Length, sizesArray, type, out var p));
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
    public UMat(IEnumerable<int> sizes, MatType type, Scalar s)
    {
        ArgumentNullException.ThrowIfNull(sizes);
        var sizesArray = sizes.ToArray();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_new5(sizesArray.Length, sizesArray, type, s, out var p));
        InitSafeHandle(p);
    }

    /// <summary>
    /// Releases the resources
    /// </summary>
    public void Release()
    {
        Dispose();
    }

    /// <inheritdoc />
    /// <summary>
    /// Releases unmanaged resources
    /// </summary>

    private void InitSafeHandle(IntPtr p, bool ownsHandle = true)
    {
        SetSafeHandle(new OpenCvPtrSafeHandle(p, ownsHandle,
            static h => NativeMethods.HandleException(NativeMethods.core_UMat_delete(h))));
    }

    #endregion

    #region Static

    /// <summary>
    /// Extracts a diagonal from a matrix, or creates a diagonal matrix.
    /// </summary>
    /// <param name="d">One-dimensional matrix that represents the main diagonal.</param>
    /// <returns></returns>
    public static UMat Diag(UMat d)
    {
        ArgumentNullException.ThrowIfNull(d);

        NativeMethods.HandleException(
            NativeMethods.core_UMat_diag_static(d.CvPtr, out var ret));
        GC.KeepAlive(d);
        var retVal = new UMat(ret);
        return retVal;
    }

    /// <summary>
    /// Returns a zero array of the specified size and type.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static UMat Zeros(int rows, int cols, MatType type)
    {
        NativeMethods.HandleException(
            NativeMethods.core_UMat_zeros1(rows, cols, type, out var ret));
        var retVal = new UMat(ret);
        return retVal;
    }

    /// <summary>
    /// Returns a zero array of the specified size and type.
    /// </summary>
    /// <param name="size">Alternative to the matrix size specification Size(cols, rows) .</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static UMat Zeros(Size size, MatType type)
    {
        return Zeros(size.Height, size.Width, type);
    }

    /// <summary>
    /// Returns a zero array of the specified size and type.
    /// </summary>
    /// <param name="type">Created matrix type.</param>
    /// <param name="sizes"></param>
    /// <returns></returns>
    public static UMat Zeros(MatType type, params int[] sizes)
    {
        ArgumentNullException.ThrowIfNull(sizes);

        NativeMethods.HandleException(
            NativeMethods.core_UMat_zeros2(sizes.Length, sizes, type.Value, out var ret));
        var retVal = new UMat(ret);
        return retVal;
    }

    /// <summary>
    /// Returns an array of all 1’s of the specified size and type.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static UMat Ones(int rows, int cols, MatType type)
    {
        NativeMethods.HandleException(
            NativeMethods.core_UMat_ones1(rows, cols, type, out var ret));
        var retVal = new UMat(ret);
        return retVal;
    }

    /// <summary>
    /// Returns an array of all 1’s of the specified size and type.
    /// </summary>
    /// <param name="size">Alternative to the matrix size specification Size(cols, rows) .</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static UMat Ones(Size size, MatType type)
    {
        return Ones(size.Height, size.Width, type);
    }

    /// <summary>
    /// Returns an array of all 1’s of the specified size and type.
    /// </summary>
    /// <param name="type">Created matrix type.</param>
    /// <param name="sizes">Array of integers specifying the array shape.</param>
    /// <returns></returns>
    public static UMat Ones(MatType type, params int[] sizes)
    {
        ArgumentNullException.ThrowIfNull(sizes);

        NativeMethods.HandleException(
            NativeMethods.core_UMat_ones2(sizes.Length, sizes, type, out var ret));
        var retVal = new UMat(ret);
        return retVal;
    }

    /// <summary>
    /// Returns an identity matrix of the specified size and type.
    /// </summary>
    /// <param name="size">Alternative to the matrix size specification Size(cols, rows) .</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static UMat Eye(Size size, MatType type)
    {
        return Eye(size.Height, size.Width, type);
    }

    /// <summary>
    /// Returns an identity matrix of the specified size and type.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="type">Created matrix type.</param>
    /// <returns></returns>
    public static UMat Eye(int rows, int cols, MatType type)
    {
        NativeMethods.HandleException(
            NativeMethods.core_UMat_eye(rows, cols, type, out var ret));
        var retVal = new UMat(ret);
        return retVal;
    }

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
    public UMat this[int rowStart, int rowEnd, int colStart, int colEnd]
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
    public UMat this[System.Range rowRange, System.Range colRange]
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
    public UMat this[Range rowRange, Range colRange]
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
    public UMat this[Rect roi]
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
    public UMat this[params Range[] ranges]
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
    /// Returns the UMat data as a Mat.
    /// </summary>
    /// <param name="accessFlags">AccessFlag determining the mode in which the data is to be acquired</param>
    /// <returns></returns>
    public Mat GetMat(AccessFlag accessFlags)
    {
        ThrowIfDisposed();
        using var mapping = Pin is { } pin ? new Mat.ArrayPinningLifetime(pin, CvPtr) : null;
        NativeMethods.HandleException(
            NativeMethods.core_UMat_getMat(Handle, (int)accessFlags, out var matPtr));
        return new Mat(matPtr, mapping);
    }

    /// <summary>
    /// Creates a matrix header for the specified matrix column.
    /// </summary>
    /// <param name="x">A 0-based column index.</param>
    /// <returns></returns>
    public UMat Col(int x)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_col(Handle, x, out var matPtr));
        return CreateView(matPtr);
    }

    /// <summary>
    /// Creates a matrix header for the specified column span.
    /// </summary>
    /// <param name="startCol">An inclusive 0-based start index of the column span.</param>
    /// <param name="endCol"> An exclusive 0-based ending index of the column span.</param>
    /// <returns></returns>
    public UMat ColRange(int startCol, int endCol)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_colRange(Handle, startCol, endCol, out var matPtr));
        return CreateView(matPtr);
    }

    /// <summary>
    /// Creates a matrix header for the specified column span.
    /// </summary>
    /// <param name="range"></param>
    /// <returns></returns>
    public UMat ColRange(Range range)
    {
        return ColRange(range.Start, range.End);
    }

    /// <summary>
    /// Creates a matrix header for the specified column span.
    /// </summary>
    /// <param name="range"></param>
    /// <returns></returns>
    public UMat ColRange(System.Range range)
    {
        var (colStart, colLength) = range.GetOffsetAndLength(Cols);
        return ColRange(colStart, colStart + colLength);
    }

    /// <summary>
    /// Creates a matrix header for the specified matrix row.
    /// </summary>
    /// <param name="y">A 0-based row index.</param>
    /// <returns></returns>
    public UMat Row(int y)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_row(Handle, y, out var matPtr));
        return CreateView(matPtr);
    }

    /// <summary>
    /// Creates a matrix header for the specified row span.
    /// </summary>
    /// <param name="startRow"></param>
    /// <param name="endRow"></param>
    /// <returns></returns>
    public UMat RowRange(int startRow, int endRow)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_rowRange(Handle, startRow, endRow, out var matPtr));
        return CreateView(matPtr);
    }

    /// <summary>
    ///  Creates a matrix header for the specified row span.
    /// </summary>
    /// <param name="range"></param>
    /// <returns></returns>
    public UMat RowRange(Range range)
    {
        return RowRange(range.Start, range.End);
    }

    /// <summary>
    ///  Creates a matrix header for the specified row span.
    /// </summary>
    /// <param name="range"></param>
    /// <returns></returns>
    public UMat RowRange(System.Range range)
    {
        var (rowStart, rowLength) = range.GetOffsetAndLength(Rows);
        return RowRange(rowStart, rowStart + rowLength);
    }

    /// <summary>
    /// Single-column matrix that forms a diagonal matrix or index of the diagonal, with the following values:
    /// </summary>
    /// <param name="d">Single-column matrix that forms a diagonal matrix or index of the diagonal, with the following values:</param>
    /// <returns></returns>
    public UMat Diag(MatDiagType d = MatDiagType.Main)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_diag(Handle, (int)d, out var ret));
        return CreateView(ret);
    }

    /// <summary>
    /// Creates a full copy of the matrix.
    /// </summary>
    /// <returns></returns>
    public UMat Clone()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_clone(Handle, out var ret));
        var retVal = new UMat(ret);
        return retVal;
    }

    /// <summary>
    /// Returns the partial Mat of the specified Mat
    /// </summary>
    /// <param name="roi"></param>
    /// <returns></returns>
    public UMat Clone(Rect roi)
    {
        using var part = new UMat(this, roi);
        return part.Clone();
    }

    /// <summary>
    /// Copies the matrix to another one.
    /// </summary>
    /// <param name="m">Destination matrix. If it does not have a proper size or type before the operation, it is reallocated.</param>
    /// <param name="mask">Operation mask. Its non-zero elements indicate which matrix elements need to be copied.</param>
    public void CopyTo(OutputArray m, InputArray mask = default)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_copyTo2(Handle, m.Proxy, mask.Proxy));

        GC.KeepAlive(m.Source);
        GC.KeepAlive(mask.Source);
    }

    /// <summary>
    /// Copies the matrix to another one.
    /// </summary>
    /// <param name="m">Destination matrix. If it does not have a proper size or type before the operation, it is reallocated.</param>
    /// <param name="mask">Operation mask. Its non-zero elements indicate which matrix elements need to be copied.</param>
    public void CopyTo(UMat m, InputArray mask = default)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(m);
        m.ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_copyTo_toUMat2(Handle, m.CvPtr, mask.Proxy));

        GC.KeepAlive(m);
        GC.KeepAlive(mask.Source);
    }

    /// <summary>
    /// Converts an array to another data type with optional scaling.
    /// </summary>
    /// <param name="m">output matrix; if it does not have a proper size or type before the operation, it is reallocated.</param>
    /// <param name="rtype">desired output matrix type or, rather, the depth since the number of channels are the same as the input has; 
    /// if rtype is negative, the output matrix will have the same type as the input.</param>
    /// <param name="alpha">optional scale factor.</param>
    /// <param name="beta">optional delta added to the scaled values.</param>
    public void ConvertTo(OutputArray m, MatType rtype, double alpha = 1, double beta = 0)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_convertTo(Handle, m.Proxy, rtype, alpha, beta));

        GC.KeepAlive(m.Source);
    }

    /// <summary>
    /// Provides a functional form of convertTo.
    /// </summary>
    /// <param name="m">Destination array.</param>
    /// <param name="type">Desired destination array depth (or -1 if it should be the same as the source type).</param>
    public void AssignTo(UMat m, MatType? type = null)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(m);

        m.ThrowIfDisposed();
        var depth = type?.Value ?? -1;
        NativeMethods.HandleException(
            NativeMethods.core_UMat_assignTo(Handle, m.CvPtr, depth));
        if (depth < 0 && !ReferenceEquals(this, m))
            m.ShareBacking(this);

        GC.KeepAlive(m);
    }

    /// <summary>
    /// Sets all or some of the array elements to the specified value.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="mask"></param>
    /// <returns></returns>
    public UMat SetTo(Scalar value, UMat? mask = null)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_setTo_Scalar(Handle, value, mask?.Handle ?? OpenCvSafeHandle.Null));

        return this;
    }

    /// <summary>
    /// Sets all or some of the array elements to the specified value.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="mask"></param>
    /// <returns></returns>
    public UMat SetTo(InputArray value, UMat? mask = null)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_setTo_InputArray(Handle, value.Proxy, mask?.Handle ?? OpenCvSafeHandle.Null));

        GC.KeepAlive(value.Source);
        return this;
    }

    /// <summary>Returns a shared 2-D view with the requested positive row count, preserving channels.</summary>
    public UMat ReshapeRows(int rows)
    {
        var channels = Channels();
        return ReshapeCore(MatReshape.Rows(Total(), channels, channels, rows), channels);
    }

    /// <summary>
    /// Regroups scalar components without copying. By default only the last axis changes.
    /// Specify a positive row count to obtain a 2-D view with new row boundaries.
    /// </summary>
    public UMat ReshapeChannels(int channels, int? rows = null)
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
    public UMat Reshape(MatShape shape)
        => ReshapeCore(MatReshape.Dimensions(shape), Channels());

    private UMat ReshapeCore(int[] sizes, int channels, bool regroupChannels = false)
    {
        var sourceChannels = Channels();
        var dims = Dims;
        var continuous = IsContinuous();
        var preserveStrides = regroupChannels && dims > 2 && !continuous;
        MatReshape.Validate(sizes, channels, Total(), sourceChannels, dims, Rows, continuous, preserveStrides);
        // Only reshape(cn, 0) preserves the outer strides of a non-contiguous tensor.
        NativeMethods.HandleException(
            preserveStrides
                ? NativeMethods.core_UMat_reshape1(Handle, channels, 0, out var ret)
                : NativeMethods.core_UMat_reshape2(Handle, channels, sizes.Length, sizes, out ret));
        return CreateView(ret);
    }

    /// <summary>
    /// Transposes a matrix.
    /// </summary>
    /// <returns></returns>
    public UMat T()
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_t(Handle, out var ret));

        var retVal = new UMat(ret);
        return retVal;
    }

    /// <summary>
    /// Inverses a matrix.
    /// </summary>
    /// <param name="method">Matrix inversion method</param>
    /// <returns></returns>
    public UMat Inv(DecompTypes method = DecompTypes.LU)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_inv(Handle, (int)method, out var ret));

        var retVal = new UMat(ret);
        return retVal;
    }

    /// <summary>
    /// Performs an element-wise multiplication or division of the two matrices.
    /// </summary>
    /// <param name="m"></param>
    /// <param name="scale"></param>
    /// <returns></returns>
    public UMat Mul(InputArray m, double scale = 1)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.core_UMat_mul(Handle, m.Proxy, scale, out var ret));

        GC.KeepAlive(m.Source);
        var retVal = new UMat(ret);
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
            NativeMethods.core_UMat_dot(Handle, m.Proxy, out var ret));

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
        NativeMethods.HandleException(
            NativeMethods.core_UMat_create1(Handle, rows, cols, type, (int)UMatUsageFlags.None));
    }

    /// <summary>
    /// Allocates new array data if needed.
    /// </summary>
    /// <param name="size">Alternative new matrix size specification: Size(cols, rows)</param>
    /// <param name="type">New matrix type.</param>
    public void Create(Size size, MatType type)
    {
        Create(size.Height, size.Width, type);
    }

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
        NativeMethods.HandleException(
            NativeMethods.core_UMat_create2(Handle, sizes.Length, sizes, type, (int)UMatUsageFlags.None));
    }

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
            NativeMethods.core_UMat_locateROI(Handle, out wholeSize, out ofs));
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
    // ReSharper disable IdentifierTypo
    public UMat AdjustROI(int dtop, int dbottom, int dleft, int dright)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_adjustROI(Handle, dtop, dbottom, dleft, dright, out var ret));
        return CreateView(ret);
    }
    // ReSharper restore IdentifierTypo

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowStart"></param>
    /// <param name="rowEnd"></param>
    /// <param name="colStart"></param>
    /// <param name="colEnd"></param>
    /// <returns></returns>
    public UMat SubMat(int rowStart, int rowEnd, int colStart, int colEnd)
    {
        if (rowStart >= rowEnd)
            throw new ArgumentException("rowStart >= rowEnd");
        if (colStart >= colEnd)
            throw new ArgumentException("colStart >= colEnd");

        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_subMat1(Handle, rowStart, rowEnd, colStart, colEnd, out var ret));
        return CreateView(ret);
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowRange">Start and end row of the extracted submatrix. The upper boundary is not included.
    /// To select all the rows, use Range::all().</param>
    /// <param name="colRange">Start and end column of the extracted submatrix. The upper boundary is not included.
    /// To select all the columns, use Range::all().</param>
    /// <returns></returns>
    public UMat SubMat(Range rowRange, Range colRange)
    {
        return SubMat(rowRange.Start, rowRange.End, colRange.Start, colRange.End);
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowRange">Start and end row of the extracted submatrix. The upper boundary is not included.
    /// To select all the rows, use Range::all().</param>
    /// <param name="colRange">Start and end column of the extracted submatrix. The upper boundary is not included.
    /// To select all the columns, use Range::all().</param>
    /// <returns></returns>
    public UMat SubMat(System.Range rowRange, System.Range colRange)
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
    public UMat SubMat(Rect roi)
    {
        return SubMat(roi.Y, roi.Y + roi.Height, roi.X, roi.X + roi.Width);
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="ranges">Array of selected ranges along each array dimension.</param>
    /// <returns></returns>
    public UMat SubMat(Range[] ranges)
    {
        ArgumentNullException.ThrowIfNull(ranges);
        ThrowIfDisposed();
        if (ranges.Length == 0 || ranges.Length != Dims)
            throw new ArgumentException("Expected one range per dimension.", nameof(ranges));

        NativeMethods.HandleException(
            NativeMethods.core_UMat_subMat2(Handle, ranges.Length, ranges, out var ret));
        return CreateView(ret);
    }

    /// <summary>
    /// Reports whether the matrix is continuous or not.
    /// </summary>
    /// <returns></returns>
    public bool IsContinuous()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_isContinuous(Handle, out var ret));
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
            NativeMethods.core_UMat_isSubmatrix(Handle, out var ret));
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
            NativeMethods.core_UMat_elemSize(Handle, out var ret));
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
            NativeMethods.core_UMat_elemSize1(Handle, out var ret));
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
            NativeMethods.core_UMat_type(Handle, out var ret));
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
            NativeMethods.core_UMat_depth(Handle, out var ret));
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
            NativeMethods.core_UMat_channels(Handle, out var ret));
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
            NativeMethods.core_UMat_step1(Handle, i, out var ret));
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
            NativeMethods.core_UMat_empty(Handle, out var ret));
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
            NativeMethods.core_UMat_total(Handle, out var ret));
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
            NativeMethods.core_UMat_checkVector(
                Handle, elemChannels, depth, requireContinuous ? 1 : 0, out var ret));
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
                NativeMethods.core_UMat_flags(Handle, out var ret));
            return ret;
        }
    }

    /// <summary>
    /// the array dimensionality, >= 2
    /// </summary>
    public int Dims
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.core_UMat_dims(Handle, out var ret));
            return ret;
        }
    }

    /// <summary>
    /// the number of rows or -1 when the array has more than 2 dimensions
    /// </summary>
    public int Rows
    {
        get
        {
            NativeMethods.HandleException(
                NativeMethods.core_UMat_rows(Handle, out var ret));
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
                NativeMethods.core_UMat_cols(Handle, out var ret));
            return ret;
        }
    }

    /// <summary>
    /// the number of columns or -1 when the array has more than 2 dimensions
    /// </summary>
    /// <returns></returns>
    public int Width => Cols;

    /// <summary>
    /// Returns a matrix size.
    /// </summary>
    /// <returns></returns>
    public Size Size()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.core_UMat_size(Handle, out var ret));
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
            NativeMethods.core_UMat_sizeAt(Handle, dim, out var ret));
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
            NativeMethods.core_UMat_step(Handle, out var ret));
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
            NativeMethods.core_UMat_stepAt(Handle, i, out var ret));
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
               " ]";
    }

    #endregion

    #region EmptyClone

    /// <summary>
    /// Makes a Mat that have the same size, depth and channels as this image
    /// </summary>
    /// <returns></returns>
    public UMat EmptyClone(UMatUsageFlags usageFlags = UMatUsageFlags.None)
    {
        ThrowIfDisposed();
        return new UMat(Size(), Type(), usageFlags);
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <param name="usageFlags">usage flags for allocator</param>
    /// <returns></returns>
    public UMat Alignment(int n = 4, UMatUsageFlags usageFlags = UMatUsageFlags.None)
    {
        var newCols = Cv2.AlignSize(Cols, n);
        using var pMat = new UMat(Rows, newCols, Type(), usageFlags);
#pragma warning disable CA2000
        var roiMat = new UMat(pMat, new Rect(0, 0, Cols, Rows));
#pragma warning restore CA2000
        CopyTo(roiMat);
        return roiMat;
    }
        
    #endregion
}
