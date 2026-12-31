using System.Runtime.InteropServices;
using OpenCvSharp.Detail;
using OpenCvSharp.XFeatures2D;
using Xunit;

namespace OpenCvSharp.Tests.Stitching;

public class Cv2DetailTest: TestBase
{
    // Platform check for conditional test execution
    public static bool IsWindowsOrLinux => RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || RuntimeInformation.IsOSPlatform(OSPlatform.Linux);

    //[Fact] // TODO mac test fails
    [Fact(Skip = "Only runs on Windows or Linux", SkipUnless = nameof(IsWindowsOrLinux))]
    public void ComputeImageFeaturesTest()
    {
        using var featuresFinder = AKAZE.Create();
        using var image = LoadImage("abbey_road.jpg", ImreadModes.Grayscale);

        using var features = Cv2.Detail.ComputeImageFeatures(featuresFinder, image);
        Assert.NotNull(features);
        //Assert.NotEqual(0, features.ImgIdx);
        Assert.Equal(image.Size(), features.ImgSize);
        Assert.NotEmpty(features.Keypoints);
        Assert.NotNull(features.Descriptors);
        Assert.False(features.Descriptors.Empty());
    }

    [Fact]
    public void BestOf2NearestMatcherTest()
    {
        using var featuresFinder = AKAZE.Create();
        using var image1 = LoadImage("tsukuba_left.png", ImreadModes.Grayscale);
        using var image2 = LoadImage("tsukuba_right.png", ImreadModes.Grayscale);

        using var features1 = Cv2.Detail.ComputeImageFeatures(featuresFinder, image1);
        using var features2 = Cv2.Detail.ComputeImageFeatures(featuresFinder, image2);

        using var matcher = new BestOf2NearestMatcher();
        using var matchesInfo = matcher.Apply(features1, features2);
        Assert.NotEmpty(matchesInfo.Matches);
        Assert.NotEmpty(matchesInfo.InliersMask);
        Assert.False(matchesInfo.H.Empty());
        Assert.True(matchesInfo.Confidence > 0);
    }

    [Fact]
    public void AffineBestOf2NearestMatcherTest()
    {
        using var featuresFinder = AKAZE.Create();
        using var image1 = LoadImage("tsukuba_left.png", ImreadModes.Grayscale);
        using var image2 = LoadImage("tsukuba_right.png", ImreadModes.Grayscale);

        using var features1 = Cv2.Detail.ComputeImageFeatures(featuresFinder, image1);
        using var features2 = Cv2.Detail.ComputeImageFeatures(featuresFinder, image2);

        using var matcher = new AffineBestOf2NearestMatcher();
        using var matchesInfo = matcher.Apply(features1, features2);
        Assert.NotEmpty(matchesInfo.Matches);
        Assert.NotEmpty(matchesInfo.InliersMask);
        Assert.False(matchesInfo.H.Empty());
        Assert.True(matchesInfo.Confidence > 0);
    }

    [Fact]
    public void CalibrateRotatingCameraRecoversIntrinsics()
    {
        // The principal point is the origin, as in the stitching pipeline, so K is diagonal.
        const double fx = 800, fy = 750;
        var rotations = new[] { (Axis: 0, Angle: 0.2), (Axis: 1, Angle: 0.3), (Axis: 2, Angle: 0.25) };
        var focal = new[] { fx, fy, 1.0 };
        var homographies = rotations.Select(rotation =>
        {
            var r = new double[3, 3];
            var (a, b) = ((rotation.Axis + 1) % 3, (rotation.Axis + 2) % 3);
            r[rotation.Axis, rotation.Axis] = 1;
            r[a, a] = r[b, b] = Math.Cos(rotation.Angle);
            r[a, b] = -Math.Sin(rotation.Angle);
            r[b, a] = Math.Sin(rotation.Angle);

            // H = K * R * K^-1
            var h = new double[3, 3];
            for (var i = 0; i < 3; i++)
            {
                for (var j = 0; j < 3; j++)
                    h[i, j] = focal[i] * r[i, j] / focal[j];
            }
            return Mat.FromArray(h);
        }).ToArray();
        try
        {
            using var cameraMatrix = new Mat();

            Assert.True(Cv2.Detail.CalibrateRotatingCamera(homographies, cameraMatrix));

            Assert.Equal(new Size(3, 3), cameraMatrix.Size());
            for (var i = 0; i < 3; i++)
            {
                for (var j = 0; j < 3; j++)
                    Assert.Equal(i == j ? focal[i] : 0, cameraMatrix.At<double>(i, j), 1e-6);
            }
        }
        finally
        {
            foreach (var homography in homographies)
                homography.Dispose();
        }
    }
}
