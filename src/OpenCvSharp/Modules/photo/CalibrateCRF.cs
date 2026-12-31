using OpenCvSharp.Internal;

namespace OpenCvSharp;

/// <summary>
/// The base class for camera response calibration algorithms.
/// </summary>
// ReSharper disable once InconsistentNaming
public abstract class CalibrateCRF : Algorithm
{
    /// <inheritdoc />
    protected CalibrateCRF(IntPtr smartPtr, IntPtr rawPtr, Action<IntPtr> release)
        : base(smartPtr, rawPtr, release) { }

    /// <summary>
    /// Recovers inverse camera response.
    /// </summary>
    /// <param name="src">vector of input images</param>
    /// <param name="dst">256x1 matrix with inverse camera response function</param>
    /// <param name="times">vector of exposure time values for each image</param>
    public virtual void Process(IEnumerable<Mat> src, OutputArray dst, IEnumerable<float> times)
    {
        ArgumentNullException.ThrowIfNull(src);
        ArgumentNullException.ThrowIfNull(times);

        var srcMats = src as Mat[] ?? [.. src];
        var srcArray = srcMats.Select(x => x.CvPtr).ToArray();
        var timesArray = times.ToArray();
        if (srcArray.Length != timesArray.Length)
            throw new OpenCvSharpException("src.Count() != times.Count");

        NativeMethods.HandleException(
            NativeMethods.photo_CalibrateCRF_process(Handle, srcArray, srcArray.Length, dst.Proxy, timesArray));

        GC.KeepAlive(srcMats);
        GC.KeepAlive(dst.Source);
    }
}
