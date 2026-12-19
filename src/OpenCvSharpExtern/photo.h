#pragma once

#ifndef NO_PHOTO

// ReSharper disable IdentifierTypo
// ReSharper disable CppInconsistentNaming
// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile

#include "include_opencv.h"


CVAPI(ExceptionStatus) photo_inpaint(
    const interop::InputArrayProxy* src,
    const interop::InputArrayProxy* inpaintMask,
    const interop::OutputArrayProxy* dst,
    double inpaintRadius,
    int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::inpaint(InProxy(targets, *src), InProxy(targets, *inpaintMask), bound_dst, inpaintRadius, flags);
    });
}

CVAPI(ExceptionStatus) photo_fastNlMeansDenoising(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    float h,
    int templateWindowSize,
    int searchWindowSize)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::fastNlMeansDenoising(InProxy(targets, *src), bound_dst, h, templateWindowSize, searchWindowSize);
    });
}

CVAPI(ExceptionStatus) photo_fastNlMeansDenoisingColored(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    float h,
    float hColor,
    int templateWindowSize,
    int searchWindowSize)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::fastNlMeansDenoisingColored(InProxy(targets, *src), bound_dst, h, hColor, templateWindowSize, searchWindowSize);
    });
}

CVAPI(ExceptionStatus) photo_fastNlMeansDenoisingMulti(
    cv::Mat **srcImgs,
    int srcImgsLength,
    const interop::OutputArrayProxy* dst,
    int imgToDenoiseIndex,
    int temporalWindowSize,
    float h,
    int templateWindowSize,
    int searchWindowSize)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);

        std::vector<cv::Mat> srcImgsVec(srcImgsLength);
        for (int i = 0; i < srcImgsLength; i++)
            srcImgsVec[i] = *srcImgs[i];

        cv::fastNlMeansDenoisingMulti(
            srcImgsVec, bound_dst, imgToDenoiseIndex, temporalWindowSize, h, templateWindowSize, searchWindowSize);
    });
}

CVAPI(ExceptionStatus) photo_fastNlMeansDenoisingColoredMulti(
    cv::Mat**srcImgs,
    int srcImgsLength,
    const interop::OutputArrayProxy* dst,
    int imgToDenoiseIndex,
    int temporalWindowSize,
    float h,
    float hColor,
    int templateWindowSize,
    int searchWindowSize)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);

        std::vector<cv::Mat> srcImgsVec(srcImgsLength);
        for (int i = 0; i < srcImgsLength; i++)
            srcImgsVec[i] = *srcImgs[i];

        cv::fastNlMeansDenoisingColoredMulti(
            srcImgsVec, bound_dst, imgToDenoiseIndex, temporalWindowSize, h, hColor, templateWindowSize, searchWindowSize);
    });
}

CVAPI(ExceptionStatus) photo_denoise_TVL1_Output(
    cv::Mat **observations,
    int observationsSize,
    const interop::OutputArrayProxy* result,
    double lambda,
    int niters)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_result = targets(*result);
        std::vector<cv::Mat> observationsVec(observationsSize);
        for (int i = 0; i < observationsSize; i++)
        {
            observationsVec[i] = targets.input(*observations[i]);
        }
        cv::denoise_TVL1(observationsVec, bound_result.getMatRef(), lambda, niters);
    });
}



CVAPI(ExceptionStatus) photo_decolor(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* grayscale,
    const interop::OutputArrayProxy* color_boost)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_grayscale = targets(*grayscale);
        auto bound_color_boost = targets(*color_boost);
        cv::decolor(InProxy(targets, *src), bound_grayscale, bound_color_boost);
    });
}

CVAPI(ExceptionStatus) photo_seamlessClone(
    const interop::InputArrayProxy* src,
    const interop::InputArrayProxy* dst,
    const interop::InputArrayProxy* mask,
    interop::Point p,
    const interop::OutputArrayProxy* blend,
    int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_blend = targets(*blend);
        cv::seamlessClone(InProxy(targets, *src), InProxy(targets, *dst), InProxy(targets, *mask), cpp(p), bound_blend, flags);
    });
}

CVAPI(ExceptionStatus) photo_colorChange(
    const interop::InputArrayProxy* src,
    const interop::InputArrayProxy* mask,
    const interop::OutputArrayProxy* dst,
    float red_mul,
    float green_mul,
    float blue_mul)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::colorChange(InProxy(targets, *src), InProxy(targets, *mask), bound_dst, red_mul, green_mul, blue_mul);
    });
}

CVAPI(ExceptionStatus) photo_illuminationChange(
    const interop::InputArrayProxy* src,
    const interop::InputArrayProxy* mask,
    const interop::OutputArrayProxy* dst,
    float alpha,
    float beta = 0.4f)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::illuminationChange(InProxy(targets, *src), InProxy(targets, *mask), bound_dst, alpha, beta);
    });
}

CVAPI(ExceptionStatus) photo_textureFlattening(
    const interop::InputArrayProxy* src,
    const interop::InputArrayProxy* mask,
    const interop::OutputArrayProxy* dst,
    float low_threshold,
    float high_threshold,
    int kernel_size)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::textureFlattening(InProxy(targets, *src), InProxy(targets, *mask), bound_dst, low_threshold, high_threshold, kernel_size);
    });
}

CVAPI(ExceptionStatus) photo_edgePreservingFilter(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int flags,
    float sigma_s,
    float sigma_r)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::edgePreservingFilter(InProxy(targets, *src), bound_dst, flags, sigma_s, sigma_r);
    });
}

CVAPI(ExceptionStatus) photo_detailEnhance(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    float sigma_s,
    float sigma_r)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::detailEnhance(InProxy(targets, *src), bound_dst, sigma_s, sigma_r);
    });
}

CVAPI(ExceptionStatus) photo_pencilSketch(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst1,
    const interop::OutputArrayProxy* dst2,
    float sigma_s,
    float sigma_r,
    float shade_factor)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst1 = targets(*dst1);
        auto bound_dst2 = targets(*dst2);
        cv::pencilSketch(InProxy(targets, *src), bound_dst1, bound_dst2, sigma_s, sigma_r, shade_factor);
    });
}

CVAPI(ExceptionStatus) photo_stylization(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    float sigma_s,
    float sigma_r)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::stylization(InProxy(targets, *src), bound_dst, sigma_s, sigma_r);
    });
}

#endif // NO_PHOTO
