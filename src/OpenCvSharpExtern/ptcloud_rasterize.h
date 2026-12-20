#pragma once
#ifndef NO_PTCLOUD
#include "include_opencv.h"
#include <opencv2/ptcloud.hpp>

static cv::TriangleRasterizeSettings ptcloud_rasterSettings(int shading, int culling, int glCompatible)
{
    cv::TriangleRasterizeSettings settings;
    settings.shadingType = static_cast<cv::TriangleShadingType>(shading);
    settings.cullingMode = static_cast<cv::TriangleCullingMode>(culling);
    settings.glCompatibleMode = static_cast<cv::TriangleGlCompatibleMode>(glCompatible);
    return settings;
}

CVAPI(ExceptionStatus) ptcloud_triangleRasterize(
    const interop::InputArrayProxy* vertices, const interop::InputArrayProxy* indices,
    const interop::InputArrayProxy* colors, const interop::InputOutputArrayProxy* colorBuf,
    const interop::InputOutputArrayProxy* depthBuf, const interop::InputArrayProxy* world2cam,
    double fovY, double zNear, double zFar, int shading, int culling, int glCompatible)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_colorBuf = targets(*colorBuf);
        auto bound_depthBuf = targets(*depthBuf);
        cv::triangleRasterize(InProxy(targets, *vertices), InProxy(targets, *indices), InProxy(targets, *colors),
        bound_colorBuf, bound_depthBuf, InProxy(targets, *world2cam), fovY, zNear, zFar,
        ptcloud_rasterSettings(shading, culling, glCompatible));
    });
}

CVAPI(ExceptionStatus) ptcloud_triangleRasterizeDepth(
    const interop::InputArrayProxy* vertices, const interop::InputArrayProxy* indices,
    const interop::InputOutputArrayProxy* depthBuf, const interop::InputArrayProxy* world2cam,
    double fovY, double zNear, double zFar, int shading, int culling, int glCompatible)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_depthBuf = targets(*depthBuf);
        cv::triangleRasterizeDepth(InProxy(targets, *vertices), InProxy(targets, *indices),
        bound_depthBuf, InProxy(targets, *world2cam), fovY, zNear, zFar,
        ptcloud_rasterSettings(shading, culling, glCompatible));
    });
}

CVAPI(ExceptionStatus) ptcloud_triangleRasterizeColor(
    const interop::InputArrayProxy* vertices, const interop::InputArrayProxy* indices,
    const interop::InputArrayProxy* colors, const interop::InputOutputArrayProxy* colorBuf,
    const interop::InputArrayProxy* world2cam, double fovY, double zNear, double zFar,
    int shading, int culling, int glCompatible)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_colorBuf = targets(*colorBuf);
        cv::triangleRasterizeColor(InProxy(targets, *vertices), InProxy(targets, *indices),
        InProxy(targets, *colors), bound_colorBuf, InProxy(targets, *world2cam), fovY, zNear, zFar,
        ptcloud_rasterSettings(shading, culling, glCompatible));
    });
}
#endif
