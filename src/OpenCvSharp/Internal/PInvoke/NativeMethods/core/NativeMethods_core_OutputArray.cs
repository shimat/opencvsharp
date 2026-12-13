using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#pragma warning disable 1591
#pragma warning disable CA1401 // P/Invokes should not be visible
#pragma warning disable IDE1006 // Naming style

namespace OpenCvSharp.Internal;

static partial class NativeMethods
{
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int core_OutputArray_proxyAbiVersion();

    // Shared by all element types and both output proxies. Older libraries silently
    // map negative kinds to noArray(), so check before sending the first typed output.
    private static readonly Lazy<int> OutputProxyAbi = new(() =>
    {
        try
        {
            return core_OutputArray_proxyAbiVersion();
        }
        catch (EntryPointNotFoundException ex)
        {
            throw new NotSupportedException(
                "Typed Mat outputs require an OpenCvSharpExtern build matching the managed library.", ex);
        }
    });

    internal static void EnsureFixedMatOutputSupport()
    {
        if (OutputProxyAbi.Value != 2)
            throw new NotSupportedException("Typed Mat outputs require output proxy ABI version 2.");
    }

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus core_OutputArray_new_byMat(IntPtr mat, out IntPtr returnValue);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus core_OutputArray_new_byUMat(IntPtr mat, out IntPtr returnValue);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus core_OutputArray_new_byScalar(Scalar val, out IntPtr returnValue);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus core_OutputArray_delete(IntPtr oa);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus core_OutputArray_getMat(OpenCvSafeHandle oa, out IntPtr returnValue);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ExceptionStatus core_OutputArray_getScalar(IntPtr oa, out Scalar returnValue);
}
