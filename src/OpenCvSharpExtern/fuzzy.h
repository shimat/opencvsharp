#pragma once

#if !defined(NO_CONTRIB) && defined(HAVE_OPENCV_FUZZY)
#include "include_opencv.h"
#include <opencv2/fuzzy.hpp>

CVAPI(ExceptionStatus) fuzzy_createKernel(
    int function, int radius, const interop::OutputArrayProxy* kernel, int channels)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_kernel = targets(*kernel);
        cv::ft::createKernel(function, radius, bound_kernel, channels);
    });
}

CVAPI(ExceptionStatus) fuzzy_createKernelFromFunctions(
    const interop::InputArrayProxy* a, const interop::InputArrayProxy* b,
    const interop::OutputArrayProxy* kernel, int channels)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_kernel = targets(*kernel);
        cv::ft::createKernel(InProxy(targets, *a), InProxy(targets, *b), bound_kernel, channels);
    });
}

CVAPI(ExceptionStatus) fuzzy_filter(
    const interop::InputArrayProxy* image, const interop::InputArrayProxy* kernel,
    const interop::OutputArrayProxy* output)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::ft::filter(InProxy(targets, *image), InProxy(targets, *kernel), bound_output);
    });
}

CVAPI(ExceptionStatus) fuzzy_inpaint(
    const interop::InputArrayProxy* image, const interop::InputArrayProxy* mask,
    const interop::OutputArrayProxy* output, int radius, int function, int algorithm)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::ft::inpaint(InProxy(targets, *image), InProxy(targets, *mask), bound_output, radius, function, algorithm);
    });
}

CVAPI(ExceptionStatus) fuzzy_ft02dProcess(
    const interop::InputArrayProxy* image, const interop::InputArrayProxy* kernel,
    const interop::OutputArrayProxy* output, const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::ft::FT02D_process(InProxy(targets, *image), InProxy(targets, *kernel), bound_output, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) fuzzy_ft12dProcess(
    const interop::InputArrayProxy* image, const interop::InputArrayProxy* kernel,
    const interop::OutputArrayProxy* output, const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::ft::FT12D_process(InProxy(targets, *image), InProxy(targets, *kernel), bound_output, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) fuzzy_ft02dFastLinearProcess(
    const interop::InputArrayProxy* image, int radius, const interop::OutputArrayProxy* output)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::ft::FT02D_FL_process(InProxy(targets, *image), radius, bound_output);
    });
}

CVAPI(ExceptionStatus) fuzzy_ft02dFastLinearProcessFloat(
    const interop::InputArrayProxy* image, int radius, const interop::OutputArrayProxy* output)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_output = targets(*output);
        cv::ft::FT02D_FL_process_float(InProxy(targets, *image), radius, bound_output);
    });
}
#endif // !NO_CONTRIB && HAVE_OPENCV_FUZZY
