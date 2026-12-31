using Xunit;

namespace OpenCvSharp.Tests.ObjDetect;

public class RectangleGroupingTest : TestBase
{
    // Three similar rectangles whose average is (11, 11, 20, 20), and one isolated rectangle.
    private static List<Rect> CreateRects() =>
    [
        new(10, 10, 20, 20),
        new(11, 11, 20, 20),
        new(12, 12, 20, 20),
        new(100, 100, 20, 20)
    ];

    private static readonly Rect Average = new(11, 11, 20, 20);

    [Fact]
    public void GroupRectangles()
    {
        var rects = CreateRects();

        Cv2.GroupRectangles(rects, 1);

        Assert.Equal(Average, Assert.Single(rects));
    }

    [Fact]
    public void GroupRectanglesWithWeights()
    {
        var rects = CreateRects();

        Cv2.GroupRectangles(rects, out var weights, 1);

        Assert.Equal(Average, Assert.Single(rects));
        Assert.Equal(3, Assert.Single(weights));
    }

    [Fact]
    public void GroupRectanglesWithZeroThresholdKeepsEveryRect()
    {
        var rects = CreateRects();

        Cv2.GroupRectangles(rects, out var weights, 0);

        Assert.Equal(CreateRects(), rects);
        Assert.Equal(new[] { 1, 1, 1, 1 }, weights);
    }

    [Fact]
    public void GroupRectanglesWithWeightsAndLevelWeights()
    {
        var rects = CreateRects();

        Cv2.GroupRectangles(rects, 1, 0.2, out var weights, out var levelWeights);

        Assert.Equal(Average, Assert.Single(rects));
        Assert.Equal(3, Assert.Single(weights));
        Assert.Single(levelWeights);
    }

    [Fact]
    public void GroupRectanglesWithRejectLevels()
    {
        var rects = CreateRects();

        Cv2.GroupRectangles(rects, out int[] rejectLevels, out var levelWeights, 1);

        Assert.Equal(Average, Assert.Single(rects));
        Assert.Equal(3, Assert.Single(rejectLevels));
        Assert.Single(levelWeights);
    }
}
