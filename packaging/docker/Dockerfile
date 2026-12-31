# syntax=docker/dockerfile:1
#
# Builds OpenCV, OpenCvSharpExtern and the managed OpenCvSharp library from this checkout.
# This is a build recipe, not a runtime image: the only output is the built files.
#
#   docker build -f packaging/docker/Dockerfile --output type=local,dest=out .
#
# Build arguments:
#   OPENCV_VERSION           OpenCV release to download (default: .github/opencv-version)
#   OPENCV_OPTIONS_FILE      CMake initial cache file under cmake/
#   OPENCV_CMAKE_ARGS        Extra CMake arguments for OpenCV, e.g. "-D WITH_TBB=OFF"
#   OPENCVSHARP_CMAKE_ARGS   Extra CMake arguments for OpenCvSharpExtern. Exclude the bindings of
#                            any OpenCV module you turn off; without dnn, pass
#                            "-D NO_DNN=ON -D NO_CONTRIB=ON".
#
# highgui is disabled. The native library links against the Ubuntu 24.04 (noble) packages
# installed below, so run it on noble with the matching runtime packages installed.
# Set OPENBLAS_NUM_THREADS=1 at run time: OpenBLAS can crash when called from OpenCV's
# own worker threads.

# Every stage uses this one image, so the libraries never come from two Ubuntu releases.
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS base

########## Build OpenCV ##########
FROM base AS opencv
ARG OPENCV_VERSION=""
ARG OPENCV_OPTIONS_FILE=opencv_build_options.cmake
ARG OPENCV_CMAKE_ARGS=""

# Some mirrors intermittently reject HTTP requests from hosted CI runners.
RUN set -eux; \
    sed -i 's|http://|https://|g' /etc/apt/sources.list.d/ubuntu.sources; \
    apt-get -o Acquire::Retries=3 -o APT::Update::Error-Mode=any update; \
    DEBIAN_FRONTEND=noninteractive apt-get -o Acquire::Retries=3 install -y --no-install-recommends \
        build-essential cmake ninja-build pkg-config wget unzip ca-certificates \
        libtbb-dev libopenblas-dev liblapacke-dev \
        libavcodec-dev libavformat-dev libavutil-dev libswscale-dev libv4l-dev \
        libtesseract-dev

COPY .github/opencv-version /opencv-version
COPY cmake/ /cmake/

RUN set -eux; \
    version="${OPENCV_VERSION:-$(tr -d '[:space:]' < /opencv-version)}"; \
    for repo in opencv opencv_contrib; do \
        wget --no-verbose --tries=4 --waitretry=5 --timeout=60 --retry-connrefused \
            --retry-on-http-error=408,429,500,502,503,504 \
            -O "/tmp/$repo.zip" "https://github.com/opencv/$repo/archive/$version.zip"; \
        unzip -q "/tmp/$repo.zip" -d /tmp; \
        mv "/tmp/$repo-$version" "/$repo"; \
        rm "/tmp/$repo.zip"; \
    done

RUN set -eux; \
    cmake -G Ninja \
        -C "/cmake/$OPENCV_OPTIONS_FILE" \
        -S /opencv -B /build/opencv \
        -D OPENCV_EXTRA_MODULES_PATH=/opencv_contrib/modules \
        -D CMAKE_BUILD_TYPE=Release \
        -D CMAKE_INSTALL_PREFIX=/opencv_artifacts \
        -D OPENCV_LAPACK_FIND_PACKAGE_ONLY=ON \
        -D WITH_GTK=OFF \
        $OPENCV_CMAKE_ARGS; \
    cmake --build /build/opencv --parallel "$(nproc)"; \
    cmake --install /build/opencv; \
    rm -rf /build/opencv /opencv /opencv_contrib

########## Build OpenCvSharpExtern ##########
FROM opencv AS native
ARG OPENCVSHARP_CMAKE_ARGS=""
COPY src/ /src/src/

RUN set -eux; \
    cmake -G Ninja \
        -S /src/src -B /build/native \
        -D CMAKE_BUILD_TYPE=Release \
        -D CMAKE_PREFIX_PATH=/opencv_artifacts \
        -D NO_HIGHGUI=ON \
        $OPENCVSHARP_CMAKE_ARGS; \
    cmake --build /build/native --parallel "$(nproc)"; \
    install -D /build/native/OpenCvSharpExtern/libOpenCvSharpExtern.so /artifacts/libOpenCvSharpExtern.so

########## Build the managed library and check that it can call the native one ##########
FROM native AS managed
COPY .editorconfig global.json /src/
# The build context has no Git metadata.
ENV EnableSourceControlManagerQueries=false \
    EnableSourceLink=false \
    OPENBLAS_NUM_THREADS=1

RUN dotnet build /src/src/OpenCvSharp/OpenCvSharp.csproj -c Release -o /build/managed \
    && cp /build/managed/OpenCvSharp.dll /artifacts/

# Uses only core, so it still works when optional modules are turned off.
RUN mkdir /smoke
COPY <<'EOF' /smoke/Smoke.csproj
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="/src/src/OpenCvSharp/OpenCvSharp.csproj" />
  </ItemGroup>
</Project>
EOF
COPY <<'EOF' /smoke/Program.cs
using OpenCvSharp;

using var mat = new Mat(2, 2, MatType.CV_8UC1, Scalar.All(1));
if (Cv2.Sum(mat).Val0 != 4)
    throw new System.InvalidOperationException("Unexpected sum");
System.Console.WriteLine($"ok: OpenCV {Cv2.GetVersionString()}");
EOF
RUN LD_LIBRARY_PATH=/artifacts dotnet run --project /smoke/Smoke.csproj -c Release

########## Output ##########
FROM scratch AS export
COPY --from=managed /artifacts/ /
