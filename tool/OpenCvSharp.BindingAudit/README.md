# OpenCvSharp binding inventory

Run from the repository root using the .NET 10 SDK and a trusted local Release build.

```sh
dotnet build src/OpenCvSharp/OpenCvSharp.csproj -c Release
dotnet run --project tool/OpenCvSharp.BindingAudit -c Release -- src/OpenCvSharp/bin/Release/net8.0/OpenCvSharp.dll src/OpenCvSharpExtern inventory.tsv
```

An optional fourth argument names a text file containing one exported symbol per line. Windows CI supplies separate lists for the full and slim builds. The tool never loads the native binary.

The tool compares each OpenCvSharpExtern LibraryImport entry point with CVAPI headers, including vector and warper macro invocations. Missing definitions and parameter count mismatches fail the check. All conditional branches are scanned together. Exports are informational because profiles enable different modules.

The TSV lists direct callers in the managed assembly, including delegate creation. A blank caller field warrants review. Other assemblies, reflection, conditional builds and public low-level API users may still depend on a symbol. The header scanner targets this repository's conventions. It does not check parameter order, widths, struct layout or calling conventions.
