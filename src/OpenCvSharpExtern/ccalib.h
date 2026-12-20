#pragma once

#if !defined(NO_CONTRIB) && defined(HAVE_OPENCV_CCALIB)
#include "include_opencv.h"
#include <opencv2/ccalib/omnidir.hpp>

CVAPI(ExceptionStatus) ccalib_omnidir_projectPoints(
    const interop::InputArrayProxy* objectPoints, const interop::OutputArrayProxy* imagePoints,
    const interop::InputArrayProxy* rvec, const interop::InputArrayProxy* tvec,
    const interop::InputArrayProxy* K, double xi, const interop::InputArrayProxy* D,
    const interop::OutputArrayProxy* jacobian)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_imagePoints = targets(*imagePoints);
        auto bound_jacobian = targets(*jacobian);
        cv::omnidir::projectPoints(InProxy(targets, *objectPoints), bound_imagePoints,
            InProxy(targets, *rvec), InProxy(targets, *tvec), InProxy(targets, *K), xi, InProxy(targets, *D), bound_jacobian);
    });
}

CVAPI(ExceptionStatus) ccalib_omnidir_undistortPoints(
    const interop::InputArrayProxy* distorted, const interop::OutputArrayProxy* undistorted,
    const interop::InputArrayProxy* K, const interop::InputArrayProxy* D,
    const interop::InputArrayProxy* xi, const interop::InputArrayProxy* R)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_undistorted = targets(*undistorted);
        cv::omnidir::undistortPoints(InProxy(targets, *distorted), bound_undistorted,
            InProxy(targets, *K), InProxy(targets, *D), InProxy(targets, *xi), InProxy(targets, *R));
    });
}

CVAPI(ExceptionStatus) ccalib_omnidir_initUndistortRectifyMap(
    const interop::InputArrayProxy* K, const interop::InputArrayProxy* D,
    const interop::InputArrayProxy* xi, const interop::InputArrayProxy* R,
    const interop::InputArrayProxy* P, interop::Size size, int m1type,
    const interop::OutputArrayProxy* map1, const interop::OutputArrayProxy* map2, int flags)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_map1 = targets(*map1);
        auto bound_map2 = targets(*map2);
        cv::omnidir::initUndistortRectifyMap(InProxy(targets, *K), InProxy(targets, *D), InProxy(targets, *xi),
            InProxy(targets, *R), InProxy(targets, *P), cpp(size), m1type, bound_map1, bound_map2, flags);
    });
}

CVAPI(ExceptionStatus) ccalib_omnidir_undistortImage(
    const interop::InputArrayProxy* distorted, const interop::OutputArrayProxy* undistorted,
    const interop::InputArrayProxy* K, const interop::InputArrayProxy* D,
    const interop::InputArrayProxy* xi, int flags, const interop::InputArrayProxy* Knew,
    interop::Size newSize, const interop::InputArrayProxy* R)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_undistorted = targets(*undistorted);
        cv::omnidir::undistortImage(InProxy(targets, *distorted), bound_undistorted,
            InProxy(targets, *K), InProxy(targets, *D), InProxy(targets, *xi), flags, InProxy(targets, *Knew),
            cpp(newSize), InProxy(targets, *R));
    });
}

CVAPI(ExceptionStatus) ccalib_omnidir_calibrate(
    std::vector<cv::Mat>* objectPoints, std::vector<cv::Mat>* imagePoints,
    interop::Size imageSize, const interop::InputOutputArrayProxy* K,
    const interop::InputOutputArrayProxy* xi, const interop::InputOutputArrayProxy* D,
    std::vector<cv::Mat>* rvecs, std::vector<cv::Mat>* tvecs,
    int flags, interop::TermCriteria criteria, const interop::OutputArrayProxy* indices,
    double* returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_K = targets(*K);
        auto bound_xi = targets(*xi);
        auto bound_D = targets(*D);
        auto bound_indices = targets(*indices);
        *returnValue = cv::omnidir::calibrate(*objectPoints, *imagePoints, cpp(imageSize),
            bound_K, bound_xi, bound_D, *rvecs, *tvecs,
            flags, cpp(criteria), bound_indices);
    });
}
#endif // !NO_CONTRIB && HAVE_OPENCV_CCALIB
