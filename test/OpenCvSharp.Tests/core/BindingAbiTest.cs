using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using OpenCvSharp.Internal;
using Xunit;

namespace OpenCvSharp.Tests.Core;

public class BindingAbiTest
{
    [Fact]
    public void MissingVersionExportStopsTheFirstNativeCall()
    {
        // A failed type initializer is cached. Isolate it from the other tests.
        // On macOS the process handle can resolve symbols from already loaded libraries.
        var context = new AssemblyLoadContext("MissingBindingAbi", isCollectible: true);
        var library = OperatingSystem.IsMacOS()
            ? NativeLibrary.Load("/usr/lib/libSystem.B.dylib")
            : NativeLibrary.GetMainProgramHandle();
        try
        {
            var assembly = context.LoadFromAssemblyPath(typeof(NativeMethods).Assembly.Location);
            var resolutions = 0;
            NativeLibrary.SetDllImportResolver(assembly, (name, _, _) =>
            {
                if (name != NativeMethods.DllExtern)
                    return IntPtr.Zero;
                resolutions++;
                return library;
            });
            var methods = assembly.GetType(typeof(NativeMethods).FullName!, throwOnError: true)!;
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy;
            foreach (var query in new[] { nameof(NativeMethods.IsWindows), nameof(NativeMethods.IsUnix),
                         nameof(NativeMethods.IsMono), nameof(NativeMethods.IsWasm) })
                Assert.IsType<bool>(methods.GetMethod(query, flags)!.Invoke(null, null));
            Assert.Equal(0, resolutions);

            var call = methods.GetMethod(nameof(NativeMethods.core_getVersionMajor))!;
            var error = Assert.Throws<TargetInvocationException>(() => call.Invoke(null, [0]));
            var initialization = Assert.IsType<TypeInitializationException>(error.InnerException);
            var mismatch = Assert.IsType<NotSupportedException>(initialization.InnerException);
            Assert.Contains("OpenCvSharpExtern", mismatch.Message, StringComparison.Ordinal);
            var missing = Assert.IsType<EntryPointNotFoundException>(mismatch.InnerException);
            Assert.Contains("core_getBindingAbiVersion", missing.Message, StringComparison.Ordinal);
        }
        finally
        {
            context.Unload();
            if (OperatingSystem.IsMacOS())
                NativeLibrary.Free(library);
        }
    }
}
