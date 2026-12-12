using OpenCvSharp.TensorExtensions;
using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatTensorTest
{
    [Theory]
    [InlineData(2, 3, 1)]
    [InlineData(1, 3, 3)]
    [InlineData(2, 1, 3)]
    [InlineData(1, 1, 1)]
    public void SingletonAxesHaveZeroStride(int rows, int cols, int channels)
    {
        using var mat = new Mat(rows, cols, MatType.CV_32FC(channels), Scalar.All(0));
        mat.WithTensorSpan<float>(tensor =>
        {
            Assert.Equal(new nint[] { rows, cols, channels }, tensor.Lengths.ToArray());
            for (var i = 0; i < tensor.Lengths.Length; i++)
                Assert.Equal(tensor.Lengths[i] == 1, tensor.Strides[i] == 0);

            tensor[stackalloc nint[] { rows - 1, cols - 1, channels - 1 }] = 42;
        });
        Assert.Equal(42f, mat.AsSpan<float>()[^1]);
    }

    [Fact]
    public void TensorWritesThroughStridedRoi()
    {
        using var parent = new Mat(3, 5, MatType.CV_8UC3, Scalar.All(0));
        using var roi = parent[1, 3, 1, 4];
        roi.WithTensorSpan<byte>(tensor =>
        {
            Assert.Equal(new nint[] { 2, 3, 3 }, tensor.Lengths.ToArray());
            Assert.Equal((nint)15, tensor.Strides[0]);
            tensor[stackalloc nint[] { 1, 2, 1 }] = 42;
        });
        Assert.Equal(new Vec3b(0, 42, 0), parent.At<Vec3b>(2, 3));
        Assert.Throws<ArgumentException>(() => roi.WithTensorSpan<sbyte>(_ => { }));
    }
}
