#pragma once

#include "include_opencv.h"
#include <cstdint>

// ReSharper disable IdentifierTypo
// ReSharper disable CppInconsistentNaming
// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile

#pragma region core.hpp

// Permanent bootstrap signature for every profile. Bump major and reset minor for
// incompatible changes, or bump minor when adding backward-compatible functionality.
CVAPI(void) core_getBindingAbiVersion(int32_t* major, int32_t* minor)
{
    *major = 2;
    *minor = 0;
}

CVAPI(interop::RotatedRect) core_RotatedRect_byThreeVertexPoints(
    interop::Point2f p1, interop::Point2f p2, interop::Point2f p3)
{
    return c(
        cv::RotatedRect(cpp(p1), cpp(p2), cpp(p3)));
}

CVAPI(ExceptionStatus) core_borderInterpolate(int p, int len, int borderType, int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::borderInterpolate(p, len, borderType);
    });
}

CVAPI(ExceptionStatus) core_copyMakeBorder(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int top, int bottom, int left, int right,
    int borderType,
    interop::Scalar value)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::copyMakeBorder(InProxy(targets, *src), bound_dst, top, bottom, left, right, borderType, cpp(value));
    });
}

CVAPI(ExceptionStatus) core_add(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* mask,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::add(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, InProxy(targets, *mask), dtype);
    });
}

CVAPI(ExceptionStatus) core_subtract_InputArray2(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* mask,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::subtract(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, InProxy(targets, *mask), dtype);
    });
}
CVAPI(ExceptionStatus) core_subtract_InputArrayScalar(
    const interop::InputArrayProxy* src1,
    interop::Scalar src2,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* mask,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::subtract(InProxy(targets, *src1), cpp(src2), bound_dst, InProxy(targets, *mask), dtype);
    });
}
CVAPI(ExceptionStatus) core_subtract_ScalarInputArray(
    interop::Scalar src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* mask,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::subtract(cpp(src1), InProxy(targets, *src2), bound_dst, InProxy(targets, *mask), dtype);
    });
}

CVAPI(ExceptionStatus) core_multiply(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    double scale,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::multiply(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, scale, dtype);
    });
}
CVAPI(ExceptionStatus) core_divide1(
    double scale,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::divide(scale, InProxy(targets, *src2), bound_dst, dtype);
    });
}
CVAPI(ExceptionStatus) core_divide2(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    double scale,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::divide(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, scale, dtype);
    });
}

CVAPI(ExceptionStatus) core_scaleAdd(
    const interop::InputArrayProxy* src1,
    double alpha,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::scaleAdd(InProxy(targets, *src1), alpha, InProxy(targets, *src2), bound_dst);
    });
}
CVAPI(ExceptionStatus) core_addWeighted(
    const interop::InputArrayProxy* src1,
    double alpha,
    const interop::InputArrayProxy* src2,
    double beta,
    double gamma,
    const interop::OutputArrayProxy* dst,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::addWeighted(InProxy(targets, *src1), alpha, InProxy(targets, *src2), beta, gamma, bound_dst, dtype);
    });
}

CVAPI(ExceptionStatus) core_convertScaleAbs(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    double alpha,
    double beta)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::convertScaleAbs(InProxy(targets, *src), bound_dst, alpha, beta);
    });
}

CVAPI(ExceptionStatus) core_LUT(
    const interop::InputArrayProxy* src,
    const interop::InputArrayProxy* lut,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::LUT(InProxy(targets, *src), InProxy(targets, *lut), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_sum(const interop::InputArrayProxy* src, interop::Scalar* returnValue)
{
    return cvTry([&] {
        *returnValue = c(cv::sum(InProxy(*src)));
    });
}

CVAPI(ExceptionStatus) core_hasNonZero(const interop::InputArrayProxy* src, int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::hasNonZero(InProxy(*src)) ? 1 : 0;
    });
}

CVAPI(ExceptionStatus) core_countNonZero(const interop::InputArrayProxy* src, int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::countNonZero(InProxy(*src));
    });
}

CVAPI(ExceptionStatus) core_findNonZero(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* idx)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_idx = targets(*idx);
        cv::findNonZero(InProxy(targets, *src), bound_idx);
    });
}

CVAPI(ExceptionStatus) core_mean(
    const interop::InputArrayProxy* src,
    const interop::InputArrayProxy* mask,
    interop::Scalar* returnValue)
{
    return cvTry([&] {
        *returnValue = c(cv::mean(InProxy(*src), InProxy(*mask)));
    });
}

CVAPI(ExceptionStatus) core_meanStdDev_OutputArray(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* mean,
    const interop::OutputArrayProxy* stddev,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mean = targets(*mean);
        auto bound_stddev = targets(*stddev);
        cv::meanStdDev(InProxy(targets, *src), bound_mean, bound_stddev, InProxy(targets, *mask));
    });
}
CVAPI(ExceptionStatus) core_meanStdDev_Scalar(
    const interop::InputArrayProxy* src,
    interop::Scalar* mean,
    interop::Scalar* stddev,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&] {
        cv::Scalar mean0, stddev0;
        cv::meanStdDev(InProxy(*src), mean0, stddev0, InProxy(*mask));
        *mean = c(mean0);
        *stddev = c(stddev0);
    });
}

CVAPI(ExceptionStatus) core_norm1(
    const interop::InputArrayProxy* src1,
    int normType,
    const interop::InputArrayProxy* mask,
    double *returnValue)
{
    return cvTry([&] {
        *returnValue = cv::norm(InProxy(*src1), normType, InProxy(*mask));
    });
}
CVAPI(ExceptionStatus) core_norm2(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    int normType,
    const interop::InputArrayProxy* mask,
    double* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::norm(InProxy(*src1), InProxy(*src2), normType, InProxy(*mask));
    });
}

CVAPI(ExceptionStatus) core_PSNR(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    double R,
    double* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::PSNR(InProxy(*src1), InProxy(*src2), R);
    });
}

CVAPI(ExceptionStatus) core_batchDistance(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dist,
    int dtype,
    const interop::OutputArrayProxy* nidx,
    int normType,
    int K,
    const interop::InputArrayProxy* mask,
    int update,
    int crosscheck)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dist = targets(*dist);
        auto bound_nidx = targets(*nidx);
        cv::batchDistance(
            InProxy(targets, *src1), InProxy(targets, *src2), bound_dist, dtype, bound_nidx, normType, K, InProxy(targets, *mask), update, crosscheck != 0);
    });
}

CVAPI(ExceptionStatus) core_normalize(
    const interop::InputArrayProxy* src,
    const interop::InputOutputArrayProxy* dst,
    double alpha,
    double beta,
    int normType,
    int dtype,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::normalize(InProxy(targets, *src), bound_dst, alpha, beta, normType, dtype, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) core_reduceArgMax(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int axis,
    bool lastIndex)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::reduceArgMax(InProxy(targets, *src), bound_dst, axis, lastIndex);
    });
}

CVAPI(ExceptionStatus) core_reduceArgMin(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int axis,
    bool lastIndex)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::reduceArgMin(InProxy(targets, *src), bound_dst, axis, lastIndex);
    });
}

CVAPI(ExceptionStatus) core_minMaxLoc1(const interop::InputArrayProxy* src, double* minVal, double* maxVal)
{
    return cvTry([&] {
        cv::minMaxLoc(InProxy(*src), minVal, maxVal);
    });
}
CVAPI(ExceptionStatus) core_minMaxLoc2(
    const interop::InputArrayProxy* src,
    double* minVal,
    double* maxVal,
    interop::Point* minLoc,
    interop::Point* maxLoc,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&] {
        cv::Point minLoc0, maxLoc0;
        cv::minMaxLoc(InProxy(*src), minVal, maxVal, &minLoc0, &maxLoc0, InProxy(*mask));
        *minLoc = c(minLoc0);
        *maxLoc = c(maxLoc0);
    });
}

CVAPI(ExceptionStatus) core_minMaxIdx1(const interop::InputArrayProxy* src, double* minVal, double* maxVal)
{
    return cvTry([&] {
        cv::minMaxIdx(InProxy(*src), minVal, maxVal);
    });
}
CVAPI(ExceptionStatus) core_minMaxIdx2(
    const interop::InputArrayProxy* src,
    double* minVal,
    double* maxVal,
    int* minIdx,
    int* maxIdx,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&] {
        cv::minMaxIdx(InProxy(*src), minVal, maxVal, minIdx, maxIdx, InProxy(*mask));
    });
}

CVAPI(ExceptionStatus) core_reduce(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int dim,
    int rtype,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::reduce(InProxy(targets, *src), bound_dst, dim, rtype, dtype);
    });
}

CVAPI(ExceptionStatus) core_merge_Output(cv::Mat** mv, uint32_t count, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        std::vector<cv::Mat> vec(static_cast<size_t>(count));
        for (uint32_t i = 0; i < count; i++)
            vec[i] = targets.input(*mv[i]);

        cv::merge(vec, bound_dst.getMatRef());
    });
}

CVAPI(ExceptionStatus) core_split(cv::Mat* src, std::vector<cv::Mat>* mv)
{
    return cvTry([&] {
        cv::split(*src, *mv);
    });
}

CVAPI(ExceptionStatus) core_mixChannels(cv::Mat** src, uint32_t nsrcs, cv::Mat** dst, uint32_t ndsts, int* fromTo, uint32_t npairs)
{
    return cvTry([&] {
        std::vector<cv::Mat> srcVec(static_cast<size_t>(nsrcs));
        std::vector<cv::Mat> dstVec(static_cast<size_t>(ndsts));
        for (uint32_t i = 0; i < nsrcs; i++)
            srcVec[i] = *(src[i]);
        for (uint32_t i = 0; i < ndsts; i++)
            dstVec[i] = *(dst[i]);

        cv::mixChannels(srcVec, dstVec, fromTo, npairs);
    });
}

CVAPI(ExceptionStatus) core_extractChannel(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int coi)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::extractChannel(InProxy(targets, *src), bound_dst, coi);
    });
}

CVAPI(ExceptionStatus) core_insertChannel(const interop::InputArrayProxy* src, const interop::InputOutputArrayProxy* dst, int coi)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::insertChannel(InProxy(targets, *src), bound_dst, coi);
    });
}

CVAPI(ExceptionStatus) core_flip(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int flipCode)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::flip(InProxy(targets, *src), bound_dst, flipCode);
    });
}

CVAPI(ExceptionStatus) core_flipND(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int axis)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::flipND(InProxy(targets, *src), bound_dst, axis);
    });
}

CVAPI(ExceptionStatus) core_broadcast(
    const interop::InputArrayProxy* src, const interop::InputArrayProxy* shape, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::broadcast(InProxy(targets, *src), InProxy(targets, *shape), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_rotate(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int rotateCode)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::rotate(InProxy(targets, *src), bound_dst, rotateCode);
    });
}

CVAPI(ExceptionStatus) core_repeat1(
    const interop::InputArrayProxy* src,
    int ny,
    int nx,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::repeat(InProxy(targets, *src), ny, nx, bound_dst);
    });
}
CVAPI(ExceptionStatus) core_repeat2(cv::Mat* src, int ny, int nx, cv::Mat** returnValue)
{
    return cvTry([&] {
        const cv::Mat ret = cv::repeat(*src, ny, nx);
        *returnValue = new cv::Mat(ret);
    });
}

CVAPI(ExceptionStatus) core_hconcat1(cv::Mat** src, uint32_t nsrc, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        std::vector<cv::Mat> srcVec(static_cast<size_t>(nsrc));
        for (uint32_t i = 0; i < nsrc; i++)
            srcVec[i] = *(src[i]);
        cv::hconcat(&srcVec[0], nsrc, bound_dst);
    });
}
CVAPI(ExceptionStatus) core_hconcat2(const interop::InputArrayProxy* src1, const interop::InputArrayProxy* src2, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::hconcat(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_vconcat1(cv::Mat** src, uint32_t nsrc, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        std::vector<cv::Mat> srcVec(static_cast<size_t>(nsrc));
        for (uint32_t i = 0; i < nsrc; i++)
            srcVec[i] = *(src[i]);
        cv::vconcat(&srcVec[0], nsrc, bound_dst);
    });
}
CVAPI(ExceptionStatus) core_vconcat2(const interop::InputArrayProxy* src1, const interop::InputArrayProxy* src2, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::vconcat(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_bitwise_and(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::bitwise_and(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, InProxy(targets, *mask));
    });
}
CVAPI(ExceptionStatus) core_bitwise_or(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::bitwise_or(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, InProxy(targets, *mask));
    });
}
CVAPI(ExceptionStatus) core_bitwise_xor(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::bitwise_xor(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, InProxy(targets, *mask));
    });
}
CVAPI(ExceptionStatus) core_bitwise_not(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::bitwise_not(InProxy(targets, *src), bound_dst, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) core_absdiff(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::absdiff(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_copyTo(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::copyTo(InProxy(targets, *src), bound_dst, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) core_inRange_InputArray(
    const interop::InputArrayProxy* src,
    const interop::InputArrayProxy* lowerb,
    const interop::InputArrayProxy* upperb,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::inRange(InProxy(targets, *src), InProxy(targets, *lowerb), InProxy(targets, *upperb), bound_dst);
    });
}
CVAPI(ExceptionStatus) core_inRange_Scalar(
    const interop::InputArrayProxy* src,
    interop::Scalar lowerb,
    interop::Scalar upperb,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::inRange(InProxy(targets, *src), cpp(lowerb), cpp(upperb), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_compare(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    int cmpop)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::compare(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, cmpop);
    });
}

CVAPI(ExceptionStatus) core_min1(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        // Named lvalues (not InProxy temporaries): cv::min/max also have a [[nodiscard]] MatExpr(Mat,Mat)
        // overload, and passing InProxy temporaries makes overload resolution pick it (it builds a MatExpr
        // over dangling temporaries -> heap corruption, plus C4834). Binding to named cv::_InputArray
        // lvalues forces the void min(InputArray,InputArray,OutputArray) overload.
        InProxy first(targets, *src1);
        InProxy second(targets, *src2);
        const cv::_InputArray a = first;
        const cv::_InputArray b = second;
        cv::min(a, b, bound_dst);
    });
}
CVAPI(ExceptionStatus) core_min_MatMat_Output(cv::Mat* src1, cv::Mat* src2, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::min(targets.input(*src1), targets.input(*src2), bound_dst.getMatRef());
    });
}
CVAPI(ExceptionStatus) core_min_MatDouble_Output(cv::Mat* src1, double src2, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::min(targets.input(*src1), src2, bound_dst.getMatRef());
    });
}

CVAPI(ExceptionStatus) core_max1(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        // See core_min1: named lvalues force the void max(InputArray,InputArray,OutputArray) overload
        // instead of the [[nodiscard]] MatExpr max(Mat,Mat).
        InProxy first(targets, *src1);
        InProxy second(targets, *src2);
        const cv::_InputArray a = first;
        const cv::_InputArray b = second;
        cv::max(a, b, bound_dst);
    });
}
CVAPI(ExceptionStatus) core_max_MatMat_Output(cv::Mat *src1, const cv::Mat *src2, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::max(targets.input(*src1), targets.input(*src2), bound_dst.getMatRef());
    });
}
CVAPI(ExceptionStatus) core_max_MatDouble_Output(cv::Mat *src1, double src2, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::max(targets.input(*src1), src2, bound_dst.getMatRef());
    });
}

CVAPI(ExceptionStatus) core_sqrt(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::sqrt(InProxy(targets, *src), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_pow_Mat(const interop::InputArrayProxy* src, double power, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::pow(InProxy(targets, *src), power, bound_dst);
    });
}

CVAPI(ExceptionStatus) core_exp_Mat(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::exp(InProxy(targets, *src), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_log_Mat(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::log(InProxy(targets, *src), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_polarToCart(
    const interop::InputArrayProxy* magnitude,
    const interop::InputArrayProxy* angle,
    const interop::OutputArrayProxy* x,
    const interop::OutputArrayProxy* y,
    int angleInDegrees)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_x = targets(*x);
        auto bound_y = targets(*y);
        cv::polarToCart(InProxy(targets, *magnitude), InProxy(targets, *angle), bound_x, bound_y, angleInDegrees != 0);
    });
}

CVAPI(ExceptionStatus) core_cartToPolar(
    const interop::InputArrayProxy* x,
    const interop::InputArrayProxy* y,
    const interop::OutputArrayProxy* magnitude,
    const interop::OutputArrayProxy* angle,
    int angleInDegrees)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_magnitude = targets(*magnitude);
        auto bound_angle = targets(*angle);
        cv::cartToPolar(InProxy(targets, *x), InProxy(targets, *y), bound_magnitude, bound_angle, angleInDegrees != 0);
    });
}

CVAPI(ExceptionStatus) core_phase(
    const interop::InputArrayProxy* x,
    const interop::InputArrayProxy* y,
    const interop::OutputArrayProxy* angle,
    int angleInDegrees)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_angle = targets(*angle);
        cv::phase(InProxy(targets, *x), InProxy(targets, *y), bound_angle, angleInDegrees != 0);
    });
}

CVAPI(ExceptionStatus) core_magnitude_Mat(
    const interop::InputArrayProxy* x,
    const interop::InputArrayProxy* y,
    const interop::OutputArrayProxy* magnitude)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_magnitude = targets(*magnitude);
        cv::magnitude(InProxy(targets, *x), InProxy(targets, *y), bound_magnitude);
    });
}

CVAPI(ExceptionStatus) core_checkRange(
    const interop::InputArrayProxy* a,
    int quiet,
    interop::Point* pos,
    double minVal,
    double maxVal,
    int* returnValue)
{
    return cvTry([&] {
        cv::Point pos0;
        *returnValue = cv::checkRange(InProxy(*a), quiet != 0, &pos0, minVal, maxVal);
        *pos = c(pos0);
    });
}

CVAPI(ExceptionStatus) core_patchNaNs(const interop::InputOutputArrayProxy* a, double val)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_a = targets(*a);
        cv::patchNaNs(bound_a, val);
    });
}

CVAPI(ExceptionStatus) core_finiteMask(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mask = targets(*mask);
        cv::finiteMask(InProxy(targets, *src), bound_mask);
    });
}

CVAPI(ExceptionStatus) core_gemm(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    double alpha,
    const interop::InputArrayProxy* src3,
    double gamma,
    const interop::OutputArrayProxy* dst,
    int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::gemm(InProxy(targets, *src1), InProxy(targets, *src2), alpha, InProxy(targets, *src3), gamma, bound_dst, flags);
    });
}

CVAPI(ExceptionStatus) core_mulTransposed(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int aTa,
    const interop::InputArrayProxy* delta,
    double scale,
    int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::mulTransposed(InProxy(targets, *src), bound_dst, aTa != 0, InProxy(targets, *delta), scale, dtype);
    });
}

CVAPI(ExceptionStatus) core_transpose(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::transpose(InProxy(targets, *src), bound_dst);
    });
}

static std::vector<int> makeIntVector(const int* values, int count)
{
    if (count == 0)
        return {};
    return std::vector<int>(values, values + count);
}

CVAPI(ExceptionStatus) core_transposeND(
    const interop::InputArrayProxy* src, const int* order, int orderLength, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::transpose(InProxy(targets, *src), makeIntVector(order, orderLength), bound_dst);
    });
}

static std::vector<cv::Mat> makeMatVector(const cv::Mat* const* src, int count)
{
    std::vector<cv::Mat> mats(static_cast<size_t>(count));
    for (int i = 0; i < count; ++i)
        mats[i] = *src[i];
    return mats;
}

CVAPI(ExceptionStatus) core_concat(
    const cv::Mat* const* src, int count, int axis, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::concat(makeMatVector(src, count), axis, bound_dst);
    });
}

CVAPI(ExceptionStatus) core_texpr(
    const char* expression, const cv::Mat* const* inputs, int count, std::vector<cv::Mat>* outputs)
{
    return cvTry([&] {
        cv::texpr(expression, makeMatVector(inputs, count), *outputs);
    });
}

CVAPI(ExceptionStatus) core_splitND(
    const interop::InputArrayProxy* src, int axis, const int* sizes, int count, std::vector<cv::Mat>* dst)
{
    return cvTry([&] {
        cv::split(InProxy(*src), axis, makeIntVector(sizes, count), *dst);
    });
}

CVAPI(ExceptionStatus) core_slice(
    const interop::InputArrayProxy* src, const int* starts, int startCount, const int* ends, int endCount,
    const int* steps, int stepCount, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::slice(InProxy(targets, *src), makeIntVector(starts, startCount), makeIntVector(ends, endCount),
            makeIntVector(steps, stepCount), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_repeatND(
    const interop::InputArrayProxy* src, const int* repeats, int count, const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::repeat(InProxy(targets, *src), makeIntVector(repeats, count), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_squeeze(
    const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, const int* axes, int count)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::squeeze(InProxy(targets, *src), bound_dst, makeIntVector(axes, count));
    });
}

CVAPI(ExceptionStatus) core_unsqueeze(
    const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, const int* axes, int count)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::unsqueeze(InProxy(targets, *src), bound_dst, makeIntVector(axes, count));
    });
}

CVAPI(ExceptionStatus) core_flatten(
    const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int startAxis, int endAxis)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::flatten(InProxy(targets, *src), bound_dst, startAxis, endAxis);
    });
}

CVAPI(ExceptionStatus) core_reshape(
    const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, const int* shape, int count, int allowZero)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::reshape(InProxy(targets, *src), bound_dst, makeIntVector(shape, count), allowZero != 0);
    });
}

CVAPI(ExceptionStatus) core_reduceND(
    const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst,
    int rtype, const int* axes, int count, int keepDims, int dtype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::reduce(InProxy(targets, *src), bound_dst, cv::ReduceParams(rtype, makeIntVector(axes, count), keepDims != 0, dtype));
    });
}

CVAPI(ExceptionStatus) core_transform(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* m)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::transform(InProxy(targets, *src), bound_dst, InProxy(targets, *m));
    });
}

CVAPI(ExceptionStatus) core_perspectiveTransform(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* m)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::perspectiveTransform(InProxy(targets, *src), bound_dst, InProxy(targets, *m));
    });
}
CVAPI(ExceptionStatus) core_perspectiveTransform_Point2f(cv::Point2f *src, int srcLength, cv::Point2f *dst, int dstLength, const interop::InputArrayProxy* m)
{
    return cvTry([&] {
        const std::vector<cv::Point2f> srcVector(src, src + srcLength);
        std::vector<cv::Point2f> dstVector(dst, dst + dstLength);
        cv::perspectiveTransform(srcVector, dstVector, InProxy(*m));
    });
}
CVAPI(ExceptionStatus) core_perspectiveTransform_Point2d(cv::Point2d *src, int srcLength, cv::Point2d *dst, int dstLength, const interop::InputArrayProxy* m)
{
    return cvTry([&] {
        const std::vector<cv::Point2d> srcVector(src, src + srcLength);
        std::vector<cv::Point2d> dstVector(dst, dst + dstLength);
        cv::perspectiveTransform(srcVector, dstVector, InProxy(*m));
    });
}
CVAPI(ExceptionStatus) core_perspectiveTransform_Point3f(cv::Point3f *src, int srcLength, cv::Point3f *dst, int dstLength, const interop::InputArrayProxy* m)
{
    return cvTry([&] {
        const std::vector<cv::Point3f> srcVector(src, src + srcLength);
        std::vector<cv::Point3f> dstVector(dst, dst + dstLength);
        cv::perspectiveTransform(srcVector, dstVector, InProxy(*m));
    });
}
CVAPI(ExceptionStatus) core_perspectiveTransform_Point3d(cv::Point3d *src, int srcLength, cv::Point3d *dst, int dstLength, const interop::InputArrayProxy* m)
{
    return cvTry([&] {
        const std::vector<cv::Point3d> srcVector(src, src + srcLength);
        std::vector<cv::Point3d> dstVector(dst, dst + dstLength);
        cv::perspectiveTransform(srcVector, dstVector, InProxy(*m));
    });
}

CVAPI(ExceptionStatus) core_completeSymm(const interop::InputOutputArrayProxy* mtx, int lowerToUpper)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mtx = targets(*mtx);
        cv::completeSymm(bound_mtx, lowerToUpper != 0);
    });
}

CVAPI(ExceptionStatus) core_setIdentity(const interop::InputOutputArrayProxy* mtx, interop::Scalar s)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mtx = targets(*mtx);
        cv::setIdentity(bound_mtx, cpp(s));
    });
}

CVAPI(ExceptionStatus) core_determinant(const interop::InputArrayProxy* mtx, double *returnValue)
{
    return cvTry([&] {
        *returnValue = cv::determinant(InProxy(*mtx));
    });
}

CVAPI(ExceptionStatus) core_trace(const interop::InputArrayProxy* mtx, interop::Scalar *returnValue)
{
    return cvTry([&] {
        *returnValue = c(cv::trace(InProxy(*mtx)));
    });
}

CVAPI(ExceptionStatus) core_invert(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    int flags,
    double *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        *returnValue = cv::invert(InProxy(targets, *src), bound_dst, flags);
    });
}

CVAPI(ExceptionStatus) core_solve(
    const interop::InputArrayProxy* src1,
    const interop::InputArrayProxy* src2,
    const interop::OutputArrayProxy* dst,
    int flags,
    int *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        *returnValue = cv::solve(InProxy(targets, *src1), InProxy(targets, *src2), bound_dst, flags);
    });
}

CVAPI(ExceptionStatus) core_solveLP(
    const interop::InputArrayProxy* Func,
    const interop::InputArrayProxy* Constr,
    const interop::OutputArrayProxy* z,
    int *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_z = targets(*z);
        *returnValue = cv::solveLP(InProxy(targets, *Func), InProxy(targets, *Constr), bound_z);
    });
}

CVAPI(ExceptionStatus) core_linearAssignment(
    const interop::InputArrayProxy* cost,
    std::vector<int>* assignment,
    double costThreshold,
    double* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::linearAssignment(InProxy(*cost), *assignment, costThreshold);
    });
}

CVAPI(ExceptionStatus) core_sort(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::sort(InProxy(targets, *src), bound_dst, flags);
    });
}

CVAPI(ExceptionStatus) core_sortIdx(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::sortIdx(InProxy(targets, *src), bound_dst, flags);
    });
}

CVAPI(ExceptionStatus) core_solveCubic(const interop::InputArrayProxy* coeffs, const interop::OutputArrayProxy* roots, int *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_roots = targets(*roots);
        *returnValue =  cv::solveCubic(InProxy(targets, *coeffs), bound_roots);
    });
}

CVAPI(ExceptionStatus) core_solvePoly(
    const interop::InputArrayProxy* coeffs,
    const interop::OutputArrayProxy* roots,
    int maxIters,
    double *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_roots = targets(*roots);
        *returnValue =  cv::solvePoly(InProxy(targets, *coeffs), bound_roots, maxIters);
    });
}

CVAPI(ExceptionStatus) core_eigen(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* eigenvalues,
    const interop::OutputArrayProxy* eigenvectors,
    int *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_eigenvalues = targets(*eigenvalues);
        auto bound_eigenvectors = targets(*eigenvectors);
        *returnValue = cv::eigen(InProxy(targets, *src), bound_eigenvalues, bound_eigenvectors) ? 1 : 0;
    });
}

CVAPI(ExceptionStatus) core_eigenNonSymmetric(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* eigenvalues,
    const interop::OutputArrayProxy* eigenvectors)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_eigenvalues = targets(*eigenvalues);
        auto bound_eigenvectors = targets(*eigenvectors);
        cv::eigenNonSymmetric(InProxy(targets, *src), bound_eigenvalues, bound_eigenvectors);
    });
}

CVAPI(ExceptionStatus) core_calcCovarMatrix_Mat_Output(cv::Mat **samples, int nsamples, const interop::OutputArrayProxy* covar,
                                     const interop::OutputArrayProxy* mean, int flags, int ctype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_covar = targets(*covar);
        auto bound_mean = targets(*mean);
        std::vector<cv::Mat> samplesVec(nsamples);
        for (int i = 0; i < nsamples; i++)
            samplesVec[i] = targets.input(*samples[i]);

        cv::calcCovarMatrix(&samplesVec[0], nsamples, bound_covar.getMatRef(), bound_mean.getMatRef(), flags, ctype);
    });
}
CVAPI(ExceptionStatus) core_calcCovarMatrix_InputArray(
    const interop::InputArrayProxy* samples,
    const interop::OutputArrayProxy* covar,
    const interop::InputOutputArrayProxy* mean,
    int flags,
    int ctype)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_covar = targets(*covar);
        auto bound_mean = targets(*mean);
        cv::calcCovarMatrix(InProxy(targets, *samples), bound_covar, bound_mean, flags, ctype);
    });
}

CVAPI(ExceptionStatus) core_PCACompute(
    const interop::InputArrayProxy* data,
    const interop::InputOutputArrayProxy* mean,
    const interop::OutputArrayProxy* eigenvectors,
    int maxComponents)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mean = targets(*mean);
        auto bound_eigenvectors = targets(*eigenvectors);
        cv::PCACompute(InProxy(targets, *data), bound_mean, bound_eigenvectors, maxComponents);
    });
}
CVAPI(ExceptionStatus) core_PCACompute2(
    const interop::InputArrayProxy* data,
    const interop::InputOutputArrayProxy* mean,
    const interop::OutputArrayProxy* eigenvectors,
    const interop::OutputArrayProxy* eigenvalues,
    int maxComponents)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mean = targets(*mean);
        auto bound_eigenvectors = targets(*eigenvectors);
        auto bound_eigenvalues = targets(*eigenvalues);
        cv::PCACompute(InProxy(targets, *data), bound_mean, bound_eigenvectors, bound_eigenvalues, maxComponents);
    });
}

CVAPI(ExceptionStatus) core_PCAComputeVar(
    const interop::InputArrayProxy* data,
    const interop::InputOutputArrayProxy* mean,
    const interop::OutputArrayProxy* eigenvectors,
    double retainedVariance)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mean = targets(*mean);
        auto bound_eigenvectors = targets(*eigenvectors);
        cv::PCACompute(InProxy(targets, *data), bound_mean, bound_eigenvectors, retainedVariance);
    });
}
CVAPI(ExceptionStatus) core_PCAComputeVar2(
    const interop::InputArrayProxy* data,
    const interop::InputOutputArrayProxy* mean,
    const interop::OutputArrayProxy* eigenvectors,
    const interop::OutputArrayProxy* eigenvalues,
    double retainedVariance)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mean = targets(*mean);
        auto bound_eigenvectors = targets(*eigenvectors);
        auto bound_eigenvalues = targets(*eigenvalues);
        cv::PCACompute(InProxy(targets, *data), bound_mean, bound_eigenvectors, bound_eigenvalues, retainedVariance);
    });
}

CVAPI(ExceptionStatus) core_PCAProject(
    const interop::InputArrayProxy* data,
    const interop::InputArrayProxy* mean,
    const interop::InputArrayProxy* eigenvectors,
    const interop::OutputArrayProxy* result)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_result = targets(*result);
        cv::PCAProject(InProxy(targets, *data), InProxy(targets, *mean), InProxy(targets, *eigenvectors), bound_result);
    });
}
CVAPI(ExceptionStatus) core_PCABackProject(
    const interop::InputArrayProxy* data,
    const interop::InputArrayProxy* mean,
    const interop::InputArrayProxy* eigenvectors,
    const interop::OutputArrayProxy* result)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_result = targets(*result);
        cv::PCABackProject(InProxy(targets, *data), InProxy(targets, *mean), InProxy(targets, *eigenvectors), bound_result);
    });
}

CVAPI(ExceptionStatus) core_SVDecomp(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* w,
    const interop::OutputArrayProxy* u,
    const interop::OutputArrayProxy* vt,
    int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_w = targets(*w);
        auto bound_u = targets(*u);
        auto bound_vt = targets(*vt);
        cv::SVDecomp(InProxy(targets, *src), bound_w, bound_u, bound_vt, flags);
    });
}

CVAPI(ExceptionStatus) core_SVBackSubst(
    const interop::InputArrayProxy* w,
    const interop::InputArrayProxy* u,
    const interop::InputArrayProxy* vt,
    const interop::InputArrayProxy* rhs,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::SVBackSubst(InProxy(targets, *w), InProxy(targets, *u), InProxy(targets, *vt), InProxy(targets, *rhs), bound_dst);
    });
}

CVAPI(ExceptionStatus) core_Mahalanobis(
    const interop::InputArrayProxy* v1,
    const interop::InputArrayProxy* v2,
    const interop::InputArrayProxy* icovar,
    double *returnValue)
{
    return cvTry([&] {
        *returnValue = cv::Mahalanobis(InProxy(*v1), InProxy(*v2), InProxy(*icovar));
    });
}

CVAPI(ExceptionStatus) core_dft(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int flags, int nonzeroRows)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::dft(InProxy(targets, *src), bound_dst, flags, nonzeroRows);
    });
}

CVAPI(ExceptionStatus) core_idft(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int flags, int nonzeroRows)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::idft(InProxy(targets, *src), bound_dst, flags, nonzeroRows);
    });
}

CVAPI(ExceptionStatus) core_dct(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::dct(InProxy(targets, *src), bound_dst, flags);
    });
}

CVAPI(ExceptionStatus) core_idct(const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst, int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::idct(InProxy(targets, *src), bound_dst, flags);
    });
}

CVAPI(ExceptionStatus) core_mulSpectrums(
    const interop::InputArrayProxy* a,
    const interop::InputArrayProxy* b,
    const interop::OutputArrayProxy* c,
    int flags,
    int conjB)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_c = targets(*c);
        cv::mulSpectrums(InProxy(targets, *a), InProxy(targets, *b), bound_c, flags, conjB != 0);
    });
}

CVAPI(ExceptionStatus) core_divSpectrums(
    const interop::InputArrayProxy* a,
    const interop::InputArrayProxy* b,
    const interop::OutputArrayProxy* c,
    int flags,
    int conjB)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_c = targets(*c);
        cv::divSpectrums(InProxy(targets, *a), InProxy(targets, *b), bound_c, flags, conjB != 0);
    });
}

CVAPI(ExceptionStatus) core_getOptimalDFTSize(int vecsize, int *returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getOptimalDFTSize(vecsize);
    });
}

CVAPI(ExceptionStatus) core_theRNG_get(uint64 *returnValue)
{
    return cvTry([&] {
        cv::RNG &rng = cv::theRNG();
        *returnValue = rng.state;
    });
}

CVAPI(ExceptionStatus) core_theRNG_set(uint64 value)
{
    return cvTry([&] {
        cv::theRNG().state = value;
    });
}

CVAPI(ExceptionStatus) core_randu_InputArray(const interop::InputOutputArrayProxy* dst, const interop::InputArrayProxy* low, const interop::InputArrayProxy* high)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::randu(bound_dst, InProxy(targets, *low), InProxy(targets, *high));
    });
}
CVAPI(ExceptionStatus) core_randu_Scalar(const interop::InputOutputArrayProxy* dst, interop::Scalar low, interop::Scalar high)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::randu(bound_dst, cpp(low), cpp(high));
    });
}

CVAPI(ExceptionStatus) core_randn_InputArray(const interop::InputOutputArrayProxy* dst, const interop::InputArrayProxy* mean, const interop::InputArrayProxy* stddev)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::randn(bound_dst, InProxy(targets, *mean), InProxy(targets, *stddev));
    });
}
CVAPI(ExceptionStatus) core_randn_Scalar(const interop::InputOutputArrayProxy* dst, interop::Scalar mean, interop::Scalar stddev)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::randn(bound_dst, cpp(mean), cpp(stddev));
    });
}

CVAPI(ExceptionStatus) core_randShuffle(const interop::InputOutputArrayProxy* dst, double iterFactor, uint64 *rng)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::RNG rng0;
        if (rng != nullptr)
            rng0.state = *rng;
        cv::randShuffle(bound_dst, iterFactor, &rng0);
        if (rng != nullptr)
            *rng = rng0.state;
    });
}

CVAPI(ExceptionStatus) core_kmeans(
    const interop::InputArrayProxy* data,
    int k,
    const interop::InputOutputArrayProxy* bestLabels,
    interop::TermCriteria criteria,
    int attempts,
    int flags,
    const interop::OutputArrayProxy* centers,
    double* returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_bestLabels = targets(*bestLabels);
        auto bound_centers = targets(*centers);
        *returnValue = cv::kmeans(InProxy(targets, *data), k, bound_bestLabels, cpp(criteria), attempts, flags, bound_centers);
    });
}

#pragma endregion

#pragma region base.hpp

CVAPI(ExceptionStatus) core_cubeRoot(float val, float* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::cubeRoot(val);
    });
}
CVAPI(ExceptionStatus) core_fastAtan2(float y, float x, float* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::fastAtan2(y, x);
    });
}

#pragma endregion

#pragma region utility.hpp

CVAPI(int) core_setBreakOnError(int flag)
{
    return cv::setBreakOnError(flag != 0) ? 1 : 0;
}

// Reads the per-thread record of the last exception caught at the export boundary
// (see cvTry / LastNativeException). The managed side calls this after an export
// returns ExceptionStatus::Occurred.
CVAPI(ExceptionStatus) core_getLastException(
    int* code, int* line, std::string* func, std::string* file, std::string* message)
{
    return cvTry([&] {
        const auto& last = lastNativeException();
        *code = last.code;
        *line = last.line;
        func->assign(last.func);
        file->assign(last.file);
        message->assign(last.message);
    });
}

CVAPI(ExceptionStatus) core_setNumThreads(int nthreads)
{
    return cvTry([&] {
        cv::setNumThreads(nthreads);
    });
}

CVAPI(ExceptionStatus) core_getNumThreads(int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getNumThreads();
    });
}
CVAPI(ExceptionStatus) core_getThreadNum(int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getThreadNum();
    });
}

CVAPI(ExceptionStatus) core_getBuildInformation(std::string *buf)
{
    return cvTry([&] {
        const auto& str = cv::getBuildInformation();
        buf->assign(str);
    });
}

CVAPI(ExceptionStatus) core_getVersionString(char *buf, int bufLength)
{
    return cvTry([&] {
        const auto& str = cv::getVersionString();
        copyString(str, buf, bufLength);
    });
}

CVAPI(ExceptionStatus) core_getVersionMajor(int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getVersionMajor();
    });
}

CVAPI(ExceptionStatus) core_getVersionMinor(int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getVersionMinor();
    });
}

CVAPI(ExceptionStatus) core_getVersionRevision(int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getVersionRevision();
    });
}

CVAPI(ExceptionStatus) core_getTickCount(int64* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getTickCount();
    });
}

CVAPI(ExceptionStatus) core_getTickFrequency(double* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getTickFrequency();
    });
}

CVAPI(ExceptionStatus) core_getCPUTickCount(int64* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getCPUTickCount();
    });
}

CVAPI(ExceptionStatus) core_checkHardwareSupport(int feature, int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::checkHardwareSupport(feature) ? 1 : 0;
    });
}

CVAPI(ExceptionStatus) core_getHardwareFeatureName(int feature, std::string *buf)
{
    return cvTry([&] {
        const auto& str = cv::getHardwareFeatureName(feature);
        buf->assign(str);
    });
}

CVAPI(ExceptionStatus) core_getCPUFeaturesLine(std::string *buf)
{
    return cvTry([&] {
        const auto& str = cv::getCPUFeaturesLine();
        buf->assign(str);
    });
}

CVAPI(ExceptionStatus) core_getNumberOfCPUs(int* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::getNumberOfCPUs();
    });
}

CVAPI(ExceptionStatus) core_setUseOptimized(int onoff)
{
    return cvTry([&] {
        cv::setUseOptimized(onoff != 0);
    });
}
CVAPI(ExceptionStatus) core_useOptimized(int *returnValue)
{
    return cvTry([&] {
        *returnValue = cv::useOptimized() ? 1 : 0;
    });
}

CVAPI(ExceptionStatus) core_useIPP(int *returnValue)
{
    return cvTry([&] {
        *returnValue = cv::ipp::useIPP() ? 1 : 0;
    });
}
CVAPI(ExceptionStatus) core_setUseIPP(int flag)
{
    return cvTry([&] {
        cv::ipp::setUseIPP(flag != 0);
    });
}
CVAPI(ExceptionStatus) core_getIppVersion(std::string *buf)
{
    return cvTry([&] {
        buf->assign(cv::ipp::getIppVersion());
    });
}
CVAPI(ExceptionStatus) core_useIPP_NotExact(int *returnValue)
{
    return cvTry([&] {
        *returnValue = cv::ipp::useIPP_NotExact() ? 1 : 0;
    });
}
CVAPI(ExceptionStatus) core_setUseIPP_NotExact(int flag)
{
    return cvTry([&] {
        cv::ipp::setUseIPP_NotExact(flag != 0);
    });
}

CVAPI(ExceptionStatus) core_format(const interop::InputArrayProxy* mtx, int fmt, std::string *buf)
{
    return cvTry([&] {
        const auto formatted = cv::format(InProxy(*mtx), static_cast<cv::Formatter::FormatType>(fmt));

        std::stringstream s;
        s << formatted;
        buf->assign(s.str());
    });
}

#pragma endregion

#pragma region logger.hpp

CVAPI(ExceptionStatus) core_logger_setLogLevel(cv::utils::logging::LogLevel logLevel, cv::utils::logging::LogLevel* returnValue)
{
    return cvTry([&] {
        *returnValue = cv::utils::logging::setLogLevel(logLevel);
    });
}

CVAPI(ExceptionStatus) core_logger_getLogLevel(cv::utils::logging::LogLevel *returnValue)
{
    return cvTry([&] {
        *returnValue = cv::utils::logging::getLogLevel();
    });
}

#pragma endregion

#pragma region RNG

CVAPI(ExceptionStatus) core_RNG_fill(
    uint64 *state,
    const interop::InputOutputArrayProxy* mat,
    int distType,
    const interop::InputArrayProxy* a,
    const interop::InputArrayProxy* b,
    int saturateRange)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mat = targets(*mat);
        cv::RNG rng(*state);
        rng.fill(bound_mat, distType, InProxy(targets, *a), InProxy(targets, *b), saturateRange != 0);
        *state = rng.state;
    });
}

CVAPI(ExceptionStatus) core_RNG_gaussian(uint64 *state, double sigma, double *returnValue)
{
    return cvTry([&] {
        cv::RNG rng(*state);
        *returnValue = rng.gaussian(sigma);
        *state = rng.state;
    });
}

#pragma endregion
