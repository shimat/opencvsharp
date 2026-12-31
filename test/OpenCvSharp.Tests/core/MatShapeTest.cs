using Xunit;

namespace OpenCvSharp.Tests.Core;

// Tests for the OpenCV 5 MatShape value type and its Mat integration.
public class MatShapeTest : TestBase
{
    private static readonly int[] Dims234 = { 2, 3, 4 };
    private static readonly int[] Dims23 = { 2, 3 };
    private static readonly int[] Dims1_8_16_16 = { 1, 8, 16, 16 };

    [Fact]
    public void NdShapeBasics()
    {
        var shape = new MatShape(2, 3, 4);
        Assert.Equal(3, shape.Dims);
        Assert.False(shape.IsEmpty);
        Assert.False(shape.IsScalar);
        Assert.Equal(24, shape.Total);
        Assert.Equal(2, shape[0]);
        Assert.Equal(3, shape[1]);
        Assert.Equal(4, shape[2]);
        Assert.Equal(Dims234, shape.ToArray());
    }

    [Fact]
    public void ScalarShape()
    {
        var shape = MatShape.Scalar();
        Assert.Equal(0, shape.Dims);
        Assert.True(shape.IsScalar);
        Assert.False(shape.IsEmpty);
        Assert.Equal(1, shape.Total);
    }

    [Fact]
    public void EmptyShape()
    {
        var shape = MatShape.Empty;
        Assert.Equal(0, shape.Dims);
        Assert.True(shape.IsEmpty);
        Assert.False(shape.IsScalar);
        Assert.Equal(0, shape.Total);
        Assert.Equal(default(MatShape), shape);
    }

    [Fact]
    public void ImplicitFromIntArray()
    {
        MatShape shape = new[] { 5, 6 };
        Assert.Equal(2, shape.Dims);
        Assert.Equal(5, shape[0]);
        Assert.Equal(6, shape[1]);

        MatShape empty = (int[]?)null;
        Assert.True(empty.IsEmpty);
    }

    [Fact]
    public void Equality()
    {
        Assert.Equal(new MatShape(2, 3), new MatShape(2, 3));
        Assert.NotEqual(new MatShape(2, 3), new MatShape(3, 2));
        Assert.NotEqual(new MatShape(Dims23, DataLayout.NCHW), new MatShape(Dims23, DataLayout.NHWC));
    }

    [Fact]
    public void LayoutAndChannels()
    {
        var shape = new MatShape(Dims1_8_16_16, DataLayout.NCHW, 8);
        Assert.Equal(DataLayout.NCHW, shape.Layout);
        Assert.Equal(8, shape.Channels);
    }

    [Fact]
    public void MatShapeGetter()
    {
        using var mat = new Mat(3, 4, MatType.CV_8UC1);
        var shape = mat.Shape();
        Assert.Equal(2, shape.Dims);
        Assert.Equal(3, shape[0]);
        Assert.Equal(4, shape[1]);
    }

    [Fact]
    public void ConstructFromShapeRoundTrip()
    {
        using var mat = new Mat(new MatShape(2, 3, 4), MatType.CV_32FC1);
        Assert.Equal(3, mat.Dims);

        var shape = mat.Shape();
        Assert.Equal(Dims234, shape.ToArray());
    }

    [Fact]
    public void ConstructFromShapeWithScalar()
    {
        using var mat = new Mat(new MatShape(2, 2), MatType.CV_8UC1, Scalar.All(7));
        Assert.Equal(7, mat.At<byte>(0, 0));
        Assert.Equal(7, mat.At<byte>(1, 1));
    }

    // The int[] tests below also guard overload resolution: without the int[] constructors these calls
    // do not compile (CS0121, IEnumerable<int> vs. MatShape).
    [Fact]
    public void ConstructFromInt32Array()
    {
        int[] sizes = Dims234;
        using var mat = new Mat(sizes, MatType.CV_32FC1);
        Assert.Equal(Dims234, mat.Shape().ToArray());
        Assert.Equal(MatType.CV_32FC1, mat.Type());
    }

    [Fact]
    public void ConstructFromInt32ArrayWithScalar()
    {
        int[] sizes = Dims23;
        using var mat = new Mat(sizes, MatType.CV_8UC1, Scalar.All(7));
        Assert.Equal(Dims23, mat.Shape().ToArray());
        Assert.Equal(7, mat.At<byte>(1, 2));
    }

    [Fact]
    public void ConstructFromOneDimensionalInt32Array()
    {
        int[] sizes = { 5 };
        using var mat = new Mat(sizes, MatType.CV_8UC1, Scalar.All(7));
        Assert.Equal(1, mat.Dims);
        Assert.Equal(sizes, mat.Shape().ToArray());
        Assert.Equal(7, mat.At<byte>(4));
    }

    [Fact]
    public void ConstructFromEmptyInt32ArrayCreatesScalarShape()
    {
        int[] sizes = Array.Empty<int>();
        using var mat = new Mat(sizes, MatType.CV_8UC1, Scalar.All(7));
        Assert.True(mat.Shape().IsScalar);
        Assert.Equal(1, mat.Total());
        Assert.Equal(7, mat.AtLinear<byte>(0));
    }

    [Fact]
    public void ConstructFromNullInt32ArrayThrows()
    {
        int[] sizes = null!;
        Assert.Throws<ArgumentNullException>(nameof(sizes), () => new Mat(sizes, MatType.CV_8UC1));
        Assert.Throws<ArgumentNullException>(nameof(sizes), () => new Mat(sizes, MatType.CV_8UC1, Scalar.All(7)));
    }

    [Fact]
    public void ConstructFromCollectionExpressionAndList()
    {
        using var fromExpression = new Mat([2, 3], MatType.CV_8UC1, Scalar.All(7));
        using var fromList = new Mat(new List<int> { 2, 3 }, MatType.CV_8UC1, Scalar.All(7));
        using var fromRowsCols = new Mat(2, 3, MatType.CV_8UC1, Scalar.All(7));
        Assert.Equal(Dims23, fromExpression.Shape().ToArray());
        Assert.Equal(Dims23, fromList.Shape().ToArray());
        Assert.Equal(Dims23, fromRowsCols.Shape().ToArray());
    }

    [Fact]
    public void TypedReshapeKeepsPixelsAndSharesStorage()
    {
        using var src = new Mat<Vec3b>(2, 3);
        using Mat<Vec3b> rows = src.ReshapeRows(3);
        using Mat<Vec3b> tensor = src.Reshape(new MatShape(1, 2, 3));
        using var components = src.ReshapeChannels(1);
        Assert.Equal(new Size(2, 3), rows.Size());
        Assert.Equal(3, tensor.Dims);
        Assert.Equal(src.Data, tensor.Data);
        Assert.IsType<Mat>(components);
        Assert.Equal(new Size(9, 2), components.Size());
        rows[0, 0] = new Vec3b(1, 2, 3);
        Assert.Equal((byte)3, components.At<byte>(0, 2));
        using var flat = tensor.ReshapeChannels(1, rows: 1);
        Assert.Equal(new Size(18, 1), flat.Size());
    }

    [Fact]
    public void ReshapeChecksAllAxesAndNeverInfersRows()
    {
        using var src = new Mat<byte>(2, 3);
        Assert.Throws<ArgumentException>(() => src.Reshape(new MatShape(3, 99)));
        Assert.Throws<ArgumentException>(() => src.Reshape(new MatShape(0, -1)));
        Assert.Throws<ArgumentException>(() => src.Reshape(MatShape.Empty));
        Assert.Throws<ArgumentOutOfRangeException>(() => src.Reshape(new MatShape(new int[11])));
        Assert.Throws<OverflowException>(() => src.Reshape(new MatShape(int.MaxValue, int.MaxValue, 3)));
        using var empty = new Mat<byte>();
        Assert.Throws<InvalidOperationException>(() => empty.ReshapeRows(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => src.ReshapeRows(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => src.ReshapeChannels(129));
        Assert.Throws<ArgumentException>(() => src.ReshapeChannels(2));
        using var pairs = src.ReshapeChannels(2, rows: 1);
        Assert.Equal(new Size(3, 1), pairs.Size());
        using var roi = src.ColRange(0, 2);
        Assert.Throws<InvalidOperationException>(() => roi.ReshapeRows(1));
        using var grouped = roi.ReshapeChannels(2);
        Assert.Equal(roi.Step(), grouped.Step());
    }

    [Fact]
    public void ReshapeSupportsScalarAndVectorTargets()
    {
        using var src = new Mat<int>(1, 1, Scalar.All(42));
        using var scalar = src.Reshape(MatShape.Scalar());
        Assert.Equal(0, scalar.Dims);
        using var same = scalar.Reshape(MatShape.Scalar());
        Assert.Equal(0, same.Dims);
        using var vector = scalar.Reshape(new MatShape(1));
        Assert.Equal(1, vector.Dims);
        Assert.Equal(42, Assert.Single(vector.ToArray()));
    }

    [Fact]
    public void StridedTensorRegroupsChannelsWithoutMovingRows()
    {
        using var src = new Mat(new MatShape(2, 3, 4), MatType.CV_8UC1, Scalar.All(0));
        using var roi = src.SubMat(new[] { Range.All, new Range(0, 2), Range.All });
        Assert.False(roi.IsContinuous());
        using var pairs = roi.ReshapeChannels(2);
        Assert.Equal(new[] { 2, 2, 2 }, pairs.Shape().ToArray());
        Assert.Equal(roi.Step(0), pairs.Step(0));
        Assert.Equal(roi.Step(1), pairs.Step(1));
        Assert.Equal(roi.Data, pairs.Data);
        pairs.Set(1, 1, 1, new Vec2b(7, 9));
        Assert.Equal((byte)9, src.At<byte>(1, 1, 3));
        using var restored = pairs.ReshapeChannels(1);
        Assert.Equal(roi.Shape(), restored.Shape());
        Assert.Throws<InvalidOperationException>(() => roi.ReshapeChannels(2, rows: 2));
        Assert.Throws<ArgumentException>(() => roi.ReshapeChannels(3));
    }

    [Fact]
    public void StridedUMatRegroupsChannelsWithoutMovingRows()
    {
        using var src = new UMat(new[] { 2, 3, 4 }, MatType.CV_8UC1, Scalar.All(7));
        using var roi = src.SubMat(new[] { Range.All, new Range(0, 2), Range.All });
        Assert.False(roi.IsContinuous());
        using var pairs = roi.ReshapeChannels(2);
        Assert.Equal(3, pairs.Dims);
        Assert.Equal(2, pairs.Size(2));
        Assert.Equal(2, pairs.Channels());
        Assert.Equal(roi.Step(0), pairs.Step(0));
        Assert.Equal(roi.Step(1), pairs.Step(1));
        using var restored = pairs.ReshapeChannels(1);
        Assert.Equal(4, restored.Size(2));
        Assert.Throws<InvalidOperationException>(() => roi.ReshapeRows(2));
    }

    [Fact]
    public void UMatReshapeUsesTheSameRules()
    {
        using var src = new UMat(2, 3, MatType.CV_8UC3);
        using var rows = src.ReshapeRows(3);
        using var components = src.ReshapeChannels(1);
        using var tensor = src.Reshape(new MatShape(1, 2, 3));
        Assert.Equal(new Size(2, 3), rows.Size());
        Assert.Equal(new Size(9, 2), components.Size());
        Assert.Equal(3, tensor.Dims);
        Assert.Throws<ArgumentException>(() => src.Reshape(new MatShape(2, 4)));
    }

    [Fact]
    public void ReshapeWithMatShape()
    {
        using var mat = new Mat(new MatShape(4, 6), MatType.CV_8UC1);
        using var reshaped = mat.Reshape(new MatShape(2, 3, 4));
        Assert.Equal(3, reshaped.Dims);
        Assert.Equal(Dims234, reshaped.Shape().ToArray());
    }

    [Fact]
    public void ZerosAndOnesWithMatShape()
    {
        using var zeros = Mat.Zeros(new MatShape(2, 3), MatType.CV_8UC1).ToMat();
        Assert.Equal(0, zeros.At<byte>(0, 0));
        Assert.Equal(Dims23, zeros.Shape().ToArray());

        using var ones = Mat.Ones(new MatShape(2, 3), MatType.CV_8UC1).ToMat();
        Assert.Equal(1, ones.At<byte>(0, 0));
    }
}
