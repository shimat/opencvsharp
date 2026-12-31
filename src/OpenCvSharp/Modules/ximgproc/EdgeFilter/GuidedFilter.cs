using OpenCvSharp.Internal;

// ReSharper disable once CheckNamespace
namespace OpenCvSharp.XImgProc;

/// <summary>
/// Interface for realizations of Guided Filter.
/// </summary>
// ReSharper disable once InconsistentNaming
public class GuidedFilter : Algorithm
{

    /// <summary>
    /// Creates instance by raw pointer
    /// </summary>
    private GuidedFilter(IntPtr smartPtr, IntPtr rawPtr)
        : base(smartPtr, rawPtr, p => NativeMethods.HandleException(NativeMethods.ximgproc_Ptr_GuidedFilter_delete(p)))
    { }

    /// <summary>
    /// Factory method, create instance of GuidedFilter and produce initialization routines.
    /// </summary>
    /// <param name="guide">guided image (or array of images) with up to 3 channels, if it have more then 3
    /// channels then only first 3 channels will be used.</param>
    /// <param name="radius">radius of Guided Filter.</param>
    /// <param name="eps">regularization term of Guided Filter. eps^2 is similar to the sigma in the color
    /// space into bilateralFilter.</param>
    /// <returns></returns>
    public static GuidedFilter Create(
        InputArray guide, int radius, double eps)
    {
        NativeMethods.HandleException(
            NativeMethods.ximgproc_createGuidedFilter(
                guide.Proxy, radius, eps, out var smartPtr));
            
        GC.KeepAlive(guide.Source); 
        NativeMethods.HandleException(NativeMethods.ximgproc_Ptr_GuidedFilter_get(smartPtr, out var rawPtr));
        return new GuidedFilter(smartPtr, rawPtr);
    }

    /// <summary>
    /// Apply Guided Filter to the filtering image.
    /// </summary>
    /// <param name="src">filtering image with any numbers of channels.</param>
    /// <param name="dst">output image.</param>
    /// <param name="dDepth">optional depth of the output image. dDepth can be set to -1, which will be equivalent to src.depth().</param>
    public virtual void Filter(InputArray src, OutputArray dst, int dDepth = -1)
    {
        ThrowIfDisposed();

        NativeMethods.HandleException(
            NativeMethods.ximgproc_GuidedFilter_filter(
                Handle, src.Proxy, dst.Proxy, dDepth));

        GC.KeepAlive(src.Source);
        GC.KeepAlive(dst.Source);
    }
}
