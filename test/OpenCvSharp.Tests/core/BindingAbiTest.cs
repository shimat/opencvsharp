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
        // A failed type initializer is cached. Isolate it from the other tests and
        // use the test host as a library without any OpenCvSharpExtern exports.
        var context = new AssemblyLoadContext("MissingBindingAbi", isCollectible: true);
        try
        {
            var assembly = context.LoadFromAssemblyPath(typeof(NativeMethods).Assembly.Location);
            NativeLibrary.SetDllImportResolver(assembly, (name, _, _) =>
                name == NativeMethods.DllExtern ? NativeLibrary.GetMainProgramHandle() : IntPtr.Zero);
            var methods = assembly.GetType(typeof(NativeMethods).FullName!, throwOnError: true)!;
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
        }
    }
}
