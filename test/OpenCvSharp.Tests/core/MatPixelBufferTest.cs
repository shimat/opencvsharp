using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatPixelBufferTest
{
    [Fact]
    public void RejectsUndersizedBuffers()
    {
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData(2, 2, MatType.CV_8UC3, new byte[4]));
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData(2, 2, MatType.CV_8UC1, new byte[5], 4));
        Assert.Throws<ArgumentException>(() => Mat<byte>.FromPixelData(1, 1, Array.Empty<byte>()));
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([2, 2, 2], MatType.CV_16UC1, new ushort[7]));
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([2, 2, 2], MatType.CV_8UC1, new byte[13], [8, 4]));
        Assert.Throws<OverflowException>(() => Mat.FromPixelData(3, 1, MatType.CV_8UC1, new byte[1], long.MaxValue));
    }

    [Fact]
    public void ScalarSharesOneCompleteElement()
    {
        var data = new byte[] { 7 };
        using var scalar = Mat.FromPixelData([], MatType.CV_8UC1, data);
        Assert.True(scalar.Shape().IsScalar);
        Assert.Equal(1, scalar.Total());
        data[0] = 42;
        Assert.Equal(42, System.Runtime.InteropServices.Marshal.ReadByte(scalar.Data));
        using var borrowed = Mat.FromPixelData([], MatType.CV_8UC1, scalar.Data, []);
        Assert.Equal(scalar.Data, borrowed.Data);
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([], MatType.CV_8UC3, new byte[2]));
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([], MatType.CV_8UC1, data, [1]));
    }

    [Fact]
    public void ZeroExtentAvoidsOverflowRegardlessOfAxis()
    {
        const int n = 1 << 21;
        var data = new byte[1];
        using var outer = Mat.FromPixelData([0, n, n, n], MatType.CV_8UC1, data);
        using var inner = Mat.FromPixelData([n, n, n, 0], MatType.CV_8UC1, data);
        Assert.Equal(0, outer.Total());
        Assert.Equal(0, inner.Total());
        Assert.Throws<OverflowException>(() => Mat.FromPixelData([n, n, n], MatType.CV_8UC1, data));
    }

    [Fact]
    public void ZeroExtentStillValidatesSizesAndSteps()
    {
        var data = new byte[1];
        Assert.Throws<ArgumentOutOfRangeException>(() => Mat.FromPixelData([0, -1], MatType.CV_8UC1, data));
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([0, 2], MatType.CV_8UC1, data, [1]));
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([0, 2], MatType.CV_16UC1, data, [5]));
    }

    [Fact]
    public void AcceptsExactBufferAndPaddingBetweenRows()
    {
        using var single = Mat.FromPixelData(1, 1, MatType.CV_8UC3, new Vec3b[1]);
        using var matrix = Mat.FromPixelData(2, 2, MatType.CV_16UC1, new ushort[2, 2]);
        using var padded = Mat.FromPixelData(2, 2, MatType.CV_8UC1, new byte[6], 4);
        using var tensor = Mat.FromPixelData([2, 2, 2], MatType.CV_8UC1, new byte[14], [8, 4]);
        Assert.Equal(3, single.ElemSize());
        Assert.Equal(4, matrix.Total());
        Assert.Equal(4, padded.Step());
        Assert.Equal(8, tensor.Step());
    }

    [Fact]
    public void ValidatesStepsForArraysAndPointers()
    {
        var data = new byte[16];
        using var owner = Mat.FromPixelData(4, 4, MatType.CV_8UC1, data);
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([2, 2, 2], MatType.CV_8UC1, data, [4]));
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([2, 2], MatType.CV_8UC1, data, [1]));
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([2, 2], MatType.CV_16UC1, data, [5]));
        Assert.Throws<ArgumentException>(() => Mat.FromPixelData([2, 2], MatType.CV_8UC1, owner.Data, [4, 1]));
        Assert.Throws<ArgumentException>(() => Mat<byte>.FromPixelData([2, 2, 2], owner.Data, [4]));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void RequiresExactlyOneRangePerDimension(int count)
    {
        var ranges = Enumerable.Repeat(new Range(0, 1), count).ToArray();
        using var m = new Mat(2, 2, MatType.CV_8UC1);
        using var u = new UMat(2, 2, MatType.CV_8UC1);
        Assert.Throws<ArgumentException>(() => new Mat(m, ranges));
        Assert.Throws<ArgumentException>(() => m.SubMat(ranges));
        Assert.Throws<ArgumentException>(() => new UMat(u, ranges));
        Assert.Throws<ArgumentException>(() => u.SubMat(ranges));
    }
}
