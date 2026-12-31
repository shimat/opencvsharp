using System.Diagnostics;
using Xunit;

namespace OpenCvSharp.Tests.Calib3D;

public class StereoBMTest : TestBase
{
    [Fact]
    public void SimpleCompute()
    {
        var left = LoadImage("tsukuba_left.png", ImreadModes.Grayscale);
        var right = LoadImage("tsukuba_right.png", ImreadModes.Grayscale);

        using var sbm = StereoBM.Create();
        var disparity = new Mat();
        sbm.Compute(left, right, disparity);

        if (Debugger.IsAttached)
        {
            Cv2.MinMaxLoc(disparity, out double min, out double max);

            var disparityU8 = new Mat();
            disparity.ConvertTo(disparityU8, MatType.CV_8UC1, 255 / (max - min), -255 * min / (max - min));
            Window.ShowImages(disparityU8);
        }
    }

    [Fact]
    public void GetValidDisparityROI()
    {
        // With minDisparity 0, 16 disparities and a 9x9 window: the maximum disparity is 15 and the half window is 4.
        var actual = Cv2.GetValidDisparityROI(new Rect(10, 20, 200, 100), new Rect(15, 25, 180, 90), 0, 16, 9);

        Assert.Equal(new Rect(34, 29, 157, 82), actual);
    }

    [Fact]
    public void GetValidDisparityROIWithoutOverlapIsEmpty()
    {
        var actual = Cv2.GetValidDisparityROI(new Rect(0, 0, 20, 20), new Rect(100, 100, 20, 20), 0, 16, 9);

        Assert.Equal(new Rect(), actual);
    }
}
