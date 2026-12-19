#pragma once

// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile
// ReSharper disable CppInconsistentNaming
// ReSharper disable CppParameterMayBeConst

#include "include_opencv.h"

CVAPI(ExceptionStatus) imgproc_getGaussianKernel(
    int ksize,
    double sigma,
    int ktype,
    cv::Mat **returnValue)
{
    return cvTry([&] {
        const auto ret = cv::getGaussianKernel(ksize, sigma, ktype);
        *returnValue = new cv::Mat(ret);
    });
}

CVAPI(ExceptionStatus) imgproc_getDerivKernels(
    const interop::OutputArrayProxy* kx,
    const interop::OutputArrayProxy* ky,
    int dx,
    int dy,
    int ksize,
    int normalize,
    int ktype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_kx = targets(*kx);
        auto bound_ky = targets(*ky);
        cv::getDerivKernels(bound_kx, bound_ky, dx, dy, ksize, normalize != 0, ktype);
    });
}

CVAPI(ExceptionStatus) imgproc_getGaborKernel(
    interop::Size ksize,
    double sigma,
    double theta,
    double lambd,
    double gamma,
    double psi,
    int ktype,
    cv::Mat **returnValue)
{
    return cvTry([&] {
        const auto ret = cv::getGaborKernel(cpp(ksize), sigma, theta, lambd, gamma, psi, ktype);
        *returnValue = new cv::Mat(ret);
    });
}

CVAPI(ExceptionStatus) imgproc_getStructuringElement(
    int shape,
    interop::Size ksize,
    interop::Point anchor,
    cv::Mat **returnValue)
{
    return cvTry([&] {
        const auto ret = cv::getStructuringElement(shape, cpp(ksize), cpp(anchor));
        *returnValue = new cv::Mat(ret);
    });
}

CVAPI(ExceptionStatus) imgproc_medianBlur(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int ksize)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::medianBlur(InProxy(targets, *src), bound_dst, ksize);
    });
}

CVAPI(ExceptionStatus) imgproc_GaussianBlur(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    interop::Size ksize,
    double sigmaX,
    double sigmaY,
    int borderType,
    int hint)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::GaussianBlur(InProxy(targets, *src), bound_dst, cpp(ksize), sigmaX, sigmaY, borderType, static_cast<cv::AlgorithmHint>(hint));
    });
}

CVAPI(ExceptionStatus) imgproc_bilateralFilter(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int d,
    double sigmaColor,
    double sigmaSpace,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::bilateralFilter(InProxy(targets, *src), bound_dst, d, sigmaColor, sigmaSpace, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_boxFilter(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int ddepth,
    interop::Size ksize,
    interop::Point anchor,
    int normalize,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::boxFilter(InProxy(targets, *src), bound_dst, ddepth, cpp(ksize), cpp(anchor), normalize != 0, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_sqrBoxFilter(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int ddepth,
    interop::Size ksize,
    interop::Point anchor,
    int normalize,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::sqrBoxFilter(InProxy(targets, *src), bound_dst, ddepth, cpp(ksize), cpp(anchor), normalize != 0, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_blur(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    interop::Size ksize,
    interop::Point anchor,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::blur(InProxy(targets, *src), bound_dst, cpp(ksize), cpp(anchor), borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_stackBlur(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    interop::Size ksize)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::stackBlur(InProxy(targets, *src), bound_dst, cpp(ksize));
    });
}

CVAPI(ExceptionStatus) imgproc_filter2D(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int ddepth,
    const interop::InputArrayProxy* kernel,
    interop::Point anchor,
    double delta,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::filter2D(InProxy(targets, *src), bound_dst, ddepth, InProxy(targets, *kernel), cpp(anchor), delta, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_filter2Dp(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* kernel,
    int anchorX,
    int anchorY,
    int borderType,
    interop::Scalar borderValue,
    int ddepth,
    double scale,
    double shift)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::Filter2DParams params;
        params.anchorX = anchorX;
        params.anchorY = anchorY;
        params.borderType = borderType;
        params.borderValue = cpp(borderValue);
        params.ddepth = ddepth;
        params.scale = scale;
        params.shift = shift;
        cv::filter2D(InProxy(targets, *src), bound_dst, InProxy(targets, *kernel), params);
    });
}

CVAPI(ExceptionStatus) imgproc_sepFilter2D(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int ddepth,
    const interop::InputArrayProxy* kernelX,
    const interop::InputArrayProxy* kernelY,
    interop::Point anchor,
    double delta,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::sepFilter2D(InProxy(targets, *src), bound_dst, ddepth, InProxy(targets, *kernelX), InProxy(targets, *kernelY), cpp(anchor), delta, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_Sobel(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int ddepth,
    int dx,
    int dy,
    int ksize,
    double scale,
    double delta,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::Sobel(InProxy(targets, *src), bound_dst, ddepth, dx, dy, ksize, scale, delta, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_spatialGradient(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dx,
    const interop::OutputArrayProxy* dy,
    int ksize,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dx = targets(*dx);
        auto bound_dy = targets(*dy);
        cv::spatialGradient(InProxy(targets, *src), bound_dx, bound_dy, ksize, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_Scharr(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int ddepth,
    int dx,
    int dy,
    double scale,
    double delta,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::Scharr(InProxy(targets, *src), bound_dst, ddepth, dx, dy, scale, delta, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_Laplacian(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int ddepth,
    int ksize,
    double scale,
    double delta,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::Laplacian(InProxy(targets, *src), bound_dst, ddepth, ksize, scale, delta, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_Canny1(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* edges,
    double threshold1,
    double threshold2,
    int apertureSize,
    int L2gradient)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_edges = targets(*edges);
        cv::Canny(InProxy(targets, *src), bound_edges, threshold1, threshold2, apertureSize, L2gradient != 0);
    });
}

CVAPI(ExceptionStatus) imgproc_Canny2(
    const interop::InputArrayProxy* dx,
    const interop::InputArrayProxy* dy,
    const interop::OutputArrayProxy* edges,
    double threshold1,
    double threshold2,
    int L2gradient = false)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_edges = targets(*edges);
        cv::Canny(InProxy(targets, *dx), InProxy(targets, *dy), bound_edges, threshold1, threshold2, L2gradient != 0);
    });
}

CVAPI(ExceptionStatus) imgproc_cornerMinEigenVal(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int blockSize,
    int ksize,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::cornerMinEigenVal(InProxy(targets, *src), bound_dst, blockSize, ksize, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_cornerHarris(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int blockSize,
    int ksize,
    double k,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::cornerHarris(InProxy(targets, *src), bound_dst, blockSize, ksize, k, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_cornerEigenValsAndVecs(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int blockSize,
    int ksize,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::cornerEigenValsAndVecs(InProxy(targets, *src), bound_dst, blockSize, ksize, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_preCornerDetect(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int ksize,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::preCornerDetect(InProxy(targets, *src), bound_dst, ksize, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_cornerSubPix(
    const interop::InputArrayProxy* image,
    std::vector<cv::Point2f> *corners,
    interop::Size winSize,
    interop::Size zeroZone,
    interop::TermCriteria criteria)
{
    return cvTry([&] {
        cv::cornerSubPix(InProxy(*image), *corners, cpp(winSize), cpp(zeroZone), cpp(criteria));
    });
}

#ifndef OPENCVSHARP_MINIMAL
CVAPI(ExceptionStatus) imgproc_goodFeaturesToTrack(
    const interop::InputArrayProxy* src,
    std::vector<cv::Point2f> *corners,
    int maxCorners,
    double qualityLevel,
    double minDistance,
    const interop::InputArrayProxy* mask,
    int blockSize,
    int useHarrisDetector,
    double k)
{
    return cvTry([&] {
        cv::goodFeaturesToTrack(InProxy(*src), *corners, maxCorners, qualityLevel, minDistance,
            InProxy(*mask), blockSize, useHarrisDetector != 0, k);
    });
}

CVAPI(ExceptionStatus) imgproc_goodFeaturesToTrack_gradientSize(
    const interop::InputArrayProxy* src,
    std::vector<cv::Point2f> *corners,
    int maxCorners,
    double qualityLevel,
    double minDistance,
    const interop::InputArrayProxy* mask,
    int blockSize,
    int gradientSize,
    int useHarrisDetector,
    double k)
{
    return cvTry([&] {
        cv::goodFeaturesToTrack(InProxy(*src), *corners, maxCorners, qualityLevel, minDistance,
            InProxy(*mask), blockSize, gradientSize, useHarrisDetector != 0, k);
    });
}

CVAPI(ExceptionStatus) imgproc_goodFeaturesToTrackWithQuality(
    const interop::InputArrayProxy* src,
    std::vector<cv::Point2f> *corners,
    int maxCorners,
    double qualityLevel,
    double minDistance,
    const interop::InputArrayProxy* mask,
    const interop::OutputArrayProxy* cornersQuality,
    int blockSize,
    int gradientSize,
    int useHarrisDetector,
    double k)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_cornersQuality = targets(*cornersQuality);
        cv::goodFeaturesToTrack(InProxy(targets, *src), *corners, maxCorners, qualityLevel, minDistance,
            InProxy(targets, *mask), bound_cornersQuality, blockSize, gradientSize, useHarrisDetector != 0, k);
    });
}
#endif // OPENCVSHARP_MINIMAL

CVAPI(ExceptionStatus) imgproc_HoughLines(
    const interop::InputArrayProxy* src,
    std::vector<cv::Vec2f> *lines,
    double rho,
    double theta,
    int threshold,
    double srn,
    double stn)
{
    return cvTry([&] {
        cv::HoughLines(InProxy(*src), *lines, rho, theta, threshold, srn, stn);
    });
}

CVAPI(ExceptionStatus) imgproc_HoughLinesP(
    const interop::InputArrayProxy* src,
    std::vector<cv::Vec4i> *lines,
    double rho,
    double theta,
    int threshold,
    double minLineLength,
    double maxLineGap)
{
    return cvTry([&] {
        cv::HoughLinesP(InProxy(*src), *lines, rho, theta, threshold, minLineLength, maxLineGap);
    });
}

CVAPI(ExceptionStatus) imgproc_HoughLinesPointSet(
    const interop::InputArrayProxy* _point,
    const interop::OutputArrayProxy* _lines,
    int lines_max,
    int threshold,
    double min_rho,
    double max_rho,
    double rho_step,
    double min_theta,
    double max_theta,
    double theta_step)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound__lines = targets(*_lines);
        cv::HoughLinesPointSet(InProxy(targets, *_point), bound__lines, lines_max, threshold, min_rho, max_rho, rho_step, min_theta, max_theta, theta_step);
    });
}

CVAPI(ExceptionStatus) imgproc_HoughCircles(
    const interop::InputArrayProxy* src,
    std::vector<cv::Vec3f> *circles,
    int method,
    double dp,
    double minDist,
    double param1,
    double param2,
    int minRadius,
    int maxRadius)
{
    return cvTry([&] {
        cv::HoughCircles(InProxy(*src), *circles, method, dp, minDist, param1, param2, minRadius, maxRadius);
    });
}

CVAPI(ExceptionStatus) imgproc_erode(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* kernel,
    interop::Point anchor,
    int iterations,
    int borderType,
    interop::Scalar borderValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::erode(InProxy(targets, *src), bound_dst, InProxy(targets, *kernel), cpp(anchor), iterations, borderType, cpp(borderValue));
    });
}

CVAPI(ExceptionStatus) imgproc_dilate(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* kernel,
    interop::Point anchor,
    int iterations,
    int borderType,
    interop::Scalar borderValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::dilate(InProxy(targets, *src), bound_dst, InProxy(targets, *kernel), cpp(anchor), iterations, borderType, cpp(borderValue));
    });
}

CVAPI(ExceptionStatus) imgproc_morphologyEx(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int op,
    const interop::InputArrayProxy* kernel,
    interop::Point anchor,
    int iterations,
    int borderType,
    interop::Scalar borderValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::morphologyEx(InProxy(targets, *src), bound_dst, op, InProxy(targets, *kernel), cpp(anchor), iterations, borderType, cpp(borderValue));
    });
}

CVAPI(ExceptionStatus) imgproc_resize(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    interop::Size dsize,
    double fx,
    double fy,
    int interpolation)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::resize(InProxy(targets, *src), bound_dst, cpp(dsize), fx, fy, interpolation);
    });
}

CVAPI(ExceptionStatus) imgproc_warpAffine(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* M,
    interop::Size dsize,
    int flags,
    int borderMode,
    interop::Scalar borderValue,
    int hint)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::warpAffine(InProxy(targets, *src), bound_dst, InProxy(targets, *M), cpp(dsize), flags, borderMode, cpp(borderValue), static_cast<cv::AlgorithmHint>(hint));
    });
}

CVAPI(ExceptionStatus) imgproc_warpPerspective_MisInputArray(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* m,
    interop::Size dsize,
    int flags,
    int borderMode,
    interop::Scalar borderValue,
    int hint)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::warpPerspective(InProxy(targets, *src), bound_dst, InProxy(targets, *m), cpp(dsize), flags, borderMode, cpp(borderValue), static_cast<cv::AlgorithmHint>(hint));
    });
}

CVAPI(ExceptionStatus) imgproc_warpPerspective_MisArray(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    float* m,
    int mRow,
    int mCol,
    interop::Size dsize,
    int flags,
    int borderMode,
    interop::Scalar borderValue,
    int hint)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        const cv::Mat mmat(mRow, mCol, CV_32FC1, m);
        cv::warpPerspective(InProxy(targets, *src), bound_dst, mmat, cpp(dsize), flags, borderMode, cpp(borderValue), static_cast<cv::AlgorithmHint>(hint));
    });
}

CVAPI(ExceptionStatus) imgproc_remap(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* map1,
    const interop::InputArrayProxy* map2,
    int interpolation,
    int borderMode,
    interop::Scalar borderValue,
    int hint)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::remap(InProxy(targets, *src), bound_dst, InProxy(targets, *map1), InProxy(targets, *map2), interpolation, borderMode, cpp(borderValue), static_cast<cv::AlgorithmHint>(hint));
    });
}

CVAPI(ExceptionStatus) imgproc_convertMaps(
    const interop::InputArrayProxy* map1,
    const interop::InputArrayProxy* map2,
    const interop::OutputArrayProxy* dstmap1,
    const interop::OutputArrayProxy* dstmap2,
    int dstmap1type,
    int nnInterpolation)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dstmap1 = targets(*dstmap1);
        auto bound_dstmap2 = targets(*dstmap2);
        cv::convertMaps(InProxy(targets, *map1), InProxy(targets, *map2), bound_dstmap1, bound_dstmap2, dstmap1type, nnInterpolation != 0);
    });
}

CVAPI(ExceptionStatus) imgproc_getRectSubPix(
    const interop::InputArrayProxy* image,
    interop::Size patchSize,
    interop::Point2f center,
    const interop::OutputArrayProxy* patch,
    int patchType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_patch = targets(*patch);
        cv::getRectSubPix(InProxy(targets, *image), cpp(patchSize), cpp(center), bound_patch, patchType);
    });
}

CVAPI(ExceptionStatus) imgproc_warpPolar(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    interop::Size dsize,
    interop::Point2f center,
    double maxRadius,
    int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::warpPolar(InProxy(targets, *src), bound_dst, cpp(dsize), cpp(center), maxRadius, flags);
    });
}

CVAPI(ExceptionStatus) imgproc_integral1(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* sum,
    int sdepth)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_sum = targets(*sum);
        cv::integral(InProxy(targets, *src), bound_sum, sdepth);
    });
}

CVAPI(ExceptionStatus) imgproc_integral2(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* sum,
    const interop::OutputArrayProxy* sqsum,
    int sdepth)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_sum = targets(*sum);
        auto bound_sqsum = targets(*sqsum);
        cv::integral(InProxy(targets, *src), bound_sum, bound_sqsum, sdepth);
    });
}

CVAPI(ExceptionStatus) imgproc_integral3(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* sum,
    const interop::OutputArrayProxy* sqsum,
    const interop::OutputArrayProxy* tilted,
    int sdepth,
    int sqdepth)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_sum = targets(*sum);
        auto bound_sqsum = targets(*sqsum);
        auto bound_tilted = targets(*tilted);
        cv::integral(InProxy(targets, *src), bound_sum, bound_sqsum, bound_tilted, sdepth, sqdepth);
    });
}

CVAPI(ExceptionStatus) imgproc_accumulate(
    const interop::InputArrayProxy* src,
    const interop::InputOutputArrayProxy* dst,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::accumulate(InProxy(targets, *src), bound_dst, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) imgproc_accumulateSquare(
    const interop::InputArrayProxy* src,
    const interop::InputOutputArrayProxy* dst,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::accumulateSquare(InProxy(targets, *src), bound_dst, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) imgproc_accumulateProduct(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::InputOutputArrayProxy* dst,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::accumulateProduct(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) imgproc_accumulateWeighted(
    const interop::InputArrayProxy* src,
    const interop::InputOutputArrayProxy* dst,
    double alpha,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::accumulateWeighted(InProxy(targets, *src), bound_dst, alpha, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) imgproc_phaseCorrelate(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::InputArrayProxy* window,
    double* response,
    interop::Point2d* returnValue)
{
    return cvTry([&] {
        const auto p = cv::phaseCorrelate(InProxy(*src1), InProxy(*src2), InProxy(*window), response);
        *returnValue = { p.x, p.y };
    });
}

CVAPI(ExceptionStatus) imgproc_phaseCorrelateIterative(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    int l2size,
    int maxIters,
    interop::Point2d* returnValue)
{
    return cvTry([&] {
        const auto p = cv::phaseCorrelateIterative(InProxy(*src1), InProxy(*src2), l2size, maxIters);
        *returnValue = { p.x, p.y };
    });
}

CVAPI(ExceptionStatus) imgproc_createHanningWindow(
    const interop::OutputArrayProxy* dst,
    interop::Size winSize,
    int type)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::createHanningWindow(bound_dst, cpp(winSize), type);
    });
}

CVAPI(ExceptionStatus) imgproc_threshold(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    double thresh,
    double maxVal,
    int type,
    double *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        *returnValue = cv::threshold(InProxy(targets, *src), bound_dst, thresh, maxVal, type);
    });
}

CVAPI(ExceptionStatus) imgproc_thresholdWithMask(
    const interop::InputArrayProxy* src,
    const interop::InputOutputArrayProxy* dst,
    const interop::InputArrayProxy* mask,
    double thresh,
    double maxVal,
    int type,
    double *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        *returnValue = cv::thresholdWithMask(InProxy(targets, *src), bound_dst, InProxy(targets, *mask), thresh, maxVal, type);
    });
}

CVAPI(ExceptionStatus) imgproc_adaptiveThreshold(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    double maxValue,
    int adaptiveMethod,
    int thresholdType,
    int blockSize,
    double C)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::adaptiveThreshold(InProxy(targets, *src), bound_dst, maxValue, adaptiveMethod, thresholdType, blockSize, C);
    });
}

CVAPI(ExceptionStatus) imgproc_pyrDown(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    interop::Size dstSize,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::pyrDown(InProxy(targets, *src), bound_dst, cpp(dstSize), borderType);
    });
}
CVAPI(ExceptionStatus) imgproc_pyrUp(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    interop::Size dstSize,
    int borderType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::pyrUp(InProxy(targets, *src), bound_dst, cpp(dstSize), borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_buildPyramid(
    const interop::InputArrayProxy* src,
    std::vector<cv::Mat> *dst,
    int maxlevel,
    int borderType)
{
    return cvTry([&] {
        cv::buildPyramid(InProxy(*src), *dst, maxlevel, borderType);
    });
}

CVAPI(ExceptionStatus) imgproc_calcHist(
    cv::Mat **images,
    int nimages,
    const int* channels,
    const interop::InputArrayProxy* mask,
    const interop::OutputArrayProxy* hist,
    int dims,
    const int* histSize,
    const float** ranges,
    int uniform,
    int accumulate)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_hist = targets(*hist);
        std::vector<cv::Mat> imagesVec(nimages);
        for (auto i = 0; i < nimages; i++)
            imagesVec[i] = *(images[i]);
        cv::calcHist(&imagesVec[0], nimages, channels, InProxy(targets, *mask), bound_hist, dims, histSize, ranges, uniform != 0, accumulate != 0);
    });
}

CVAPI(ExceptionStatus) imgproc_calcBackProject(
    cv::Mat **images,
    int nimages,
    const int* channels,
    const interop::InputArrayProxy* hist,
    const interop::OutputArrayProxy* backProject,
    const float** ranges,
    int uniform)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_backProject = targets(*backProject);
        std::vector<cv::Mat> imagesVec(nimages);
        for (auto i = 0; i < nimages; i++)
            imagesVec[i] = *(images[i]);
        cv::calcBackProject(&imagesVec[0], nimages, channels, InProxy(targets, *hist), bound_backProject, ranges, uniform != 0);
    });
}

CVAPI(ExceptionStatus) imgproc_compareHist(
    const interop::InputArrayProxy* h1,
    const interop::InputArrayProxy* h2,
    int method,
    double *returnValue)
{
    return cvTry([&] {
        *returnValue = cv::compareHist(InProxy(*h1), InProxy(*h2), method);
    });
}

CVAPI(ExceptionStatus) imgproc_equalizeHist(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::equalizeHist(InProxy(targets, *src), bound_dst);
    });
}

CVAPI(ExceptionStatus) imgproc_EMD(
    const interop::InputArrayProxy* signature1,
    const interop::InputArrayProxy* signature2,
    int distType,
    const interop::InputArrayProxy* cost,
    float* lowerBound,
    const interop::OutputArrayProxy* flow,
    float* returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_flow = targets(*flow);
        *returnValue = cv::EMD(InProxy(targets, *signature1), InProxy(targets, *signature2), distType, InProxy(targets, *cost), lowerBound, bound_flow);
    });
}

CVAPI(ExceptionStatus) imgproc_watershed(const interop::InputArrayProxy* image, const interop::InputOutputArrayProxy* markers)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_markers = targets(*markers);
        cv::watershed(InProxy(targets, *image), bound_markers);
    });
}
CVAPI(ExceptionStatus) imgproc_pyrMeanShiftFiltering(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    double sp,
    double sr,
    int maxLevel,
    interop::TermCriteria termCrit)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::pyrMeanShiftFiltering(InProxy(targets, *src), bound_dst, sp, sr, maxLevel, cpp(termCrit));
    });
}
CVAPI(ExceptionStatus) imgproc_grabCut(
    const interop::InputArrayProxy* img,
    const interop::InputOutputArrayProxy* mask,
    interop::Rect rect,
    const interop::InputOutputArrayProxy* bgdModel,
    const interop::InputOutputArrayProxy* fgdModel,
    int iterCount,
    int mode)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mask = targets(*mask);
        auto bound_bgdModel = targets(*bgdModel);
        auto bound_fgdModel = targets(*fgdModel);
        cv::grabCut(InProxy(targets, *img), bound_mask, cpp(rect), bound_bgdModel, bound_fgdModel, iterCount, mode);
    });
}

CVAPI(ExceptionStatus) imgproc_distanceTransformWithLabels(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::OutputArrayProxy* labels,
    int distanceType,
    int maskSize,
    int labelType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        auto bound_labels = targets(*labels);
        cv::distanceTransform(InProxy(targets, *src), bound_dst, bound_labels, distanceType, maskSize, labelType);
    });
}

CVAPI(ExceptionStatus) imgproc_distanceTransform(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int distanceType,
    int maskSize,
    int dstType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::distanceTransform(InProxy(targets, *src), bound_dst, distanceType, maskSize, dstType);
    });
}

CVAPI(ExceptionStatus) imgproc_floodFill1(
    const interop::InputOutputArrayProxy* image,
    interop::Point seedPoint,
    interop::Scalar newVal,
    interop::Rect *rect,
    interop::Scalar loDiff,
    interop::Scalar upDiff,
    int flags,
    int *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        cv::Rect rect0;
        *returnValue = cv::floodFill(bound_image, cpp(seedPoint), cpp(newVal), &rect0, cpp(loDiff), cpp(upDiff), flags);
        *rect = c(rect0);
    });
}
CVAPI(ExceptionStatus) imgproc_floodFill2(
    const interop::InputOutputArrayProxy* image,
    const interop::InputOutputArrayProxy* mask,
    interop::Point seedPoint,
    interop::Scalar newVal,
    interop::Rect *rect,
    interop::Scalar loDiff,
    interop::Scalar upDiff,
    int flags,
    int* returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        auto bound_mask = targets(*mask);
        cv::Rect rect0;
        *returnValue = cv::floodFill(bound_image, bound_mask, cpp(seedPoint), cpp(newVal), &rect0, cpp(loDiff), cpp(upDiff), flags);
        *rect = c(rect0);
    });
}

CVAPI(ExceptionStatus) imgproc_blendLinear(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::InputArrayProxy* weights1,
    const interop::InputArrayProxy* weights2,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::blendLinear(InProxy(targets, *src1), InProxy(targets, *src2), InProxy(targets, *weights1), InProxy(targets, *weights2), bound_dst);
    });
}

CVAPI(ExceptionStatus) imgproc_alphaComposite(
    const interop::InputArrayProxy* overlay,
    const interop::InputArrayProxy* background,
    const interop::OutputArrayProxy* dst,
    int op,
    int premultiplied)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::alphaComposite(InProxy(targets, *overlay), InProxy(targets, *background), bound_dst, op, premultiplied != 0);
    });
}

CVAPI(ExceptionStatus) imgproc_cvtColor(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int code,
    int dstCn,
    int hint)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::cvtColor(InProxy(targets, *src), bound_dst, code, dstCn, static_cast<cv::AlgorithmHint>(hint));
    });
}

CVAPI(ExceptionStatus) imgproc_cvtColorTwoPlane(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    int code,
    int hint)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::cvtColorTwoPlane(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, code, static_cast<cv::AlgorithmHint>(hint));
    });
}

CVAPI(ExceptionStatus) imgproc_demosaicing(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int code,
    int dstCn)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::demosaicing(InProxy(targets, *src), bound_dst, code, dstCn);
    });    
}

CVAPI(ExceptionStatus) imgproc_matchTemplate(
    const interop::InputArrayProxy* image,
    const interop::InputArrayProxy* templ,
    const interop::OutputArrayProxy* result,
    int method,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_result = targets(*result);
        cv::matchTemplate(InProxy(targets, *image), InProxy(targets, *templ), bound_result, method, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) imgproc_connectedComponentsWithAlgorithm(
    const interop::InputArrayProxy* image,
    const interop::OutputArrayProxy* labels,
    int connectivity,
    int ltype,
    int ccltype,
    int* returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_labels = targets(*labels);
        *returnValue = cv::connectedComponents(InProxy(targets, *image), bound_labels, connectivity, ltype, ccltype);
    });
}

CVAPI(ExceptionStatus) imgproc_connectedComponents(
    const interop::InputArrayProxy* image,
    const interop::OutputArrayProxy* labels,
    int connectivity,
    int ltype,
    int *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_labels = targets(*labels);
        *returnValue = cv::connectedComponents(InProxy(targets, *image), bound_labels, connectivity, ltype);
    });
}

CVAPI(ExceptionStatus) imgproc_connectedComponentsWithStatsWithAlgorithm(
    const interop::InputArrayProxy* image,
    const interop::OutputArrayProxy* labels,
    const interop::OutputArrayProxy* stats,
    const interop::OutputArrayProxy* centroids,
    int connectivity,
    int ltype,
    int ccltype,
    int* returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_labels = targets(*labels);
        auto bound_stats = targets(*stats);
        auto bound_centroids = targets(*centroids);
        *returnValue = cv::connectedComponentsWithStats(
                InProxy(targets, *image), bound_labels, bound_stats, bound_centroids, connectivity, ltype, ccltype);
    });
}

CVAPI(ExceptionStatus) imgproc_connectedComponentsWithStats(
    const interop::InputArrayProxy* image,
    const interop::OutputArrayProxy* labels,
    const interop::OutputArrayProxy* stats,
    const interop::OutputArrayProxy* centroids,
    int connectivity,
    int ltype,
    int* returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_labels = targets(*labels);
        auto bound_stats = targets(*stats);
        auto bound_centroids = targets(*centroids);
        *returnValue = cv::connectedComponentsWithStats(
            InProxy(targets, *image), bound_labels, bound_stats, bound_centroids, connectivity, ltype);
    });
}

CVAPI(ExceptionStatus) imgproc_findContours1_vector(
    const interop::InputArrayProxy* image,
    std::vector<std::vector<cv::Point> > *contours,
    std::vector<cv::Vec4i> *hierarchy,
    int mode,
    int method,
    interop::Point offset)
{
    return cvTry([&] {
        cv::findContours(InProxy(*image), *contours, *hierarchy, mode, method, cpp(offset));
    });
}
CVAPI(ExceptionStatus) imgproc_findContours1_OutputArray(
    const interop::InputArrayProxy* image,
    std::vector<cv::Mat> *contours,
    const interop::OutputArrayProxy* hierarchy,
    int mode,
    int method,
    interop::Point offset)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_hierarchy = targets(*hierarchy);
        cv::findContours(InProxy(targets, *image), *contours, bound_hierarchy, mode, method, cpp(offset));
    });
}
CVAPI(ExceptionStatus) imgproc_findContours2_vector(
    const interop::InputArrayProxy* image,
    std::vector<std::vector<cv::Point> > *contours,
    int mode,
    int method,
    interop::Point offset)
{
    return cvTry([&] {
        cv::findContours(InProxy(*image), *contours, mode, method, cpp(offset));
    });
}
CVAPI(ExceptionStatus) imgproc_findContours2_OutputArray(
    const interop::InputArrayProxy* image,
    std::vector<cv::Mat> *contours,
    int mode,
    int method,
    interop::Point offset)
{
    return cvTry([&] {
        cv::findContours(InProxy(*image), *contours, mode, method, cpp(offset));
    });
}

CVAPI(ExceptionStatus) imgproc_findContoursLinkRuns1(
    const interop::InputArrayProxy* image,
    std::vector<std::vector<cv::Point> > *contours,
    std::vector<cv::Vec4i> *hierarchy)
{
    return cvTry([&] {
        cv::findContoursLinkRuns(InProxy(*image), *contours, *hierarchy);
    });
}
CVAPI(ExceptionStatus) imgproc_findContoursLinkRuns2(const interop::InputArrayProxy* image,
                                          std::vector<std::vector<cv::Point> > *contours)
{
    return cvTry([&] {
        cv::findContoursLinkRuns(InProxy(*image), *contours);
    });
}

CVAPI(ExceptionStatus) imgproc_applyColorMap1(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int colorMap)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::applyColorMap(InProxy(targets, *src), bound_dst, colorMap);
    });
}

CVAPI(ExceptionStatus) imgproc_applyColorMap2(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* userColor)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::applyColorMap(InProxy(targets, *src), bound_dst, InProxy(targets, *userColor));
    });    
}

#pragma region Drawing

CVAPI(ExceptionStatus) imgproc_line(
    const interop::InputOutputArrayProxy* img,
    interop::Point pt1,
    interop::Point pt2,
    interop::Scalar color,
    int thickness,
    int lineType,
    int shift)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::line(bound_img, cpp(pt1), cpp(pt2), cpp(color), thickness, lineType, shift);
    });
}

CVAPI(ExceptionStatus) imgproc_arrowedLine(
    const interop::InputOutputArrayProxy* img,
    interop::Point pt1,
    interop::Point pt2,
    interop::Scalar color,
    int thickness,
    int line_type,
    int shift,
    double tipLength)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::arrowedLine(bound_img, cpp(pt1), cpp(pt2), cpp(color), thickness, line_type, shift, tipLength);
    });
}

CVAPI(ExceptionStatus) imgproc_rectangle_InputOutputArray_Point(
    const interop::InputOutputArrayProxy* img,
    interop::Point pt1,
    interop::Point pt2,
    interop::Scalar color,
    int thickness,
    int lineType,
    int shift)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::rectangle(bound_img, cpp(pt1), cpp(pt2), cpp(color), thickness, lineType, shift);
    });
}
CVAPI(ExceptionStatus) imgproc_rectangle_InputOutputArray_Rect(
    const interop::InputOutputArrayProxy* img,
    interop::Rect rect,
    interop::Scalar color,
    int thickness,
    int lineType,
    int shift)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::rectangle(bound_img, cpp(rect), cpp(color), thickness, lineType, shift);
    });
}
CVAPI(ExceptionStatus) imgproc_rectangle_Mat_Point(
    cv::Mat* img,
    interop::Point pt1,
    interop::Point pt2,
    interop::Scalar color,
    int thickness,
    int lineType,
    int shift)
{
    return cvTry([&] {
        cv::rectangle(*img, cpp(pt1), cpp(pt2), cpp(color), thickness, lineType, shift);
    });
}
CVAPI(ExceptionStatus) imgproc_rectangle_Mat_Rect(
    cv::Mat *img,
    interop::Rect rect,
    interop::Scalar color,
    int thickness,
    int lineType,
    int shift)
{
    return cvTry([&] {
        cv::rectangle(*img, cpp(rect), cpp(color), thickness, lineType, shift);
    });
}

CVAPI(ExceptionStatus) imgproc_circle(
    const interop::InputOutputArrayProxy* img,
    interop::Point center,
    int radius,
    interop::Scalar color,
    int thickness,
    int lineType,
    int shift)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::circle(bound_img, cpp(center), radius, cpp(color), thickness, lineType, shift);
    });
}

CVAPI(ExceptionStatus) imgproc_ellipse1(
    const interop::InputOutputArrayProxy* img,
    interop::Point center,
    interop::Size axes,
    double angle,
    double startAngle,
    double endAngle,
    interop::Scalar color,
    int thickness,
    int lineType,
    int shift)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::ellipse(bound_img, cpp(center), cpp(axes), angle, startAngle, endAngle, cpp(color), thickness, lineType, shift);
    });
}
CVAPI(ExceptionStatus) imgproc_ellipse2(
    const interop::InputOutputArrayProxy* img,
    interop::RotatedRect box,
    interop::Scalar color,
    int thickness,
    int lineType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::ellipse(bound_img, cpp(box), cpp(color), thickness, lineType);
    });
}

CVAPI(ExceptionStatus) imgproc_drawMarker(
    const interop::InputOutputArrayProxy* img,
    interop::Point position,
    interop::Scalar color,
    int markerType,
    int markerSize,
    int thickness,
    int lineType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::drawMarker(bound_img, cpp(position), cpp(color), markerType, markerSize, thickness, lineType);
    });
}

CVAPI(ExceptionStatus) imgproc_fillConvexPoly_Mat(
    cv::Mat *img,
    cv::Point *pts,
    int npts,
    interop::Scalar color,
    int lineType,
    int shift)
{
    return cvTry([&] {
        cv::fillConvexPoly(*img, pts, npts, cpp(color), lineType, shift);
    });
}
CVAPI(ExceptionStatus) imgproc_fillConvexPoly_InputOutputArray(
    const interop::InputOutputArrayProxy* img,
    const interop::InputArrayProxy* points,
    interop::Scalar color,
    int lineType,
    int shift)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::fillConvexPoly(bound_img, InProxy(targets, *points), cpp(color), lineType, shift);
    });
}

CVAPI(ExceptionStatus) imgproc_fillPoly_Mat(
    cv::Mat *img,
    const cv::Point **pts,
    const int *npts,
    int ncontours,
    interop::Scalar color,
    int lineType,
    int shift,
    interop::Point offset)
{
    return cvTry([&] {
        cv::fillPoly(*img, pts, npts, ncontours, cpp(color), lineType, shift, cpp(offset));
    });
}
CVAPI(ExceptionStatus) imgproc_fillPoly_InputOutputArray(
    const interop::InputOutputArrayProxy* img,
    const interop::InputArrayProxy* pts,
    interop::Scalar color,
    int lineType,
    int shift,
    interop::Point offset)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::fillPoly(bound_img, InProxy(targets, *pts), cpp(color), lineType, shift, cpp(offset));
    });
}

CVAPI(ExceptionStatus) imgproc_polylines_Mat(
    cv::Mat *img,
    const cv::Point **pts,
    const int *npts,
    int ncontours,
    int isClosed,
    interop::Scalar color,
    int thickness,
    int lineType,
    int shift)
{
    return cvTry([&] {
        cv::polylines(
            *img, pts, npts, ncontours, isClosed != 0, cpp(color), thickness, lineType, shift);
    });
}
CVAPI(ExceptionStatus) imgproc_polylines_InputOutputArray(
    const interop::InputOutputArrayProxy* img,
    const interop::InputArrayProxy* pts,
    int isClosed,
    interop::Scalar color,
    int thickness,
    int lineType,
    int shift)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::polylines(bound_img, InProxy(targets, *pts), isClosed != 0, cpp(color), thickness, lineType, shift);
    });
}

CVAPI(ExceptionStatus) imgproc_drawContours_vector(
    const interop::InputOutputArrayProxy* image,
    cv::Point **contours,
    int contoursSize1,
    int *contoursSize2,
    int contourIdx,
    interop::Scalar color,
    int thickness,
    int lineType,
    cv::Vec4i *hierarchy,
    int hiearchyLength,
    int maxLevel,
    interop::Point offset)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        std::vector<std::vector<cv::Point> > contoursVec;
        for (auto i = 0; i < contoursSize1; i++)
        {
            std::vector<cv::Point> c1(contours[i], contours[i] + contoursSize2[i]);
            contoursVec.push_back(c1);
        }
        std::vector<cv::Vec4i> hierarchyVec;
        if (hierarchy != nullptr)
        {
            hierarchyVec = std::vector<cv::Vec4i>(hierarchy, hierarchy + hiearchyLength);
        }

        cv::drawContours(
            bound_image, contoursVec, contourIdx, cpp(color), thickness, lineType, hierarchyVec, maxLevel, cpp(offset));
    });
}
CVAPI(ExceptionStatus) imgproc_drawContours_InputArray(
    const interop::InputOutputArrayProxy* image,
    cv::Mat **contours,
    int contoursLength,
    int contourIdx,
    interop::Scalar color,
    int thickness,
    int lineType,
    const interop::InputArrayProxy* hierarchy,
    int maxLevel,
    interop::Point offset)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        std::vector<std::vector<cv::Point> > contoursVec(contoursLength);
        for (auto i = 0; i < contoursLength; i++)
            contoursVec[i] = *contours[i];
        cv::drawContours(
            bound_image, contoursVec, contourIdx, cpp(color), thickness, lineType, InProxy(targets, *hierarchy), maxLevel, cpp(offset));
    });
}

CVAPI(ExceptionStatus) imgproc_clipLine1(
    interop::Size imgSize,
    interop::Point *pt1,
    interop::Point *pt2,
    int* returnValue)
{
    return cvTry([&] {
        auto pt1c = cpp(*pt1), pt2c = cpp(*pt2);
        const auto result = cv::clipLine(cpp(imgSize), pt1c, pt2c);
        *pt1 = c(pt1c);
        *pt2 = c(pt2c);
        *returnValue = result ? 1 : 0;
    });
}
CVAPI(ExceptionStatus) imgproc_clipLine2(
    interop::Rect imgRect,
    interop::Point *pt1,
    interop::Point *pt2,
    int* returnValue)
{
    return cvTry([&] {
        auto pt1c = cpp(*pt1), pt2c = cpp(*pt2);
        const auto result = cv::clipLine(cpp(imgRect), pt1c, pt2c);
        *pt1 = c(pt1c);
        *pt2 = c(pt2c);
        *returnValue = result ? 1 : 0;
    });
}

CVAPI(ExceptionStatus) imgproc_ellipse2Poly_int(
    interop::Point center,
    interop::Size axes,
    int angle,
    int arcStart,
    int arcEnd,
    int delta,
    std::vector<cv::Point>* pts)
{
    return cvTry([&] {
        cv::ellipse2Poly(cpp(center), cpp(axes), angle, arcStart, arcEnd, delta, *pts);
    });
}

CVAPI(ExceptionStatus) imgproc_ellipse2Poly_double(
    interop::Point2d center,
    interop::Size2d axes,
    int angle,
    int arcStart,
    int arcEnd,
    int delta,
    std::vector<cv::Point2d>* pts)
{
    return cvTry([&] {
        cv::ellipse2Poly(cpp(center), cpp(axes), angle, arcStart, arcEnd, delta, *pts);
    });
}

CVAPI(ExceptionStatus) imgproc_putText(
    const interop::InputOutputArrayProxy* img,
    const char *text,
    interop::Point org,
    int fontFace,
    double fontScale,
    interop::Scalar color,
    int thickness,
    int lineType,
    int bottomLeftOrigin)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_img = targets(*img);
        cv::putText(bound_img, text, cpp(org), fontFace, fontScale, cpp(color), thickness, lineType, bottomLeftOrigin != 0);
    });
}

CVAPI(ExceptionStatus) imgproc_getTextSize(
    const char *text,
    int fontFace,
    double fontScale,
    int thickness,
    int *baseLine,
    interop::Size *returnValue)
{
    return cvTry([&] {
        *returnValue = c(cv::getTextSize(text, fontFace, fontScale, thickness, baseLine));
    });
}

CVAPI(ExceptionStatus) imgproc_getFontScaleFromHeight(
    int fontFace,
    int pixelHeight,
    int thickness,
    double* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getFontScaleFromHeight(fontFace, pixelHeight, thickness);
    });
}

#pragma endregion
