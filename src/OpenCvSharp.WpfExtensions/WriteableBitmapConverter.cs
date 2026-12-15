#if WINDOWS && (NET48 || NETCOREAPP3_1_OR_GREATER)
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace OpenCvSharp.WpfExtensions;

/// <summary>
/// Static class which provides conversion between System.Windows.Media.Imaging.WriteableBitmap and Mat
/// </summary>
public static class WriteableBitmapConverter
{
    /// <summary>
    /// Borrows the locked Gray8, Bgr24 or Bgra32 pixels for synchronous, in-place operations.
    /// Do not retain the Mat, derived views or pointers after the callback, or change its shape or type.
    /// Clone the Mat inside the callback if an independent result is needed.
    /// </summary>
    public static void WithMat(this WriteableBitmap bitmap, Action<Mat> action)
    {
        ArgumentNullException.ThrowIfNull(bitmap);
        ArgumentNullException.ThrowIfNull(action);
        var type = bitmap.Format == PixelFormats.Gray8 ? MatType.CV_8UC1 :
            bitmap.Format == PixelFormats.Bgr24 ? MatType.CV_8UC3 :
            bitmap.Format == PixelFormats.Bgra32 ? MatType.CV_8UC4 :
            throw new NotSupportedException("WithMat requires Gray8, Bgr24 or Bgra32.");

        bitmap.Lock();
        try
        {
            using var view = Mat.WrapPixelData(bitmap.PixelHeight, bitmap.PixelWidth, type,
                bitmap.BackBuffer, bitmap.BackBufferStride);
            try
            {
                action(view);
            }
            finally
            {
                bitmap.AddDirtyRect(new Int32Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));
            }
        }
        finally
        {
            bitmap.Unlock();
        }
    }

    private static readonly Dictionary<PixelFormat, int> optimumChannels;
    private static readonly Dictionary<PixelFormat, MatType> optimumTypes;

#pragma warning disable CA1810 
    static WriteableBitmapConverter()
#pragma warning restore CA1810 
    {
        optimumChannels = new Dictionary<PixelFormat, int>();
        optimumChannels[PixelFormats.Gray2] =
        optimumChannels[PixelFormats.Gray4] =
        optimumChannels[PixelFormats.Gray8] =
        optimumChannels[PixelFormats.Gray16] =
        optimumChannels[PixelFormats.Gray32Float] =
        optimumChannels[PixelFormats.Indexed1] =
        optimumChannels[PixelFormats.Indexed2] =
        optimumChannels[PixelFormats.Indexed4] =
        optimumChannels[PixelFormats.Indexed8] =
        optimumChannels[PixelFormats.BlackWhite] = 1;
        // Bgr555/Bgr565 (16bpp packed) are intentionally excluded: they don't fit any
        // byte-compatible MatType (see optimumTypes below), so treat them as unsupported
        // rather than silently copying the wrong number of bytes per row.
        optimumChannels[PixelFormats.Bgr24] =
        optimumChannels[PixelFormats.Rgb24] =
        optimumChannels[PixelFormats.Rgb48] =
        optimumChannels[PixelFormats.Rgb128Float] = 3;
        // Pbgra32/Prgba64 are intentionally excluded for the same reason (see optimumTypes below).
        optimumChannels[PixelFormats.Bgr32] =
        optimumChannels[PixelFormats.Bgra32] =
        optimumChannels[PixelFormats.Cmyk32] =
        optimumChannels[PixelFormats.Prgba128Float] =
        optimumChannels[PixelFormats.Rgba64] =
        optimumChannels[PixelFormats.Rgba128Float] = 4;

        optimumTypes = new Dictionary<PixelFormat, MatType>();
        optimumTypes[PixelFormats.Gray2] =
        optimumTypes[PixelFormats.Gray4] =
        optimumTypes[PixelFormats.Gray8] =
        optimumTypes[PixelFormats.Indexed1] =
        optimumTypes[PixelFormats.Indexed2] =
        optimumTypes[PixelFormats.Indexed4] =
        optimumTypes[PixelFormats.Indexed8] =
        optimumTypes[PixelFormats.BlackWhite] = MatType.CV_8UC1;
        optimumTypes[PixelFormats.Gray16] = MatType.CV_16UC1;
        optimumTypes[PixelFormats.Rgb48] = MatType.CV_16UC3;
        optimumTypes[PixelFormats.Rgba64] = MatType.CV_16UC4;
        optimumTypes[PixelFormats.Gray32Float] = MatType.CV_32FC1;
        optimumTypes[PixelFormats.Rgb128Float] = MatType.CV_32FC3;
        optimumTypes[PixelFormats.Prgba128Float] =
        optimumTypes[PixelFormats.Rgba128Float] = MatType.CV_32FC4;
        optimumTypes[PixelFormats.Bgr24] =
        optimumTypes[PixelFormats.Rgb24] = MatType.CV_8UC3;
        optimumTypes[PixelFormats.Bgr32] =
        optimumTypes[PixelFormats.Bgra32] =
        optimumTypes[PixelFormats.Cmyk32] = MatType.CV_8UC4;
    }

    /// <summary>
    /// Returns the number of Mat channels that fit the specified PixelFormat
    /// </summary>
    /// <param name="f"></param>
    /// <returns></returns>
    internal static int GetOptimumChannels(PixelFormat f)
    {
        if (optimumChannels.TryGetValue(f, out var ret))
            return ret;
        throw new ArgumentException("Not supported PixelFormat");
    }

    /// <summary>
    /// Returns the MatType that fits the specified PixelFormat
    /// </summary>
    /// <param name="f"></param>
    /// <returns></returns>
    internal static MatType GetOptimumType(PixelFormat f)
    {
        if (optimumTypes.TryGetValue(f, out var ret))
            return ret;
        throw new ArgumentException("Not supported PixelFormat");
    }

    /// <summary>
    /// Returns the PixelFormat that fits the specified Mat's bit depth and channel count
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private static PixelFormat GetOptimumPixelFormats(MatType type)
    {
        if (type == MatType.CV_8UC1 || type == MatType.CV_8SC1)
            return PixelFormats.Gray8;
        if (type == MatType.CV_8UC3 || type == MatType.CV_8SC3)
            return PixelFormats.Bgr24;
        if (type == MatType.CV_8UC4 || type == MatType.CV_8SC4)
            return PixelFormats.Bgra32;

        if (type == MatType.CV_16UC1 || type == MatType.CV_16SC1)
            return PixelFormats.Gray16;
        if (type == MatType.CV_16UC3 || type == MatType.CV_16SC3)
            return PixelFormats.Rgb48;
        if (type == MatType.CV_16UC4 || type == MatType.CV_16SC4)
            return PixelFormats.Rgba64;

        // CV_32SC4 (16 bytes/pixel) has no byte-compatible PixelFormat: Prgba64 is only
        // 8 bytes/pixel, so mapping to it was removed along with optimumTypes/optimumChannels above.

        if (type == MatType.CV_32FC1)
            return PixelFormats.Gray32Float;
        if (type == MatType.CV_32FC3)
            return PixelFormats.Rgb128Float;
        if (type == MatType.CV_32FC4)
            return PixelFormats.Rgba128Float;

        throw new ArgumentOutOfRangeException(nameof(type), "Not supported MatType");
    }

    /// <summary>
    /// BGR -> RGB
    /// </summary>
    /// <param name="src"></param>
    /// <returns></returns>
    private static Mat SwapChannelsIfNeeded(Mat src)
    {
        var type = src.Type();
        if (type == MatType.CV_16UC3 || type == MatType.CV_16SC3) // PixelFormats.Rgb48
        {
            var dst = new Mat();
            Cv2.CvtColor(src, dst, ColorConversionCodes.BGR2RGB);
            return dst;
        }
        if (type == MatType.CV_16UC4 || type == MatType.CV_16SC4) // PixelFormats.Rgba64
        {
            var dst = new Mat();
            Cv2.CvtColor(src, dst, ColorConversionCodes.BGRA2RGBA);
            return dst;
        }
        return src;
    }

    // Indexed2/4 store palette indices. Preserve the existing 0/255 convention for 1bpp.
    internal static bool IsPackedIndex(PixelFormat format)
        => format == PixelFormats.Indexed2 || format == PixelFormats.Indexed4;

    #region ToWriteableBitmap

    /// <summary>
    /// Converts Mat to WriteableBitmap.
    /// The arguments of this method corresponds the consructor of WriteableBitmap.
    /// </summary>
    /// <param name="src">Input Mat</param>
    /// <param name="dpiX">Horizontal dots per inch</param>
    /// <param name="dpiY">Vertical dots per inch</param>
    /// <param name="pf">Pixel format of output WriteableBitmap</param>
    /// <param name="bp">Bitmap palette</param>
    /// <returns>WriteableBitmap</returns>
    public static WriteableBitmap ToWriteableBitmap(this Mat src, double dpiX, double dpiY, PixelFormat pf,
        BitmapPalette? bp)
    {
        ArgumentNullException.ThrowIfNull(src);
        
        var wb = new WriteableBitmap(src.Width, src.Height, dpiX, dpiY, pf, bp);
        ToWriteableBitmap(src, wb);
        return wb;
    }

    /// <summary>
    /// Converts Mat to WriteableBitmap (dpi=96, BitmapPalette=null)
    /// </summary>
    /// <param name="src">Input Mat</param>
    /// <param name="pf">Pixel format of output WriteableBitmap</param>
    /// <returns>WriteableBitmap</returns>
    public static WriteableBitmap ToWriteableBitmap(this Mat src, PixelFormat pf)
    {
        return ToWriteableBitmap(src, 96, 96, pf, null);
    }

    /// <summary>
    /// Converts Mat to WriteableBitmap (dpi=96, BitmapPalette=null)
    /// </summary>
    /// <param name="src">Input Mat</param>
    /// <returns>WriteableBitmap</returns>
    public static WriteableBitmap ToWriteableBitmap(this Mat src)
    {
        ArgumentNullException.ThrowIfNull(src);

        PixelFormat pf = GetOptimumPixelFormats(src.Type());
        Mat swappedMat = SwapChannelsIfNeeded(src);
        try
        {
            return ToWriteableBitmap(swappedMat, 96, 96, pf, null);
        }
        finally
        {
            if (src != swappedMat)
                swappedMat.Dispose();
        }
    }

    /// <summary>
    /// Converts Mat to WriteableBitmap.
    /// This method is more efficient because new instance of WriteableBitmap is not allocated.
    /// </summary>
    /// <param name="src">Input Mat</param>
    /// <param name="dst">Output WriteableBitmap</param>
    public static void ToWriteableBitmap(Mat src, WriteableBitmap dst)
    {
        ArgumentNullException.ThrowIfNull(src);
        ArgumentNullException.ThrowIfNull(dst);
        if (src.Width != dst.PixelWidth || src.Height != dst.PixelHeight)
            throw new ArgumentException("size of src must be equal to size of dst");
        //if (src.Depth != BitDepth.U8)
        //throw new ArgumentException("bit depth of src must be BitDepth.U8", "src");
        if (src.Dims > 2)
            throw new ArgumentException("Mat dimensions must be 2");

        int w = src.Width;
        int h = src.Height;
        int bpp = dst.Format.BitsPerPixel;

        int channels = GetOptimumChannels(dst.Format);
        if (src.Channels() != channels)
        {
            throw new ArgumentException("channels of dst != channels of PixelFormat", nameof(dst));
        }

        if (bpp < 8)
        {
            if (src.ElemSize() != 1)
                throw new ArgumentException("Packed pixels require a byte per sample.", nameof(src));
            int stride = checked((w * bpp + 7) / 8);
            var pixels = new byte[checked(h * stride)];
            int mask = (1 << bpp) - 1;
            bool indexed = IsPackedIndex(dst.Format);
            var rows = src.AsRawRows<byte>();
            for (int y = 0; y < h; y++)
            {
                var row = rows[y];
                for (int x = 0; x < w; x++)
                {
                    int sample = row[x];
                    if (indexed && sample > mask)
                        throw new ArgumentException("Palette index exceeds the pixel bit depth.", nameof(src));
                    if (!indexed)
                        sample = bpp == 1 ? Math.Min(sample, 1) : (sample * mask + 127) / 255;
                    int bit = x * bpp;
                    pixels[y * stride + bit / 8] |= (byte)(sample << (8 - bpp - bit % 8));
                }
            }
            dst.WritePixels(new Int32Rect(0, 0, w, h), pixels, stride, 0);
            GC.KeepAlive(src);
            return;
        }

        if (dst.Format == PixelFormats.Rgb128Float)
        {
            if (src.Type() != MatType.CV_32FC3)
                throw new ArgumentException("Rgb128Float requires CV_32FC3.", nameof(src));
            var pixels = new float[checked(w * 4)];
            var rows = src.AsRawRows<float>();
            for (int y = 0; y < h; y++)
            {
                var row = rows[y];
                for (int x = 0; x < w; x++)
                {
                    pixels[4 * x] = row[3 * x + 2];
                    pixels[4 * x + 1] = row[3 * x + 1];
                    pixels[4 * x + 2] = row[3 * x];
                }
                dst.WritePixels(new Int32Rect(0, y, w, 1), pixels, checked(w * 16), 0);
            }
            GC.KeepAlive(src);
            return;
        }

        if (bpp != src.ElemSize() * 8)
            throw new ArgumentException("Pixel size does not match the source Mat.", nameof(src));

        try
        {
            dst.Lock();
            dst.AddDirtyRect(new Int32Rect(0, 0, dst.PixelWidth, dst.PixelHeight));
            src.CopyPixelsTo(dst.BackBuffer, dst.BackBufferStride);
        }
        finally
        {
            dst.Unlock();
        }
    }

    #endregion

    #region ToMat

    // https://github.com/shimat/opencvsharp_2410/blob/master/src/OpenCvSharp.Extensions/WriteableBitmapConverter_IplImage.cs#L167

    /// <summary>
    /// Converts WriteableBitmap to IplImage
    /// </summary>
    /// <param name="src">Input WriteableBitmap</param>
    /// <returns>IplImage</returns>
    public static Mat ToMat(this WriteableBitmap src)
    {
        ArgumentNullException.ThrowIfNull(src);

        var w = src.PixelWidth;
        var h = src.PixelHeight;
        var matType = GetOptimumType(src.Format);
        var dst = new Mat(new Size(w, h), matType);
        ToMat(src, dst);
        return dst;
    }

    /// <summary>
    /// Converts WriteableBitmap to Mat
    /// </summary>
    /// <param name="src">Input WriteableBitmap</param>
    /// <param name="dst">Output Mat</param>
    public static void ToMat(this WriteableBitmap src, Mat dst)
    {
        ArgumentNullException.ThrowIfNull(src);
        ArgumentNullException.ThrowIfNull(dst);
        if (src.PixelWidth != dst.Width || src.PixelHeight != dst.Height)
            throw new ArgumentException("size of src must be equal to size of dst");
        //if (dst.Depth != BitDepth.U8)
        //    throw new ArgumentException("bit depth of dst must be BitDepth.U8", "dst");

        if (src.Format.BitsPerPixel < 8 || src.Format == PixelFormats.Rgb128Float)
        {
            BitmapSourceConverter.ToMat(src, dst);
            return;
        }
        if (dst.Channels() != GetOptimumChannels(src.Format) || dst.ElemSize() * 8 != src.Format.BitsPerPixel)
            throw new ArgumentException("Pixel size or channel count does not match the destination Mat.", nameof(dst));

        // For 8bpp and above, read directly from the WriteableBitmap's buffer and copy
        try
        {
            src.Lock();
            dst.CopyPixelsFrom(src.BackBuffer, src.BackBufferStride);
        }
        finally
        {
            src.Unlock();
        }
    }

    #endregion
}
#endif
