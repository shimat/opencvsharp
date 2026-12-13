using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatPixelCopyTest
{
    [Fact]
    public void ArrayCopyAndExistingViewHaveDifferentOwnership()
    {
        byte[] pixels = [1, 2, 3, 99, 4, 5, 6];
        Array input = pixels;
        using var copy = Mat.CopyFromPixelData(2, 3, MatType.CV_8UC1, input, step: 4);
#pragma warning disable OCVS005 // Legacy views accept a final row without trailing padding.
        using var shared = Mat.FromPixelData(2, 3, MatType.CV_8UC1, input, step: 4);
#pragma warning restore OCVS005

        Assert.True(copy.IsContinuous());
        Assert.Equal(3, copy.Step());
        pixels[0] = 7;
        Assert.Equal(7, shared.At<byte>(0, 0));
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6 }, copy.AsSpan<byte>().ToArray());
        copy.Set(1, 0, (byte)8);
        Assert.Equal(4, pixels[4]);
    }

    [Fact]
    public void SinglePaddedRowNeedsOnlyLogicalPixelBytes()
    {
        byte[] pixels = [1, 2, 3, 4, 5, 6];
        using Mat<Vec3b> copy = Mat<Vec3b>.CopyFromPixelData(1, 2, pixels, step: 8);
        Assert.Equal(6, copy.Step());
        Assert.Equal(new Vec3b(4, 5, 6), copy.At<Vec3b>(0, 1));
    }

    [Fact]
    public void TypedAndRectangularArraysAreCopiedAsRawPixels()
    {
        var pixels = new ushort[,] { { 1, 2 }, { 3, 4 } };
        using var copy = Mat.CopyFromPixelData(2, 2, MatType.CV_16UC1, pixels);
        pixels[1, 1] = 0;
        Assert.Equal(4, copy.At<ushort>(1, 1));

        Vec3b[] colors = [new(10, 20, 30)];
        using var typed = Mat<Vec3b>.CopyFromPixelData(1, 1, colors);
        colors[0] = default;
        Assert.Equal(new Vec3b(10, 20, 30), typed.At<Vec3b>(0, 0));
    }

    [Fact]
    public void ArrayCanBeCollectedWhileTheCopyIsLive()
    {
        using var copy = MakeCopy(out var source);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.False(source.IsAlive);
        Assert.Equal(42, copy.At<byte>(0, 0));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Mat MakeCopy(out WeakReference source)
    {
        byte[] pixels = [42];
        source = new WeakReference(pixels);
        return Mat.CopyFromPixelData(1, 1, MatType.CV_8UC1, pixels);
    }

    [Fact]
    public void PointerCopiesSurviveSourceRelease()
    {
        nint ptr = Marshal.AllocHGlobal(5);
        Mat copy;
        Mat<byte> typed;
        try
        {
            Marshal.Copy(new byte[] { 1, 2, 99, 3, 4 }, 0, ptr, 5);
            copy = Mat.CopyFromPixelData(2, 2, MatType.CV_8UC1, ptr, step: 3);
            typed = Mat<byte>.CopyFromPixelData(2, 2, ptr, step: 3);
            Marshal.WriteByte(ptr, 9);
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }
        using (copy)
        using (typed)
        {
            Assert.Equal(new byte[] { 1, 2, 3, 4 }, copy.AsSpan<byte>().ToArray());
            Assert.Equal(copy.AsSpan<byte>().ToArray(), typed.AsSpan<byte>().ToArray());
        }
    }

    [Fact]
    public unsafe void TensorCopiesSkipRowAndPlanePadding()
    {
        byte[] pixels = [1, 2, 99, 3, 4, 99, 99, 99, 5, 6, 99, 7, 8];
        int[] sizes = [2, 2, 2];
        long[] strides = [8, 3];
        using var array = Mat.CopyFromPixelData(sizes, MatType.CV_8UC1, pixels, steps: strides);
        using var typedArray = Mat<byte>.CopyFromPixelData(sizes, pixels, steps: strides);
        fixed (byte* data = pixels)
        {
            using var pointer = Mat.CopyFromPixelData(sizes, MatType.CV_8UC1, (IntPtr)data, steps: strides);
            using var typedPointer = Mat<byte>.CopyFromPixelData(sizes, (IntPtr)data, steps: strides);
            Array.Clear(pixels);
            foreach (var copy in new Mat[] { array, typedArray, pointer, typedPointer })
            {
                Assert.Equal(3, copy.Dims);
                Assert.True(copy.IsContinuous());
                Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }, copy.AsSpan<byte>().ToArray());
            }
        }
    }

    [Fact]
    public void DenseTensorPreservesShapeAndChannels()
    {
        byte[] pixels = Enumerable.Range(0, 24).Select(i => (byte)i).ToArray();
        using var copy = Mat.CopyFromPixelData([2, 3, 2], MatType.CV_8UC2, pixels);
        Assert.Equal([2, 3, 2], copy.Shape().ToArray());
        Assert.Equal(MatType.CV_8UC2, copy.Type());
        Assert.Equal(pixels, copy.AsSpan<byte>().ToArray());
    }

    [Fact]
    public void ScalarCopyPreservesRankAndOwnsItsData()
    {
        byte[] pixels = [7];
        using var source = Mat.WrapPixelData([], MatType.CV_8UC1, pixels);
        using var array = Mat.CopyFromPixelData([], MatType.CV_8UC1, pixels);
        using var typedArray = Mat<byte>.CopyFromPixelData([], pixels, steps: []);
        using var pointer = Mat.CopyFromPixelData([], MatType.CV_8UC1, source.Data, steps: []);
        using var typedPointer = Mat<byte>.CopyFromPixelData([], source.Data);
        pixels[0] = 42;
        foreach (var copy in new Mat[] { array, typedArray, pointer, typedPointer })
        {
            Assert.True(copy.Shape().IsScalar);
            Assert.Equal(1, copy.Total());
            Assert.Equal(7, copy.AsSpan<byte>()[0]);
        }
        GC.KeepAlive(source);
    }

    [Fact]
    public void OneDimensionalCopyPreservesRank()
    {
        int[] values = [10, 20, 30];
        using var copy = Mat<int>.CopyFromPixelData([3], values, steps: []);
        Assert.Equal(1, copy.Dims);
        Assert.Equal(values, copy.AsSpan<int>().ToArray());
    }

    [Fact]
    public void InvalidLayoutsAreRejectedBeforeCopy()
    {
        byte[] data = new byte[8];
        Assert.Throws<ArgumentNullException>(() => Mat<byte>.CopyFromPixelData(1, 1, IntPtr.Zero));
        Assert.Throws<ArgumentNullException>(() => Mat.CopyFromPixelData(1, 1, MatType.CV_8UC1, (Array)null!));
        Assert.Throws<ArgumentException>(() => Mat.CopyFromPixelData(2, 2, MatType.CV_8UC3, data));
        Assert.Throws<ArgumentException>(() => Mat<byte>.CopyFromPixelData(2, 3, data, step: 2));
        Assert.Throws<ArgumentException>(() => Mat<ushort>.CopyFromPixelData(2, 1, data, step: 3));
        Assert.Throws<ArgumentException>(() => Mat<byte>.CopyFromPixelData([2, 2, 2], data, steps: [4]));
        Assert.Throws<ArgumentException>(() => Mat<byte>.CopyFromPixelData([2, 2, 2], data, steps: [6, 3]));
        Assert.Throws<ArgumentException>(() => Mat<byte>.CopyFromPixelData([], Array.Empty<byte>()));
        Assert.Throws<ArgumentOutOfRangeException>(() => Mat<byte>.CopyFromPixelData([2, 0], data));
        Assert.Throws<ArgumentOutOfRangeException>(() => Mat<byte>.CopyFromPixelData(1, 1, data, step: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Mat.CopyFromPixelData(1, 1, new MatType(31), data));
        Assert.Throws<ArgumentOutOfRangeException>(() => Mat.CopyFromPixelData(1, 1, new MatType(4096), data));
        Assert.Throws<OverflowException>(() => Mat<byte>.CopyFromPixelData(2, 1, data, step: long.MaxValue));
    }
}
