#if WINDOWS && (NET48 || NETCOREAPP3_1_OR_GREATER)
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using PixelFormat = System.Windows.Media.PixelFormat;

namespace OpenCvSharp.WpfExtensions;

/// <summary>
/// Static class which provides conversion between System.Windows.Media.Imaging.BitmapSource and IplImage
/// </summary>
public static class BitmapSourceConverter
{
    /// <summary>
    /// Converts Mat to BitmapSource.
    /// </summary>
    /// <param name="src">Input IplImage</param>
    /// <returns>BitmapSource</returns>
    public static BitmapSource ToBitmapSource(
        this Mat src) =>
        src.ToWriteableBitmap();

    /// <summary>
    /// Converts Mat to BitmapSource.
    /// </summary>
    /// <param name="src">Input IplImage</param>
    /// <param name="horizontalResolution"></param>
    /// <param name="verticalResolution"></param>
    /// <param name="pixelFormat"></param>
    /// <param name="palette"></param>
    /// <returns>BitmapSource</returns>
    public static BitmapSource ToBitmapSource(
        this Mat src,
        int horizontalResolution,
        int verticalResolution,
        PixelFormat pixelFormat,
        BitmapPalette palette) =>
        src.ToWriteableBitmap(horizontalResolution, verticalResolution, pixelFormat, palette);

    /// <summary>
    /// Converts System.Drawing.Bitmap to BitmapSource.
    /// </summary>
    /// <param name="src">Input System.Drawing.Bitmap</param>
    /// <remarks>http://www.codeproject.com/Articles/104929/Bitmap-to-BitmapSource</remarks>
    /// <returns>BitmapSource</returns>
    public static BitmapSource ToBitmapSource(this Bitmap src)
    {
        ArgumentNullException.ThrowIfNull(src);

        if (Application.Current?.Dispatcher is null)
        {
            using var memoryStream = new MemoryStream();
            src.Save(memoryStream, ImageFormat.Png);
            return CreateBitmapSourceFromBitmap(memoryStream);
        }

        using (var memoryStream = new MemoryStream())
        {
            // You need to specify the image format to fill the stream. 
            // I'm assuming it is PNG
            src.Save(memoryStream, ImageFormat.Png);
            memoryStream.Seek(0, SeekOrigin.Begin);

            // Make sure to create the bitmap in the UI thread
            if (IsInvokeRequired())
                return (BitmapSource) Application.Current.Dispatcher.Invoke(
                    new Func<Stream, BitmapSource>(CreateBitmapSourceFromBitmap),
                    DispatcherPriority.Normal,
                    memoryStream);

            return CreateBitmapSourceFromBitmap(memoryStream);
        }
    }

    // http://www.codeproject.com/Articles/104929/Bitmap-to-BitmapSource
    private static bool IsInvokeRequired() 
        => Dispatcher.CurrentDispatcher != Application.Current.Dispatcher;

    // http://www.codeproject.com/Articles/104929/Bitmap-to-BitmapSource
    private static WriteableBitmap CreateBitmapSourceFromBitmap(Stream stream)
    {
        var bitmapDecoder = BitmapDecoder.Create(
            stream,
            BitmapCreateOptions.PreservePixelFormat,
            BitmapCacheOption.OnLoad);

        // This will disconnect the stream from the image completely...
        var writable = new WriteableBitmap(bitmapDecoder.Frames.Single());
        writable.Freeze();

        return writable;
    }

    #region ToMat

    /// <summary>
    /// Converts BitmapSource to Mat
    /// </summary>
    /// <param name="src">Input BitmapSource</param>
    /// <returns>IplImage</returns>
    public static Mat ToMat(this BitmapSource src)
    {
        ArgumentNullException.ThrowIfNull(src);

        int w = src.PixelWidth;
        int h = src.PixelHeight;
        MatType type = WriteableBitmapConverter.GetOptimumType(src.Format);
        Mat dst = new Mat(h, w, type);
        ToMat(src, dst);
        return dst;
    }

    /// <summary>
    /// Converts BitmapSource to Mat
    /// </summary>
    /// <param name="src">Input BitmapSource</param>
    /// <param name="dst">Output Mat</param>
    public static void ToMat(this BitmapSource src, Mat dst)
    {
        ArgumentNullException.ThrowIfNull(src);
        ArgumentNullException.ThrowIfNull(dst);
        if (src.PixelWidth != dst.Width || src.PixelHeight != dst.Height)
            throw new ArgumentException("size of src must be equal to size of dst");
        if (dst.Dims > 2)
            throw new ArgumentException("Mat dimensions must be 2");

        int w = src.PixelWidth;
        int h = src.PixelHeight;
        int bpp = src.Format.BitsPerPixel;
        int channels = WriteableBitmapConverter.GetOptimumChannels(src.Format);
        if (dst.Channels() != channels)
        {
            throw new ArgumentException("nChannels of dst is invalid", nameof(dst));
        }

        if (bpp < 8)
        {
            if (dst.ElemSize() != 1)
                throw new ArgumentException("Packed pixels require a byte per sample.", nameof(dst));
            int stride = checked((w * bpp + 7) / 8);
            var pixels = new byte[checked(h * stride)];
            src.CopyPixels(pixels, stride, 0);
            int mask = (1 << bpp) - 1;
            int scale = WriteableBitmapConverter.IsPackedIndex(src.Format) ? 1 : 255 / mask;
            var rows = dst.AsRawRows<byte>();
            for (int y = 0; y < h; y++)
            {
                var row = rows[y];
                for (int x = 0; x < w; x++)
                {
                    int bit = x * bpp;
                    int sample = pixels[y * stride + bit / 8] >> (8 - bpp - bit % 8);
                    row[x] = (byte)((sample & mask) * scale);
                }
            }
        }
        else if (src.Format == System.Windows.Media.PixelFormats.Rgb128Float)
        {
            if (dst.Type() != MatType.CV_32FC3)
                throw new ArgumentException("Rgb128Float requires CV_32FC3.", nameof(dst));
            // WPF reserves a fourth float per RGB pixel. Mat stores three BGR values.
            var pixels = new float[checked(w * 4)];
            var rows = dst.AsRawRows<float>();
            for (int y = 0; y < h; y++)
            {
                src.CopyPixels(new Int32Rect(0, y, w, 1), pixels, checked(w * 16), 0);
                var row = rows[y];
                for (int x = 0; x < w; x++)
                {
                    row[3 * x] = pixels[4 * x + 2];
                    row[3 * x + 1] = pixels[4 * x + 1];
                    row[3 * x + 2] = pixels[4 * x];
                }
            }
        }
        else
        {
            if (bpp != dst.ElemSize() * 8)
                throw new ArgumentException("Pixel size does not match the destination Mat.", nameof(dst));
            int stride = checked(w * dst.ElemSize());
            if (!dst.IsSubmatrix() && dst.IsContinuous())
            {
                src.CopyPixels(Int32Rect.Empty, dst.Data, checked(h * stride), stride);
            }
            else
            {
                for (int y = 0; y < h; y++)
                    src.CopyPixels(new Int32Rect(0, y, w, 1), dst.Ptr(y), stride, stride);
            }
        }
        GC.KeepAlive(dst);
    }

    /// <summary>
    /// Copies pixel data from System.Windows.Media.Imaging.BitmapSource to IplImage instance
    /// </summary>
    /// <param name="mat"></param>
    /// <param name="wb"></param>
    /// <returns></returns>
    public static void CopyFrom(this Mat mat, BitmapSource wb)
    {
        ArgumentNullException.ThrowIfNull(wb);

        ToMat(wb, mat);
    }

    #endregion
}
#endif
