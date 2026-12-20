using Xunit;

namespace OpenCvSharp.Tests.Core;

public class DirectMatOutputTest
{
    [Fact]
    public void MergeChecksChannelsThroughBaseReference()
    {
        using var src = new Mat(2, 3, MatType.CV_32SC1, Scalar.All(4));
        using Mat wrong = new Mat<int>(1, 1, Scalar.All(42));
        var data = wrong.Data;
        Assert.Throws<OpenCVException>(() => Cv2.Merge(new Mat[] { src, src }, wrong));
        Assert.Equal(data, wrong.Data);
        Assert.Equal(MatType.CV_32SC1, wrong.Type());

        using Mat pair = new Mat<Point>();
        Cv2.Merge(new Mat[] { src, src }, pair);
        Assert.Equal(new Point(4, 4), pair.At<Point>(0, 0));
    }

    [Fact]
    public void MinPreservesInPlaceStorage()
    {
        using Mat src = new Mat<float>(2, 3, Scalar.All(4));
        var data = src.Data;
        Cv2.Min(src, 3d, src);
        Assert.Equal(data, src.Data);
        Assert.Equal(3f, src.At<float>(0, 0));
    }

    [Fact]
    public void InvalidMeanDoesNotPublishCovariance()
    {
        using var x = new Mat(1, 2, MatType.CV_32FC1, Scalar.All(2));
        using var y = new Mat(1, 2, MatType.CV_32FC1, Scalar.All(3));
        using Mat covariance = new Mat<double>();
        using Mat mean = new Mat<byte>();
        Assert.Throws<OpenCVException>(() =>
            Cv2.CalcCovarMatrix(new Mat[] { x, y }, covariance, mean, CovarFlags.Normal));
        Assert.True(covariance.Empty());
        Assert.True(mean.Empty());
        using var plain = new Mat();
        Cv2.CalcCovarMatrix(new Mat[] { x, y }, covariance, plain, CovarFlags.Normal);
        Assert.False(covariance.Empty());
    }

    [Fact]
    public void ComputeValidatesAllDescriptorHeadersBeforePublishing()
    {
        using var sift = SIFT.Create();
        using var gray = new Mat(128, 128, MatType.CV_8UC1, Scalar.All(1));
        using Mat first = new Mat<float>();
        using Mat wrong = new Mat<short>();
        var point = new KeyPoint(64, 64, 16);
        KeyPoint[][] points = [[point], [point]];
        Assert.Throws<OpenCVException>(() => sift.Compute([gray, gray], ref points, [first, wrong]));
        Assert.True(first.Empty());
        Assert.True(wrong.Empty());
        using var plain = new Mat();
        sift.Compute([gray, gray], ref points, [first, plain]);
        Assert.False(first.Empty());
        Assert.Equal(MatType.CV_32FC1, plain.Type());
    }
}
