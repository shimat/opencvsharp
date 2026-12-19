#pragma once

// ReSharper disable IdentifierTypo
// ReSharper disable CppInconsistentNaming
// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile

#include "include_opencv.h"


CVAPI(ExceptionStatus) imgproc_drawFrameAxes(
    const interop::InputOutputArrayProxy* image,
    const interop::InputArrayProxy* cameraMatrix,
    const interop::InputArrayProxy* distCoeffs,
    const interop::InputArrayProxy* rvec,
    const interop::InputArrayProxy* tvec,
    float length,
    int thickness)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        cv::drawFrameAxes(bound_image, InProxy(targets, *cameraMatrix), InProxy(targets, *distCoeffs), InProxy(targets, *rvec), InProxy(targets, *tvec), length, thickness);
    });
}


CVAPI(ExceptionStatus) imgproc_undistort(
    const interop::InputArrayProxy* src,
    const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* cameraMatrix,
    const interop::InputArrayProxy* distCoeffs,
    const interop::InputArrayProxy* newCameraMatrix)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        cv::undistort(InProxy(targets, *src), bound_dst, InProxy(targets, *cameraMatrix), InProxy(targets, *distCoeffs), InProxy(targets, *newCameraMatrix));
    });
}


CVAPI(ExceptionStatus) imgproc_initUndistortRectifyMap(
    const interop::InputArrayProxy* cameraMatrix,
    const interop::InputArrayProxy* distCoeffs,
    const interop::InputArrayProxy* R,
    const interop::InputArrayProxy* newCameraMatrix,
    interop::Size size,
    int m1type,
    const interop::OutputArrayProxy* map1,
    const interop::OutputArrayProxy* map2)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_map1 = targets(*map1);
        auto bound_map2 = targets(*map2);
        cv::initUndistortRectifyMap(InProxy(targets, *cameraMatrix), InProxy(targets, *distCoeffs), InProxy(targets, *R), InProxy(targets, *newCameraMatrix), cpp(size), m1type, bound_map1, bound_map2);
    });
}


CVAPI(ExceptionStatus) imgproc_initWideAngleProjMap(
    const interop::InputArrayProxy* cameraMatrix,
    const interop::InputArrayProxy* distCoeffs,
    interop::Size imageSize,
    int destImageWidth,
    int m1type,
    const interop::OutputArrayProxy* map1,
    const interop::OutputArrayProxy* map2,
    int projType,
    double alpha,
    float *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_map1 = targets(*map1);
        auto bound_map2 = targets(*map2);
        *returnValue = cv::initWideAngleProjMap(InProxy(targets, *cameraMatrix), InProxy(targets, *distCoeffs), cpp(imageSize), destImageWidth, m1type,
            bound_map1, bound_map2, static_cast<cv::UndistortTypes>(projType), alpha);
    });
}
