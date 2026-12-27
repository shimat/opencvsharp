using OpenCvSharp.Typed;
using Xunit;

namespace OpenCvSharp.Tests.ImgProc;

public class TypedCvTest : TestBase
{
    [Fact]
    public void GrayscalePipelineReturnsByteMatrices()
    {
        var path = Path.Combine(Path.GetTempPath(), $"opencvsharp-{Guid.NewGuid():N}.png");
        try
        {
            using var pixels = new Mat<Vec3w>(8, 8, Scalar.All(0));
            using (var rightHalf = pixels.SubMat(new Rect(4, 0, 4, 8)))
                rightHalf.SetTo(Scalar.All(ushort.MaxValue));
            Assert.True(Cv2.ImWrite(path, pixels));

            using Mat<byte> gray = TypedCv.ImReadGrayscale(path);
            using Mat<byte> resized = TypedCv.Resize(gray, new Size(16, 16), interpolation: InterpolationFlags.Nearest);
            using Mat<byte> edges = TypedCv.Canny(resized, 50, 150);

            Assert.Equal(MatType.CV_8UC1, gray.Type());
            Assert.Equal((byte)0, gray[0, 0]);
            Assert.Equal(byte.MaxValue, gray[0, 7]);
            Assert.Equal(new Size(16, 16), resized.Size());
            Assert.Equal(resized.Size(), edges.Size());
            Assert.Equal(MatType.CV_8UC1, edges.Type());
            Assert.InRange(Cv2.CountNonZero(edges), 1, 255);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void GrayscaleReadReturnsEmptyMatrixForMissingFile()
    {
        ExplainExpectedNativeWarning("The missing input file must produce an empty Mat<byte>.");
        var path = Path.Combine(Path.GetTempPath(), $"opencvsharp-{Guid.NewGuid():N}.png");
        using var image = TypedCv.ImReadGrayscale(path);

        Assert.True(image.Empty());
    }

    [Fact]
    public void ResizeWithScaleFactorsPreservesMultichannelType()
    {
        using var source = new Mat<Vec3b>(2, 3, new Scalar(25, 100, 200));

        using Mat<Vec3b> resized = TypedCv.Resize(source, default, fx: 2, fy: 3,
            interpolation: InterpolationFlags.Nearest);

        Assert.Equal(new Size(3, 2), source.Size());
        Assert.Equal(new Size(6, 6), resized.Size());
        Assert.Equal(MatType.CV_8UC3, resized.Type());
        Assert.Equal(new Vec3b(25, 100, 200), resized[5, 5]);
    }

    [Fact]
    public void CannyReturnsSingleChannelEdgesForColorInput()
    {
        using var source = new Mat<Vec3b>(8, 8, Scalar.All(0));
        using (var rightHalf = source.SubMat(new Rect(4, 0, 4, 8)))
            rightHalf.SetTo(new Scalar(0, 0, 255));

        using var expected = new Mat();
        Cv2.Canny(source, expected, 50, 150, apertureSize: 5, L2gradient: true);
        using Mat<byte> edges = TypedCv.Canny(source, 50, 150, apertureSize: 5, l2Gradient: true);

        Assert.Equal(source.Size(), edges.Size());
        Assert.Equal(MatType.CV_8UC1, edges.Type());
        Assert.Equal(0, Cv2.Norm(expected, edges, NormTypes.INF));
    }

    [Fact]
    public void CannyPropagatesNativeErrors()
    {
        using var source = new Mat<byte>(8, 8, Scalar.All(0));

        Assert.Throws<OpenCVException>(() =>
        {
            using var edges = TypedCv.Canny(source, 50, 150, apertureSize: 4);
        });
    }
}
