# OpenCvSharp Native Runtime Package

This is an **internal implementation package** for [OpenCvSharp](https://github.com/shimat/opencvsharp). It provides the native OpenCV shared library (`OpenCvSharpExtern`) for a specific platform.

The managed OpenCvSharp API is intentionally designed to stay as close as practical to the native OpenCV C++ API. See [OpenCV C++, Python (cv2), and OpenCvSharp](https://shimat.github.io/opencvsharp/articles/getting-started/opencv-api-comparison.html) for the main API and data-model differences.

> In most cases you do not need to reference this package directly. Use one of the all-in-one packages instead:
> - **Windows:** `OpenCvSharp5.Windows` or `OpenCvSharp5.Windows.Slim`
> - **Linux:** `OpenCvSharp5` + `OpenCvSharp5.official.runtime.linux-x64` (or `OpenCvSharp5.official.runtime.linux-arm64` on ARM64)

> The `OpenCvSharp5.*` runtime packages target OpenCV 5.1.x. An identically-named `OpenCvSharp4.*` counterpart (OpenCV 4.13.0) is also published for .NET Framework / older runtimes.

> 🔄 **Already using OpenCvSharp4?** See the [Migration Guide (4 → 5)](https://github.com/shimat/opencvsharp/blob/main/docs/migration-4-to-5.md) on GitHub for target framework changes, package/namespace renames, and OpenCV 5 API changes.

The Linux `linux-x64` and `official.runtime.linux-arm64` packages are built on **manylinux_2_28** (glibc 2.28) and work on Ubuntu 20.04+, Debian 10+, RHEL/AlmaLinux 8+, and other Linux distributions. The full (non-slim) packages include FFmpeg (LGPL v2.1) and Tesseract statically linked.

> **Linux `highgui` dependency:** The **full** `linux-x64` package uses GTK3 for `highgui` (`Cv2.ImShow`, `Cv2.WaitKey`, etc.). GTK3 is pre-installed on standard Ubuntu/Debian/RHEL environments. In minimal or container environments where it is absent, install it manually:
> - Ubuntu/Debian: `apt-get install libgtk-3-0`
> - RHEL/AlmaLinux: `dnf install gtk3`
>
> For headless servers or minimal containers that still need `videoio`, `dnn`, `ml`, supported contrib bindings, `stitching`, etc., use the **headless** package (`OpenCvSharp5.official.runtime.linux-x64.headless`) instead: same supported modules as full, `highgui` disabled, no GTK3/X11 dependency. If the reduced **slim** module set (see below) is enough, that has no GUI dependencies either.

> **macOS:** The `osx.x64` and `osx.arm64` packages include FFmpeg, Tesseract, Freetype, and all standard OpenCV modules, statically linked.

## Available Runtime Packages

| Package | Platform |
|---|---|
| `OpenCvSharp5.runtime.win` | Windows x64 |
| `OpenCvSharp5.runtime.win.slim` | Windows x64 (slim) |
| `OpenCvSharp5.runtime.win-arm64` | Windows ARM64 (Snapdragon X and other arm64 devices). FFmpeg not included. |
| `OpenCvSharp5.runtime.win-arm64.slim` | Windows ARM64 (slim) |
| `OpenCvSharp5.official.runtime.linux-x64` | Linux x64 (portable, manylinux_2_28) |
| `OpenCvSharp5.official.runtime.linux-x64.headless` | Linux x64 (portable, manylinux_2_28, headless — full module set minus `highgui`) |
| `OpenCvSharp5.official.runtime.linux-x64.slim` | Linux x64 (portable, manylinux_2_28, slim) |
| `OpenCvSharp5.official.runtime.linux-arm64` | Linux ARM64 (portable, manylinux_2_28) |
| `OpenCvSharp5.official.runtime.linux-arm64.headless` | Linux ARM64 (portable, manylinux_2_28, headless — full module set minus `highgui`) |
| `OpenCvSharp5.official.runtime.linux-arm64.slim` | Linux ARM64 (portable, manylinux_2_28, slim) |
| `OpenCvSharp5.runtime.linux-arm64` | Linux ARM64 (AArch64) |
| `OpenCvSharp5.runtime.linux-arm` | Linux ARM64 — **deprecated**, use `linux-arm64` |
| `OpenCvSharp5.runtime.osx.x64` | macOS x64 (Intel) |
| `OpenCvSharp5.runtime.osx.arm64` | macOS 11.0+ arm64 (Apple Silicon) |
| `OpenCvSharp5.runtime.android` | Android API 24+, arm64-v8a and x86_64 (preview) |

> **Note:** `OpenCvSharp5.runtime.linux-arm` has been renamed to `OpenCvSharp5.runtime.linux-arm64` to correctly reflect the ARM64 (AArch64) RID. The old package is kept as a compatibility shim that automatically pulls in the renamed package, but new projects should reference `OpenCvSharp5.runtime.linux-arm64` directly.

## Headless Profile (Linux only)

The `OpenCvSharp5.official.runtime.linux-x64.headless` and `OpenCvSharp5.official.runtime.linux-arm64.headless` packages have the same supported modules as the corresponding full package (`videoio`, `dnn`, `ml`, supported contrib bindings, `stitching`, `barcode`, ...) but `highgui` is disabled at build time, so it never links GTK3/X11 and needs no GUI dependency to be installed. Use it for containerized/headless services (e.g. an ASP.NET Core service using `VideoCapture`/`imgcodecs`) that need more than the `slim` module set below but never call `highgui`.

## Slim Profile

The `slim` packages bundle a smaller native library with a reduced OpenCV module set:

| | Modules |
|---|---|
| **Enabled** | `core`, `imgproc`, `imgcodecs`, `geometry`, `calib`, `stereo`, `ptcloud`, `features`, `flann`, `objdetect` (including ArUco, `barcode`, and selected `xobjdetect` APIs), `photo`, `ml`, `video`, `bgsegm`, `img_hash`, selected `ximgproc` and `xphoto` APIs, and BRISK/KAZE/AKAZE/AGAST from `xfeatures2d` |
| **Disabled** | `dnn`, `videoio`, `highgui`, `stitching`, and most contrib bindings |

See the [OpenCV module coverage matrix](https://shimat.github.io/opencvsharp/articles/getting-started/module-coverage.html) for full, headless, slim, and Android availability. A listed module does not imply complete API coverage.

## Android Profile

In Visual Studio, enable **Include prerelease** to find the [Android preview](https://www.nuget.org/packages/OpenCvSharp5.runtime.android/5.1.0.20261220-beta). To install the tested pair in an Android project, run the following commands.

```bash
dotnet add package OpenCvSharp5 --version 5.1.0.20261220
dotnet add package OpenCvSharp5.runtime.android --version 5.1.0.20261220-beta
```

The Android runtime is CPU-only and contains OpenCV `core`, `imgproc`, and `imgcodecs`. It supports Android API 24 or later on arm64-v8a and x86_64. Use it with `OpenCvSharp5` in a `net10.0-android` application. The managed assembly exposes more APIs than this native profile implements; calls into modules outside the profile fail at runtime. `Subdiv2D`, `IntelligentScissorsMB`, and `GoodFeaturesToTrack` are excluded because OpenCV 5 places them in the `geometry`, `photo`, and `features` modules. Camera capture, `VideoCapture`, `highgui`, DNN, contrib modules, and hardware acceleration are not included. Acquire camera frames through Android platform APIs and pass their image data to OpenCvSharp.

## Resources

- [GitHub Repository](https://github.com/shimat/opencvsharp)
- [OpenCvSharp5 (managed package)](https://www.nuget.org/packages/OpenCvSharp5)
- [Documentation and API Reference](https://shimat.github.io/opencvsharp/)
- [Issue Tracker](https://github.com/shimat/opencvsharp/issues)
