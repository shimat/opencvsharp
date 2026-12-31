# OpenCvSharp Build Instructions

## OpenGL support

The HighGUI OpenGL APIs and `Viz3d` require a native OpenCV build with `WITH_OPENGL=ON`. Add `-D WITH_OPENGL=ON` to the CMake configure command for OpenCV. If you use the [Windows build script](../scripts/build_opencv_windows.ps1), add the option to its OpenCV configure command. Use an OpenGL-capable HighGUI backend and install the OpenGL development libraries required by your platform.

Confirm that the OpenCV CMake configuration summary reports `OpenGL support: YES`. When configuring `OpenCvSharpExtern`, set `CMAKE_PREFIX_PATH` to that OpenCV installation as shown in the platform steps below.

When switching OpenCV installations, CMake can reuse a cached `OpenCV_DIR`. Use either of the following approaches.

- Configure `OpenCvSharpExtern` in a fresh build directory by replacing `-B src/build` (or `-B src\build` on Windows) with `-B src/build-opengl`. Use the same directory in the subsequent `cmake --build` command. Also use it when setting up the runtime library path: replace `src\build` with `src\build-opengl` in the Windows `PATH` entry (or copy `OpenCvSharpExtern.dll` from the new directory), and `src/build` with `src/build-opengl` in the Ubuntu `LD_LIBRARY_PATH` entry. Remove any entry for the old directory so the application does not load the previous library. On Windows, build the managed library with the `dotnet build` command below instead of building `OpenCvSharp.slnx`, because the native project in the solution always builds `src\build`.
- To reuse the wrapper build directory, add `-D "OpenCV_DIR=<directory-containing-OpenCVConfig.cmake>"` to the `OpenCvSharpExtern` configure command, using the directory from the new OpenCV installation.

## Windows

### Prerequisites
- Visual Studio 2022 / 2026, or the corresponding Build Tools, with the **Desktop development with C++** workload
- CMake 3.20+ in PATH (`winget install Kitware.CMake`)
- Git in PATH
- [vcpkg](https://github.com/microsoft/vcpkg) in PATH or `VCPKG_INSTALLATION_ROOT` set
  ```powershell
  git clone https://github.com/microsoft/vcpkg C:\vcpkg
  C:\vcpkg\bootstrap-vcpkg.bat
  # Add C:\vcpkg to PATH, or set $env:VCPKG_INSTALLATION_ROOT = 'C:\vcpkg'
  ```

### Steps
1. Clone the repository with submodules (opencv + opencv_contrib are included as submodules):
   ```powershell
   git clone --recursive https://github.com/shimat/opencvsharp.git
   cd opencvsharp
   ```
   If you already cloned without submodules:
   ```powershell
   git submodule update --init --recursive
   ```

2. Build OpenCV from source (Tesseract and other native dependencies are automatically installed via vcpkg):
   ```powershell
   # Install vcpkg dependencies (only needed once, or after vcpkg.json changes)
   C:\vcpkg\vcpkg.exe install --triplet x64-windows-static --overlay-triplets cmake\triplets --x-install-root vcpkg_installed
   ```
   ```powershell
   .\scripts\build_opencv_windows.ps1
   # Use -Jobs N to control parallel build (default: 4)
   .\scripts\build_opencv_windows.ps1 -Jobs 8
   ```
   Output is installed to `opencv_artifacts/`.

3. Build the native wrapper `OpenCvSharpExtern`:
   ```powershell
   # Use "Visual Studio 17 2022" for VS 2022, or "Visual Studio 18 2026" for VS 2026
   cmake -S src -B src\build -G "Visual Studio 18 2026" -A x64 `
         -D "CMAKE_PREFIX_PATH=$PWD\opencv_artifacts" `
         -D CMAKE_TOOLCHAIN_FILE="C:\vcpkg\scripts\buildsystems\vcpkg.cmake" `
         -D VCPKG_TARGET_TRIPLET=x64-windows-static `
         -D "VCPKG_INSTALLED_DIR=$PWD\vcpkg_installed" `
         -D "VCPKG_OVERLAY_TRIPLETS=$PWD\cmake\triplets"
   cmake --build src\build --config Release
   ```

4. Build the managed OpenCvSharp library:
   - Open `OpenCvSharp.slnx` and build (requires Visual Studio 2022 17.12+, or VS 2026), or:
   ```powershell
   dotnet build src/OpenCvSharp/OpenCvSharp.csproj -c Release
   ```
   > **Note on the native DLL:** Step 3 automatically copies `OpenCvSharpExtern.dll` into `test/OpenCvSharp.Tests/` as a post-build step, so `dotnet test` works out of the box.
   > For your own application, either add `src\build\OpenCvSharpExtern\Release` to `PATH`, or copy `OpenCvSharpExtern.dll` alongside your app's output directory.

## Docker

[packaging/docker/Dockerfile](../packaging/docker/Dockerfile) builds OpenCV, `OpenCvSharpExtern` and the managed library from your checkout on Ubuntu 24.04. Submodules are not needed; the OpenCV sources are downloaded during the build.

```bash
docker build -f packaging/docker/Dockerfile --output type=local,dest=out .
```

`out/` then contains `libOpenCvSharpExtern.so` and `OpenCvSharp.dll`. To change the OpenCV configuration, edit `cmake/opencv_build_options.cmake` or pass extra arguments:

```bash
docker build -f packaging/docker/Dockerfile --output type=local,dest=out \
  --build-arg OPENCV_CMAKE_ARGS="-D WITH_TBB=OFF" .
```

If you turn off OpenCV modules, you also need to exclude their bindings with `OPENCVSHARP_CMAKE_ARGS`, and not every combination builds. CI only checks the reduced module sets that [manylinux.yml](../.github/workflows/manylinux.yml) uses for the slim and headless builds.

The other build arguments and the run-time requirements are listed at the top of the Dockerfile. The library links against Ubuntu packages, so it does not run on chiseled images.

## Ubuntu

Tesseract and image libraries (libjpeg-turbo, libpng, libtiff, libwebp) can be managed either via **vcpkg** (recommended, consistent with Windows) or via the system package manager.

### Option A: vcpkg (recommended)

Prerequisites: `cmake`, `git`, `g++`, vcpkg installed.

```bash
git clone --recursive https://github.com/shimat/opencvsharp.git
cd opencvsharp
git submodule update --init --recursive
```

```bash
# Install dependencies via vcpkg
/path/to/vcpkg/vcpkg install \
  --triplet x64-linux-static \
  --overlay-triplets cmake/triplets
```

Build OpenCV and OpenCvSharpExtern pointing to vcpkg:
```bash
cmake -C cmake/opencv_build_options.cmake \
      -S opencv -B opencv/build \
      -D OPENCV_EXTRA_MODULES_PATH=$PWD/opencv_contrib/modules \
      -D CMAKE_INSTALL_PREFIX=$PWD/opencv_artifacts \
      -D CMAKE_TOOLCHAIN_FILE=/path/to/vcpkg/scripts/buildsystems/vcpkg.cmake \
      -D VCPKG_TARGET_TRIPLET=x64-linux-static
cmake --build opencv/build -j$(nproc)
cmake --install opencv/build

cmake -S src -B src/build \
      -D CMAKE_BUILD_TYPE=Release \
      -D CMAKE_PREFIX_PATH=$PWD/opencv_artifacts \
      -D CMAKE_TOOLCHAIN_FILE=/path/to/vcpkg/scripts/buildsystems/vcpkg.cmake \
      -D VCPKG_TARGET_TRIPLET=x64-linux-static
cmake --build src/build -j$(nproc)
```

### Option B: system packages (apt)

```bash
sudo apt-get install -y g++ cmake libtesseract-dev \
  libjpeg-dev libpng-dev libtiff-dev libwebp-dev \
  libavcodec-dev libavformat-dev libswscale-dev
```

Build OpenCV from source: https://docs.opencv.org/4.x/d7/d9f/tutorial_linux_install.html

Then build the native wrapper:
```bash
cmake -S src -B src/build \
      -D CMAKE_BUILD_TYPE=Release \
      -D CMAKE_PREFIX_PATH=${YOUR_OPENCV_INSTALL_PATH}
cmake --build src/build -j$(nproc)
```

Add a reference to the built shared library:
```bash
export LD_LIBRARY_PATH="${LD_LIBRARY_PATH}:/path/to/opencvsharp/src/build/OpenCvSharpExtern"
```

### Build managed library (both options)
```bash
dotnet build src/OpenCvSharp/OpenCvSharp.csproj -c Release
```

## Customizing OpenCV and OpenCvSharp for embedded (ARM) Platforms

If you want to use OpenCV and OpenCvSharp on an embedded platform like a Raspberry Pi with a 64-bit OS, you have to build both libraries manually, and it's easiest to build it right on your target hardware to avoid cross-compiler toolchain challenges. [The instructions for this build and install are here](embedded-builds.md).
