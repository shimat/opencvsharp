#pragma once

// ReSharper disable IdentifierTypo
// ReSharper disable CppInconsistentNaming
// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile

#include "include_opencv.h"

CVAPI(ExceptionStatus) imgproc_LineSegmentDetector_detect_OutputArray(
    cv::LineSegmentDetector *obj,
    const interop::InputArrayProxy *image,
    const interop::OutputArrayProxy *lines,
    const interop::OutputArrayProxy *width,
    const interop::OutputArrayProxy *prec,
    const interop::OutputArrayProxy *nfa)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_lines = targets(*lines);
        auto bound_width = targets(*width);
        auto bound_prec = targets(*prec);
        auto bound_nfa = targets(*nfa);
        obj->detect(InProxy(targets, *image), bound_lines, bound_width, bound_prec, bound_nfa);
    });
}

CVAPI(ExceptionStatus) imgproc_LineSegmentDetector_detect_vector(
    cv::LineSegmentDetector *obj,
    const interop::InputArrayProxy *image,
    std::vector<cv::Vec4f> *lines,
    std::vector<double> *width,
    std::vector<double> *prec,
    std::vector<double> *nfa)
{
    return cvTry([&] {
        obj->detect(InProxy(*image), *lines, *width, *prec, *nfa);
    });
}

CVAPI(ExceptionStatus) imgproc_LineSegmentDetector_drawSegments(
    cv::LineSegmentDetector *obj,
    const interop::InputOutputArrayProxy *image,
    const interop::InputArrayProxy *lines)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        obj->drawSegments(bound_image, InProxy(targets, *lines));
    });
}

CVAPI(ExceptionStatus) imgproc_LineSegmentDetector_compareSegments(
    cv::LineSegmentDetector *obj,
    interop::Size size,
    const interop::InputArrayProxy *lines1,
    const interop::InputArrayProxy *lines2,
    const interop::InputOutputArrayProxy *image,
    int *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        *returnValue = obj->compareSegments(cpp(size), InProxy(targets, *lines1), InProxy(targets, *lines2), bound_image);
    });
}


CVAPI(ExceptionStatus) imgproc_createLineSegmentDetector(
    int refine, double scale, double sigma_scale, double quant, double ang_th,
    double log_eps, double density_th, int n_bins,
    cv::Ptr<cv::LineSegmentDetector> **returnValue)
{
    return cvTry([&] {
        *returnValue = clone(cv::createLineSegmentDetector(
            static_cast<cv::LineSegmentDetectorModes>(refine), scale, sigma_scale, quant, ang_th, log_eps, density_th, n_bins));
    });
}

CVAPI(ExceptionStatus) imgproc_Ptr_LineSegmentDetector_delete(cv::Ptr<cv::LineSegmentDetector> *obj)
{
    return cvTry([&] {
        delete obj;
    });
}

CVAPI(ExceptionStatus) imgproc_Ptr_LineSegmentDetector_get(cv::Ptr<cv::LineSegmentDetector> *obj, cv::LineSegmentDetector **returnValue)
{
    return cvTry([&] {
        *returnValue = obj->get();
    });
}
