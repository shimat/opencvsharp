using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#pragma warning disable 1591
#pragma warning disable CA1401 // P/Invokes should not be visible
#pragma warning disable CA1720 // Identifiers should not contain type names
#pragma warning disable IDE1006 // Naming style

namespace OpenCvSharp.Internal;

partial class NativeMethods
{
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_new(
        out IntPtr returnValue);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_delete(
        IntPtr obj);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_setWeights(
        OpenCvSafeHandle obj,
        float weight_non_edge, float weight_gradient_direction, float weight_gradient_magnitude);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_setGradientMagnitudeMaxLimit(
        OpenCvSafeHandle obj,
        float gradient_magnitude_threshold_max);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_setEdgeFeatureZeroCrossingParameters(
        OpenCvSafeHandle obj,
        float gradient_magnitude_min_value);


    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_setEdgeFeatureCannyParameters(
        OpenCvSafeHandle obj,
        double threshold1, double threshold2,
        int apertureSize, int L2gradient);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_applyImage(
        OpenCvSafeHandle obj,
        in InputArrayProxy image);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_applyImageFeatures(
        OpenCvSafeHandle obj,
        in InputArrayProxy non_edge,
        in InputArrayProxy gradient_direction,
        in InputArrayProxy gradient_magnitude,
        in InputArrayProxy image);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_buildMap(
        OpenCvSafeHandle obj,
        Point sourcePt);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial ExceptionStatus imgproc_segmentation_IntelligentScissorsMB_getContour(
        OpenCvSafeHandle obj,
        Point targetPt, in OutputArrayProxy contour, int backward);
}
