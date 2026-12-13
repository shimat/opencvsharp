namespace OpenCvSharp;

public partial class Mat
{
    /// <summary>
    /// Borrows a two-dimensional matrix for typed pixel access without creating a native header.
    /// Use <c>using var view = mat.AsView&lt;T&gt;();</c> to keep the owner alive through the last row access.
    /// </summary>
    /// <remarks>
    /// Do not dispose or change the owner's storage while using a row or pixel reference.
    /// Use <see cref="AsTyped{T}"/> for an independent header that survives such changes.
    /// </remarks>
    public unsafe MatView<T> AsView<T>() where T : unmanaged
    {
        ThrowIfDisposed();
        if (Dims != 2)
            throw new InvalidOperationException("A pixel view requires a two-dimensional matrix.");
        var expected = Mat<T>.GetMatType();
        var actual = Type();
        if (actual != expected || sizeof(T) != ElemSize())
            throw new OpenCvSharpException($"Mat element type {actual} does not match {typeof(T)} ({expected}).");
        return new MatView<T>(this, actual);
    }
}

/// <summary>
/// A borrowed, writable view of two-dimensional pixels. The dimensions describe the original layout.
/// </summary>
/// <remarks>
/// Each row lookup checks the owner and layout. A span or reference already returned cannot
/// detect later changes. Keep it within the borrow and exclude concurrent header changes.
/// External memory must stay valid for the entire borrow.
/// </remarks>
public readonly ref struct MatView<T> where T : unmanaged
{
    private readonly Mat? owner;
    private readonly MatType type;
    private readonly Size size;
    private readonly nint data;
    private readonly nint step;

    internal MatView(Mat owner, MatType type)
    {
        this.owner = owner;
        this.type = type;
        size = owner.Size();
        data = owner.Data;
        step = checked((nint)owner.Step());
    }

    /// <summary>Number of rows at acquisition.</summary>
    public int Rows => size.Height;

    /// <summary>Number of pixels per row at acquisition.</summary>
    public int Cols => size.Width;

    /// <summary>Returns one pixel. Prefer <see cref="RowSpan"/> for loops.</summary>
    public ref T this[int row, int col] => ref RowSpan(row)[col];

    /// <summary>Returns the pixels in one row, excluding padding.</summary>
    public Span<T> RowSpan(int row)
    {
        var mat = owner ?? throw new InvalidOperationException("The view is uninitialized.");
        if (mat.Data != data || mat.Dims != 2 || mat.Type() != type || mat.Size() != size || mat.Step() != step)
            throw new InvalidOperationException("The matrix storage or layout changed. Acquire a new view.");
        return new MatRowAccessor<T>(data, step, Rows, Cols)[row];
    }

    /// <summary>Keeps the owner alive through the end of the borrow. Does not dispose the matrix.</summary>
    public void Dispose() => GC.KeepAlive(owner);
}
