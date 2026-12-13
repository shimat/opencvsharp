using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using OpenCvSharp.AvaloniaExtensions;
using Xunit;

namespace OpenCvSharp.Tests.Avalonia;

public class WriteableBitmapConverterTest(AvaloniaTestEnvironment testEnvironment) :
    IClassFixture<AvaloniaTestEnvironment>
{
    [Fact]
    public void WithMatWritesThroughAndUnlocksAfterException() => testEnvironment.Run(() =>
    {
        using var image = new Mat(2, 3, MatType.CV_8UC4, Scalar.All(0));
        using var wb = image.ToWriteableBitmap();
        Assert.Throws<InvalidOperationException>(() => wb.WithMat(view =>
        {
            view.Set(1, 2, new Vec4b(1, 2, 3, 255));
            throw new InvalidOperationException();
        }));

        using var copy = wb.ToMat();
        Assert.Equal(new Vec4b(1, 2, 3, 255), copy.At<Vec4b>(1, 2));
    });

    [Fact]
    public void ToWriteableBitmapBgra() => testEnvironment.Run(() =>
    {
        var expected = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
        using var mat = Mat.WrapPixelData(1, 2, MatType.CV_8UC4, expected);

        using var wb = mat.ToWriteableBitmap();

        Assert.Equal(PixelFormats.Bgra8888, wb.Format);
        Assert.Equal(expected, ReadPixels(wb, expected.Length));
    });

    [Fact]
    public void ToWriteableBitmapFromBgr() => testEnvironment.Run(() =>
    {
        // one BGR pixel: B=10, G=20, R=30
        var bgr = new byte[] { 10, 20, 30 };
        using var mat = Mat.WrapPixelData(1, 1, MatType.CV_8UC3, bgr);

        using var wb = mat.ToWriteableBitmap();

        Assert.Equal(new byte[] { 10, 20, 30, 255 }, ReadPixels(wb, 4));
    });

    [Fact]
    public void ToWriteableBitmapFromGray() => testEnvironment.Run(() =>
    {
        var gray = new byte[] { 42 };
        using var mat = Mat.WrapPixelData(1, 1, MatType.CV_8UC1, gray);

        using var wb = mat.ToWriteableBitmap();

        Assert.Equal(new byte[] { 42, 42, 42, 255 }, ReadPixels(wb, 4));
    });

    [Fact]
    public void ToWriteableBitmapSubmatrix() => testEnvironment.Run(() =>
    {
        var expected = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
        using var mat = Mat.WrapPixelData(3, 1, MatType.CV_8UC4, expected);
        using var submat = mat[1, 3, 0, 1];
        Assert.True(submat.IsSubmatrix());

        using var wb = submat.ToWriteableBitmap();

        Assert.Equal(expected[4..12], ReadPixels(wb, 8));
    });

    [Fact]
    public void ToWriteableBitmapInPlaceReusesDestination() => testEnvironment.Run(() =>
    {
        using var mat1 = Mat.WrapPixelData(1, 1, MatType.CV_8UC4, new byte[] { 1, 2, 3, 4 });
        using var mat2 = Mat.WrapPixelData(1, 1, MatType.CV_8UC4, new byte[] { 5, 6, 7, 8 });
        using var wb = mat1.ToWriteableBitmap();

        WriteableBitmapConverter.ToWriteableBitmap(mat2, wb);

        Assert.Equal(new byte[] { 5, 6, 7, 8 }, ReadPixels(wb, 4));
    });

    [Fact]
    public void ToWriteableBitmapUnsupportedDestinationFormatThrows() => testEnvironment.Run(() =>
    {
        using var mat = new Mat(1, 1, MatType.CV_8UC4);
        using var wb = new WriteableBitmap(new PixelSize(1, 1), new Vector(96, 96), PixelFormats.Rgb565);

        Assert.Throws<NotSupportedException>(() => WriteableBitmapConverter.ToWriteableBitmap(mat, wb));
    });

    [Fact]
    public void ToMatBgra8888() => testEnvironment.Run(() =>
    {
        using var wb = new WriteableBitmap(new PixelSize(1, 1), new Vector(96, 96), PixelFormats.Bgra8888);
        WritePixels(wb, new byte[] { 11, 22, 33, 44 });

        using var mat = wb.ToMat();

        Assert.Equal(MatType.CV_8UC4, mat.Type());
        var indexer = mat.GetUnsafeGenericIndexer<Vec4b>();
        Assert.Equal(new Vec4b(11, 22, 33, 44), indexer[0, 0]);
    });

    [Fact]
    public void ToMatRgba8888SwapsRedAndBlue() => testEnvironment.Run(() =>
    {
        using var wb = new WriteableBitmap(new PixelSize(1, 1), new Vector(96, 96), PixelFormats.Rgba8888);
        // R=11, G=22, B=33, A=44
        WritePixels(wb, new byte[] { 11, 22, 33, 44 });

        using var mat = wb.ToMat();

        // Mat is BGRA-ordered, so R and B must be swapped relative to the Rgba8888 source bytes.
        var indexer = mat.GetUnsafeGenericIndexer<Vec4b>();
        Assert.Equal(new Vec4b(33, 22, 11, 44), indexer[0, 0]);
    });

    [Fact]
    public void ToMatRgb32SwapsRedAndBlue() => testEnvironment.Run(() =>
    {
        using var wb = new WriteableBitmap(new PixelSize(1, 1), new Vector(96, 96), PixelFormats.Rgb32);
        // Rgb32 (SKColorType.Rgb888x) is R,G,B,[ignored] byte order: R=11, G=22, B=33, X=255
        WritePixels(wb, new byte[] { 11, 22, 33, 255 });

        using var mat = wb.ToMat();

        // Mat is BGRA-ordered, so R and B must be swapped relative to the Rgb32 source bytes.
        var indexer = mat.GetUnsafeGenericIndexer<Vec4b>();
        Assert.Equal(new Vec4b(33, 22, 11, 255), indexer[0, 0]);
    });

    [Fact]
    public void ToMatRgb565Throws() => testEnvironment.Run(() =>
    {
        using var wb = new WriteableBitmap(new PixelSize(1, 1), new Vector(96, 96), PixelFormats.Rgb565);
        Assert.Throws<NotSupportedException>(() => wb.ToMat());
    });

    private static byte[] ReadPixels(WriteableBitmap wb, int byteCount)
    {
        using var framebuffer = wb.Lock();
        var buffer = new byte[byteCount];
        Marshal.Copy(framebuffer.Address, buffer, 0, byteCount);
        return buffer;
    }

    private static void WritePixels(WriteableBitmap wb, byte[] data)
    {
        using var framebuffer = wb.Lock();
        Marshal.Copy(data, 0, framebuffer.Address, data.Length);
    }
}
