#pragma once
#ifndef NO_CONTRIB
#include "include_opencv.h"
#include "rgbd_kinfu.h" // BuildKinfuParams / ReadKinfuParams (dynafu::Params is an alias of kinfu::Params)

// Keep the exported functions compact while using the repository's cvTry exception boundary.
#define BEGIN_WRAP return cvTry([&] {
#define END_WRAP });

using cv::dynafu::DynaFu;

CVAPI(ExceptionStatus) rgbd_dynafu_Ptr_DynaFu_delete(cv::Ptr<DynaFu> *obj)
{ BEGIN_WRAP delete obj; END_WRAP }

CVAPI(ExceptionStatus) rgbd_dynafu_Ptr_DynaFu_get(cv::Ptr<DynaFu> *obj, DynaFu **returnValue)
{ BEGIN_WRAP *returnValue = obj->get(); END_WRAP }

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_create(
    const CvKinFuParams *pod, const interop::InputArrayProxy *intr, const interop::InputArrayProxy *rgbIntr,
    const interop::InputArrayProxy *volumePose, const std::vector<int> *icpIterations,
    cv::Ptr<DynaFu> **returnValue)
{
    BEGIN_WRAP
    const auto p = BuildKinfuParams(pod, intr, rgbIntr, volumePose, icpIterations);
    *returnValue = new cv::Ptr<DynaFu>(DynaFu::create(cv::makePtr<cv::kinfu::Params>(p)));
    END_WRAP
}

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_getParams(
    DynaFu *obj, CvKinFuParams *pod, const interop::OutputArrayProxy *intr, const interop::OutputArrayProxy *rgbIntr,
    const interop::OutputArrayProxy *volumePose, std::vector<int> *icpIterations)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_intr = targets(*intr);
        auto bound_rgbIntr = targets(*rgbIntr);
        auto bound_volumePose = targets(*volumePose);
        ReadKinfuParams(obj->getParams(), pod, bound_intr, bound_rgbIntr, bound_volumePose, icpIterations);
    });
}

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_render(DynaFu *obj, const interop::OutputArrayProxy *image)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        obj->render(bound_image);
    });
}

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_renderWithPose(
    DynaFu *obj, const interop::OutputArrayProxy *image, const interop::InputArrayProxy *cameraPose)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_image = targets(*image);
        const cv::Matx44f pose(static_cast<cv::InputArray>(InProxy(targets, *cameraPose)).getMat());
        obj->render(bound_image, pose);
    });
}

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_getCloud(
    DynaFu *obj, const interop::OutputArrayProxy *points, const interop::OutputArrayProxy *normals)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_points = targets(*points);
        auto bound_normals = targets(*normals);
        obj->getCloud(bound_points, bound_normals);
    });
}

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_getPoints(DynaFu *obj, const interop::OutputArrayProxy *points)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_points = targets(*points);
        obj->getPoints(bound_points);
    });
}

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_getNormals(
    DynaFu *obj, const interop::InputArrayProxy *points, const interop::OutputArrayProxy *normals)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_normals = targets(*normals);
        obj->getNormals(InProxy(targets, *points), bound_normals);
    });
}

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_reset(DynaFu *obj)
{ BEGIN_WRAP obj->reset(); END_WRAP }

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_getPose(DynaFu *obj, const interop::OutputArrayProxy *pose)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_pose = targets(*pose);
        const cv::Matx44f m = obj->getPose().matrix;
        cv::Mat(m).copyTo(bound_pose);
    });
}

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_update(DynaFu *obj, const interop::InputArrayProxy *depth, int *returnValue)
{ BEGIN_WRAP *returnValue = obj->update(InProxy(*depth)) ? 1 : 0; END_WRAP }

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_getNodesPos(DynaFu *obj, std::vector<cv::Point3f> *returnValue)
{ BEGIN_WRAP *returnValue = obj->getNodesPos(); END_WRAP }

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_marchCubes(
    DynaFu *obj, const interop::OutputArrayProxy *vertices, const interop::OutputArrayProxy *edges)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_vertices = targets(*vertices);
        auto bound_edges = targets(*edges);
        obj->marchCubes(bound_vertices, bound_edges);
    });
}

CVAPI(ExceptionStatus) rgbd_dynafu_DynaFu_renderSurface(
    DynaFu *obj, const interop::OutputArrayProxy *depthImage, const interop::OutputArrayProxy *vertImage,
    const interop::OutputArrayProxy *normImage, int warp)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_depthImage = targets(*depthImage);
        auto bound_vertImage = targets(*vertImage);
        auto bound_normImage = targets(*normImage);
        obj->renderSurface(bound_depthImage, bound_vertImage, bound_normImage, warp != 0);
    });
}

#undef BEGIN_WRAP
#undef END_WRAP
#endif
