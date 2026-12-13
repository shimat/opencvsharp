using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using OpenCvSharp.WpfExtensions;
using Xunit;

namespace OpenCvSharp.Tests.Windows;

public class WriteableBitmapConverterTest
{
    [Fact]
    public void Rgb128FloatPreservesPixelAndRowBoundaries()
    {
        float[] bgr = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12];
        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_32FC3, bgr);
        var bitmap = mat.ToWriteableBitmap();
        Assert.Equal(PixelFormats.Rgb128Float, bitmap.Format);
        var raw = new float[16];
        bitmap.CopyPixels(raw, 32, 0);
        Assert.Equal(new float[] { 3, 2, 1, 0, 6, 5, 4, 0, 9, 8, 7, 0, 12, 11, 10, 0 }, raw);
        using var result = bitmap.ToMat();
        Assert.Equal(bgr, result.AsSpan<float>().ToArray());
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(4, false)]
    [InlineData(2, true)]
    [InlineData(4, true)]
    public void PackedPixelsRoundTripAcrossOddWidthRows(int bits, bool indexed)
    {
        var format = (bits, indexed) switch
        {
            (2, false) => PixelFormats.Gray2,
            (4, false) => PixelFormats.Gray4,
            (2, true) => PixelFormats.Indexed2,
            _ => PixelFormats.Indexed4,
        };
        var palette = indexed ? (bits == 2 ? BitmapPalettes.Gray4 : BitmapPalettes.Gray16) : null;
        byte[] packed = bits == 2 ? [0x1b, 0x40, 0xe4, 0x80] : [0x01, 0x23, 0x10, 0x32, 0x10, 0x20];
        int stride = packed.Length / 2;
        BitmapSource source = BitmapSource.Create(5, 2, 96, 96, format, palette, packed, stride);
        using var mat = source.ToMat();
        int scale = indexed ? 1 : 255 / ((1 << bits) - 1);
        byte[] samples = [0, 1, 2, 3, 1, 3, 2, 1, 0, 2];
        Assert.Equal(samples.Select(v => (byte)(v * scale)).ToArray(), mat.AsSpan<byte>().ToArray());
        var bitmap = mat.ToWriteableBitmap(96, 96, format, palette);
        var actual = new byte[packed.Length];
        bitmap.CopyPixels(actual, stride, 0);
        Assert.Equal(packed, actual);
        using var result = bitmap.ToMat();
        Assert.Equal(mat.AsSpan<byte>().ToArray(), result.AsSpan<byte>().ToArray());
    }

    [Fact]
    public void WithMatWritesThroughAndUnlocksAfterException()
    {
        using var image = new Mat(2, 3, MatType.CV_8UC4, Scalar.All(0));
        var wb = image.ToWriteableBitmap(PixelFormats.Bgra32);
        Assert.Throws<InvalidOperationException>(() => wb.WithMat(view =>
        {
            view.Set(1, 2, new Vec4b(1, 2, 3, 255));
            throw new InvalidOperationException();
        }));

        using var copy = wb.ToMat();
        Assert.Equal(new Vec4b(1, 2, 3, 255), copy.At<Vec4b>(1, 2));
    }

    [Fact]
    public void ToWriteableBitmap()
    {
        var expected = new byte[] {1, 2, 3, 4, 5, 6};
        using (var mat = Mat.WrapPixelData(3, 2, MatType.CV_8UC1, expected))
        {
            var wb = mat.ToWriteableBitmap();

            byte[] actual = new byte[6]; 
            wb.CopyPixels(Int32Rect.Empty, actual, mat.Cols, 0);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.True(expected[i] == actual[i], $"values[{i}] = {expected[i]}, pixels[{i}] = {actual[i]}");
            }
        }

        GC.KeepAlive(expected);
    }

    [Fact]
    public void ToWriteableBitmapSubmat()
    {
        var expected = new byte[] {1, 2, 3, 4, 5, 6};
        using (var mat = Mat.WrapPixelData(3, 2, MatType.CV_8UC1, expected))
        using (var submat = mat[0, 2, 0, 2])
        {
            var wb = submat.ToWriteableBitmap();

            byte[] actual = new byte[4]; 
            wb.CopyPixels(Int32Rect.Empty, actual, submat.Cols, 0);
            for (int i = 0; i < actual.Length; i++)
            {
                Assert.True(expected[i] == actual[i], $"values[{i}] = {expected[i]}, pixels[{i}] = {actual[i]}");
            }
        }

        GC.KeepAlive(expected);
    }

    [Fact]
    public void ToMatGray8()
    {
        const int width = 3;
        const int height = 4;

        var buffer = new byte[height, width]
        {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9},
            {10, 11, 12},
        };

        var wb = new WriteableBitmap(width, height, 92, 92, PixelFormats.Gray8, null);
        wb.WritePixels(new Int32Rect(0, 0, width, height), buffer, width, 0);

        using var mat = wb.ToMat();
        Assert.Equal(MatType.CV_8UC1, mat.Type());
        Assert.Equal(width, mat.Cols);
        Assert.Equal(height, mat.Rows);

        var indexer = mat.GetUnsafeGenericIndexer<byte>();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Assert.True(buffer[y, x] == indexer[y, x], 
                    $"wb[{y},{x}] = {buffer[y, x]}, mat[{y},{x}] = {indexer[y, x]}");
            }
        }
    }

    [Fact]
    public void ToMatBgr24()
    {
        const int width = 3;
        const int height = 4;

        var buffer = new byte[height, width * 3]
        {
            {1,2,3, 4,5,6, 7,8,9},
            {10,11,12, 13,14,15, 16,17,18},
            {19,20,21, 22,23,24, 25,26,27},
            {28,29,30, 31,32,33, 34,35,36},
        };

        var wb = new WriteableBitmap(width, height, 92, 92, PixelFormats.Bgr24, null);
        wb.WritePixels(new Int32Rect(0, 0, width, height), buffer, width*3, 0);

        using var mat = wb.ToMat();
        Assert.Equal(MatType.CV_8UC3, mat.Type());
        Assert.Equal(width, mat.Cols);
        Assert.Equal(height, mat.Rows);

        var indexer = mat.GetUnsafeGenericIndexer<Vec3b>();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var expected = new Vec3b(buffer[y, x*3+0], buffer[y, x*3+1], buffer[y, x*3+2]);
                var actual = indexer[y, x];

                Assert.True(actual == expected,
                    $"wb[{y},{x}] = {expected}, mat[{y},{x}] = {actual}");
            }
        }
    }

    // Bgr565 (16bpp) and Pbgra32 (32bpp, mapped to CV_32SC4 = 16 bytes/pixel) are not
    // byte-compatible with any Mat type, so ToMat must reject them rather than copy the
    // wrong number of bytes per row.
    [Theory]
    [InlineData(nameof(PixelFormats.Bgr565))]
    [InlineData(nameof(PixelFormats.Pbgra32))]
    public void ToMatThrowsForByteIncompatiblePixelFormat(string formatName)
    {
        var format = formatName switch
        {
            nameof(PixelFormats.Bgr565) => PixelFormats.Bgr565,
            nameof(PixelFormats.Pbgra32) => PixelFormats.Pbgra32,
            _ => throw new ArgumentOutOfRangeException(nameof(formatName)),
        };
        var wb = new WriteableBitmap(2, 2, 92, 92, format, null);

        Assert.Throws<ArgumentException>(() => wb.ToMat());
    }

    // CV_32SC4 (16 bytes/pixel) has no byte-compatible PixelFormat (Prgba64 is only 8
    // bytes/pixel), so ToWriteableBitmap must reject it rather than pick a mismatched format.
    [Fact]
    public void ToWriteableBitmapThrowsForByteIncompatibleMatType()
    {
        using var mat = new Mat(2, 2, MatType.CV_32SC4);
        Assert.Throws<ArgumentOutOfRangeException>(() => mat.ToWriteableBitmap());
    }
}
