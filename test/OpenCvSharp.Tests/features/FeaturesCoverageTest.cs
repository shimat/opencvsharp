using Xunit;

namespace OpenCvSharp.Tests.Features;

// ArrayProxy migration coverage (issue #1976): tests for migrated feature methods
// that previously lacked coverage.
public class FeaturesCoverageTest : TestBase
{
    [Fact]
    // ReSharper disable once InconsistentNaming
    public void FAST()
    {
        using var image = LoadImage("lenna.png", ImreadModes.Grayscale);
        var keypoints = Cv2.FAST(image, 50, nonmaxSupression: true);

        Assert.NotEmpty(keypoints);
    }

    [Fact]
    public void DrawKeypoints()
    {
        using var image = LoadImage("lenna.png", ImreadModes.Grayscale);
        var keypoints = Cv2.FAST(image, 50);
        using var outImage = new Mat();
        Cv2.DrawKeypoints(image, keypoints, outImage);

        Assert.Equal(image.Size(), outImage.Size());
        Assert.False(outImage.Empty());
    }

    [Fact]
    public void MserDetectRegions()
    {
        using var image = LoadImage("lenna.png", ImreadModes.Grayscale);
        using var mser = MSER.Create();
        mser.DetectRegions(image, out var msers, out var bboxes);

        Assert.NotEmpty(msers);
        Assert.Equal(msers.Length, bboxes.Length);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DrawMatchesKnn(bool useMask)
    {
        using var image = new Mat(60, 60, MatType.CV_8UC3, Scalar.All(0));
        var keypoints1 = new[] { new KeyPoint(10, 10, 5), new KeyPoint(10, 40, 5) };
        var keypoints2 = new[] { new KeyPoint(40, 10, 5), new KeyPoint(40, 40, 5) };
        var matches = new[] { new[] { new DMatch(0, 0, 1) }, new[] { new DMatch(1, 1, 1) } };
        var mask = useMask ? new[] { new byte[] { 1 }, new byte[] { 0 } } : null;
        using var output = new Mat();

        Cv2.DrawMatchesKnn(image, keypoints1, image, keypoints2, matches, output,
            matchColor: new Scalar(0, 255, 0), matchesMask: mask, flags: DrawMatchesFlags.NotDrawSinglePoints);

        Assert.Equal(new Size(120, 60), output.Size());
        // The midpoint of each line, which runs from x = 10 to x = 60 + 40.
        AssertGreen(output.At<Vec3b>(10, 55));
        if (useMask)
            Assert.Equal(new Vec3b(0, 0, 0), output.At<Vec3b>(40, 55));
        else
            AssertGreen(output.At<Vec3b>(40, 55));
        Assert.Equal(new Vec3b(0, 0, 0), output.At<Vec3b>(25, 55));

        // The line is anti-aliased, so the green channel does not reach exactly 255.
        static void AssertGreen(Vec3b pixel)
        {
            Assert.Equal(0, pixel.Item0);
            Assert.InRange(pixel.Item1, 200, 255);
            Assert.Equal(0, pixel.Item2);
        }
    }

    [Fact]
    public void RecallPrecisionCurve()
    {
        // Sorted by distance the matches are correct, wrong, correct, wrong.
        var matches = new[]
        {
            new[] { new DMatch(0, 0, 3), new DMatch(0, 1, 4) },
            new[] { new DMatch(1, 0, 1), new DMatch(1, 1, 2) }
        };
        var correct = new[] { new byte[] { 1, 0 }, new byte[] { 1, 0 } };

        var curve = Cv2.ComputeRecallPrecisionCurve(matches, correct);

        // Each point is (1 - precision, recall) after accepting one more match.
        var expected = new[] { (0f, 0.5f), (0.5f, 0.5f), (1f / 3, 1f), (0.5f, 1f) };
        Assert.Equal(expected.Length, curve.Length);
        for (var i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i].Item1, curve[i].X, 1e-6);
            Assert.Equal(expected[i].Item2, curve[i].Y, 1e-6);
        }
    }

    [Fact]
    public void GetNearestPointAndRecall()
    {
        var curve = new[] { new Point2f(0.1f, 0.2f), new Point2f(0.4f, 0.6f), new Point2f(0.8f, 0.9f) };

        Assert.Equal(1, Cv2.GetNearestPoint(curve, 0.5f));
        Assert.Equal(0.6f, Cv2.GetRecall(curve, 0.5f));
        Assert.Equal(2, Cv2.GetNearestPoint(curve, 1f));
        Assert.Equal(0.9f, Cv2.GetRecall(curve, 1f));

        // Precision values outside [0, 1] have no nearest point.
        Assert.Equal(-1, Cv2.GetNearestPoint(curve, 1.5f));
        Assert.Equal(-1f, Cv2.GetRecall(curve, -0.5f));
    }
}
