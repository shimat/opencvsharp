using System.Runtime.CompilerServices;
using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatViewTest
{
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
        using var empty = new Mat<byte>(2, 0);
        using var view = empty.AsView<byte>();
        Assert.True(view.RowSpan(1).IsEmpty);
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
            view.RowSpan(0);
        });
        Assert.Throws<ObjectDisposedException>(() =>
        {
            using var view = source.AsView<byte>();
            source.Dispose();
            view.RowSpan(0);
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
        var row = view.RowSpan(0);
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
        Assert.True(pixels.IsAlive);
        row[0] = 42;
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
