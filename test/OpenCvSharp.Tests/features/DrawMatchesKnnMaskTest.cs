using Xunit;

namespace OpenCvSharp.Tests.Features;

public class DrawMatchesKnnMaskTest : TestBase
{
    private static readonly KeyPoint[] Keypoints1 = [new(10, 10, 5), new(10, 40, 5)];
    private static readonly KeyPoint[] Keypoints2 = [new(40, 10, 5), new(40, 40, 5)];
    private static readonly DMatch[][] Matches = [[new(0, 0, 1)], [new(1, 1, 1)]];

    [Fact]
    public void DrawsOnlyMaskedMatches()
    {
        using var image = new Mat(60, 60, MatType.CV_8UC3, Scalar.All(0));
        using var output = new Mat();

        Draw(image, output, [[1], [0]]);

        Assert.Equal(new Size(120, 60), output.Size());
        // The midpoint of each line, which runs from x = 10 to x = 60 + 40.
        Assert.NotEqual(new Vec3b(0, 0, 0), output.At<Vec3b>(10, 55));
        Assert.Equal(new Vec3b(0, 0, 0), output.At<Vec3b>(40, 55));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void RejectsMismatchedRowCount(int rowCount)
    {
        using var image = new Mat(60, 60, MatType.CV_8UC3, Scalar.All(0));
        using var output = new Mat();
        var mask = Enumerable.Range(0, rowCount).Select(_ => new byte[] { 1 }).ToArray();

        Assert.Throws<OpenCVException>(() => Draw(image, output, mask));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void RejectsMismatchedRowLength(int rowLength)
    {
        using var image = new Mat(60, 60, MatType.CV_8UC3, Scalar.All(0));
        using var output = new Mat();
        byte[][] mask = [[1], Enumerable.Repeat((byte)1, rowLength).ToArray()];

        Assert.Throws<ArgumentException>(() => Draw(image, output, mask));
    }

    [Theory]
    [InlineData(-1, 0, false)]
    [InlineData(2, 0, false)]
    [InlineData(0, -1, false)]
    [InlineData(0, 2, false)]
    [InlineData(2, 0, true)]
    [InlineData(0, 2, true)]
    public void RejectsMatchIndexOutOfRange(int queryIdx, int trainIdx, bool useMask)
    {
        using var image = new Mat(60, 60, MatType.CV_8UC3, Scalar.All(0));
        using var output = new Mat();
        DMatch[][] matches = [[new(0, 0, 1)], [new(queryIdx, trainIdx, 1)]];

        Assert.Throws<ArgumentException>(() => Draw(image, output, useMask ? [[1], [1]] : null, matches));
    }

    [Fact]
    public void IgnoresIndicesOfMaskedOutMatches()
    {
        using var image = new Mat(60, 60, MatType.CV_8UC3, Scalar.All(0));
        using var output = new Mat();

        Draw(image, output, [[1], [0]], [[new(0, 0, 1)], [new(-1, 2, 1)]]);

        Assert.NotEqual(new Vec3b(0, 0, 0), output.At<Vec3b>(10, 55));
    }

    private static void Draw(Mat image, Mat output, byte[][]? mask, DMatch[][]? matches = null)
        => Cv2.DrawMatchesKnn(image, Keypoints1, image, Keypoints2, matches ?? Matches, output,
            matchColor: new Scalar(0, 255, 0), matchesMask: mask, flags: DrawMatchesFlags.NotDrawSinglePoints);
}
