# OpenCvSharp binding inventory

Run from the repository root using the .NET 10 SDK and a trusted local Release build.

```sh
dotnet build src/OpenCvSharp/OpenCvSharp.csproj -c Release
dotnet run --project tool/OpenCvSharp.BindingAudit -c Release -- src/OpenCvSharp/bin/Release/net8.0/OpenCvSharp.dll src/OpenCvSharpExtern inventory.tsv
```

An optional fourth argument names a text file containing one exported symbol per line. Windows CI supplies separate lists for the full and slim builds. The tool never loads the native binary.

The tool compares each OpenCvSharpExtern LibraryImport entry point with CVAPI headers, including vector and warper macro invocations. Missing definitions and parameter count mismatches fail the check. All conditional branches are scanned together. Each supplied export list must include `core_getBindingAbiVersion`. Other exports are informational because profiles enable different modules.

The TSV lists direct callers in the managed assembly, including delegate creation. A blank caller field warrants review. Other assemblies, reflection, conditional builds and public low-level API users may still depend on a symbol. The header scanner targets this repository's conventions. It does not check parameter order, widths, struct layout or calling conventions.

## Binding ABI version policy

Keep the C export `void core_getBindingAbiVersion(int32_t* major, int32_t* minor)` and its cdecl calling convention stable in all profiles. The version is independent of the OpenCV and package versions. Update the native values in `core.h` and the managed requirements in `NativeMethods.cs` together when a new binding contract is required.

- Increment major and reset minor for removals, incompatible signatures, calling convention changes or incompatible layout changes.
- Increment minor for compatible additions. Managed callers accept a newer minor within the same major.
- Keep both values for implementation-only fixes.

An older managed library may never check the ABI. Avoid reusing exported names for incompatible signatures. ABI 1.0 includes fixed-type output proxies, the combined view layout query, checked 2D access and reusable Mat release.
