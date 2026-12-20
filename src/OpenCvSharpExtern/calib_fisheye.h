#pragma once

#ifndef NO_CALIB

// ReSharper disable IdentifierTypo
// ReSharper disable CppInconsistentNaming
// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile

#include "include_opencv.h"

/*CVAPI(ExceptionStatus) calib_fisheye_projectPoints1(
    const interop::InputArrayProxy* objectPoints,
    const interop::OutputArrayProxy* imagePoints,
    const cv::Affine3d& affine,
    const interop::InputArrayProxy* K,
    const interop::InputArrayProxy* D,
    double alpha,
    const interop::OutputArrayProxy* jacobian)
{
    return cvTry([&] {
        cv::fisheye::projectPoints(InProxy(*objectPoints), targets(*imagePoints), affine, InProxy(*K), InProxy(*D), alpha, targets(*jacobian));
    });
}*/

CVAPI(ExceptionStatus) calib_fisheye_projectPoints(
    const interop::InputArrayProxy* objectPoints,
    const interop::OutputArrayProxy* imagePoints,
    const interop::InputArrayProxy* rvec,
    const interop::InputArrayProxy* tvec,
    const interop::InputArrayProxy* K,
    const interop::InputArrayProxy* D,
    double alpha,
    const interop::OutputArrayProxy* jacobian)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_imagePoints = targets(*imagePoints);
        auto bound_jacobian = targets(*jacobian);
        cv::fisheye::projectPoints(InProxy(targets, *objectPoints), bound_imagePoints, InProxy(targets, *rvec), InProxy(targets, *tvec), InProxy(targets, *K), InProxy(targets, *D), alpha, bound_jacobian);
    });
}

CVAPI(ExceptionStatus) calib_fisheye_distortPoints(
    const interop::InputArrayProxy* undistorted,
    const interop::OutputArrayProxy* distorted,
    const interop::InputArrayProxy* K,
    const interop::InputArrayProxy* D,
    double alpha)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_distorted = targets(*distorted);
        cv::fisheye::distortPoints(InProxy(targets, *undistorted), bound_distorted, InProxy(targets, *K), InProxy(targets, *D), alpha);
    });
}

CVAPI(ExceptionStatus) calib_fisheye_distortPointsWithNewCameraMatrix(
    const interop::InputArrayProxy* undistorted,
    const interop::OutputArrayProxy* distorted,
    const interop::InputArrayProxy* Kundistorted,
    const interop::InputArrayProxy* K,
    const interop::InputArrayProxy* D,
    double alpha)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_distorted = targets(*distorted);
        cv::fisheye::distortPoints(InProxy(targets, *undistorted), bound_distorted, InProxy(targets, *Kundistorted), InProxy(targets, *K), InProxy(targets, *D), alpha);
    });
}

CVAPI(ExceptionStatus) calib_fisheye_undistortPoints(
    const interop::InputArrayProxy* distorted,
    const interop::OutputArrayProxy* undistorted,
    const interop::InputArrayProxy* K,
    const interop::InputArrayProxy* D,
    const interop::InputArrayProxy* R,
    const interop::InputArrayProxy* P)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_undistorted = targets(*undistorted);
        cv::fisheye::undistortPoints(InProxy(targets, *distorted), bound_undistorted, InProxy(targets, *K), InProxy(targets, *D), InProxy(targets, *R), InProxy(targets, *P));
    });
}

CVAPI(ExceptionStatus) calib_fisheye_initUndistortRectifyMap(
    const interop::InputArrayProxy* K,
    const interop::InputArrayProxy* D,
    const interop::InputArrayProxy* R,
    const interop::InputArrayProxy* P,
    interop::Size size,
    int m1type,
    const interop::OutputArrayProxy* map1,
    const interop::OutputArrayProxy* map2)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_map1 = targets(*map1);
        auto bound_map2 = targets(*map2);
        cv::fisheye::initUndistortRectifyMap(InProxy(targets, *K), InProxy(targets, *D), InProxy(targets, *R), InProxy(targets, *P), cpp(size), m1type, bound_map1, bound_map2);
    });
}

CVAPI(ExceptionStatus) calib_fisheye_undistortImage(
    const interop::InputArrayProxy* distorted,
    const interop::OutputArrayProxy* undistorted,
    const interop::InputArrayProxy* K,
    const interop::InputArrayProxy* D,
    const interop::InputArrayProxy* Knew,
    interop::Size newSize)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_undistorted = targets(*undistorted);
        cv::fisheye::undistortImage(InProxy(targets, *distorted), bound_undistorted, InProxy(targets, *K), InProxy(targets, *D), InProxy(targets, *Knew), cpp(newSize));
    });
}

CVAPI(ExceptionStatus) calib_fisheye_estimateNewCameraMatrixForUndistortRectify(
    const interop::InputArrayProxy* K,
    const interop::InputArrayProxy* D,
    interop::Size image_size,
    const interop::InputArrayProxy* R,
    const interop::OutputArrayProxy* P,
    double balance,
    interop::Size newSize,
    double fov_scale)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_P = targets(*P);
        cv::fisheye::estimateNewCameraMatrixForUndistortRectify(InProxy(targets, *K), InProxy(targets, *D), cpp(image_size), InProxy(targets, *R), bound_P, balance, cpp(newSize), fov_scale);
    });
}

CVAPI(ExceptionStatus) calib_fisheye_calibrate(
    std::vector<cv::Mat> *objectPoints,
    std::vector<cv::Mat> *imagePoints,
    interop::Size imageSize,
    const interop::InputOutputArrayProxy* K,
    const interop::InputOutputArrayProxy* D,
    std::vector<cv::Mat> *rvecs,
    std::vector<cv::Mat> *tvecs,
    int flags,
    interop::TermCriteria criteria,
    double *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_K = targets(*K);
        auto bound_D = targets(*D);
        // Work around an OpenCV 5 upstream regression: cv::fisheye::calibrate's internal
        // ComputeJacobians/EstimateUncertainties helpers (modules/calib/src/fisheye.cpp) subtract
        // a `cv::Mat(std::vector<Point2d>)` from the per-view points Mat without transposing it
        // (their orientation check tests channels() == 1, which is never true for a 2-channel
        // points Mat). Since OpenCV 5 changed `Mat(vector<T>)` to build a 1xN mat instead of
        // OpenCV 4's Nx1, a column-shaped (Nx1) per-view Mat now mismatches and throws
        // StsUnmatchedSizes. Row-shaped (1xN) input sidesteps the bug, so reshape any Nx1 views
        // to 1xN before calling into OpenCV. reshape() requires a continuous Mat, which an
        // ROI/submat view is not, so clone those before reshaping.
        const auto toRow = [](const cv::Mat &m) {
            if (m.rows <= m.cols)
                return m;
            const cv::Mat continuous = m.isContinuous() ? m : m.clone();
            return continuous.reshape(0, 1);
        };

        std::vector<cv::Mat> objectPointsRow(objectPoints->size());
        for (size_t i = 0; i < objectPoints->size(); i++)
            objectPointsRow[i] = toRow((*objectPoints)[i]);
        std::vector<cv::Mat> imagePointsRow(imagePoints->size());
        for (size_t i = 0; i < imagePoints->size(); i++)
            imagePointsRow[i] = toRow((*imagePoints)[i]);

        *returnValue = cv::fisheye::calibrate(
            objectPointsRow, imagePointsRow, cpp(imageSize),
            bound_K, bound_D, *rvecs, *tvecs, flags, cpp(criteria));
    });
}

CVAPI(ExceptionStatus) calib_fisheye_stereoRectify(
    const interop::InputArrayProxy* K1,
    const interop::InputArrayProxy* D1,
    const interop::InputArrayProxy* K2,
    const interop::InputArrayProxy* D2,
    interop::Size imageSize,
    const interop::InputArrayProxy* R,
    const interop::InputArrayProxy* tvec,
    const interop::OutputArrayProxy* R1,
    const interop::OutputArrayProxy* R2,
    const interop::OutputArrayProxy* P1,
    const interop::OutputArrayProxy* P2,
    const interop::OutputArrayProxy* Q,
    int flags,
    interop::Size newImageSize,
    double balance,
    double fov_scale)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_R1 = targets(*R1);
        auto bound_R2 = targets(*R2);
        auto bound_P1 = targets(*P1);
        auto bound_P2 = targets(*P2);
        auto bound_Q = targets(*Q);
        cv::fisheye::stereoRectify(InProxy(targets, *K1), InProxy(targets, *D1), InProxy(targets, *K2), InProxy(targets, *D2), cpp(imageSize), InProxy(targets, *R), InProxy(targets, *tvec), bound_R1, bound_R2, bound_P1, bound_P2, bound_Q, flags, cpp(newImageSize), balance, fov_scale);
    });
}

CVAPI(ExceptionStatus) calib_fisheye_stereoCalibrate(
    std::vector<cv::Mat> *objectPoints,
    std::vector<cv::Mat> *imagePoints1,
    std::vector<cv::Mat> *imagePoints2,
    const interop::InputOutputArrayProxy* K1,
    const interop::InputOutputArrayProxy* D1,
    const interop::InputOutputArrayProxy* K2,
    const interop::InputOutputArrayProxy* D2,
    interop::Size imageSize,
    const interop::OutputArrayProxy* R,
    const interop::OutputArrayProxy* T,
    int flags,
    interop::TermCriteria criteria,
    double *returnValue)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_K1 = targets(*K1);
        auto bound_D1 = targets(*D1);
        auto bound_K2 = targets(*K2);
        auto bound_D2 = targets(*D2);
        auto bound_R = targets(*R);
        auto bound_T = targets(*T);
        *returnValue = cv::fisheye::stereoCalibrate(
            *objectPoints, *imagePoints1, *imagePoints2,
            bound_K1, bound_D1,
            bound_K2, bound_D2,
            cpp(imageSize), bound_R, bound_T, flags, cpp(criteria));
    });
}

#endif // NO_CALIB
