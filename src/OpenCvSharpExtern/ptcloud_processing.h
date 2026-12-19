#pragma once
#ifndef NO_PTCLOUD

#include "include_opencv.h"
#include <opencv2/ptcloud.hpp>

CVAPI(ExceptionStatus) ptcloud_removeStatisticalOutliers(
    const interop::InputArrayProxy* inputCloud, const interop::OutputArrayProxy* outputCloud, int meanK,
    double stddevMulThresh, const interop::OutputArrayProxy* keptIndices)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_outputCloud = targets(*outputCloud);
        auto bound_keptIndices = targets(*keptIndices);
        cv::removeStatisticalOutliers(InProxy(targets, *inputCloud), bound_outputCloud, meanK, stddevMulThresh, bound_keptIndices);
    });
}

CVAPI(ExceptionStatus) ptcloud_removeRadiusOutliers(
    const interop::InputArrayProxy* inputCloud, const interop::OutputArrayProxy* outputCloud, double radius,
    int minNeighbors, const interop::OutputArrayProxy* keptIndices)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_outputCloud = targets(*outputCloud);
        auto bound_keptIndices = targets(*keptIndices);
        cv::removeRadiusOutliers(InProxy(targets, *inputCloud), bound_outputCloud, radius, minNeighbors, bound_keptIndices);
    });
}

CVAPI(ExceptionStatus) ptcloud_orientNormals(
    const interop::InputArrayProxy* inputCloud, const interop::InputOutputArrayProxy* normals,
    interop::Point3f viewpoint)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_normals = targets(*normals);
        cv::orientNormals(InProxy(targets, *inputCloud), bound_normals, cpp(viewpoint));
    });
}

CVAPI(ExceptionStatus) ptcloud_orientNormalsConsistent(
    const interop::InputArrayProxy* inputCloud, const interop::InputOutputArrayProxy* normals, int k)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_normals = targets(*normals);
        cv::orientNormalsConsistent(InProxy(targets, *inputCloud), bound_normals, k);
    });
}

CVAPI(ExceptionStatus) ptcloud_estimateMedianSpacing(
    const interop::InputArrayProxy* inputCloud, float* result)
{
    return cvTry([&] {
        *result = cv::estimateMedianSpacing(InProxy(*inputCloud));
    });
}

CVAPI(ExceptionStatus) ptcloud_createMeshBPA(
    const interop::InputArrayProxy* inputCloud, const interop::InputArrayProxy* normals,
    const interop::OutputArrayProxy* vertices, const interop::OutputArrayProxy* triangles,
    const interop::InputArrayProxy* radii)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_vertices = targets(*vertices);
        auto bound_triangles = targets(*triangles);
        cv::createMeshBPA(InProxy(targets, *inputCloud), InProxy(targets, *normals), bound_vertices, bound_triangles, InProxy(targets, *radii));
    });
}

CVAPI(ExceptionStatus) ptcloud_boundingBox3D(
    const interop::InputArrayProxy* inputCloud, const interop::OutputArrayProxy* minBound,
    const interop::OutputArrayProxy* maxBound)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_minBound = targets(*minBound);
        auto bound_maxBound = targets(*maxBound);
        cv::boundingBox3D(InProxy(targets, *inputCloud), bound_minBound, bound_maxBound);
    });
}

CVAPI(ExceptionStatus) ptcloud_orientedBoundingBox3D(
    const interop::InputArrayProxy* inputCloud, const interop::OutputArrayProxy* center,
    const interop::OutputArrayProxy* axes, const interop::OutputArrayProxy* halfExtents)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_center = targets(*center);
        auto bound_axes = targets(*axes);
        auto bound_halfExtents = targets(*halfExtents);
        cv::orientedBoundingBox3D(InProxy(targets, *inputCloud), bound_center, bound_axes, bound_halfExtents);
    });
}

CVAPI(ExceptionStatus) ptcloud_approxEnclosingSphere3D(
    const interop::InputArrayProxy* inputCloud, const interop::OutputArrayProxy* center, double* result)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_center = targets(*center);
        *result = cv::approxEnclosingSphere3D(InProxy(targets, *inputCloud), bound_center);
    });
}

CVAPI(ExceptionStatus) ptcloud_decodeGaussianSplats(
    const interop::InputArrayProxy* attributes, const interop::OutputArrayProxy* splats)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_splats = targets(*splats);
        cv::decodeGaussianSplats(InProxy(targets, *attributes), bound_splats);
    });
}

CVAPI(ExceptionStatus) ptcloud_decodeGaussianSplatsPacked(
    const interop::InputArrayProxy* buffer, const interop::OutputArrayProxy* splats)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_splats = targets(*splats);
        cv::decodeGaussianSplatsPacked(InProxy(targets, *buffer), bound_splats);
    });
}

CVAPI(ExceptionStatus) ptcloud_getGaussianSplatPlyPropNames(std::vector<std::string>* names)
{
    return cvTry([&] {
        *names = cv::getGaussianSplatPlyPropNames();
    });
}

CVAPI(ExceptionStatus) ptcloud_loadGaussianSplats(
    const char* filename, const interop::OutputArrayProxy* splats, const std::vector<std::string>* properties)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_splats = targets(*splats);
        cv::loadGaussianSplats(filename, bound_splats, *properties);
    });
}

#endif
