using System.Collections;
using System.Diagnostics.CodeAnalysis;
using OpenCvSharp.Internal;

namespace OpenCvSharp;

/// <summary>
/// Type-specific matrix. <typeparamref name="TElem"/> fixes the element type, so elements can be
/// read and written as <typeparamref name="TElem"/> (e.g. via <c>mat[row, col]</c>) and the matrix
/// can be enumerated.
/// </summary>
/// <typeparam name="TElem">Element Type</typeparam>
/// <remarks>
/// Compatibility depends on OpenCV depth and channel count. For example, Point, Size and Vec2i
/// all represent CV_32SC2. OutputArray and InputOutputArray request a fixed type, not a fixed size.
/// Create, AssignTo, ConvertTo and PushBack reject incompatible writes through a Mat
/// reference, including the first element appended to an empty typed matrix.
/// OpenCV may convert values or reject the operation. If a call fails, earlier outputs may have
/// been modified. Use temporary outputs when the original contents must survive a failure.
/// </remarks>
public class Mat<TElem> : Mat, IEnumerable<TElem>
    where TElem : unmanaged
{
    #region Init & Disposal

    internal sealed override MatType? ExpectedType => GetMatType();

    private Mat(IntPtr header, Mat source) : base(header, source) { }

    internal sealed override Mat<TElem> CreateSlice(IntPtr header) => new(header, this);

    // Resolve the native encoding only on the first typed output for each element type.
    // Older libraries would silently treat an unknown proxy kind as noArray().
    private static readonly Lazy<int> FixedOutputKind = new(() =>
    {
        try
        {
            return NativeMethods.core_OutputArray_fixedMatKind(GetMatType().Value);
        }
        catch (EntryPointNotFoundException ex)
        {
            throw new NotSupportedException(
                "Typed Mat outputs require an OpenCvSharpExtern build matching the managed library.", ex);
        }
    });

    internal sealed override int OutputProxyKind => FixedOutputKind.Value;

    private static MatType GetMatType()
    {
        var type = typeof(TElem);
        if (TypeMap.TryGetValue(type, out var value))
            return value;
        throw new NotSupportedException($"Type parameter {type} is not supported by Mat<T>");
    }

    /// <summary>
    /// Throws if this matrix's element type does not match <typeparamref name="TElem"/>.
    /// Empty matrices (which have no element type) are not checked.
    /// </summary>
    private void ThrowIfTypeMismatch()
    {
        if (Empty())
            return;
        var expected = GetMatType();
        var actual = Type();
        if (actual != expected)
            throw new OpenCvSharpException(
                $"Mat element type {actual} does not match {typeof(TElem)} ({expected}).");
    }

    /// <summary>
    /// Creates empty Mat
    /// </summary>
    public Mat()
        : this(0, 0)
    {
    }

    /// <summary>
    /// Creates from native cv::Mat* pointer
    /// </summary>
    /// <param name="ptr"></param>
    internal Mat(IntPtr ptr)
        : base(ptr)
    {
    }

    /// <summary>
    /// Creates from native cv::Mat* pointer
    /// </summary>
    /// <param name="ptr"></param>
#pragma warning disable CA1000 // Do not declare static members on generic types
    public new static Mat<TElem> FromNativePointer(IntPtr ptr)
#pragma warning restore CA1000
    {
        var mat = new Mat<TElem>(ptr);
        mat.ThrowIfTypeMismatch();
        return mat;
    }

    /// <summary>
    /// Creates a shallow header sharing the data of a compatible matrix.
    /// An empty source can be used to initialize an output of the requested type.
    /// </summary>
    /// <param name="mat">Managed Mat object</param>
    public Mat(Mat mat)
        : base(mat)
    {
        var expected = GetMatType();
        var actual = Type();
        if (actual == expected)
            return;
        if (!Empty())
            throw new OpenCvSharpException(
                $"Mat element type {actual} does not match {typeof(TElem)} ({expected}).");

        // Initialize only our copy. Preserve zero-length axes, even for a 1-D source.
        var dims = Dims;
        if (dims == 0)
        {
            Create(0, 0, expected);
            return;
        }
        var sizes = new int[dims];
        for (var d = 0; d < dims; d++)
            sizes[d] = Size(d);
        NativeMethods.HandleException(NativeMethods.core_Mat_create2(Handle, dims, sizes, expected));
    }

    /// <summary>
    /// constructs 2D matrix of the specified size and type
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    public Mat(int rows, int cols)
        : base(rows, cols, GetMatType())
    {
    }

    /// <summary>
    /// constructs 2D matrix of the specified size and type
    /// </summary>
    /// <param name="size">2D array size: Size(cols, rows) . In the Size() constructor, 
    /// the number of rows and the number of columns go in the reverse order.</param>
    public Mat(Size size)
        : base(size, GetMatType())
    {
    }

    /// <summary>
    /// constructs 2D matrix and fills it with the specified Scalar value.
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="s">An optional value to initialize each matrix element with. 
    /// To set all the matrix elements to the particular value after the construction, use SetTo(Scalar s) method .</param>
    public Mat(int rows, int cols, Scalar s)
        : base(rows, cols, GetMatType(), s)
    {
    }

    /// <summary>
    /// constructs 2D matrix and fills it with the specified Scalar value.
    /// </summary>
    /// <param name="size">2D array size: Size(cols, rows) . In the Size() constructor, 
    /// the number of rows and the number of columns go in the reverse order.</param>
    /// <param name="s">An optional value to initialize each matrix element with. 
    /// To set all the matrix elements to the particular value after the construction, use SetTo(Scalar s) method .</param>
    public Mat(Size size, Scalar s)
        : base(size, GetMatType(), s)
    {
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
    public Mat(Mat<TElem> m, Range rowRange, Range? colRange = null)
        : base(m, rowRange, colRange)
    {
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
    protected Mat(Mat<TElem> m, Range[] ranges)
        : base(m, ranges)
    {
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
    public Mat(Mat<TElem> m, Rect roi)
        : base(m, roi)
    {
    }

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="step">Number of bytes each matrix row occupies. The value should include the padding bytes at the end of each row, if any.
    /// If the parameter is missing (set to AUTO_STEP ), no padding is assumed and the actual step is calculated as cols*elemSize() .</param>
#pragma warning disable CA1000
    [Obsolete(BorrowedPixelDataMessage, DiagnosticId = PixelDataDiagnosticId, UrlFormat = PixelDataMigrationUrl)]
    public static Mat<TElem> FromPixelData(int rows, int cols, IntPtr data, long step = 0)
#pragma warning restore CA1000
    {
        NativeMethods.HandleException(
            NativeMethods.core_Mat_new8(rows, cols, GetMatType(), data, new IntPtr(step), out var ptr));
        return new Mat<TElem>(ptr);
    }

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="step">Number of bytes each matrix row occupies. The value should include the padding bytes at the end of each row, if any.
    /// If the parameter is missing (set to AUTO_STEP ), no padding is assumed and the actual step is calculated as cols*elemSize() .</param>
#pragma warning disable CA1000
    [Obsolete(SharedPixelDataMessage, DiagnosticId = PixelDataDiagnosticId, UrlFormat = PixelDataMigrationUrl)]
    public static Mat<TElem> FromPixelData(int rows, int cols, Array data, long step = 0)
#pragma warning restore CA1000
        => new (rows, cols, data, step);

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="rows">Number of rows in a 2D array.</param>
    /// <param name="cols">Number of columns in a 2D array.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="step">Number of bytes each matrix row occupies. The value should include the padding bytes at the end of each row, if any.
    /// If the parameter is missing (set to AUTO_STEP ), no padding is assumed and the actual step is calculated as cols*elemSize() .</param>
    protected Mat(int rows, int cols, Array data, long step = 0)
        : base(rows, cols, GetMatType(), data, step)
    {
    }

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="steps">Array of ndims-1 steps in case of a multi-dimensional array (the last step is always set to the element size). 
    /// If not specified, the matrix is assumed to be continuous.</param>
#pragma warning disable CA1000
    [Obsolete(BorrowedPixelDataMessage, DiagnosticId = PixelDataDiagnosticId, UrlFormat = PixelDataMigrationUrl)]
    public static Mat<TElem> FromPixelData(IEnumerable<int> sizes, IntPtr data, IEnumerable<long>? steps = null)
#pragma warning restore CA1000
        => new(CreatePixelHeader(sizes, GetMatType(), data, steps));

    /// <summary>
    /// constructor for matrix headers pointing to user-allocated data
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. 
    /// Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. 
    /// This operation is very efficient and can be used to process external data using OpenCV functions. 
    /// The external data is not automatically de-allocated, so you should take care of it.</param>
    /// <param name="steps">Array of ndims-1 steps in case of a multi-dimensional array (the last step is always set to the element size). 
    /// If not specified, the matrix is assumed to be continuous.</param>
    [Obsolete(SharedPixelDataMessage, DiagnosticId = PixelDataDiagnosticId, UrlFormat = PixelDataMigrationUrl)]
    public Mat(IEnumerable<int> sizes, Array data, IEnumerable<long>? steps = null)
        : base(sizes, GetMatType(), data, steps)
    {
    }

#pragma warning disable CA1000
    /// <summary>
    /// Copies a 2-D pixel buffer into independent, contiguous OpenCV storage.
    /// The array is pinned only during the copy and can be reused immediately afterwards.
    /// </summary>
    /// <param name="rows">Positive number of rows.</param>
    /// <param name="cols">Positive number of columns.</param>
    /// <param name="data">Pinnable array containing raw pixel bytes in the specified layout.</param>
    /// <param name="step">Source row stride in bytes, or zero for tightly packed rows.</param>
    /// <returns>A copy of the pixels without padding or format conversion.</returns>
    public static Mat<TElem> CopyFromPixelData(int rows, int cols, Array data, long step = 0)
        => new(CopyPixelBuffer(CopyLayout(rows, cols, step), GetMatType(), data));

    /// <summary>
    /// Copies a 2-D pixel buffer into independent, contiguous OpenCV storage.
    /// The caller owns the buffer and must keep it readable until this method returns.
    /// </summary>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="data">Address of the first pixel. The caller must supply enough bytes for the specified layout.</param>
    /// <param name="step">Source row stride in bytes, or zero for tightly packed rows.</param>
    /// <returns>A copy of the pixels without padding or format conversion.</returns>
    public static Mat<TElem> CopyFromPixelData(int rows, int cols, IntPtr data, long step = 0)
        => new(CopyPixelBuffer(CopyLayout(rows, cols, step), GetMatType(), data));

    /// <summary>
    /// Copies an N-dimensional pixel buffer into independent, contiguous OpenCV storage.
    /// The array is pinned only during the copy and can be reused immediately afterwards.
    /// </summary>
    /// <param name="sizes">Positive size of each dimension, or an empty sequence for a scalar.</param>
    /// <param name="data">Pinnable array containing raw pixel bytes in the specified layout.</param>
    /// <param name="steps">Byte strides for all dimensions except the last. Omit for dense storage.</param>
    /// <returns>A copy of the pixels without padding or format conversion.</returns>
    public static Mat<TElem> CopyFromPixelData(IEnumerable<int> sizes, Array data, IEnumerable<long>? steps = null)
        => new(CopyPixelBuffer(CopyLayout(sizes, steps), GetMatType(), data));

    /// <summary>
    /// Copies an N-dimensional pixel buffer into independent, contiguous OpenCV storage.
    /// The caller owns the buffer and must keep it readable until this method returns.
    /// </summary>
    /// <param name="sizes">Positive size of each dimension, or an empty sequence for a scalar.</param>
    /// <param name="data">Address of the first pixel. The caller must supply enough bytes for the specified layout.</param>
    /// <param name="steps">Byte strides for all dimensions except the last. Omit for dense storage.</param>
    /// <returns>A copy of the pixels without padding or format conversion.</returns>
    public static Mat<TElem> CopyFromPixelData(IEnumerable<int> sizes, IntPtr data, IEnumerable<long>? steps = null)
        => new(CopyPixelBuffer(CopyLayout(sizes, steps), GetMatType(), data));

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
    /// <param name="data">Pinnable array containing the pixel buffer.</param>
    /// <param name="step">Row stride in bytes, or zero for tightly packed rows.</param>
    public static Mat<TElem> WrapPixelData(int rows, int cols, Array data, long step = 0)
        => new(PixelLayout(rows, cols, step), data);

    /// <summary>
    /// Borrows a pixel buffer without copying or freeing it.
    /// </summary>
    /// <remarks>
    /// Keep the storage valid through every view and pending operation. Pin managed storage yourself.
    /// Provide the full row stride for every row, including padding after the last row.
    /// </remarks>
    /// <param name="rows">Number of rows.</param>
    /// <param name="cols">Number of columns.</param>
    /// <param name="data">Address of caller-owned storage with sufficient capacity.</param>
    /// <param name="step">Row stride in bytes, or zero for tightly packed rows.</param>
    public static Mat<TElem> WrapPixelData(int rows, int cols, IntPtr data, long step = 0)
        => new(BorrowPixelBuffer(PixelLayout(rows, cols, step), GetMatType(), data));

    /// <summary>
    /// Pins an array and shares pixel writes in both directions without copying.
    /// </summary>
    /// <remarks>
    /// Do not reuse or pool the array while views are active. Keep the Mat alive while native code
    /// retains untracked aliases. Reallocating a Mat detaches it from the array.
    /// Provide complete strides, including padding after the last row and plane.
    /// </remarks>
    /// <param name="sizes">Dimension sizes, or an empty sequence for a scalar.</param>
    /// <param name="data">Pinnable array containing the pixel buffer.</param>
    /// <param name="steps">Byte strides for all dimensions except the last. Omit for dense storage.</param>
    public static Mat<TElem> WrapPixelData(IEnumerable<int> sizes, Array data, IEnumerable<long>? steps = null)
        => new(PixelLayout(sizes, steps), data);

    /// <summary>
    /// Borrows a pixel buffer without copying or freeing it.
    /// </summary>
    /// <remarks>
    /// Keep the storage valid through every view and pending operation. Pin managed storage yourself.
    /// Provide complete strides, including padding after the last row and plane.
    /// </remarks>
    /// <param name="sizes">Dimension sizes, or an empty sequence for a scalar.</param>
    /// <param name="data">Address of caller-owned storage with sufficient capacity.</param>
    /// <param name="steps">Byte strides for all dimensions except the last. Omit for dense storage.</param>
    public static Mat<TElem> WrapPixelData(IEnumerable<int> sizes, IntPtr data, IEnumerable<long>? steps = null)
        => new(BorrowPixelBuffer(PixelLayout(sizes, steps), GetMatType(), data));
#pragma warning restore CA1000

    private Mat((int[] Sizes, nint[]? Strides) layout, Array data)
        : base(layout, GetMatType(), data)
    {
    }

    /// <summary>
    /// constructs n-dimensional matrix
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    public Mat(IEnumerable<int> sizes)
        : base(sizes, GetMatType())
    {
    }

    /// <summary>
    /// constructs n-dimensional matrix
    /// </summary>
    /// <param name="sizes">Array of integers specifying an n-dimensional array shape.</param>
    /// <param name="s">An optional value to initialize each matrix element with. 
    /// To set all the matrix elements to the particular value after the construction, use SetTo(Scalar s) method .</param>
    public Mat(IEnumerable<int> sizes, Scalar s)
        : base(sizes, GetMatType(), s)
    {
    }

    #endregion

    #region Indexer

    /// <summary>
    /// Matrix indexer
    /// </summary>
#pragma warning disable CA1034 // Nested types should not be visible
    public sealed unsafe class Indexer : MatIndexer<TElem>
#pragma warning restore CA1034
    {
        private readonly byte* ptr;

        internal Indexer(Mat parent)
            : base(parent)
        {
            ptr = (byte*)parent.Data.ToPointer();
        }

        /// <summary>
        /// 1-dimensional indexer
        /// </summary>
        /// <param name="i0">Index along the dimension 0</param>
        /// <returns>A value to the specified array element.</returns>
        public override TElem this[int i0]
        {
            get => *(TElem*)(ptr + (Steps[0] * i0));
            set => *(TElem*)(ptr + (Steps[0] * i0)) = value;
        }

        /// <summary>
        /// 2-dimensional indexer
        /// </summary>
        /// <param name="i0">Index along the dimension 0</param>
        /// <param name="i1">Index along the dimension 1</param>
        /// <returns>A value to the specified array element.</returns>
        public override TElem this[int i0, int i1]
        {
            get => *(TElem*)(ptr + (Steps[0] * i0) + (Steps[1] * i1));
            set => *(TElem*)(ptr + (Steps[0] * i0) + (Steps[1] * i1)) = value;
        }

        /// <summary>
        /// 3-dimensional indexer
        /// </summary>
        /// <param name="i0">Index along the dimension 0</param>
        /// <param name="i1">Index along the dimension 1</param>
        /// <param name="i2"> Index along the dimension 2</param>
        /// <returns>A value to the specified array element.</returns>
        public override TElem this[int i0, int i1, int i2]
        {
            get => *(TElem*)(ptr + (Steps[0] * i0) + (Steps[1] * i1) + (Steps[2] * i2));
            set => *(TElem*)(ptr + (Steps[0] * i0) + (Steps[1] * i1) + (Steps[2] * i2)) = value;
        }

        /// <summary>
        /// n-dimensional indexer
        /// </summary>
        /// <param name="idx">Array of Mat::dims indices.</param>
        /// <returns>A value to the specified array element.</returns>
        public override TElem this[params int[] idx]
        {
            get
            {
                long offset = 0;
                for (var i = 0; i < idx.Length; i++)
                {
                    offset += Steps[i] * idx[i];
                }
                return *(TElem*)(ptr + offset);
            }
            set
            {
                long offset = 0;
                for (var i = 0; i < idx.Length; i++)
                {
                    offset += Steps[i] * idx[i];
                }
                *(TElem*)(ptr + offset) = value;
            }
        }
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets a type-specific indexer for fast repeated element access. The indexer captures the data
    /// pointer once, so it is faster than <c>this[row, col]</c> for tight loops.
    /// </summary>
    /// <remarks>
    /// The indexer keeps this matrix alive, but it caches the data pointer at creation time. Do not
    /// keep using an indexer after an operation that may reallocate the matrix data (e.g.
    /// <see cref="Mat.Create(int, int, MatType)"/>); obtain a fresh one instead. For occasional
    /// access prefer the <c>this[row, col]</c> indexer, which resolves the pointer each time.
    /// </remarks>
    /// <returns></returns>
#pragma warning disable CA1024 // Use properties where appropriate
    public MatIndexer<TElem> GetIndexer()
#pragma warning restore CA1024
    {
        return new Indexer(this);
    }

    /// <summary>
    /// Gets or sets the element at the specified 2-D position.
    /// </summary>
    /// <param name="row">Row index (dimension 0).</param>
    /// <param name="col">Column index (dimension 1).</param>
    public TElem this[int row, int col]
    {
        get => At<TElem>(row, col);
        set => At<TElem>(row, col) = value;
    }

    /// <summary>
    /// Enumerates all elements in row-major order (works for any dimensionality).
    /// </summary>
    /// <returns></returns>
    public IEnumerator<TElem> GetEnumerator()
    {
        ThrowIfDisposed();
        var dims = Dims;
        var indexer = new Indexer(this);
        if (dims == 2)
        {
            var rows = Rows;
            var cols = Cols;
            for (var r = 0; r < rows; r++)
            {
                for (var c = 0; c < cols; c++)
                {
                    yield return indexer[r, c];
                }
            }
            yield break;
        }

        // General n-dimensional traversal in row-major order (last dimension varies fastest).
        // A rank-zero scalar has one element at the empty index tuple.
        var sizes = new int[dims];
        for (var d = 0; d < dims; d++)
            sizes[d] = Size(d);
        var total = Total();
        var idx = new int[dims];
        for (long n = 0; n < total; n++)
        {
            yield return indexer[idx];
            for (var d = dims - 1; d >= 0; d--)
            {
                if (++idx[d] < sizes[d])
                    break;
                idx[d] = 0;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        
    /// <summary>
    /// Convert this mat to managed array
    /// </summary>
    /// <returns></returns>
    public TElem[] ToArray()
    {
        if (!GetArray(out TElem[] array))
            throw new OpenCvSharpException("Failed to copy pixel data into managed array");

        return array;
    }

    /// <summary>
    /// Convert this mat to managed rectangular array
    /// </summary>
    /// <returns></returns>
    public TElem[,] ToRectangularArray()
    {
        if (!GetRectangularArray(out TElem[,] array))
            throw new OpenCvSharpException("Failed to copy pixel data into managed array");

        return array;
    }

    #endregion

    #region Mat Methods
    /// <summary>
    /// 
    /// </summary>
    /// <param name="mat"></param>
    /// <returns></returns>
    protected Mat<TElem> Wrap(Mat mat)
    {
        ArgumentNullException.ThrowIfNull(mat);

        var ret = new Mat<TElem>();
        mat.AssignTo(ret);
        return ret;
    }
        
    #region Clone

    /// <summary>
    /// Creates a full copy of the matrix.
    /// </summary>
    /// <returns></returns>
    public override Mat<TElem> Clone()
    {
        ThrowIfDisposed();

        if (Empty())            
            return new Mat<TElem>(Size());            

        using var result = base.Clone();
        return Wrap(result);
    }

    #endregion
    #region Reshape

    /// <summary>
    /// Changes the shape of channels of a 2D matrix without copying the data.
    /// </summary>
    /// <param name="rows">New number of rows. If the parameter is 0, the number of rows remains the same.</param>
    /// <returns></returns>
    public Mat<TElem> Reshape(int rows)
    {
        using var result = base.Reshape(0, rows);
        return Wrap(result);
    }

    /// <summary>
    /// Changes the shape of a 2D matrix without copying the data.
    /// </summary>
    /// <param name="newDims">New number of rows. If the parameter is 0, the number of rows remains the same.</param>
    /// <returns></returns>
    public Mat<TElem> Reshape(int[] newDims)
    {
        using var result = base.Reshape(0, newDims);
        return Wrap(result);
    }

    #endregion
    #region T

    /// <summary>
    /// Transposes a matrix.
    /// </summary>
    /// <returns></returns>
    public new Mat<TElem> T()
    {
        using var result = base.T().ToMat();
        return Wrap(result);
    }

    #endregion

    #region SubMat

    /// <inheritdoc/>
    public override Mat<TElem> Clone(Rect roi)
    {
        using var slice = SubMat(roi);
        return slice.Clone();
    }

    /// <inheritdoc/>
    public override Mat<TElem> Row(int y)
        => (Mat<TElem>)base.Row(y);

    /// <inheritdoc/>
    public override Mat<TElem> Col(int x)
        => (Mat<TElem>)base.Col(x);

    /// <inheritdoc/>
    public override Mat<TElem> RowRange(int startRow, int endRow)
        => (Mat<TElem>)base.RowRange(startRow, endRow);

    /// <inheritdoc/>
    public override Mat<TElem> RowRange(Range range)
        => (Mat<TElem>)base.RowRange(range);

    /// <inheritdoc/>
    public override Mat<TElem> RowRange(System.Range range)
        => (Mat<TElem>)base.RowRange(range);

    /// <inheritdoc/>
    public override Mat<TElem> ColRange(int startCol, int endCol)
        => (Mat<TElem>)base.ColRange(startCol, endCol);

    /// <inheritdoc/>
    public override Mat<TElem> ColRange(Range range)
        => (Mat<TElem>)base.ColRange(range);

    /// <inheritdoc/>
    public override Mat<TElem> ColRange(System.Range range)
        => (Mat<TElem>)base.ColRange(range);

    /// <inheritdoc/>
    public override Mat<TElem> SubMat(System.Range rowRange, System.Range colRange)
        => (Mat<TElem>)base.SubMat(rowRange, colRange);
    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowStart">Start row of the extracted submatrix. The upper boundary is not included.</param>
    /// <param name="rowEnd">End row of the extracted submatrix. The upper boundary is not included.</param>
    /// <param name="colStart">Start column of the extracted submatrix. The upper boundary is not included.</param>
    /// <param name="colEnd">End column of the extracted submatrix. The upper boundary is not included.</param>
    /// <returns></returns>
    public override Mat<TElem> SubMat(int rowStart, int rowEnd, int colStart, int colEnd)
        => (Mat<TElem>)base.SubMat(rowStart, rowEnd, colStart, colEnd);

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowRange">Start and end row of the extracted submatrix. The upper boundary is not included. 
    /// To select all the rows, use Range.All().</param>
    /// <param name="colRange">Start and end column of the extracted submatrix. 
    /// The upper boundary is not included. To select all the columns, use Range.All().</param>
    /// <returns></returns>
    public override Mat<TElem> SubMat(Range rowRange, Range colRange)
    {
        return SubMat(rowRange.Start, rowRange.End, colRange.Start, colRange.End);
    }
        
    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="roi">Extracted submatrix specified as a rectangle.</param>
    /// <returns></returns>
    public override Mat<TElem> SubMat(Rect roi)
    {
        return SubMat(roi.Y, roi.Y + roi.Height, roi.X, roi.X + roi.Width);
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="ranges">Array of selected ranges along each array dimension.</param>
    /// <returns></returns>
    public override Mat<TElem> SubMat(Range[] ranges)
        => (Mat<TElem>)base.SubMat(ranges);

    #endregion
    #region Mat Indexers
    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowStart">Start row of the extracted submatrix. The upper boundary is not included.</param>
    /// <param name="rowEnd">End row of the extracted submatrix. The upper boundary is not included.</param>
    /// <param name="colStart">Start column of the extracted submatrix. The upper boundary is not included.</param>
    /// <param name="colEnd">End column of the extracted submatrix. The upper boundary is not included.</param>
    /// <returns></returns>
    public new Mat<TElem> this[int rowStart, int rowEnd, int colStart, int colEnd]
    {
        get
        {
            var result = base[rowStart, rowEnd, colStart, colEnd];
            return Wrap(result);
        }
        set => base[rowStart, rowEnd, colStart, colEnd] = value;
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="rowRange">Start and end row of the extracted submatrix. The upper boundary is not included. 
    /// To select all the rows, use Range.All().</param>
    /// <param name="colRange">Start and end column of the extracted submatrix. 
    /// The upper boundary is not included. To select all the columns, use Range.All().</param>
    /// <returns></returns>
    public new Mat<TElem> this[Range rowRange, Range colRange]
    {
        get
        {
            var result = base[rowRange, colRange];
            return Wrap(result);
        }
        set => base[rowRange, colRange] = value;
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="roi">Extracted submatrix specified as a rectangle.</param>
    /// <returns></returns>
    [SuppressMessage("Microsoft.Design", "CA1043: Use integral or string argument for indexers")]
    public new Mat<TElem> this[Rect roi]
    {
        get
        {
            var result = base[roi];
            return Wrap(result);
        }
        set => base[roi] = value;
    }

    /// <summary>
    /// Extracts a rectangular submatrix.
    /// </summary>
    /// <param name="ranges">Array of selected ranges along each array dimension.</param>
    /// <returns></returns>
#pragma warning disable CA1043 // Use integral or string argument for indexers
    public new Mat<TElem> this[params Range[] ranges]
#pragma warning restore CA1043
    {
        get
        {
            var result = base[ranges];
            return Wrap(result);
        }
        set => base[ranges] = value;
    }
    #endregion

    #endregion
}
