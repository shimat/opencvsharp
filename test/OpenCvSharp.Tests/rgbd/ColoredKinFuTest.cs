using OpenCvSharp.Rgbd;
using Xunit;

namespace OpenCvSharp.Tests.Rgbd;

public class ColoredKinFuTest
{
    private readonly ITestOutputHelper testOutputHelper;

    public ColoredKinFuTest(ITestOutputHelper testOutputHelper)
    {
        this.testOutputHelper = testOutputHelper;
    }

    [Fact]
    public void ParamsFactoriesRoundTripFields()
    {
        var defaultParams = ColoredKinFuParams.DefaultParams();
        Assert.False(defaultParams.Intr.Empty());

        var coarse = ColoredKinFuParams.CoarseParams();
        Assert.NotEmpty(coarse.IcpIterations);

        var hash = ColoredKinFuParams.HashTsdfParams(true);
        Assert.False(hash.VolumePose.Empty());

        var colored = ColoredKinFuParams.ColoredTsdfParams(false);
        Assert.Equal(VolumeType.ColorTSDF, colored.VolumeKind);

        defaultParams.RgbFrameSize = new Size(32, 24);
        Assert.Equal(new Size(32, 24), defaultParams.RgbFrameSize);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(128)]
    public void GetCloudReturnsColorsForReconstructedPoints(int intensity)
    {
        var parameters = ColoredKinFuParams.ColoredTsdfParams(isCoarse: true);
        parameters.RgbFrameSize = parameters.FrameSize;
        using var intr = parameters.Intr;
        using var rgbIntr = parameters.RgbIntr;
        using var volumePose = parameters.VolumePose;
        using var kinFu = ColoredKinFu.Create(parameters);

        // A uniformly colored plane two meters in front of the camera.
        using var depth = new Mat(parameters.FrameSize, MatType.CV_16UC1, Scalar.All(2 * parameters.DepthFactor));
        using var rgb = new Mat(parameters.RgbFrameSize, MatType.CV_8UC3, Scalar.All(intensity));
        Assert.True(kinFu.Update(depth, rgb));

        using var points = new Mat();
        using var normals = new Mat();
        using var colors = new Mat();
        kinFu.GetCloud(points, normals, colors);

        Assert.False(points.Empty());
        Assert.Equal(points.Size(), normals.Size());
        Assert.Equal(points.Size(), colors.Size());
        Assert.Equal(MatType.CV_32FC4, points.Type());
        Assert.Equal(MatType.CV_32FC4, normals.Type());
        Assert.Equal(MatType.CV_32FC4, colors.Type());
        Assert.InRange(Cv2.Mean(points).Val2, 1.95, 2.05);
        // Use the peak because the volume interpolates colors at the surface.
        Assert.InRange(Cv2.Norm(colors, NormTypes.INF), intensity - 1d, intensity + 1d);

        using var legacyPoints = new Mat();
        using var legacyNormals = new Mat();
        kinFu.GetCloud(legacyPoints, legacyNormals);
        Assert.Equal(points.Size(), legacyPoints.Size());
        Assert.Equal(normals.Size(), legacyNormals.Size());
    }

    [Fact]
    public void CreateAndUpdateWireUpCorrectly()
    {
        var parameters = ColoredKinFuParams.CoarseParams();
        parameters.FrameSize = new Size(64, 48);
        parameters.RgbFrameSize = new Size(64, 48);

        using var coloredKinFu = ColoredKinFu.Create(parameters);
        var readBack = coloredKinFu.GetParams();
        Assert.Equal(parameters.FrameSize, readBack.FrameSize);

        using var depth = new Mat(48, 64, MatType.CV_32FC1, Scalar.All(2.0));
        using var rgb = new Mat(48, 64, MatType.CV_8UC3, Scalar.All(100));

        void Tolerant(string name, Action action)
        {
            try { action(); }
            catch (Exception ex) when (ex is OpenCvSharpException or OpenCVException)
            {
                testOutputHelper.WriteLine($"{name} threw (wiring resolved): {ex.Message}");
            }
        }

        Tolerant("Update", () => coloredKinFu.Update(depth, rgb));
        Tolerant("GetPose", () => coloredKinFu.GetPose().Dispose());
        Tolerant("Reset", coloredKinFu.Reset);
    }
}
