# Issue Backlog

> Last updated: 2026-12-31  
> Scope: issues closed as stale that appear actionable or are waiting for more information.

Check off items as they are resolved.

---

## ✅ Quick wins (small, self-contained fixes)

### [x] #1766 — IL3000 warning with PublishTrimmed / PublishAoT

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1766
- **Root cause**: `WindowsLibraryLoader.cs` uses `Assembly.Location`, which always returns an empty string in single-file / AoT apps, triggering the IL3000 trimming warning.
- **Fix**: Replace `Assembly.Location` with `AppContext.BaseDirectory` (one-line change).
- **Effort**: Low

---

### [x] #1704 — Assembly version reported as `0.0.0.0`

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1704
- **Root cause**: `AssemblyVersion` and `FileVersion` were not aligned with the NuGet package version. The csproj now has them hardcoded to `4.13.0.0`, so the `0.0.0.0` symptom may already be resolved. The remaining issue is that these values must be updated manually on each release.
- **Note**: Because OpenCvSharp is a strong-named assembly (`SignAssembly=true`), bumping `AssemblyVersion` on every release would be a breaking change for .NET Framework consumers (binding redirects required). The recommended approach is to keep `AssemblyVersion` pinned to the major version (e.g. `4.0.0.0`) and only align `FileVersion` / `InformationalVersion` with the NuGet package version automatically via CI.
- **Fix**: Keep `AssemblyVersion` at `4.0.0.0` (major-pinned); `FileVersion` is intentionally pinned to `4.0.0.0` in `Directory.Build.props` (due to Windows PE/FILEVERSION 65535-per-component limits and the project comment in `Directory.Build.props`); `InformationalVersion` remains automated from `$(Version)` by the SDK. The recommended approach is to pin `AssemblyVersion` to the major version (e.g., `4.0.0.0`) and automate only `InformationalVersion` in CI.
- **Effort**: Low–Medium

---

## 🔧 Medium effort

### [x] #1765 — Native DLLs copied twice when targeting .NET Framework 4.8

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1765
- **Root cause**: NuGet restore already copies the `runtimes/` DLLs to the output directory, but the package's custom `.targets` file copies them again into `dll/x64`, resulting in duplicates.
- **Fix**: Add a condition to the custom copy task in the `.targets` file so it is skipped when NuGet has already handled the copy (i.e., on net48 targets).
- **Effort**: Medium

---

### [x] #1753 — `NativeMethods` static constructor fires too early

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1753
- **Root cause**: `NativeMethods` performed an automatic pre-flight P/Invoke in its static constructor, before applications could reliably configure custom native library resolution.
- **Fix**: Removed the static constructor and the obsolete `TryPInvoke()` and `LoadLibraries()` helpers from OpenCvSharp5. Native libraries are now resolved by the .NET runtime on the first ordinary OpenCvSharp API call, so applications can register `NativeLibrary.SetDllImportResolver` via `typeof(NativeMethods).Assembly` beforehand.
- **Effort**: Medium

---

### [ ] #1731 — WASM runtime fails to publish under .NET 9 with trimming/linking enabled

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1731
- **Root cause**: `OpenCvSharp4.runtime.wasm` shipped `OpenCvSharpExtern.a` compiled with Emscripten 3.1.32 (.NET 8 era). .NET 9 uses Emscripten 3.1.56, whose C++ stdlib ABI differs, causing `undefined symbol` linker errors.
- **Current state**: `OpenCvSharp5.runtime.wasm` ships archives built with Emscripten 3.1.56 and 6.0.2. The `net8.0` props file, which also applies to `net9.0` projects, references the 3.1.56 archive, and `.github/workflows/wasm.yml` publishes a Release consumer for `net8.0`, `net10.0` and `net11.0` and fails on undefined symbols.
- **Remaining**: No `net9.0` publish is tested, so the reported scenario is unverified. Add `net9.0` to the browser test matrix in `.github/workflows/wasm.yml` (and to the test project) and check this off once it passes.
- **Effort**: Low

---

## 🏗️ Large effort

### [x] #1743 — No NuGet runtime package for Windows ARM64

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1743
- **Resolution**: `OpenCvSharp5.runtime.win-arm64` and `OpenCvSharp5.runtime.win-arm64.slim` are packaged from `packaging/nuget/`. The `build-arm64` job in `.github/workflows/windows.yml` builds both variants and tests the full native DLL, `.github/workflows/publish_nuget.yml` downloads them for release, and `README.md` documents the installation.

---

### [x] #1737 — Camera calibration with `CharucoBoard` not supported

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1737
- **Resolution**: `CharucoBoard` and `CharucoDetector` are now implemented (`src/OpenCvSharp/Modules/aruco/`). The original request (instantiating a `CharucoBoard`) is fully addressed. A dedicated aruco `CalibrateCamera` overload is not wrapped, but `Cv2.CalibrateCamera` from the `calib3d` module serves as a drop-in alternative.

---

## ⏸️ On hold (need more information)

### #1774 — Suspected memory leak in `CvtColor BGR2RGBA`

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1774
- **Note**: Cannot confirm this is a wrapper bug without a verified minimal repro showing native heap growth (e.g. via a native heap profiler). Revisit if a clean repro is provided.

### [x] #1748 — `libssl.lib` linked in `OpenCvSharpExtern.vcxproj`

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1748
- **Resolution**: `OpenCvSharpExtern.vcxproj` and the CMake files no longer reference `libssl`. The linker entries were removed in commit `08f10f20`.

### #1745 — Intermittent `AccessViolationException` in `CLAHE.Apply`

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1745
- **Note**: Occurs roughly once every few days. Hard to attribute to the wrapper layer without a repro. Likely a race condition or memory corruption in native OpenCV. Revisit if a repro is found.

### #1863 — Crash in `BarcodeDetector` (0xc0000409)

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1863
- **Note**: Not reproduced by our tests. The reporter saw the crash with `DetectAndDecode` on a 30x30 black image (OpenCvSharp 4.13.0.20260330, Windows 11, .NET 8 and 9). No fix has been identified. Revisit if the crash is reported on a current release.

### #1789 — `ConcatLayer` throws "Inconsistent shape"

- **State**: closed (stale)
- **URL**: https://github.com/shimat/opencvsharp/issues/1789
- **Note**: Reportedly fixed in OpenCV 4.10, but the reporter sees it on 4.11. Likely an ONNX export configuration issue. No fix has been verified, and it cannot be investigated without the model file.
