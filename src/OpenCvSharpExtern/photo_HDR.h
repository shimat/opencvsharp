#pragma once

#ifndef NO_PHOTO

#include "include_opencv.h"

CVAPI(ExceptionStatus) photo_AlignMTB_create(int maxBits, int excludeRange, int cut, cv::Ptr<cv::AlignMTB>** returnValue)
{
    return cvTry([&] {
        *returnValue = clone(cv::createAlignMTB(maxBits, excludeRange, cut != 0));
    });
}

CVAPI(ExceptionStatus) photo_Ptr_AlignMTB_delete(cv::Ptr<cv::AlignMTB>* obj)
{
    return cvTry([&] { delete obj; });
}

CVAPI(ExceptionStatus) photo_Ptr_AlignMTB_get(cv::Ptr<cv::AlignMTB>* obj, cv::AlignMTB** returnValue)
{
    return cvTry([&] { *returnValue = obj->get(); });
}

CVAPI(ExceptionStatus) photo_AlignMTB_process(cv::AlignMTB* obj, std::vector<cv::Mat>* src,
    std::vector<cv::Mat>* dst, const interop::InputArrayProxy* times,
    const interop::InputArrayProxy* response)
{
    return cvTry([&] { obj->process(*src, *dst, InProxy(*times), InProxy(*response)); });
}

CVAPI(ExceptionStatus) photo_AlignMTB_processShort(cv::AlignMTB* obj,
    std::vector<cv::Mat>* src, std::vector<cv::Mat>* dst)
{
    return cvTry([&] { obj->process(*src, *dst); });
}

CVAPI(ExceptionStatus) photo_AlignMTB_calculateShift(cv::AlignMTB* obj,
    const interop::InputArrayProxy* img0, const interop::InputArrayProxy* img1,
    interop::Point* returnValue)
{
    return cvTry([&] { *returnValue = c(obj->calculateShift(InProxy(*img0), InProxy(*img1))); });
}

CVAPI(ExceptionStatus) photo_AlignMTB_shiftMat(cv::AlignMTB* obj,
    const interop::InputArrayProxy* src, const interop::OutputArrayProxy* dst,
    interop::Point shift)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        obj->shiftMat(InProxy(targets, *src), bound_dst, cpp(shift));
    });
}

CVAPI(ExceptionStatus) photo_AlignMTB_computeBitmaps(cv::AlignMTB* obj,
    const interop::InputArrayProxy* img, const interop::OutputArrayProxy* tb,
    const interop::OutputArrayProxy* eb)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_tb = targets(*tb);
        auto bound_eb = targets(*eb);
        obj->computeBitmaps(InProxy(targets, *img), bound_tb, bound_eb);
    });
}

CVAPI(ExceptionStatus) photo_AlignMTB_getMaxBits(cv::AlignMTB* obj, int* value)
{ return cvTry([&] { *value = obj->getMaxBits(); }); }
CVAPI(ExceptionStatus) photo_AlignMTB_setMaxBits(cv::AlignMTB* obj, int value)
{ return cvTry([&] { obj->setMaxBits(value); }); }
CVAPI(ExceptionStatus) photo_AlignMTB_getExcludeRange(cv::AlignMTB* obj, int* value)
{ return cvTry([&] { *value = obj->getExcludeRange(); }); }
CVAPI(ExceptionStatus) photo_AlignMTB_setExcludeRange(cv::AlignMTB* obj, int value)
{ return cvTry([&] { obj->setExcludeRange(value); }); }
CVAPI(ExceptionStatus) photo_AlignMTB_getCut(cv::AlignMTB* obj, int* value)
{ return cvTry([&] { *value = obj->getCut() ? 1 : 0; }); }
CVAPI(ExceptionStatus) photo_AlignMTB_setCut(cv::AlignMTB* obj, int value)
{ return cvTry([&] { obj->setCut(value != 0); }); }

// ReSharper disable IdentifierTypo
// ReSharper disable CppInconsistentNaming
// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile

CVAPI(ExceptionStatus) photo_createCalibrateDebevec(
    int samples,
    float lambda,
    int random,
    cv::Ptr<cv::CalibrateDebevec> **returnValue) 
{
    return cvTry([&] {
        *returnValue = clone(cv::createCalibrateDebevec(samples, lambda, random != 0));
    });
}

CVAPI(ExceptionStatus) photo_Ptr_CalibrateDebevec_delete(cv::Ptr<cv::CalibrateDebevec> *obj)
{
    return cvTry([&] {
        delete obj;
    });
}

CVAPI(ExceptionStatus) photo_Ptr_CalibrateDebevec_get(cv::Ptr<cv::CalibrateDebevec> *obj, cv::CalibrateDebevec **returnValue)
{
    return cvTry([&] {
        *returnValue = obj->get();
    });
}

CVAPI(ExceptionStatus) photo_CalibrateDebevec_getLambda(cv::CalibrateDebevec *obj, float *returnValue)
{
    return cvTry([&] {
        *returnValue = obj->getLambda();
    });
}
CVAPI(ExceptionStatus) photo_CalibrateDebevec_setLambda(cv::CalibrateDebevec *obj, float value)
{
    return cvTry([&] {
        obj->setLambda(value);
    });
}

CVAPI(ExceptionStatus) photo_CalibrateDebevec_getSamples(cv::CalibrateDebevec *obj, int *returnValue)
{
    return cvTry([&] {
        *returnValue = obj->getSamples();
    });
}
CVAPI(ExceptionStatus) photo_CalibrateDebevec_setSamples(cv::CalibrateDebevec *obj, int value)
{
    return cvTry([&] {
        obj->setSamples(value);
    });
}

CVAPI(ExceptionStatus) photo_CalibrateDebevec_getRandom(cv::CalibrateDebevec *obj, int *returnValue)
{
    return cvTry([&] {
        *returnValue = obj->getRandom() ? 1 : 0;
    });
}
CVAPI(ExceptionStatus) photo_CalibrateDebevec_setRandom(cv::CalibrateDebevec *obj, int value)
{
    return cvTry([&] {
        obj->setRandom(value != 0);
    });
}

CVAPI(ExceptionStatus) photo_createCalibrateRobertson(
    int max_iter,
    float threshold,
    cv::Ptr<cv::CalibrateRobertson> **returnValue)
{
    return cvTry([&] {
        *returnValue = clone(cv::createCalibrateRobertson(max_iter, threshold));
    });
}

CVAPI(ExceptionStatus) photo_Ptr_CalibrateRobertson_delete(cv::Ptr<cv::CalibrateRobertson> *obj)
{
    return cvTry([&] {
        delete obj;
    });
}

CVAPI(ExceptionStatus) photo_Ptr_CalibrateRobertson_get(cv::Ptr<cv::CalibrateRobertson> *obj, cv::CalibrateRobertson **returnValue)
{
    return cvTry([&] {
        *returnValue = obj->get();
    });
}

CVAPI(ExceptionStatus) photo_CalibrateRobertson_getMaxIter(cv::CalibrateRobertson *obj, int *returnValue)
{
    return cvTry([&] {
        *returnValue = obj->getMaxIter();
    });
}
CVAPI(ExceptionStatus) photo_CalibrateRobertson_setMaxIter(cv::CalibrateRobertson *obj, int value)
{
    return cvTry([&] {
        obj->setMaxIter(value);
    });
}

CVAPI(ExceptionStatus) photo_CalibrateRobertson_getThreshold(cv::CalibrateRobertson *obj, float *returnValue)
{
    return cvTry([&] {
        *returnValue = obj->getThreshold();
    });
}
CVAPI(ExceptionStatus) photo_CalibrateRobertson_setThreshold(cv::CalibrateRobertson *obj, float value)
{
    return cvTry([&] {
        obj->setThreshold(value);
    });
}

CVAPI(ExceptionStatus) photo_CalibrateRobertson_getRadiance(cv::CalibrateRobertson *obj, cv::Mat *returnValue)
{
    return cvTry([&] {
        obj->getRadiance().copyTo(*returnValue);
    });
}


CVAPI(ExceptionStatus) photo_CalibrateCRF_process(
    cv::CalibrateCRF *obj,
    cv::Mat ** srcImgs,
    int srcImgsLength,
    const interop::OutputArrayProxy* dst,
    float* times)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);

        // Build Mat Vector of images
        std::vector<cv::Mat> srcImgsVec(srcImgsLength);

        // Build float Vector of times
        std::vector<float> times_vec(srcImgsLength);
    
        for (int i = 0; i < srcImgsLength; i++) {
            srcImgsVec[i] = *srcImgs[i];
            times_vec[i] = times[i];
        }

        obj->process(srcImgsVec, bound_dst, times_vec);
    });
}

CVAPI(ExceptionStatus) photo_createMergeDebevec(cv::Ptr<cv::MergeDebevec>** returnValue)
{
    return cvTry([&] {
        *returnValue = clone(cv::createMergeDebevec());
    });
}
CVAPI(ExceptionStatus) photo_Ptr_MergeDebevec_delete(cv::Ptr<cv::MergeDebevec>* obj)
{
    return cvTry([&] {
        delete obj;
    });
}
CVAPI(ExceptionStatus) photo_Ptr_MergeDebevec_get(cv::Ptr<cv::MergeDebevec>* obj, cv::MergeDebevec **returnValue)
{
    return cvTry([&] {
        *returnValue = obj->get();
    });
}

CVAPI(ExceptionStatus) photo_createMergeMertens(cv::Ptr<cv::MergeMertens>** returnValue)
{
    return cvTry([&] {
        *returnValue = clone(cv::createMergeMertens());
    });
}

CVAPI(ExceptionStatus) photo_createMergeRobertson(cv::Ptr<cv::MergeRobertson>** returnValue)
{
    return cvTry([&] { *returnValue = clone(cv::createMergeRobertson()); });
}
CVAPI(ExceptionStatus) photo_Ptr_MergeRobertson_delete(cv::Ptr<cv::MergeRobertson>* obj)
{ return cvTry([&] { delete obj; }); }
CVAPI(ExceptionStatus) photo_Ptr_MergeRobertson_get(cv::Ptr<cv::MergeRobertson>* obj, cv::MergeRobertson** returnValue)
{ return cvTry([&] { *returnValue = obj->get(); }); }

CVAPI(ExceptionStatus) photo_MergeRobertson_process(cv::MergeRobertson* obj,
    std::vector<cv::Mat>* src, const interop::OutputArrayProxy* dst,
    const interop::InputArrayProxy* times)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        const auto input = InProxy(targets, *times);
        const cv::Mat timesMat = static_cast<const cv::_InputArray&>(input).getMat();
        CV_Assert(timesMat.type() == CV_32FC1);
        obj->process(*src, bound_dst, timesMat);
    });
}
CVAPI(ExceptionStatus) photo_Ptr_MergeMertens_delete(cv::Ptr<cv::MergeMertens>* obj)
{
    return cvTry([&] {
        delete obj;
    });
}
CVAPI(ExceptionStatus) photo_Ptr_MergeMertens_get(cv::Ptr<cv::MergeMertens>* obj, cv::MergeMertens **returnValue)
{
    return cvTry([&] {
        *returnValue = obj->get();
    });
}

CVAPI(ExceptionStatus) photo_MergeExposures_process(
    cv::MergeExposures* obj,
    cv::Mat** srcImgs,
    int srcImgsLength,
    const interop::OutputArrayProxy* dst,
    float* times,
    const interop::InputArrayProxy* response)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        std::vector<cv::Mat> srcImgsVec(srcImgsLength);
        std::vector<float> times_vec(srcImgsLength);
        for (int i = 0; i < srcImgsLength; i++) {
            srcImgsVec[i] = *srcImgs[i];
            times_vec[i] = times[i];
        }
        obj->process(srcImgsVec, bound_dst, times_vec, InProxy(targets, *response));
    });
}

CVAPI(ExceptionStatus) photo_MergeMertens_process(
    cv::MergeMertens* obj,
    cv::Mat** srcImgs,
    int srcImgsLength,
    const interop::OutputArrayProxy* dst)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_dst = targets(*dst);
        std::vector<cv::Mat> srcImgsVec(srcImgsLength);
        for (int i = 0; i < srcImgsLength; i++) {
            srcImgsVec[i] = *srcImgs[i];
        }
        obj->process(srcImgsVec, bound_dst);
    });
}

#endif // NO_PHOTO
