using OpenCvSharp.Internal;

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
    public MatView<T> AsView<T>() where T : unmanaged
    {
        var layout = GetViewLayout();
        if (layout.Dims != 2)
            throw new InvalidOperationException("A pixel view requires a two-dimensional matrix.");
        CheckPixelType<T>(layout.Type, layout.ElemSize);
        return new MatView<T>(this, layout);
    }

    // Older runtimes predate the combined layout query. Keep ordinary Mat access available.
    private static volatile bool useLegacyLayoutQueries;

    internal MatViewLayout GetViewLayout()
    {
        ThrowIfDisposed();
        if (!useLegacyLayoutQueries)
        {
            try
            {
                NativeMethods.HandleException(NativeMethods.core_Mat_viewLayout(Handle, out var layout));
                return layout;
            }
            catch (EntryPointNotFoundException)
            {
                useLegacyLayoutQueries = true;
            }
        }

        var dims = Dims;
        return dims == 2
            ? new MatViewLayout(Data, checked((nuint)Step()), Rows, Cols, Type(), ElemSize(), dims)
            : new MatViewLayout(0, 0, 0, 0, default, 0, dims);
    }
}

/// <summary>
/// A borrowed, writable view of two-dimensional pixels. The dimensions describe the original layout.
/// </summary>
/// <remarks>
/// The indexer, RowSpan and AsRows check the owner and layout on each call. Returned spans,
/// references and row accessors cannot detect later changes. Keep them within the borrow
/// and exclude concurrent header changes.
/// External memory must stay valid for the entire borrow.
/// </remarks>
public readonly ref struct MatView<T> where T : unmanaged
{
    private readonly Mat? owner;
    private readonly MatViewLayout layout;

    internal MatView(Mat owner, MatViewLayout layout)
    {
        this.owner = owner;
        this.layout = layout;
    }

    /// <summary>Number of rows at acquisition.</summary>
    public int Rows => layout.Rows;

    /// <summary>Number of pixels per row at acquisition.</summary>
    public int Cols => layout.Cols;

    /// <summary>Returns one pixel. Prefer <see cref="RowSpan"/> for loops.</summary>
    public ref T this[int row, int col] => ref RowSpan(row)[col];

    /// <summary>Returns the pixels in one row, excluding padding.</summary>
    public Span<T> RowSpan(int row) => AsRows()[row];

    /// <summary>
    /// Checks the current layout once and borrows all rows for a loop with no per-row P/Invoke.
    /// Each row contains <see cref="Cols"/> pixels, excluding padding.
    /// </summary>
    /// <remarks>
    /// Keep the view in a <c>using</c> scope and the matrix storage unchanged throughout the loop.
    /// Use <see cref="RowSpan"/> to recheck the layout at each row instead.
    /// </remarks>
    public MatRowAccessor<T> AsRows()
    {
        var mat = owner ?? throw new InvalidOperationException("The view is uninitialized.");
        if (mat.GetViewLayout() != layout)
            throw new InvalidOperationException("The matrix storage or layout changed. Acquire a new view.");
        return new MatRowAccessor<T>(layout.Data, checked((nint)layout.Step), Rows, Cols);
    }

    /// <summary>Keeps the owner alive through the end of the borrow. Does not dispose the matrix.</summary>
    public void Dispose() => GC.KeepAlive(owner);
}
