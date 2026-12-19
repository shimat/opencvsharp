using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#pragma warning disable 1591
#pragma warning disable CA1401 // P/Invokes should not be visible
#pragma warning disable IDE1006 // Naming style

namespace OpenCvSharp.Internal;

partial class NativeMethods
{
    // ReSharper disable InconsistentNaming

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial ExceptionStatus features_drawKeypoints(
        in InputArrayProxy image, KeyPoint[] keypoints, int keypointsLength,
        in InputOutputArrayProxy outImage, Scalar color, int flags);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial ExceptionStatus features_drawMatches_Output(
        IntPtr img1, KeyPoint[] keypoints1, int keypoints1Length,
        IntPtr img2, KeyPoint[] keypoints2, int keypoints2Length,
        DMatch[] matches1to2, int matches1to2Length, in OutputArrayProxy outImg,
        Scalar matchColor, Scalar singlePointColor,
        byte[]? matchesMask, int matchesMaskLength, int flags);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial ExceptionStatus features_drawMatchesKnn_Output(
        IntPtr img1, KeyPoint[] keypoints1, int keypoints1Length,
        IntPtr img2, KeyPoint[] keypoints2, int keypoints2Length,
        IntPtr[] matches1to2, int matches1to2Size1, int[] matches1to2Size2,
        in OutputArrayProxy outImg, Scalar matchColor, Scalar singlePointColor,
        IntPtr[]? matchesMask, int matchesMaskSize1, int[]? matchesMaskSize2, int flags);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus features_evaluateFeatureDetector(
        IntPtr img1, IntPtr img2, IntPtr H1to2,
        IntPtr keypoints1, IntPtr keypoints2,
        out float repeatability, out int correspCount);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus features_computeRecallPrecisionCurve(
        IntPtr[] matches1to2, int matches1to2Size1, int[] matches1to2Size2,
        IntPtr[] correctMatches1to2Mask, int correctMatches1to2MaskSize1, int[] correctMatches1to2MaskSize2,
        IntPtr recallPrecisionCurve);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus features_getRecall(
        Point2f[] recallPrecisionCurve, int recallPrecisionCurveSize, float l_precision, out float returnValue);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus features_getNearestPoint(
        Point2f[] recallPrecisionCurve, int recallPrecisionCurveSize, float l_precision, out int returnValue);

    #region KeyPointsFilter

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus features_KeyPointsFilter_runByImageBorder(
        IntPtr keypoints, Size imageSize, int borderSize);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus features_KeyPointsFilter_runByKeypointSize(
        IntPtr keypoints, float minSize, float maxSize);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial ExceptionStatus features_KeyPointsFilter_runByPixelsMask(
        IntPtr keypoints, in InputArrayProxy mask);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial ExceptionStatus features_KeyPointsFilter_runByPixelsMask2VectorPoint(
        IntPtr keypoints, IntPtr[] removeFrom, int removeFromSize1, int[] removeFromSize2,
        in InputArrayProxy mask, IntPtr removeFromResult);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus features_KeyPointsFilter_removeDuplicated(
        IntPtr keypoints);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus features_KeyPointsFilter_removeDuplicatedSorted(
        IntPtr keypoints);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus features_KeyPointsFilter_retainBest(
        IntPtr keypoints, int nPoints);

    #endregion
}
