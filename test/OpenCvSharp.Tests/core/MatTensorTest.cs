using OpenCvSharp.TensorExtensions;
using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatTensorTest
{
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
