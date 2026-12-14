using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatAtTest
{
    [Fact]
    public void TwoCoordinatesCheckTypeAndBoundsBeforeWriting()
    {
        using var image = new Mat(2, 5, MatType.CV_8UC1, Scalar.All(7));
        using var roi = image.ColRange(1, 4);
        Assert.Throws<OpenCvSharpException>(() => roi.At<sbyte>(0, 0) = -1);
        Assert.Throws<OpenCvSharpException>(() => roi.At<Vec3b>(0, 0) = default);
        Assert.Throws<ArgumentOutOfRangeException>(() => roi.At<byte>(1, -1) = 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => roi.At<byte>(0, 3) = 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => roi.At<byte>(int.MinValue, 1) = 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => roi.At<byte>(1, int.MaxValue) = 0);
        Assert.All(image.ToRawBytes(), value => Assert.Equal(7, value));

        roi.At<byte>(1, 2) = 42;
        Assert.Equal(42, image.At<byte>([1, 3]));
        roi.Dispose();
        Assert.Throws<ObjectDisposedException>(() => roi.At<byte>(0, 0));
    }

    [Fact]
    public void SingleIndexAcceptsOnlyVectorsAndColumns()
    {
        byte[] data = [1, 2, 3, 4, 5, 6];
        using var vector = Mat<byte>.WrapPixelData([6], data);
        using var image = Mat<byte>.WrapPixelData(2, 3, data);
        using var column = image.Col(1);
        using var wide = image.RowRange(0, 1);
        Assert.Equal(6, vector.At<byte>(5));
        Assert.Equal(5, column.At<byte>(1));
        Assert.Equal(5, column.At<byte>([1]));
        Assert.Throws<ArgumentException>(() => image.At<byte>(1));
        Assert.Throws<ArgumentException>(() => wide.At<byte>(0));
        Assert.Equal(3, wide.AtLinear<byte>(2));
        Assert.Equal(3, wide.At<byte>(0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => vector.At<byte>(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => column.At<byte>(-1));
    }

    [Fact]
    public void LinearIndexSkipsRoiPaddingAndPreservesPixelLayout()
    {
        using var image = new Mat<Point>(2, 4, Scalar.All(0));
        using var roi = image.ColRange(1, 3);
        roi.AtLinear<Vec2i>(2) = new Vec2i(3, 4);
        Assert.Equal(new Size(3, 4), roi.At<Size>(1, 0));
        Assert.Equal(new Point(3, 4), image[1, 1]);
        Assert.Equal(default, image[0, 3]);
        Assert.Throws<OpenCvSharpException>(() => roi.At<int>(0, 0));
        Assert.Throws<OpenCvSharpException>(() => roi.AtLinear<Vec2f>(0));
        Assert.Throws<NotSupportedException>(() => roi.At<decimal>(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => roi.AtLinear<Point>(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => roi.AtLinear<Point>(4));
        Assert.Throws<ArgumentOutOfRangeException>(() => roi.AtLinear<Point>(long.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => roi.At<Point>(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => roi.At<Point>(0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => roi[2, 0]);
    }

    [Fact]
    public void CoordinatesAndLinearIndicesAgreeAcrossPaddedPlanes()
    {
        var data = new byte[12];
        using var tensor = Mat<byte>.WrapPixelData([2, 2, 2], data, steps: [6, 3]);
        tensor.AtLinear<byte>(6) = 42;
        Assert.Equal(42, data[9]);
        Assert.Equal(42, tensor.At<byte>(1, 1, 0));
        Assert.Equal(42, tensor.At<byte>([1, 1, 0]));
        Assert.Throws<ArgumentException>(() => tensor.At<byte>(0, 0));
        Assert.Throws<ArgumentException>(() => tensor.At<byte>([0, 0]));
        Assert.Throws<ArgumentException>(() => tensor.At<byte>([0, 0, 0, 0]));
        Assert.Throws<ArgumentException>(() => tensor.Ptr([0, 0]));
        Assert.Throws<ArgumentNullException>(() => tensor.At<byte>(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => tensor.At<byte>(1, 2, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => tensor.At<byte>([0, 0, -1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => tensor.AtLinear<byte>(8));
    }

    [Fact]
    public void ScalarHasOnePixelButEmptyMatricesHaveNone()
    {
        using var scalar = Mat<byte>.WrapPixelData([], new byte[] { 7 });
        Assert.Equal(7, scalar.At<byte>());
        scalar.AtLinear<byte>(0) = 9;
        Assert.Equal(9, scalar.At<byte>([]));
        Assert.Throws<ArgumentOutOfRangeException>(() => scalar.AtLinear<byte>(1));
        Assert.Throws<ArgumentException>(() => scalar.At<byte>(0));
        using var empty = new Mat();
        Assert.Throws<InvalidOperationException>(() => empty.AtLinear<byte>(0));
        using var zero = new Mat<byte>(2, 0);
        Assert.Throws<InvalidOperationException>(() => zero.At<byte>(0, 0));
        scalar.Dispose();
        Assert.Throws<ObjectDisposedException>(() => scalar.AtLinear<byte>(0));
    }
}
