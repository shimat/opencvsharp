using System.Runtime.CompilerServices;
using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatPixelWrapTest
{
    [Fact]
    public void ArrayViewsShareWritesAndRespectPadding()
    {
        byte[] bytes = [1, 2, 3, 99, 4, 5, 6, 99];
        Array data = bytes;
        using var mat = Mat.WrapPixelData(2, 3, MatType.CV_8UC1, data, step: 4);
        using var typed = Mat<byte>.WrapPixelData(2, 3, bytes, step: 4);
        using var tensor = Mat.WrapPixelData([2, 3], MatType.CV_8UC1, data, steps: [4]);
        using var typedTensor = Mat<byte>.WrapPixelData([2, 3], bytes, steps: [4]);
        foreach (var view in new Mat[] { mat, typed, tensor, typedTensor })
        {
            Assert.Equal(mat.Data, view.Data);
            bytes[4] = 17;
            Assert.Equal(17, view.At<byte>(1, 0));
            view.Set(1, 0, (byte)42);
            Assert.Equal(42, bytes[4]);
            Assert.Equal(99, bytes[3]);
        }
    }

    [Fact]
    public unsafe void PointerViewsBorrowCallerStorage()
    {
        byte* pixels = stackalloc byte[8];
        nint address = (nint)pixels;
        using (var mat = Mat.WrapPixelData(2, 3, MatType.CV_8UC1, address, step: 4))
        using (var typed = Mat<byte>.WrapPixelData(2, 3, address, step: 4))
        using (var tensor = Mat.WrapPixelData([2, 3], MatType.CV_8UC1, address, steps: [4]))
        using (var typedTensor = Mat<byte>.WrapPixelData([2, 3], address, steps: [4]))
        {
            foreach (var view in new Mat[] { mat, typed, tensor, typedTensor })
            {
                Assert.Equal(address, view.Data);
                pixels[6] = 23;
                Assert.Equal(23, view.At<byte>(1, 2));
                view.Set(1, 2, (byte)57);
                Assert.Equal(57, pixels[6]);
            }
        }
        Assert.Equal(57, pixels[6]);
    }

    [Fact]
    public void RectangularStructArrayUsesTheManagedElementSize()
    {
        var data = new Vec3b[2, 3];
        using var mat = Mat<Vec3b>.WrapPixelData(2, 3, data);
        mat.Set(1, 2, new Vec3b(1, 2, 3));
        Assert.Equal(new Vec3b(1, 2, 3), data[1, 2]);
    }

    [Fact]
    public void ScalarAndEmptyAxesHaveDifferentCapacityRequirements()
    {
        using var scalar = Mat<byte>.WrapPixelData([], new byte[] { 7 }, steps: []);
        Assert.True(scalar.Shape().IsScalar);
        Assert.Equal(7, scalar.AsSpan<byte>()[0]);
        Assert.Throws<ArgumentException>(() => Mat<byte>.WrapPixelData([], Array.Empty<byte>()));
        using var empty = Mat<byte>.WrapPixelData([0, 3], Array.Empty<byte>());
        Assert.Equal(0, empty.Total());
    }

    [Fact]
    public void EmptyRowsStillRequireTheExplicitStride()
    {
        Assert.Throws<ArgumentException>(() => Mat.WrapPixelData(2, 0, MatType.CV_8UC1, Array.Empty<byte>(), step: 4));
        Assert.Throws<ArgumentException>(() => Mat<byte>.WrapPixelData(2, 0, new byte[7], step: 4));
        using var full = Mat<byte>.WrapPixelData(2, 0, new byte[8], step: 4);
        Assert.Equal(0, full.Total());
        Assert.Equal(4, full.Step());
    }

    [Fact]
    public void EmptyInnerAxisStillRequiresFullOuterStorage()
    {
        int[] shape = [2, 0, 3];
        Assert.Throws<ArgumentException>(() => Mat<byte>.WrapPixelData(shape, Array.Empty<byte>(), [4, 4]));
        Assert.Throws<ArgumentException>(() => Mat<byte>.WrapPixelData(shape, new byte[7], [4, 4]));
        using var full = Mat.WrapPixelData(shape, MatType.CV_8UC1, new byte[8], [4, 4]);
        Assert.Equal(0, full.Total());
        Assert.Equal(4, full.Step());
    }

    [Fact]
    public void EmptyOuterAxisNeedsNoStorageButStillValidatesInnerStrides()
    {
        int[] shape = [0, 2, 3];
        using var empty = Mat<byte>.WrapPixelData(shape, Array.Empty<byte>(), [8, 4]);
        Assert.Equal(0, empty.Total());
        Assert.Throws<ArgumentException>(() => Mat<byte>.WrapPixelData(shape, Array.Empty<byte>(), [7, 4]));
    }

    [Fact]
    public void OnlyWrapRequiresFullTrailingPadding()
    {
        var data = new byte[7];
        using var copy = Mat<byte>.CopyFromPixelData(2, 3, data, 4);
#pragma warning disable OCVS005 // Legacy views accept a final row without trailing padding.
        using var legacy = Mat<byte>.FromPixelData(2, 3, data, 4);
#pragma warning restore OCVS005
        Assert.Throws<ArgumentException>(() => Mat<byte>.WrapPixelData(2, 3, data, 4));
        using var full = Mat<byte>.WrapPixelData(2, 3, new byte[8], 4);
        Assert.Equal(4, full.Step());
    }

    [Fact]
    public void TensorRequiresCompleteRowsAndPlanes()
    {
        int[] shape = [2, 2, 3];
        Assert.Throws<ArgumentException>(() => Mat<byte>.WrapPixelData(shape, new byte[16], [7, 4]));
        Assert.Throws<ArgumentException>(() => Mat<byte>.WrapPixelData(shape, new byte[15], [8, 4]));
        var data = new byte[16];
        using var tensor = Mat<byte>.WrapPixelData(shape, data, [8, 4]);
        tensor.Set(1, 1, 2, (byte)42);
        Assert.Equal(42, data[14]);
    }

    [Fact]
    public void InvalidLayoutsAreRejected()
    {
        var data = new byte[8];
        Assert.Throws<ArgumentNullException>(() => Mat<byte>.WrapPixelData(1, 1, IntPtr.Zero));
        Assert.Throws<ArgumentNullException>(() => Mat<byte>.WrapPixelData([1], (Array)null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => Mat<byte>.WrapPixelData(1, 1, data, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Mat<byte>.WrapPixelData([-1], data));
        Assert.Throws<ArgumentOutOfRangeException>(() => Mat<byte>.WrapPixelData(new int[11], data));
        Assert.Throws<ArgumentException>(() => Mat<ushort>.WrapPixelData(2, 1, data, 3));
        Assert.Throws<ArgumentException>(() => Mat<byte>.WrapPixelData([2, 3], data, []));
        Assert.Throws<OverflowException>(() => Mat<byte>.WrapPixelData(2, 1, data, long.MaxValue / 2 + 1));
    }

    [Fact]
    public void TensorRangeKeepsPaddedStridesAndSharesWritesAfterParentDisposal()
    {
        using var parent = CreatePaddedTensor(out var array);
        var address = parent.Data;
        using var slice = parent.SubMat([new Range(1, 2), new Range(0, 2), new Range(1, 3)]);
        parent.Dispose();
        GC.Collect(2, GCCollectionMode.Forced, true, true);

        Assert.True(array.IsAlive);
        Assert.Equal(address + 9, slice.Data);
        Assert.Equal(4, slice.Step(1));
        VerifyWrite(slice, [0, 1, 1], array, offset: 14);

        slice.Dispose();
        GC.Collect();
        Assert.False(array.IsAlive);
    }

    [Fact]
    public void ReshapeKeepsTypedStorageAliveAfterParentDisposal()
    {
        using var parent = CreateParent(out var array, step: 3);
        var address = parent.Data;
        using Mat<byte> reshaped = parent.Reshape(new MatShape(3, 2));
        parent.Dispose();
        GC.Collect(2, GCCollectionMode.Forced, true, true);

        Assert.True(array.IsAlive);
        Assert.Equal(new Size(2, 3), reshaped.Size());
        Assert.Equal(address, reshaped.Data);
        VerifyWrite(reshaped, [2, 0], array, offset: 4);

        reshaped.Dispose();
        GC.Collect();
        Assert.False(array.IsAlive);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DiagonalSharesPaddedStorageInEitherDisposalOrder(bool parentFirst)
    {
        using var parent = CreateParent(out var array);
        using var diagonal = parent.Diag();
        Assert.Equal(parent.Data, diagonal.Data);
        Assert.Equal(new Size(1, 2), diagonal.Size());
        Assert.Equal(5, diagonal.Step());

        var first = parentFirst ? parent : diagonal;
        var last = parentFirst ? diagonal : parent;
        first.Dispose();
        GC.Collect(2, GCCollectionMode.Forced, true, true);

        Assert.True(array.IsAlive);
        VerifyWrite(last, parentFirst ? [1, 0] : [1, 1], array, offset: 5);

        last.Dispose();
        GC.Collect();
        Assert.False(array.IsAlive);
    }

    [Fact]
    public void ClonePreservesPixelsWithoutKeepingTheSourcePinned()
    {
        using var parent = CreateParent(out var array);
        parent.Set(1, 2, (byte)17);
        using var clone = parent.Clone();
        Assert.NotEqual(parent.Data, clone.Data);
        parent.Set(1, 2, (byte)42);
        parent.Dispose();

        GC.Collect();
        Assert.False(array.IsAlive);
        Assert.Equal(17, clone.At<byte>(1, 2));
    }

    [Fact]
    public void RejectedReshapeLeavesThePaddedSourceUsable()
    {
        using var parent = CreateParent(out var array);
        var address = parent.Data;
        Assert.Throws<InvalidOperationException>(() => parent.Reshape(new MatShape(3, 2)));

        GC.Collect(2, GCCollectionMode.Forced, true, true);
        Assert.True(array.IsAlive);
        Assert.Equal(new Size(3, 2), parent.Size());
        Assert.Equal(address, parent.Data);
        Assert.Equal(4, parent.Step());
        VerifyWrite(parent, [1, 2], array, offset: 6);

        parent.Dispose();
        GC.Collect();
        Assert.False(array.IsAlive);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RoiSurvivesParentDisposalAndReleasesPin(bool viaUMat)
    {
        var enabled = Cv2.Ocl.UseOpenCL();
        try
        {
            Cv2.Ocl.SetUseOpenCL(false);
            using var roi = CreateRoi(viaUMat, out var array, out var address);
            GC.Collect(2, GCCollectionMode.Forced, true, true);
            Assert.True(array.IsAlive);
            Assert.Equal(address + 5, roi.Data);
            VerifyWrite(roi, [0, 0], array, offset: 5);
            roi.Dispose();
            GC.Collect();
            Assert.False(array.IsAlive);
        }
        finally
        {
            Cv2.Ocl.SetUseOpenCL(enabled);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Mat CreateRoi(bool viaUMat, out WeakReference array, out IntPtr address)
    {
        using var parent = CreateParent(out array);
        address = parent.Data;
        var rect = new Rect(1, 1, 2, 1);
        if (!viaUMat)
            return parent.SubMat(rect);
        using var umat = parent.GetUMat(AccessFlag.RW, UMatUsageFlags.None);
        using var roi = new UMat(umat, rect);
        umat.Dispose();
        parent.Dispose();
        GC.Collect(2, GCCollectionMode.Forced, true, true);
        Assert.True(array.IsAlive);
        return roi.GetMat(AccessFlag.RW);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Mat<byte> CreateParent(out WeakReference array, int step = 4)
    {
        var data = new byte[2 * step];
        array = new WeakReference(data);
        return Mat<byte>.WrapPixelData(2, 3, data, step);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Mat<byte> CreatePaddedTensor(out WeakReference array)
    {
        var data = new byte[16];
        array = new WeakReference(data);
        return Mat<byte>.WrapPixelData([2, 2, 3], data, [8, 4]);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void VerifyWrite(Mat view, int[] indices, WeakReference array, int offset)
    {
        view.Set(indices, (byte)42);
        Assert.Equal(42, Assert.IsType<byte[]>(array.Target)[offset]);
    }
}
