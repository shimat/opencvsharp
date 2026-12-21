# Installation

This page creates a .NET console application and installs the packages selected in [Choose a Version and Package](package-selection.md). Android requires a `net10.0-android` application instead of the console project below. The commands require the [.NET 8 SDK or later](https://dotnet.microsoft.com/download).

## Create a project

```bash
dotnet new console -n OpenCvSharpExample
cd OpenCvSharpExample
```

## Windows x64

The all-in-one package is the simplest option for Windows x64:

```bash
dotnet add package OpenCvSharp5.Windows
```

For the reduced module set, use `OpenCvSharp5.Windows.Slim` instead.

## Windows ARM64

```bash
dotnet add package OpenCvSharp5
dotnet add package OpenCvSharp5.runtime.win-arm64
```

Use `OpenCvSharp5.runtime.win-arm64.slim` instead of the full runtime when the reduced module set is sufficient.

## Linux x64

For a desktop application that uses native OpenCV windows:

```bash
dotnet add package OpenCvSharp5
dotnet add package OpenCvSharp5.official.runtime.linux-x64
```

For a service or container that does not use `Cv2.ImShow`, `Cv2.WaitKey`, or other `highgui` APIs:

```bash
dotnet add package OpenCvSharp5
dotnet add package OpenCvSharp5.official.runtime.linux-x64.headless
```

The full runtime requires GTK3. On a minimal Ubuntu or Debian installation, install it with:

```bash
sudo apt-get update
sudo apt-get install libgtk-3-0
```

The official Linux x64 packages require glibc 2.28 or later.

## Linux ARM64

```bash
dotnet add package OpenCvSharp5
dotnet add package OpenCvSharp5.official.runtime.linux-arm64
```

The `.headless` and `.slim` variants (`OpenCvSharp5.official.runtime.linux-arm64.headless`, `OpenCvSharp5.official.runtime.linux-arm64.slim`) are available as on x64, and also require glibc 2.28 or later. `OpenCvSharp5.runtime.linux-arm64`, built on Ubuntu, remains available as well.

## macOS

For Apple Silicon:

```bash
dotnet add package OpenCvSharp5
dotnet add package OpenCvSharp5.runtime.osx.arm64
```

For an Intel Mac:

```bash
dotnet add package OpenCvSharp5
dotnet add package OpenCvSharp5.runtime.osx.x64
```

## Android (preview)

Install the [Android preview](https://www.nuget.org/packages/OpenCvSharp5.runtime.android/5.1.0.20261220-beta) in a `net10.0-android` project targeting Android API 24 or later. In Visual Studio, enable **Include prerelease** to find the runtime.

```bash
dotnet add package OpenCvSharp5 --version 5.1.0.20261220
dotnet add package OpenCvSharp5.runtime.android --version 5.1.0.20261220-beta
```

The runtime supports arm64-v8a and x86_64 and contains only `core`, `imgproc`, and `imgcodecs`. See [Android runtime support](android.md) before using other managed APIs.

## WebAssembly

WebAssembly uses static native linking and requires a Blazor WebAssembly project rather than the console project created above. Install the WebAssembly build tools and create a standalone Blazor WebAssembly application:

```bash
dotnet workload install wasm-tools
dotnet new blazorwasm -n OpenCvSharpWasmExample
cd OpenCvSharpWasmExample
dotnet add package OpenCvSharp5
dotnet add package OpenCvSharp5.runtime.wasm
```

Add the following properties to the project file:

```xml
<PropertyGroup>
  <WasmInitialHeapSize>268435456</WasmInitialHeapSize>
  <WasmAllowUndefinedSymbols>true</WasmAllowUndefinedSymbols>
</PropertyGroup>
```

The larger initial heap accommodates the statically linked OpenCV runtime. `WasmAllowUndefinedSymbols` is currently a package and toolchain-specific linker workaround: it allows the static link to complete even though the managed assembly declares APIs for OpenCV modules that are not included in the WebAssembly build. Calling one of those unavailable APIs will still fail at run time. This property does not configure exception handling; the runtime package supplies the native archive and its required `WasmEnableExceptionHandling` setting.

See the [OpenCvSharp Blazor sample](https://github.com/shimat/opencvsharp_blazor_sample) for a complete browser application.

## Verify the package references

```bash
dotnet list package
dotnet restore
dotnet build
```

The package list should contain `OpenCvSharp5` and exactly one runtime package for the deployment target, unless you selected a Windows convenience package.

## Next step

Continue to [Your First Application](first-application.md).
