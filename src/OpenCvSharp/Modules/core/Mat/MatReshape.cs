namespace OpenCvSharp;

/// <summary>Shared shape rules for zero-copy Mat and UMat views.</summary>
internal static class MatReshape
{
    internal static int[] Rows(long total, int sourceChannels, int channels, int rows)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        CheckChannels(channels);
        var components = checked(total * sourceChannels);
        var divisor = (long)rows * channels;
        if (components % divisor != 0)
            throw new ArgumentException("The requested rows and channels must divide the scalar count.", nameof(rows));
        return [rows, checked((int)(components / divisor))];
    }

    internal static int[] Channels(int[] sizes, int sourceChannels, int channels)
    {
        CheckChannels(channels);
        if (sizes.Length == 0)
            throw new InvalidOperationException("A scalar has no axis to regroup. Specify the row count explicitly.");
        var width = (long)sizes[^1] * sourceChannels;
        if (width % channels != 0)
            throw new ArgumentException("The last axis must contain a whole number of output elements.", nameof(channels));
        sizes[^1] = checked((int)(width / channels));
        return sizes;
    }

    private static void CheckChannels(int channels)
    {
        if (channels is < 1 or > MatType.CV_CN_MAX)
            throw new ArgumentOutOfRangeException(nameof(channels));
    }

    internal static int[] Dimensions(MatShape shape)
    {
        if (shape.IsEmpty || shape.Layout != DataLayout.UNKNOWN || shape.Channels != 0)
            throw new ArgumentException("Specify only the target dimensions, without layout or channel metadata.", nameof(shape));
        return shape.ToArray();
    }

    internal static void Validate(int[] shape, int channels, long total, int sourceChannels,
        int dims, int rows, bool continuous, bool preserveStrides)
    {
        if (total == 0)
            throw new InvalidOperationException("Cannot reshape an empty matrix.");
        ArgumentOutOfRangeException.ThrowIfGreaterThan(shape.Length, 10, nameof(shape)); // cv::MatShape::MAX_DIMS
        long components = channels;
        foreach (var size in shape)
        {
            if (size <= 0)
                throw new ArgumentException("All target dimensions must be positive.", nameof(shape));
            components = checked(components * size);
        }
        // OpenCV's 2-D fast path ignores the requested column count and uses signed int arithmetic.
        if (components != checked(total * sourceChannels))
            throw new ArgumentException("The target shape must preserve the scalar count.", nameof(shape));
        var sameRows = dims == 2 && shape.Length == 2 && shape[0] == rows;
        if (preserveStrides && (long)shape[^1] * channels > int.MaxValue)
            throw new OverflowException("The last axis exceeds OpenCV's channel regrouping limit.");
        if (!continuous && !sameRows && !preserveStrides)
            throw new InvalidOperationException("Changing row boundaries requires continuous storage. Clone the matrix first.");
        if (dims == 2 && shape.Length == 2 && (sameRows ? components / rows : components) > int.MaxValue)
            throw new OverflowException("The scalar count exceeds OpenCV's 2-D reshape limit.");
    }
}
