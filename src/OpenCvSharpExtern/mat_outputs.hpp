#pragma once

#include <opencv2/core.hpp>
#include <memory>
#include <optional>
#include <type_traits>
#include <utility>
#include <vector>

namespace interop
{
    struct OutputArrayProxy;
    struct InputOutputArrayProxy;
}

// One per cvTry call. Only fixed-type Mats need a temporary header. Pixels are
// shared, so a failed call can still have changed the contents of an existing buffer.
class MatOutputs
{
    struct Slot
    {
        cv::Mat& owner;
        cv::Mat work;
        const int expectedType;
        std::unique_ptr<Slot> next;

        explicit Slot(cv::Mat& mat) : owner(mat), work(mat), expectedType(mat.type()) {}
    };

    // Keep the first slot inline and all addresses stable as more outputs are bound.
    std::optional<Slot> first;

    Slot* find(cv::Mat& mat)
    {
        for (auto* slot = first ? &*first : nullptr; slot; slot = slot->next.get())
            if (&slot->owner == &mat)
                return slot;
        return nullptr;
    }

    cv::Mat& stage(cv::Mat& mat)
    {
        if (!first)
            return first.emplace(mat).work;
        auto* slot = &*first;
        while (&slot->owner != &mat)
        {
            if (!slot->next)
                slot->next = std::make_unique<Slot>(mat);
            slot = slot->next.get();
        }
        return slot->work;
    }

    // Compare the logical header, including ROI bounds, ownership and tensor layout.
    // A reshape can keep the same data pointer. Unused dimension slots are irrelevant.
    static bool sameHeader(const cv::Mat& a, const cv::Mat& b)
    {
        if (a.data != b.data || a.u != b.u || a.flags != b.flags || a.dims != b.dims ||
            a.rows != b.rows || a.cols != b.cols || a.datastart != b.datastart ||
            a.dataend != b.dataend || a.datalimit != b.datalimit || a.allocator != b.allocator ||
            a.size.dims != b.size.dims || a.size.layout != b.size.layout || a.size.C != b.size.C)
            return false;
        for (int i = 0; i < a.dims; ++i)
            if (a.size.p[i] != b.size.p[i] || a.step.p[i] != b.step.p[i])
                return false;
        return true;
    }

    template<typename Array>
    Array fixed(void* handle, int kind, cv::AccessFlag access);

public:
    MatOutputs() = default;
    MatOutputs(const MatOutputs&) = delete;
    MatOutputs& operator=(const MatOutputs&) = delete;

    cv::_OutputArray operator()(const interop::OutputArrayProxy& p);
    cv::_InputOutputArray operator()(const interop::InputOutputArrayProxy& p);
    cv::_OutputArray optional(const interop::OutputArrayProxy* p);
    std::vector<cv::Mat*> array(const interop::OutputArrayProxy* items, int count);

    // Bind all outputs before converting inputs. OpenCV checks header identity
    // for some in-place operations. Distinct ROIs may share a data pointer.
    cv::Mat& input(cv::Mat& src)
    {
        auto* slot = find(src);
        return slot ? slot->work : src;
    }

    const cv::Mat& input(const cv::Mat& src)
    {
        return input(const_cast<cv::Mat&>(src));
    }

    void commit()
    {
        if (!first)
            return;

        // Validate every destination before publishing any replacement header.
        for (auto* slot = &*first; slot; slot = slot->next.get())
            if (slot->work.type() != slot->expectedType)
                CV_Error_(cv::Error::StsUnmatchedFormats,
                    ("Typed Mat output type changed from %d to %d", slot->expectedType, slot->work.type()));

        for (auto* slot = &*first; slot; slot = slot->next.get())
            if (!sameHeader(slot->owner, slot->work))
                slot->owner = std::move(slot->work);
    }
};
