#pragma once

#ifndef NO_CONTRIB

// ReSharper disable IdentifierTypo
// ReSharper disable CppInconsistentNaming
// ReSharper disable CppNonInlineFunctionDefinitionInHeaderFile

#include "include_opencv.h"

CVAPI(ExceptionStatus) signal_resampleSignal(
    const interop::InputArrayProxy* inputSignal,
    const interop::OutputArrayProxy* outSignal,
    int inFreq, int outFreq)
{
    return cvTry([&](MatOutputs& targets) {
        auto bound_outSignal = targets(*outSignal);
        cv::signal::resampleSignal(InProxy(targets, *inputSignal), bound_outSignal, inFreq, outFreq);
    });
}

#endif // NO_CONTRIB
