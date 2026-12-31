namespace OpenCvSharp;

/// <summary>Multidimensional matrix slices expressed with C# ranges.</summary>
public static class MatRangeExtensions
{
    /// <summary>Returns a shared view over the selected ranges of a matrix.</summary>
    /// <param name="source">The source matrix.</param>
    /// <param name="ranges">One end-exclusive range per dimension. From-end indices use that dimension's length.</param>
    /// <returns>A view sharing the source pixels.</returns>
    public static Mat SubMat(this Mat source, ReadOnlySpan<System.Range> ranges)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.SubMat(ResolveRanges(ranges, source.Dims, source.Size));
    }

    /// <summary>Returns a shared view over the selected ranges and preserves the matrix element type.</summary>
    /// <typeparam name="TElem">The matrix element type.</typeparam>
    /// <param name="source">The source matrix.</param>
    /// <param name="ranges">One end-exclusive range per dimension. From-end indices use that dimension's length.</param>
    /// <returns>A typed view sharing the source pixels.</returns>
    public static Mat<TElem> SubMat<TElem>(this Mat<TElem> source, ReadOnlySpan<System.Range> ranges)
        where TElem : unmanaged
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.SubMat(ResolveRanges(ranges, source.Dims, source.Size));
    }

    /// <summary>Returns a shared view over the selected ranges of a unified matrix.</summary>
    /// <param name="source">The source matrix.</param>
    /// <param name="ranges">One end-exclusive range per dimension. From-end indices use that dimension's length.</param>
    /// <returns>A view sharing the source pixels.</returns>
    public static UMat SubMat(this UMat source, ReadOnlySpan<System.Range> ranges)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.SubMat(ResolveRanges(ranges, source.Dims, source.Size));
    }

    private static Range[] ResolveRanges(ReadOnlySpan<System.Range> ranges, int dimensions, Func<int, int> sizeAt)
    {
        if (ranges.IsEmpty || ranges.Length != dimensions)
            throw new ArgumentException("Expected one range per dimension.", nameof(ranges));

        var resolved = new Range[dimensions];
        for (var axis = 0; axis < dimensions; axis++)
        {
            var size = sizeAt(axis);
            var (start, length) = ranges[axis].GetOffsetAndLength(size);
            // OpenCV uses Range.All to select an entire axis, including an empty one.
            if (length == size)
            {
                resolved[axis] = Range.All;
                continue;
            }

            // Native OpenCV rejects empty non-full ranges (start == end), so report it as a managed exception.
            if (length == 0)
                throw new ArgumentOutOfRangeException(nameof(ranges), $"Range for axis {axis} selects no elements.");

            resolved[axis] = new Range(start, start + length);
        }

        return resolved;
    }
}
