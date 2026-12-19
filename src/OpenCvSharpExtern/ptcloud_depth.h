#pragma once

// ReSharper disable CppInconsistentNaming
// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile

#ifndef NO_PTCLOUD

#include "include_opencv.h"
#include <opencv2/ptcloud.hpp>
#include <opencv2/ptcloud/depth.hpp>

CVAPI(ExceptionStatus) ptcloud_registerDepth(
    const interop::InputArrayProxy* unregisteredCameraMatrix,
    const interop::InputArrayProxy* registeredCameraMatrix,
    const interop::InputArrayProxy* registeredDistCoeffs,
    const interop::InputArrayProxy* Rt,
    const interop::InputArrayProxy* unregisteredDepth,
    interop::Size outputImagePlaneSize,
    const interop::OutputArrayProxy* registeredDepth,
    int depthDilation)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_registeredDepth = targets(*registeredDepth);
        cv::registerDepth(
            InProxy(targets, *unregisteredCameraMatrix), InProxy(targets, *registeredCameraMatrix), InProxy(targets, *registeredDistCoeffs),
            InProxy(targets, *Rt), InProxy(targets, *unregisteredDepth), cpp(outputImagePlaneSize),
            bound_registeredDepth, depthDilation != 0);
    });
}

CVAPI(ExceptionStatus) ptcloud_depthTo3dSparse(
    const interop::InputArrayProxy* depth,
    const interop::InputArrayProxy* in_K,
    const interop::InputArrayProxy* in_points,
    const interop::OutputArrayProxy* points3d)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_points3d = targets(*points3d);
        cv::depthTo3dSparse(InProxy(targets, *depth), InProxy(targets, *in_K), InProxy(targets, *in_points), bound_points3d);
    });
}

CVAPI(ExceptionStatus) ptcloud_depthTo3d(
    const interop::InputArrayProxy* depth,
    const interop::InputArrayProxy* K,
    const interop::OutputArrayProxy* points3d,
    const interop::InputArrayProxy* mask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_points3d = targets(*points3d);
        cv::depthTo3d(InProxy(targets, *depth), InProxy(targets, *K), bound_points3d, InProxy(targets, *mask));
    });
}

CVAPI(ExceptionStatus) ptcloud_rescaleDepth(
    const interop::InputArrayProxy* in,
    int type,
    const interop::OutputArrayProxy* out,
    double depth_factor)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_out = targets(*out);
        cv::rescaleDepth(InProxy(targets, *in), type, bound_out, depth_factor);
    });
}

CVAPI(ExceptionStatus) ptcloud_warpFrame(
    const interop::InputArrayProxy* depth,
    const interop::InputArrayProxy* image,
    const interop::InputArrayProxy* mask,
    const interop::InputArrayProxy* Rt,
    const interop::InputArrayProxy* cameraMatrix,
    const interop::OutputArrayProxy* warpedDepth,
    const interop::OutputArrayProxy* warpedImage,
    const interop::OutputArrayProxy* warpedMask)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_warpedDepth = targets(*warpedDepth);
        auto bound_warpedImage = targets(*warpedImage);
        auto bound_warpedMask = targets(*warpedMask);
        cv::warpFrame(
            InProxy(targets, *depth), InProxy(targets, *image), InProxy(targets, *mask), InProxy(targets, *Rt), InProxy(targets, *cameraMatrix),
            bound_warpedDepth, bound_warpedImage, bound_warpedMask);
    });
}

CVAPI(ExceptionStatus) ptcloud_findPlanes(
    const interop::InputArrayProxy* points3d,
    const interop::InputArrayProxy* normals,
    const interop::OutputArrayProxy* mask,
    const interop::OutputArrayProxy* plane_coefficients,
    int block_size,
    int min_size,
    double threshold,
    double sensor_error_a,
    double sensor_error_b,
    double sensor_error_c,
    int method)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_mask = targets(*mask);
        auto bound_plane_coefficients = targets(*plane_coefficients);
        cv::findPlanes(
            InProxy(targets, *points3d), InProxy(targets, *normals), bound_mask, bound_plane_coefficients,
            block_size, min_size, threshold,
            sensor_error_a, sensor_error_b, sensor_error_c,
            static_cast<cv::RgbdPlaneMethod>(method));
    });
}

#endif // NO_PTCLOUD
