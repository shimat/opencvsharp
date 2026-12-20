# Release Process

This document describes the steps required to publish a new version of OpenCvSharp.

---

## Version numbering

NuGet package versions follow the pattern `{opencv_version}.{YYYYMMDD}`, e.g. `5.0.0.20261012`. Every build produced by `windows.yml` / `linux-arm64.yml` / `manylinux.yml` / `macos.yml` / `wasm.yml` carries a `-beta` suffix. By default, `publish_nuget.yml` strips this suffix (from both the package file name and the embedded `.nuspec`) before pushing to NuGet.org. Run the workflow with the `keep_beta` input set to `true` to publish those packages as a pre-release instead. Android is published separately and always keeps its `-beta` suffix.

The version is passed at pack time via `-p:Version=...` in CI. **No source file needs to be edited to change the version number.**

### Assembly versioning policy

Managed assembly attributes are set as follows (see `src/Directory.Build.props`):

| Attribute | Value | Rationale |
|---|---|---|
| `AssemblyVersion` | `4.0.0.0` (major-pinned, hardcoded) | Changing this on every release is a breaking change for .NET Framework consumers of the strong-named assembly — they would need binding redirects in `app.config`. Only bump the major component when there is a breaking API change. |
| `FileVersion` | `4.0.0.0` (hardcoded) | The date-based 4th component (e.g. `20260530`) exceeds the 65535 per-component limit of the Windows FILEVERSION PE resource. |
| `InformationalVersion` | Set automatically by the .NET SDK to `$(Version)` | This is the human-readable version visible in Windows file properties ("Product version") and most tooling. It tracks the NuGet version correctly with no manual action needed. |

### When to bump `AssemblyVersion`

- **Patch / minor OpenCV update** (e.g. 4.13.0 → 4.13.1, or 4.13 → 4.14): **do nothing**. The assembly version stays at `4.0.0.0`.
- **OpenCV major version bump** (e.g. 4.x → 5.x): update `AssemblyVersion` and `FileVersion` in `src/Directory.Build.props` to `5.0.0.0`. Be aware this is a breaking change for .NET Framework consumers.
- **Breaking API change in the C# wrapper** (rare): same as above — bump the major component.

---

## CI workflow

Releases are produced by running the following workflows in order:

1. **`windows.yml`** — builds `OpenCvSharpExtern.dll` (full and slim), runs tests, packs NuGet packages with a `-beta` version suffix.
2. **`linux-arm64.yml`** — builds the Linux ARM64 native library.
3. **`manylinux.yml`** — builds the Linux x64 native library.
4. **`wasm.yml`** — builds the WASM native library.
5. Wait for the Windows, Linux ARM64, manylinux, WASM, and macOS workflows to finish successfully on the same `main` commit.
6. **`publish_nuget.yml`** — downloads only artifacts built from its own commit, validates the package set, strips the `-beta` suffix (unless `keep_beta` is set), and pushes to NuGet.org. If any required build has not completed successfully on that commit, the publish workflow fails rather than using an older artifact.

For an Android beta release, dispatch `android.yml` on the current `main` commit with `managed_version` set to the exact stable OpenCvSharp5 version intended for users. Both RID jobs must pass with that published assembly and the candidate native package. Automatic runs leave this input blank and build both packages locally.

Confirm that nuget.org trusted publishing covers `publish_android_preview.yml` and the `nuget-production` environment. After approval, dispatch that workflow on the same `main` commit with the successful Android run ID. Only `OpenCvSharp5.runtime.android` is published. The shared publish plan checks package identity and both native assets before login. An identical published beta is skipped. If contents differ, retry the original artifact or build a new version. After indexing, verify installation from nuget.org and update the Android installation instructions.

The `OPENCV_VERSION` environment variables in the platform build workflows control the OpenCV version embedded in their package version strings. Keep them aligned with the pinned OpenCV submodule when upgrading OpenCV.

### Retrying a partial NuGet release

NuGet.org cannot replace an existing package ID and version. Reuse the original build artifacts and run `publish_nuget.yml` with `dry_run` first. The workflow checks every ID in [ReleasePackages.psd1](../scripts/nuget/ReleasePackages.psd1) at the exact release version, including beta releases and skipped platforms. When adding a package, update that list as well.

Before signing in, the publish job repeats the check on the release artifacts. It compares each published package with its local counterpart by file path and SHA-256 of the uncompressed contents, including dependencies in the nuspec. ZIP timestamps, compression and the repository signature are ignored. This prevents combining a new managed library with a different native build, even on platforms outside the smoke test matrix.

- If all existing packages match, the workflow pushes the missing packages. A previously skipped platform with a published package must be included for verification.
- If contents differ, recover the original artifacts or rebuild **all** platforms with a fresh version. A new date-based version requires a new build date. Do not bypass the check by skipping a platform.
- A missing download also triggers a registration lookup, including for skipped platforms. If a registered package cannot be downloaded, the workflow stops before publishing.
- Publishing multiple packages is not atomic. After a partial push, wait for NuGet indexing before retrying with the original artifacts and platform selection. Both public endpoints can lag behind an accepted upload.

Run `pwsh -File scripts/nuget/Test-PublishPlan.ps1` to test retry handling offline.

---

## Upgrading OpenCV

1. Update the `opencv` and `opencv_contrib` submodules to the new tag.
2. Update `.github/opencv-version`, `OPENCV_VERSION` in the platform build workflows, and the Docker build contexts and image names.
3. If the FFmpeg DLL name changed, update its filename in `.github/workflows/windows.yml`, `test/OpenCvSharp.Tests/OpenCvSharp.Tests.csproj`, and `packaging/nuget/OpenCvSharp5.runtime.win.csproj` (e.g. `opencv_videoio_ffmpeg500_64.dll` → `opencv_videoio_ffmpeg510_64.dll`).
4. Run the full CI pipeline and verify all tests pass.
5. `AssemblyVersion` does **not** need to be changed for a minor/patch OpenCV upgrade.
