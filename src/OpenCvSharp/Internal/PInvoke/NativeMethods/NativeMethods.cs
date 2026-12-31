using System.Runtime.InteropServices;

// AssemblyDirectory is needed on .NET 10+: NativeAOT and single-file apps no longer look next to the
// executable on Linux and macOS unless it is listed. SafeDirectories alone does not include it.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories | DllImportSearchPath.AssemblyDirectory)]

// ReSharper disable InconsistentNaming
#pragma warning disable 1591

namespace OpenCvSharp.Internal;

/// <summary>
/// P/Invoke methods for the OpenCV C++ interface.
/// </summary>
public static partial class NativeMethods
{
    public const string DllExtern = "OpenCvSharpExtern";

    // An explicit type initializer gates even direct calls to the generated imports.
    // This version is independent of OpenCV, NuGet and optional modules.
    static NativeMethods()
    {
        const int requiredMajor = 3;
        const int requiredMinor = 1;
        const string remedy = "Install matching OpenCvSharp managed and native packages and remove stale copies of OpenCvSharpExtern.";
        int major, minor;
        try
        {
            core_getBindingAbiVersion(out major, out minor);
        }
        catch (EntryPointNotFoundException ex)
        {
            throw new NotSupportedException(
                $"OpenCvSharpExtern binding ABI {requiredMajor}.{requiredMinor} required, but the loaded library has no ABI version entry point. {remedy}", ex);
        }

        if (major != requiredMajor || minor < requiredMinor)
            throw new NotSupportedException(
                $"OpenCvSharpExtern binding ABI {requiredMajor}.{requiredMinor} required, found {major}.{minor}. {remedy}");
    }

    private const UnmanagedType StringUnmanagedTypeWindows = UnmanagedType.LPStr;

    private const UnmanagedType StringUnmanagedTypeNotWindows =
        UnmanagedType.LPUTF8Str;

    public static void HandleException(ExceptionStatus status)
    {
        // The native wrapper caught an exception and reported it through the status
        // return value (on every platform). Surface the recorded details as a managed exception.
        if (status == ExceptionStatus.Occurred)
        {
            ExceptionHandler.ThrowPossibleException();
        }
    }
}
