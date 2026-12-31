using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatRangeExtensionsTest
{
    [Fact]
    public void MatRangeLiteralsShareTheSamePaddedSliceAsOpenCvRanges()
    {
        var pixels = new byte[16];
        using var source = Mat.WrapPixelData([2, 2, 3], MatType.CV_8UC1, pixels, steps: [8, 4]);
        using var slice = source.SubMat([1..2, 0..2, 1..3]);
        using var legacy = source.SubMat([new(1, 2), new(0, 2), new(1, 3)]);

        Assert.Equal(legacy.Data, slice.Data);
        Assert.Equal(legacy.Shape(), slice.Shape());
        Assert.Equal(4, slice.Step(1));
        slice.Set(0, 1, 1, (byte)42);
        Assert.Equal(42, pixels[14]);
    }

    [Fact]
    public void TypedSliceResolvesOpenAndFromEndRangesPerDimension()
    {
        using var source = new Mat<byte>([2, 3, 4], Scalar.All(0));
        using Mat<byte> slice = source.SubMat([(..), ^2.., 1..^1]);

        Assert.Equal([2, 2, 2], slice.Shape().ToArray());
        slice.Set(1, 1, 1, (byte)42);
        Assert.Equal(42, source.At<byte>(1, 2, 2));
    }

    [Fact]
    public void UMatRangeLiteralsShareTheSelectedPixels()
    {
        using var source = new UMat([2, 3, 4], MatType.CV_8UC1, Scalar.All(0));
        using var slice = source.SubMat([1..2, (..2), ^2..]);

        Assert.Equal(4, slice.Total());
        using (var mappedSlice = slice.GetMat(AccessFlag.RW))
            mappedSlice.Set(0, 1, 1, (byte)42);
        using var mappedSource = source.GetMat(AccessFlag.READ);
        Assert.Equal(42, mappedSource.At<byte>(1, 1, 3));
        Assert.Equal(0, mappedSource.At<byte>(0, 1, 3));
    }

    [Fact]
    public void FullRangeCanSelectAnEmptyAxis()
    {
        using var source = new Mat<byte>([0, 2, 3]);
        using var slice = source.SubMat([(..), 0..2, 0..3]);

        Assert.Equal(3, slice.Dims);
        Assert.Equal(0, slice.Size(0));
        Assert.Equal(2, slice.Size(1));
        Assert.Equal(3, slice.Size(2));
        Assert.Equal(0, slice.Total());
    }

    [Fact]
    public void RequiresOneInBoundsRangePerDimension()
    {
        using var source = new Mat([2, 3, 4], MatType.CV_8UC1);

        Assert.Throws<ArgumentException>(() => source.SubMat([0..2, 0..3]));
        Assert.Throws<ArgumentException>(() => source.SubMat(ReadOnlySpan<System.Range>.Empty));
        Assert.Throws<ArgumentException>(() => source.SubMat([]));
        Assert.Throws<ArgumentOutOfRangeException>(() => source.SubMat([0..2, 0..3, ^5..]));
        Assert.Throws<ArgumentOutOfRangeException>(() => source.SubMat([0..2, 2..1, 0..4]));
        Assert.Throws<ArgumentOutOfRangeException>(() => source.SubMat([0..2, 1..1, 0..4]));
        Assert.Throws<ArgumentOutOfRangeException>(() => source.SubMat([0..2, 0..0, 0..4]));
    }
}
