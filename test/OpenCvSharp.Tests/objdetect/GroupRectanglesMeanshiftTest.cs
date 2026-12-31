using Xunit;

namespace OpenCvSharp.Tests.ObjDetect;

public class GroupRectanglesMeanshiftTest : TestBase
{
    [Fact]
    public void GroupsRectanglesAndUpdatesWeights()
    {
        var rects = new List<Rect> { new(10, 10, 64, 128), new(10, 10, 64, 128), new(300, 300, 64, 128) };
        var weights = new[] { 1.0, 2.0, 4.0 };

        Cv2.GroupRectanglesMeanshift(rects, ref weights, new[] { 1.0, 1.0, 1.0 });

        Assert.Equal(2, rects.Count);
        Assert.Equal(rects.Count, weights.Length);
        Assert.Contains(new Rect(10, 10, 64, 128), rects);
        Assert.Contains(new Rect(300, 300, 64, 128), rects);
        Assert.All(weights, w => Assert.True(w > 0));
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(3, 2)]
    [InlineData(2, 1)]
    [InlineData(2, 3)]
    [InlineData(0, 0)]
    public void RejectsMismatchedCounts(int weightCount, int scaleCount)
    {
        var rects = new List<Rect> { new(10, 10, 64, 128), new(300, 300, 64, 128) };
        var weights = Enumerable.Repeat(1.0, weightCount).ToArray();
        var scales = Enumerable.Repeat(1.0, scaleCount).ToArray();

        Assert.Throws<ArgumentException>(() => Cv2.GroupRectanglesMeanshift(rects, ref weights, scales));
        Assert.Equal(2, rects.Count);
    }
}
