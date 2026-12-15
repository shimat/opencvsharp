using System.Runtime.CompilerServices;
using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatViewTest
{
    [Fact]
    public void ReleaseInvalidatesBorrowWithoutDisposingOwner()
    {
        using var mat = new Mat<byte>(2, 3);
        Assert.Throws<InvalidOperationException>(() =>
        {
            using var view = mat.AsView<byte>();
            mat.Release();
            view.RowSpan(0);
        });
        Assert.True(mat.Empty());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BorrowDetectsStorageOrShapeChange(bool reallocate)
    {
        using var mat = new Mat<byte>(2, 3, Scalar.All(42));
        using var alias = mat.AsTyped<byte>();
        Assert.Throws<InvalidOperationException>(() =>
        {
            using var view = mat.AsView<byte>();
            if (reallocate)
                mat.Reserve(128);
            else
                mat.PopBack();
            view.AsRows();
        });
        Assert.Equal(42, alias[1, 2]);
    }

    [Fact]
    public void TypedAndRawRowsSharePixelsAndSkipPadding()
    {
        using var image = new Mat(2, 4, MatType.CV_8UC3, Scalar.All(0));
        using var roi = image.ColRange(1, 3);
        using var view = roi.AsView<Vec3b>();
        var pixels = view.AsRows();
        var bytes = roi.AsRawRows<byte>();
        Assert.Equal(2, pixels.Count);
        Assert.Equal(2, pixels[0].Length);
        Assert.Equal(6, bytes[0].Length);
        pixels[1][0] = new Vec3b(1, 2, 3);
        bytes[1][5] = 4;
        Assert.Equal(new Vec3b(0, 0, 4), pixels[1][1]);
        Assert.Equal(new byte[] { 0, 0, 0, 1, 2, 3, 0, 0, 4, 0, 0, 0 }, image.AsRawRows<byte>()[1].ToArray());
        Assert.Throws<OpenCvSharpException>(() => { roi.AsView<byte>(); });
    }

    [Fact]
    public void ObsoleteAsRowsKeepsRawByteSemantics()
    {
        using var source = new Mat<sbyte>(1, 2);
        source.SetArray(new sbyte[] { -1, -128 });
#pragma warning disable CS0618 // Exercise the legacy raw alias.
        var legacy = source.AsRows<byte>();
#pragma warning restore CS0618
        Assert.Equal(new byte[] { 255, 128 }, legacy[0].ToArray());
        legacy[0][0] = 1;
        Assert.Equal((byte)1, source.AsRawRows<byte>()[0][0]);
    }

    [Fact]
    public void StridedViewUsesWholePixelsAndEquivalentLayouts()
    {
        using var source = new Mat<Point>(2, 4, Scalar.All(0));
        using var roi = source.ColRange(1, 3);
        using (var view = roi.AsView<Vec2i>())
        {
            Assert.Equal(2, view.Rows);
            Assert.Equal(2, view.Cols);
            Assert.Equal(2, view.RowSpan(1).Length);
            view[1, 0] = new Vec2i(3, 4);
            view.RowSpan(0).Fill(new Vec2i(5, 6));
        }
        Assert.Equal(new Point(3, 4), source[1, 1]);
        Assert.Equal(new Point(5, 6), source[0, 2]);
        Assert.Equal(default, source[0, 3]);
        using var sizes = roi.AsView<Size>();
        Assert.Equal(new Size(3, 4), sizes[1, 0]);
    }

    [Fact]
    public void RejectsMismatchesBeforeAccess()
    {
        using var source = new Mat<byte>(1, 2);
        Assert.Throws<OpenCvSharpException>(() => { source.AsView<sbyte>(); });
        Assert.Throws<OpenCvSharpException>(() => { source.AsView<Vec2b>(); });
        Assert.Throws<NotSupportedException>(() => { source.AsView<decimal>(); });
        using var tensor = new Mat<byte>(new[] { 2, 1, 2 });
        Assert.Throws<InvalidOperationException>(() => { tensor.AsView<byte>(); });
        Assert.Throws<InvalidOperationException>(() => { tensor.AsRawRows<byte>(); });
        using var empty = new Mat<byte>(2, 0);
        using var view = empty.AsView<byte>();
        Assert.True(view.RowSpan(1).IsEmpty);
        Assert.True(view.AsRows()[1].IsEmpty);
    }

    [Fact]
    public void BoundsAreRelativeToTheRoi()
    {
        using var source = new Mat<byte>(3, 4);
        using var roi = source.ColRange(1, 3);
        Assert.Throws<ArgumentOutOfRangeException>(() => { roi.AsView<byte>().RowSpan(-1); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { roi.AsView<byte>().RowSpan(3); });
        Assert.Throws<IndexOutOfRangeException>(() => { roi.AsView<byte>()[0, 2] = 42; });
        Assert.Throws<InvalidOperationException>(() => { default(MatView<byte>).RowSpan(0); });
    }

    [Fact]
    public void ChecksOwnerBeforeReturningAnotherRow()
    {
        using var source = new Mat(2, 2, MatType.CV_8UC1);
        Assert.Throws<InvalidOperationException>(() =>
        {
            using var view = source.AsView<byte>();
            using var larger = new Mat<byte>(4, 4);
            Cv2.CopyTo(larger, source);
            view.AsRows();
        });
        Assert.Throws<ObjectDisposedException>(() =>
        {
            using var view = source.AsView<byte>();
            source.Dispose();
            view.AsRows();
        });
    }

    [Theory]
    [InlineData(2, 3, 6, MatType.CV_8U)] // stride
    [InlineData(1, 3, 3, MatType.CV_8U)] // rows
    [InlineData(2, 2, 3, MatType.CV_8U)] // columns
    [InlineData(2, 3, 3, MatType.CV_8S)] // signedness
    public void ChecksLayoutEvenWhenDataAddressIsUnchanged(int rows, int cols, int step, int depth)
    {
        byte[] pixels = new byte[12];
        using var source = Mat.WrapPixelData(2, 3, MatType.CV_8UC1, pixels);
        using var replacement = Mat.WrapPixelData(rows, cols, MatType.MakeType(depth, 1), pixels, step);
        Assert.Equal(source.Data, replacement.Data);
        Assert.Throws<InvalidOperationException>(() =>
        {
            using var view = source.AsView<byte>();
            replacement.AssignTo(source);
            view.RowSpan(0);
        });
    }

    [Fact]
    public void RejectsScalarAndReplacementWithTensor()
    {
        byte[] pixels = new byte[6];
        using var scalar = Mat.WrapPixelData([], MatType.CV_8UC1, pixels);
        Assert.Throws<InvalidOperationException>(() => { scalar.AsView<byte>(); });
        using var source = Mat.WrapPixelData(2, 3, MatType.CV_8UC1, pixels);
        using var tensor = Mat.WrapPixelData([2, 3, 1], MatType.CV_8UC1, pixels);
        Assert.Throws<InvalidOperationException>(() =>
        {
            using var view = source.AsView<byte>();
            tensor.AssignTo(source);
            view.RowSpan(0);
        });
    }

    [Fact]
    public void BorrowKeepsTemporaryOwnerAndPinAlive()
    {
        using var view = Borrow(out var pixels);
        var rows = view.AsRows();
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
        Assert.True(pixels.IsAlive);
        rows[0][0] = 42;
        Assert.Equal(42, Assert.IsType<byte[]>(pixels.Target)[0]);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static MatView<byte> Borrow(out WeakReference pixels)
    {
        byte[] data = [7];
        pixels = new WeakReference(data);
        return Mat<byte>.WrapPixelData(1, 1, data).AsView<byte>();
    }
}
