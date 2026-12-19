using System.Runtime.InteropServices;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]

// ReSharper disable InconsistentNaming
#pragma warning disable 1591

namespace OpenCvSharp.Internal;

/// <summary>
/// P/Invoke methods for the OpenCV C++ interface.
/// </summary>
public sealed partial class NativeMethods : NativePlatform
{
    private NativeMethods() { }

    public const string DllExtern = "OpenCvSharpExtern";

    // An explicit type initializer gates even direct calls to the generated imports.
    // This version is independent of OpenCV, NuGet and optional modules.
    static NativeMethods()
    {
        const int requiredMajor = 2;
        const int requiredMinor = 0;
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

/// <summary>
/// Managed platform queries inherited by NativeMethods. Calling a static member
/// initializes its declaring type, keeping these checks independent of the native ABI.
/// </summary>
public abstract class NativePlatform
{
    private protected NativePlatform() { }

    /// <summary>
    /// Returns whether the OS is Windows or not
    /// </summary>
    /// <returns></returns>
    public static bool IsWindows()
    {
        return OperatingSystem.IsWindows();
    }

    /// <summary>
    /// Returns whether the OS is *nix or not
    /// </summary>
    /// <returns></returns>
    public static bool IsUnix()
    {
        return OperatingSystem.IsLinux() ||
               OperatingSystem.IsMacOS() ||
               OperatingSystem.IsFreeBSD();
    }

    /// <summary>
    /// Returns whether the runtime is Mono or not
    /// </summary>
    /// <returns></returns>
    public static bool IsMono()
    {
        return (Type.GetType("Mono.Runtime") is not null);
    }

    /// <summary>
    /// Returns whether the architecture is Wasm or not
    /// </summary>
    /// <returns></returns>
    public static bool IsWasm()
    {
        return RuntimeInformation.OSArchitecture == Architecture.Wasm;
    }

}
