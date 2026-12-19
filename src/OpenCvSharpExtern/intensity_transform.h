#pragma once

#if !defined(NO_CONTRIB) && defined(HAVE_OPENCV_INTENSITY_TRANSFORM)
#include "include_opencv.h"
#include <opencv2/intensity_transform.hpp>

CVAPI(ExceptionStatus) intensity_transform_logTransform_Output(const cv::Mat* input, const interop::OutputArrayProxy* output)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::intensity_transform::logTransform(targets.input(*input), bound_output.getMatRef());
    });
}

CVAPI(ExceptionStatus) intensity_transform_gammaCorrection_Output(const cv::Mat* input, const interop::OutputArrayProxy* output, float gamma)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::intensity_transform::gammaCorrection(targets.input(*input), bound_output.getMatRef(), gamma);
    });
}

CVAPI(ExceptionStatus) intensity_transform_autoscaling_Output(const cv::Mat* input, const interop::OutputArrayProxy* output)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::intensity_transform::autoscaling(targets.input(*input), bound_output.getMatRef());
    });
}

CVAPI(ExceptionStatus) intensity_transform_contrastStretching_Output(
    const cv::Mat* input, const interop::OutputArrayProxy* output, int r1, int s1, int r2, int s2)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::intensity_transform::contrastStretching(targets.input(*input), bound_output.getMatRef(), r1, s1, r2, s2);
    });
}

CVAPI(ExceptionStatus) intensity_transform_bimef1(
    const interop::InputArrayProxy* input, const interop::OutputArrayProxy* output,
    float mu, float a, float b)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::intensity_transform::BIMEF(InProxy(targets, *input), bound_output, mu, a, b);
    });
}

CVAPI(ExceptionStatus) intensity_transform_bimef2(
    const interop::InputArrayProxy* input, const interop::OutputArrayProxy* output,
    float exposureRatio, float mu, float a, float b)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::intensity_transform::BIMEF(InProxy(targets, *input), bound_output, exposureRatio, mu, a, b);
    });
}
#endif // !NO_CONTRIB && HAVE_OPENCV_INTENSITY_TRANSFORM
