namespace OpenCvSharp.Typed;

/// <summary>
/// OpenCV operations that return a newly owned matrix with a known element type.
/// </summary>
public static class TypedCv
{
    /// <summary>
    /// Loads a file as an 8-bit, single-channel grayscale image.
    /// </summary>
    /// <param name="fileName">The path of the image to load.</param>
    /// <returns>An owned image, or an empty matrix if the image cannot be read or decoded.</returns>
    public static Mat<byte> ImReadGrayscale(string fileName)
    {
        using var image = Cv2.ImRead(fileName, ImreadModes.Grayscale);
        return image.AsTyped<byte>();
    }

    /// <summary>
    /// Resizes an image while preserving its element type.
    /// </summary>
    /// <typeparam name="T">The element type of the source and destination.</typeparam>
    /// <param name="src">The source image.</param>
    /// <param name="dsize">The output size. Use an empty size to derive it from <paramref name="fx"/> and <paramref name="fy"/>.</param>
    /// <param name="fx">The horizontal scale factor when the output size is empty.</param>
    /// <param name="fy">The vertical scale factor when the output size is empty.</param>
    /// <param name="interpolation">The interpolation method.</param>
    /// <returns>An owned image with the resized pixels.</returns>
    public static Mat<T> Resize<T>(Mat<T> src, Size dsize, double fx = 0, double fy = 0,
        InterpolationFlags interpolation = InterpolationFlags.Linear)
        where T : unmanaged
    {
        ArgumentNullException.ThrowIfNull(src);

        var destination = new Mat<T>();
        try
        {
            Cv2.Resize(src, destination, dsize, fx, fy, interpolation);
            return destination;
        }
        catch
        {
            destination.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Detects edges in an 8-bit image using the Canny algorithm.
    /// </summary>
    /// <param name="src">The source image.</param>
    /// <param name="threshold1">The first hysteresis threshold.</param>
    /// <param name="threshold2">The second hysteresis threshold.</param>
    /// <param name="apertureSize">The aperture size of the Sobel operator.</param>
    /// <param name="l2Gradient">Whether to use the L2 norm for the gradient magnitude. The default is the L1 norm.</param>
    /// <returns>An owned 8-bit, single-channel edge map of the same size as the source image.</returns>
    public static Mat<byte> Canny(InputArray src, double threshold1, double threshold2, int apertureSize = 3,
        bool l2Gradient = false)
    {
        var edges = new Mat<byte>();
        try
        {
            Cv2.Canny(src, edges, threshold1, threshold2, apertureSize, l2Gradient);
            return edges;
        }
        catch
        {
            edges.Dispose();
            throw;
        }
    }
}
