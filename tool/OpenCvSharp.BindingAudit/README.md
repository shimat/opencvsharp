# OpenCvSharp binding inventory

BindingAudit checks that the managed library calls the native functions it declares and that the corresponding C++ wrappers exist with the expected number of parameters. It also checks Wasm fallbacks and can inspect how wrappers handle typed Mat outputs.

## Run the audit

Run from the repository root using the .NET 10 SDK and a trusted local Release build.

```sh
dotnet build src/OpenCvSharp/OpenCvSharp.csproj -c Release
dotnet run --project tool/OpenCvSharp.BindingAudit -c Release -- src/OpenCvSharp/bin/Release/net8.0/OpenCvSharp.dll src/OpenCvSharpExtern inventory.tsv
```

An optional fourth argument names a text file containing one exported symbol per line. Windows CI supplies separate lists for the full and slim builds. The tool never loads the native binary.

The tool compares each OpenCvSharpExtern LibraryImport entry point with CVAPI headers, including vector and warper macro invocations. Missing definitions and parameter count mismatches fail the check. All conditional branches are scanned together. Each supplied export list must include `core_getBindingAbiVersion`. Other exports are informational because profiles enable different modules.

When `wasm_unavailable.cpp` is present, the audit checks each fallback against the CVAPI declarations for name, parameter count and array proxy positions. This catches stale stubs after renaming an import. It cannot discover a missing stub or verify opaque handle types. The browser link tests cover the actual Wasm build.

The TSV lists direct callers in the managed assembly, including delegate creation. An import without a caller fails the audit. Check for a wrapper calling the wrong getter, setter or deleter before removing a declaration. Native-only symbols are still reported for review. Other assemblies, reflection, conditional builds and public low-level API users may still depend on a symbol. The header scanner targets this repository's conventions. It does not check parameter order, widths, struct layout or calling conventions.

## Follow one binding through the code

Start with [Program.cs](Program.cs). For example, follow `core_UMat_copyTo` through these steps.

1. [ManagedBindings.cs](ManagedBindings.cs) reads the compiled assembly. The import names the native entry point. IL references identify `OpenCvSharp.UMat.CopyTo` as its caller, even though the C# source can use overloads.
2. [NativeHeaders.cs](NativeHeaders.cs) finds the `CVAPI` definition in [core_UMat.h](../../src/OpenCvSharpExtern/core_UMat.h). Its three parameters are the source, destination and mask.
3. [Binding.cs](Binding.cs) joins the two sides by entry point and checks the caller and parameter count. Removing the mask from only the native signature would fail this check.
4. With `--check-mat-proxies`, [MatProxyAudit.cs](MatProxyAudit.cs) checks that the wrapper registers the destination before resolving the mask. Passing the original destination directly would fail this check even if the parameter counts matched.
5. [AuditReports.cs](AuditReports.cs) writes the inventory and optional Mat review. The proxy checker writes its own findings to the requested file.

[WasmAudit.cs](WasmAudit.cs) separately checks the fallback declarations for disabled modules. For example, renaming an intensity transform in the import and header while leaving its old Wasm stub would fail this check.

Exit codes are 0 for a clean audit, 1 for findings and 2 for invalid arguments.

## Reviewing Mat boundaries

Append `--mat-review report.tsv` after the inventory path or optional export list. This separate report is informational and leaves the normal inventory and exit criteria unchanged.

```sh
dotnet run --project tool/OpenCvSharp.BindingAudit -c Release -- src/OpenCvSharp/bin/Release/net8.0/OpenCvSharp.dll src/OpenCvSharpExtern inventory.tsv --mat-review report.tsv
```

Each native row describes a Mat parameter at a one-based position for one definition and managed import. Multiple imports can share an entry point. Group by symbol and position to count distinct parameter slots. Use the signature and direct callers to check which overloads can receive a caller-owned Mat.

| Kind | What to review |
| --- | --- |
| Direct | A mutable Mat pointer or reference can be an input, an in-place edit, a temporary or a caller-provided output. Check whether the callee can replace the header without honoring the destination type. |
| Const | The declaration marks the Mat as const. This does not guarantee immutable pixels. |
| OutHeader | For a double pointer paired with a managed out parameter, check whether the wrapper owns the returned header. |
| Array | A double pointer paired with an array or pointer span can write back to existing elements. |
| Indirect | Inspect other double pointers manually. |
| OutputArrayProxy, InputOutputArrayProxy | Check the upstream implementation for header replacement through `getMatRef()`, `assign()` or similar operations. A fixed type on the proxy alone cannot enforce this for all OpenCV functions. |
| HeaderUse | One direct managed caller per IntPtr-based Mat constructor or supported factory. Check callbacks and borrowed lifetimes here. |

`Evidence` highlights common spellings of address returns, Mat allocations, element assignments and element copies between consecutive CVAPI declarations. The scan can include helper code or miss aliases, indirect writes and other spellings. Empty evidence does not prove safety. The report inventories proxy declarations only. It does not analyze upstream OpenCV implementations or model C++ data flow, vector containers or arbitrary pointer conversions.

## Checking Mat proxy wrappers

Append `--check-mat-proxies issues.tsv` last, after any export list and `--mat-review` option. Windows x64 CI enables this check for both profiles and uploads the reports with the binding inventories.

For each CVAPI definition with an OutputArrayProxy or InputOutputArrayProxy parameter, use this pattern:

```cpp
return cvTry([&](MatOutputs& targets) {
    auto bound_dst = targets(*dst);
    cv::bitwise_not(InProxy(targets, *src), bound_dst, InProxy(targets, *mask));
});
```

Register every output exactly once in consecutive declarations at the start of the lambda. Use `targets.optional(dst)` for a nullable output. Pass the resulting locals to helpers. Convert every input proxy with the same context, including masks. This ensures registration precedes input lookup regardless of argument evaluation order. The scanner also accepts cvTryMat and named InProxy locals.

For direct Mat destinations, use the `_Output` suffix and pass `bound_dst.getMatRef()` where OpenCV needs a mutable Mat reference. For collections use `_Outputs` and register `auto bound_items = targets.array(items, itemsLength);`. In these wrappers the scanner also checks that raw Mat inputs use `targets.input(*src)` or `targets.input(*items[i])`.

The report lists the export, header location, parameter and finding. Unsupported wrapper shapes and unrecognized proxy uses fail the check. The scanner checks tokens in the header inventory. It cannot verify argument roles, local data flow, helper implementations, arbitrary raw Mat pointers, type aliases or arbitrary macro expansions. A clean report still requires compilation and behavioral tests.

## Binding ABI version policy

Keep the C export `void core_getBindingAbiVersion(int32_t* major, int32_t* minor)` and its cdecl calling convention stable in all profiles. The version is independent of the OpenCV and package versions. Update the native values in `core.h` and the managed requirements in `NativeMethods.cs` together when a new binding contract is required.

- Increment major and reset minor for removals, incompatible signatures, calling convention changes or incompatible layout changes.
- Increment minor for compatible additions. Managed callers accept a newer minor within the same major.
- Keep both values for implementation-only fixes.

An older managed library may never check the ABI. Avoid reusing exported names for incompatible signatures. ABI 1.0 includes fixed-type output proxies, the combined view layout query, checked 2D access and reusable Mat release.

ABI 2.0 replaces 32 exports that took direct Mat destinations with renamed exports taking output proxies. Rebuild both sides together. The corresponding low-level imports are internal.

ABI 3.0 removes obsolete imports and exports, unifies UMat copy paths and replaces ambiguous overload numbers. Vector constructors use `new`, `newWithSize` and `newFromArray`. Keep digits that are part of the OpenCV API name such as `elemSize1` and `predict2`.
