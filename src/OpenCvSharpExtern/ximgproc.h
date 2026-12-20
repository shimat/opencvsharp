#pragma once

// OpenCV 5: kept available in every profile (including slim); see include_opencv.h.

// ReSharper disable IdentifierTypo
// ReSharper disable CppInconsistentNaming
// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile

#include "include_opencv.h"

CVAPI(ExceptionStatus) ximgproc_niBlackThreshold(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    double maxValue,
    int type,
    int blockSize,
    double k,
    int binarizationMethod,
    double r)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::niBlackThreshold(InProxy(targets, *src), bound_dst, maxValue, type, blockSize, k, binarizationMethod, r);
    });
}

CVAPI(ExceptionStatus) ximgproc_thinning(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int thinningType)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::thinning(InProxy(targets, *src), bound_dst, thinningType);
    });
}

CVAPI(ExceptionStatus) ximgproc_anisotropicDiffusion(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    float alpha,
    float K,
    int niters)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::anisotropicDiffusion(InProxy(targets, *src), bound_dst, alpha, K, niters);
    });
}

// brightedges.hpp

CVAPI(ExceptionStatus) ximgproc_BrightEdges_Output(
    cv::Mat *original,
    const interop::OutputArrayProxy* edgeview,
    int contrast,
    int shortrange,
    int longrange)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_edgeview = targets(*edgeview);
        cv::ximgproc::BrightEdges(targets.input(*original), bound_edgeview.getMatRef(), contrast, shortrange, longrange);
    });
}

// color_match.hpp

CVAPI(ExceptionStatus) ximgproc_createQuaternionImage(const interop::InputArrayProxy* img, const interop::OutputArrayProxy* qimg)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_qimg = targets(*qimg);
        cv::ximgproc::createQuaternionImage(InProxy(targets, *img), bound_qimg);
    });
}

CVAPI(ExceptionStatus) ximgproc_qconj(const interop::InputArrayProxy* qimg, const interop::OutputArrayProxy* qcimg)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_qcimg = targets(*qcimg);
        cv::ximgproc::qconj(InProxy(targets, *qimg), bound_qcimg);
    });
}

CVAPI(ExceptionStatus) ximgproc_qunitary(const interop::InputArrayProxy* qimg, const interop::OutputArrayProxy* qnimg)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_qnimg = targets(*qnimg);
        cv::ximgproc::qunitary(InProxy(targets, *qimg), bound_qnimg);
    });
}

CVAPI(ExceptionStatus) ximgproc_qmultiply(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::qmultiply(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst);
    });
}

CVAPI(ExceptionStatus) ximgproc_qdft(
    const interop::InputArrayProxy* img,
    const interop::OutputArrayProxy* qimg,
    int flags,
    int sideLeft)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_qimg = targets(*qimg);
        cv::ximgproc::qdft(InProxy(targets, *img), bound_qimg, flags, sideLeft != 0);
    });
}

CVAPI(ExceptionStatus) ximgproc_colorMatchTemplate(
    const interop::InputArrayProxy* img,
    const interop::InputArrayProxy* templ,
    const interop::OutputArrayProxy* result)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_result = targets(*result);
        cv::ximgproc::colorMatchTemplate(InProxy(targets, *img), InProxy(targets, *templ), bound_result);
    });
}

// deriche_filter.hpp

CVAPI(ExceptionStatus) ximgproc_GradientDericheY(
    const interop::InputArrayProxy* op,
    const interop::OutputArrayProxy* dst,
    double alpha,
    double omega)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::GradientDericheY(InProxy(targets, *op), bound_dst, alpha, omega);
    });
}

CVAPI(ExceptionStatus) ximgproc_GradientDericheX(
    const interop::InputArrayProxy* op,
    const interop::OutputArrayProxy* dst,
    double alpha,
    double omega)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::GradientDericheX(InProxy(targets, *op), bound_dst, alpha, omega);
    });
}

// edgepreserving_filter.hpp

CVAPI(ExceptionStatus) ximgproc_edgePreservingFilter(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int d,
    double threshold)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::edgePreservingFilter(InProxy(targets, *src), bound_dst, d, threshold);
    });
}

// estimated_covariance.hpp

CVAPI(ExceptionStatus) ximgproc_covarianceEstimation(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int windowRows,
    int windowCols)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::covarianceEstimation(InProxy(targets, *src), bound_dst, windowRows, windowCols);
    });
}

// fast_hough_transform.hpp

CVAPI(ExceptionStatus) ximgproc_FastHoughTransform(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int dstMatDepth,
    int angleRange,
    int op,
    int makeSkew)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::FastHoughTransform(InProxy(targets, *src), bound_dst, dstMatDepth, angleRange, op, makeSkew);
    });
}

CVAPI(ExceptionStatus) ximgproc_HoughPoint2Line(
    interop::Point houghPoint,
    const interop::InputArrayProxy* srcImgInfo,
    int angleRange,
    int makeSkew,
    int rules,
    interop::Vec4i* returnValue)
{
    return cvTry([&] {
        *returnValue = c(cv::ximgproc::HoughPoint2Line(cpp(houghPoint), InProxy(*srcImgInfo), angleRange, makeSkew, rules));
    });
}

// find_ellipses.hpp

CVAPI(ExceptionStatus) ximgproc_findEllipses(
    const interop::InputArrayProxy* image,
    const interop::OutputArrayProxy* ellipses,
    float scoreThreshold,
    float reliabilityThreshold,
    float centerDistanceThreshold)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_ellipses = targets(*ellipses);
        cv::ximgproc::findEllipses(InProxy(targets, *image), bound_ellipses, scoreThreshold, reliabilityThreshold, centerDistanceThreshold);
    });
}

// paillou_filter.hpp

CVAPI(ExceptionStatus) ximgproc_GradientPaillouY(
    const interop::InputArrayProxy* op,
    const interop::OutputArrayProxy* dst,
    double alpha,
    double omega)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::GradientPaillouY(InProxy(targets, *op), bound_dst, alpha, omega);
    });
}

CVAPI(ExceptionStatus) ximgproc_GradientPaillouX(
    const interop::InputArrayProxy* op,
    const interop::OutputArrayProxy* dst,
    double alpha,
    double omega)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::GradientPaillouX(InProxy(targets, *op), bound_dst, alpha, omega);
    });
}

// peilin.hpp

CVAPI(ExceptionStatus) ximgproc_PeiLinNormalization_Mat23d(const interop::InputArrayProxy* I, double *returnValue)
{
    return cvTry([&] {
        auto ret = cv::ximgproc::PeiLinNormalization(InProxy(*I));
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 3; ++c)
            {
                returnValue[r * 3 + c] = ret(r, c);
            }
        }
    });
}

CVAPI(ExceptionStatus) ximgproc_PeiLinNormalization_OutputArray(const interop::InputArrayProxy* I, const interop::OutputArrayProxy* T)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_T = targets(*T);
        cv::ximgproc::PeiLinNormalization(InProxy(targets, *I), bound_T);
    });
}

// radon_transform.hpp

CVAPI(ExceptionStatus) ximgproc_RadonTransform(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    double theta,
    double startAngle,
    double endAngle,
    int crop,
    int norm)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::RadonTransform(InProxy(targets, *src), bound_dst, theta, startAngle, endAngle, crop != 0, norm != 0);
    });
}

// run_length_morphology.hpp

CVAPI(ExceptionStatus) ximgproc_rl_threshold(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* rlDest,
    double thresh,
    int type)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_rlDest = targets(*rlDest);
        cv::ximgproc::rl::threshold(InProxy(targets, *src), bound_rlDest, thresh, type);
    });
}

CVAPI(ExceptionStatus) ximgproc_rl_dilate(
    const interop::InputArrayProxy* rlSrc,
    const interop::OutputArrayProxy* rlDest,
    const interop::InputArrayProxy* rlKernel,
    interop::Point anchor)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_rlDest = targets(*rlDest);
        cv::ximgproc::rl::dilate(InProxy(targets, *rlSrc), bound_rlDest, InProxy(targets, *rlKernel), cpp(anchor));
    });
}

CVAPI(ExceptionStatus) ximgproc_rl_erode(
    const interop::InputArrayProxy* rlSrc,
    const interop::OutputArrayProxy* rlDest,
    const interop::InputArrayProxy* rlKernel,
    int bBoundaryOn,
    interop::Point anchor)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_rlDest = targets(*rlDest);
        cv::ximgproc::rl::erode(InProxy(targets, *rlSrc), bound_rlDest, InProxy(targets, *rlKernel), bBoundaryOn != 0, cpp(anchor));
    });
}

CVAPI(ExceptionStatus) ximgproc_rl_getStructuringElement(
    int shape,
    interop::Size ksize,
    cv::Mat *outValue)
{
    return cvTry([&] {
        auto result = cv::ximgproc::rl::getStructuringElement(shape, cpp(ksize));
        result.copyTo(*outValue);
    });
}

CVAPI(ExceptionStatus) ximgproc_rl_paint(
    const interop::InputOutputArrayProxy* image,
    const interop::InputArrayProxy* rlSrc,
    interop::Scalar value)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        cv::ximgproc::rl::paint(bound_image, InProxy(targets, *rlSrc), cpp(value));
    });
}

CVAPI(ExceptionStatus) ximgproc_rl_isRLMorphologyPossible(const interop::InputArrayProxy* rlStructuringElement, int *outValue)
{
    return cvTry([&] {
        *outValue = cv::ximgproc::rl::isRLMorphologyPossible(InProxy(*rlStructuringElement)) ? 1 : 0;
    });
}

CVAPI(ExceptionStatus) ximgproc_rl_createRLEImage(
    interop::Point3i *runs,
    size_t runsLength,
    const interop::OutputArrayProxy* res,
    interop::Size size)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_res = targets(*res);
        std::vector<cv::Point3i> runsVec(runsLength);
        for (size_t i = 0; i < runsLength; i++)
        {
            runsVec[i] = cpp(runs[i]);
        }
        cv::ximgproc::rl::createRLEImage(runsVec, bound_res, cpp(size));
    });
}

CVAPI(ExceptionStatus) ximgproc_rl_morphologyEx(
    const interop::InputArrayProxy* rlSrc,
    const interop::OutputArrayProxy* rlDest,
    int op,
    const interop::InputArrayProxy* rlKernel,
    int bBoundaryOnForErosion,
    interop::Point anchor)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_rlDest = targets(*rlDest);
        cv::ximgproc::rl::morphologyEx(InProxy(targets, *rlSrc), bound_rlDest, op, InProxy(targets, *rlKernel), bBoundaryOnForErosion != 0, cpp(anchor));
    });
}

// weighted_median_filter.hpp

CVAPI(ExceptionStatus) ximgproc_weightedMedianFilter(
    const interop::InputArrayProxy* joint,
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int r,
    double sigma,
    int weightType,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::ximgproc::weightedMedianFilter(InProxy(targets, *joint), InProxy(targets, *src), bound_dst, r, sigma,
            static_cast<cv::ximgproc::WMFWeightType>(weightType), InProxy(targets, *mask));
    });
}

// (no NO_CONTRIB guard: kept in every profile for OpenCV 5)
