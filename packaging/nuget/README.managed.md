# OpenCvSharp

A cross-platform .NET wrapper for [OpenCV](https://opencv.org/), providing image processing and computer vision functionality. Its API is intentionally designed to stay as close as practical to the native OpenCV C++ API while using C# conventions such as typed enums, exceptions, and deterministic disposal.

See [OpenCV C++, Python (cv2), and OpenCvSharp](https://shimat.github.io/opencvsharp/articles/getting-started/opencv-api-comparison.html) for the main API and data-model differences.

> This is the **OpenCvSharp5** family (OpenCV 5.x, .NET 8+). If you need .NET Framework, Unity, or another pre-.NET 8 runtime, use the **OpenCvSharp4** family (OpenCV 4.13.0) instead.

> 🔄 **Already using OpenCvSharp4?** See the [Migration Guide (4 → 5)](https://github.com/shimat/opencvsharp/blob/main/docs/migration-4-to-5.md) on GitHub for target framework changes, package/namespace renames, and OpenCV 5 API changes.

## Supported Platforms

| Platform | Target Framework |
|---|---|
| .NET 8.0 or later | `net8.0` (also AvaloniaExtensions, cross-platform) |
| TensorExtensions (OpenCvSharp5 only, .NET 10.0 or later) | `net10.0` (cross-platform) |
| Windows desktop (.NET 8+) | `net8.0-windows` (WpfExtensions) |
| Android API 24+ | `net10.0-android` (arm64-v8a or x86_64, preview runtime) |

Target OpenCV version: **5.1.x** (with opencv_contrib)

## Quick Start

### Windows

```bash
dotnet add package OpenCvSharp5.Windows
```

### Linux / Ubuntu

```bash
dotnet add package OpenCvSharp5
dotnet add package OpenCvSharp5.official.runtime.linux-x64
# ARM64 (AArch64): use OpenCvSharp5.official.runtime.linux-arm64 instead
```

### macOS

```bash
dotnet add package OpenCvSharp5
# Intel (x64):
dotnet add package OpenCvSharp5.runtime.osx.x64
# Apple Silicon (arm64):
dotnet add package OpenCvSharp5.runtime.osx.arm64
```

### Android (preview)

In a `net10.0-android` project targeting API 24 or later, install both packages. In Visual Studio, enable **Include prerelease** to find the Android runtime.

```bash
dotnet add package OpenCvSharp5 --version 5.1.0.20261220
dotnet add package OpenCvSharp5.runtime.android --version 5.1.0.20261220-beta
```

The Android runtime contains only OpenCV `core`, `imgproc`, and `imgcodecs`. Camera capture, `VideoCapture`, native windows, DNN, and contrib modules are outside this profile.

For more installation options, see [Installation on GitHub](https://github.com/shimat/opencvsharp#installation).

## Requirements

### Windows
- (Windows Server only) Media Foundation:
  ```powershell
  Install-WindowsFeature Server-Media-Foundation
  ```

### Linux (Ubuntu and other distributions)
The official `OpenCvSharp5.official.runtime.linux-x64` package is built on manylinux_2_28 (glibc 2.28) and works on Ubuntu 20.04+, Debian 10+, RHEL/AlmaLinux 8+, and other Linux distributions. The `OpenCvSharp5.official.runtime.linux-arm64` packages are the ARM64 (AArch64) counterparts, with the same full/headless/slim variants described below.

- **Full package**: uses GTK3 for `highgui` support (`Cv2.ImShow`, `Cv2.WaitKey`, etc.). GTK3 (`libgtk-3.so.0`) is pre-installed on standard Ubuntu/Debian/RHEL environments and typically requires no action. In minimal or container environments where GTK3 is absent, install it manually: Ubuntu/Debian: `apt-get install libgtk-3-0`; RHEL/AlmaLinux: `dnf install gtk3`. Alternatively, use the **headless** or **slim** package below, neither of which has GUI dependencies.
- **Headless package** (`OpenCvSharp5.official.runtime.linux-x64.headless`): same supported modules as full (`videoio`, `dnn`, `ml`, supported contrib bindings, `stitching`, `barcode`, ...) but `highgui` is disabled, so it has no GTK3/X11 dependency. Suitable for containerized services that need more than the slim module set (e.g. `VideoCapture`) but never call `highgui`.
- **Slim package** (`OpenCvSharp5.official.runtime.linux-x64.slim`): `highgui` is disabled and the module set is reduced; no GTK3 or other GUI dependencies. Suitable for headless and container environments.

### macOS (Intel and Apple Silicon)
The `OpenCvSharp5.runtime.osx.x64` and `OpenCvSharp5.runtime.osx.arm64` packages provide native bindings for macOS. FFmpeg, Tesseract, Freetype, and all standard OpenCV modules are statically linked.

## Slim Profile

The `slim` runtime packages (`OpenCvSharp5.Windows.Slim`, `OpenCvSharp5.official.runtime.linux-x64.slim`, etc.) bundle a smaller native library:

| | Modules |
|---|---|
| **Enabled** | `core`, `imgproc`, `imgcodecs`, `geometry`, `calib`, `stereo`, `ptcloud`, `features`, `flann`, `objdetect` (including ArUco, `barcode`, and selected `xobjdetect` APIs), `photo`, `ml`, `video`, `bgsegm`, `img_hash`, selected `ximgproc` and `xphoto` APIs, and BRISK/KAZE/AKAZE/AGAST from `xfeatures2d` |
| **Disabled** | `dnn`, `videoio`, `highgui`, `stitching`, and most contrib bindings |

See the [OpenCV module coverage matrix](https://shimat.github.io/opencvsharp/articles/getting-started/module-coverage.html) for full, headless, slim, and Android availability. A listed module does not imply complete API coverage.

## Working with shared buffers

`Mat.FromStream` and the ONNX and TFLite stream readers borrow the remaining bytes of a plain `MemoryStream` with a publicly visible buffer. Other streams are buffered. Use `Cv2.ImEncode(".png", image, outputStream)` or `image.WriteToStream(outputStream)` to write encoded bytes without creating an intermediate managed array in OpenCvSharp.

For a writable tensor view on .NET 10 or later, install `OpenCvSharp5.TensorExtensions` and import `OpenCvSharp.TensorExtensions`. For example, `image.WithTensorSpan<byte>(pixels => pixels[stackalloc nint[] { 0, 0, 0 }] = 255);` changes the first channel of the first pixel in an 8-bit unsigned image. The final axis holds channels, including for grayscale images. Do not dispose or reallocate the Mat during the callback.

WPF and Avalonia extensions provide `bitmap.WithMat(view => view.SetTo(Scalar.All(0)))` for synchronous edits to a locked WriteableBitmap. WPF supports Gray8, Bgr24 and Bgra32. Avalonia supports Bgra8888. Use only in-place operations and clone any data you need to keep before the callback returns. Never retain a borrowed view, ROI or pointer.

## Usage

**Always release `Mat` and other `IDisposable` resources using the `using` statement:**

```csharp
using OpenCvSharp;

// Edge detection using Canny algorithm
using var src = new Mat("lenna.png", ImreadModes.Grayscale);
using var dst = new Mat();

Cv2.Canny(src, dst, 50, 200);
using (new Window("src image", src))
using (new Window("dst image", dst))
{
    Cv2.WaitKey();
}
```

`Mat` arithmetic operators (`+`, `-`, `*`, `/`, comparisons, bitwise, `T()`, `Inv()`, ...) return a
lazily-evaluated managed expression tree that holds no unmanaged resources, so chained expressions
never leak. Just receive the result in a `using Mat`:

```csharp
using var src = new Mat("lenna.png", ImreadModes.Grayscale);

// The intermediate (src * 0.8) holds no native resource; nothing leaks.
using Mat dst = 255 - src * 0.8;
```

> **Note:** OpenCvSharp does not support Unity, Xamarin, CUDA or UWP.

## Resources

- [GitHub Repository](https://github.com/shimat/opencvsharp)
- [Code Samples](https://github.com/shimat/opencvsharp_samples/)
- [Documentation and API Reference](https://shimat.github.io/opencvsharp/)
- [Issue Tracker](https://github.com/shimat/opencvsharp/issues)
