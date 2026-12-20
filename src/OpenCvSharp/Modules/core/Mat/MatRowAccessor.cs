using System.Runtime.CompilerServices;

namespace OpenCvSharp;

/// <summary>
/// Provides zero-allocation, zero-P/Invoke-per-element row access to a 2D <see cref="Mat"/>.
/// Obtain via <see cref="MatView{T}.AsRows"/> for checked pixels or <see cref="Mat.AsRawRows{T}"/>
/// to reinterpret bytes. The accessor captures the pointer and stride once. Keep the owner alive
/// and its storage unchanged while using the accessor and all returned spans.
/// </summary>
/// <typeparam name="T">Pixel or raw element type of each row.</typeparam>
/// <remarks>
/// <para>
/// Typical usage for per-pixel iteration:
/// <code>
/// using var view = mat.AsView&lt;Vec3b&gt;();
/// var rows = view.AsRows();
/// for (int r = 0; r &lt; rows.Count; r++)
/// {
///     Span&lt;Vec3b&gt; row = rows[r];
///     for (int c = 0; c &lt; row.Length; c++)
///     {
///         Vec3b pixel = row[c];
///     }
/// }
/// </code>
/// </para>
/// <para>
/// This is a <c>ref struct</c> and therefore cannot be stored in fields, boxed, or used as a
/// generic type argument.
/// </para>
/// <para>
/// <b>Parallel usage:</b> <see cref="MatRowAccessor{T}"/> is safe to use concurrently from multiple threads
/// as long as each thread writes to a distinct set of rows. Because <see cref="MatRowAccessor{T}"/> is a
/// <c>ref struct</c> it cannot be captured by a lambda closure. Acquire the view inside each iteration:
/// <code>
/// Parallel.For(0, mat.Rows, y =&gt;
/// {
///     using var local = mat.AsView&lt;float&gt;();
///     Span&lt;float&gt; row = local.RowSpan(y);
///     for (int x = 0; x &lt; row.Length; x++)
///         row[x] = ComputeValue(y, x);
/// });
/// </code>
/// </para>
/// </remarks>
public readonly ref struct MatRowAccessor<T> where T : unmanaged
{
    private readonly nint _data;
    private readonly nint _step;
    private readonly int _cols;

    /// <summary>Number of rows in the matrix.</summary>
    public int Count { get; }

    internal MatRowAccessor(nint data, nint step, int rows, int cols)
    {
        _data = data;
        _step = step;
        Count = rows;
        _cols = cols;
    }

    /// <summary>
    /// Returns a <see cref="Span{T}"/> over the specified row.
    /// No P/Invoke is performed; this is pure pointer arithmetic.
    /// The row index is bounds checked. Use <see cref="DangerousGetRowUnchecked"/> only when the
    /// caller has already proved that the index is valid and profiling shows the check is significant.
    /// </summary>
    /// <param name="row">Zero-based row index.</param>
    public unsafe Span<T> this[int row]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)row, (uint)Count, nameof(row));
            return DangerousGetRowUnchecked(row);
        }
    }

    /// <summary>
    /// Returns a row without validating <paramref name="row"/>.
    /// </summary>
    /// <remarks>
    /// This method can expose memory outside the matrix when <paramref name="row"/> is invalid.
    /// Prefer the checked indexer unless the caller has already established the bounds.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public unsafe Span<T> DangerousGetRowUnchecked(int row)
        => new((void*)(_data + _step * row), _cols);
}
