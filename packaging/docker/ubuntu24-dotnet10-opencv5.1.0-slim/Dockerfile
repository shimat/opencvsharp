########## Build arguments ##########
ARG OPENCV_VERSION=5.1.0

########## Build OpenCV (slim) ##########
FROM ubuntu:resolute AS opencv-builder
COPY packaging/docker/install-system-packages.sh /install-system-packages.sh

ARG OPENCV_VERSION
ENV DEBIAN_FRONTEND=noninteractive
ENV OPENCV_VERSION=${OPENCV_VERSION}
ENV CCACHE_DIR=/root/.ccache
ENV CCACHE_MAXSIZE=2G

WORKDIR /

# Install build dependencies (with BuildKit cache for apt)
RUN --mount=type=cache,target=/var/cache/apt,sharing=locked \
    --mount=type=cache,target=/var/lib/apt/lists,sharing=locked \
    set -eux; \
    sh /install-system-packages.sh \
      build-essential \
      cmake \
      ninja-build \
      git \
      wget \
      unzip \
      ca-certificates \
      ccache \
      libjpeg-dev \
      libpng-dev \
      libtiff-dev \
      libopenjp2-7-dev \
      zlib1g-dev \
      libopenblas-dev \
      liblapacke-dev \
      pkg-config

# Copy cmake options (needed before OpenCV configure)
COPY cmake/opencv_build_options_slim.cmake /opencv_build_options_slim.cmake
COPY cmake/opencv-hooks/ /opencv-hooks/

# Fetch OpenCV and opencv_contrib sources, retrying transient download failures.
RUN set -eux; \
    fetch_sources() { \
        wget --no-verbose --tries=4 --waitretry=5 --timeout=60 --retry-connrefused \
            --retry-on-http-error=408,429,500,502,503,504 \
            "https://github.com/opencv/$1/archive/${OPENCV_VERSION}.zip"; \
        unzip -q "${OPENCV_VERSION}.zip"; \
        rm "${OPENCV_VERSION}.zip"; \
        mv "$1-${OPENCV_VERSION}" "/$1"; \
    }; \
    fetch_sources opencv; \
    fetch_sources opencv_contrib

# Configure, build, and install OpenCV (slim profile).
# CMake's LAPACK package search finds Ubuntu's multiarch BLAS and LAPACK headers.
RUN --mount=type=cache,target=/root/.ccache \
    set -eux; \
    cmake -G Ninja \
      -C /opencv_build_options_slim.cmake \
      -S /opencv -B /opencv/build \
      -D OPENCV_EXTRA_MODULES_PATH=/opencv_contrib/modules \
      -D CMAKE_BUILD_TYPE=RELEASE \
      -D CMAKE_C_COMPILER_LAUNCHER=ccache \
      -D CMAKE_CXX_COMPILER_LAUNCHER=ccache \
      -D OPENCV_LAPACK_FIND_PACKAGE_ONLY=ON \
      -D CMAKE_INSTALL_PREFIX=/opencv_artifacts; \
    cmake --build /opencv/build --parallel "$(nproc)"; \
    cmake --install /opencv/build; \
    ldconfig

########## Build OpenCvSharp native extern (slim) ##########
FROM opencv-builder AS opencvsharp-builder

COPY src/ /opencvsharp/src/

RUN --mount=type=cache,target=/root/.ccache \
    set -eux; \
    mkdir -p /opencvsharp/make; \
    cmake -G Ninja \
      -S /opencvsharp/src -B /opencvsharp/make \
      -D CMAKE_INSTALL_PREFIX=/opencvsharp/make \
      -D CMAKE_C_COMPILER_LAUNCHER=ccache \
      -D CMAKE_CXX_COMPILER_LAUNCHER=ccache \
      -D CMAKE_PREFIX_PATH=/opencv_artifacts \
      -D NO_CONTRIB=ON \
      -D NO_VIDEOIO=ON \
      -D NO_HIGHGUI=ON \
      -D NO_DNN=ON \
      -D NO_STITCHING=ON; \
    cmake --build /opencvsharp/make --parallel "$(nproc)"; \
    cmake --install /opencvsharp/make; \
    rm -rf /opencv /opencv_contrib; \
    cp /opencvsharp/make/OpenCvSharpExtern/libOpenCvSharpExtern.so /usr/lib/; \
    mkdir -p /artifacts; \
    cp /opencvsharp/make/OpenCvSharpExtern/libOpenCvSharpExtern.so /artifacts/

########## Smoke test native .so file ##########
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS test-native
COPY packaging/docker/install-system-packages.sh /install-system-packages.sh
# libopenblas0/liblapacke: runtime deps of libOpenCvSharpExtern.so (linked against
# OpenBLAS/LAPACKE in the opencv-builder stage). Installed fresh here (rather than
# relying on the /usr/lib copy below) because the update-alternatives symlinks that
# make libopenblas.so.0 resolvable live outside /usr/lib and would otherwise be lost.
# The C smoke test needs the standard library headers provided by libc6-dev.
RUN sh /install-system-packages.sh gcc libc6-dev libopenblas0 liblapacke
# OpenBLAS's own pthread-based internal thread pool crashes (SIGABRT) when called
# concurrently from OpenCV's own parallel_for_ (e.g. stitching's BestOf2NearestMatcher
# matches image pairs on multiple threads, each hitting LAPACK/SVD). Force OpenBLAS to
# stay single-threaded internally; OpenCV's own parallelism is unaffected.
ENV OPENBLAS_NUM_THREADS=1
COPY --from=opencvsharp-builder /usr/lib /usr/lib
RUN printf '%s\n' \
    '#include <stdio.h>' \
    'int core_Mat_sizeof(void);' \
    'int main(void)' \
    '{' \
    '    printf("sizeof(Mat) = %d\n", core_Mat_sizeof());' \
    '    return 0;' \
    '}' > /test.c && \
    gcc -Werror=implicit-function-declaration -L. test.c -o test -lOpenCvSharpExtern && \
    LD_LIBRARY_PATH=. ./test

########## Final images ##########
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS final-sdk
COPY packaging/docker/install-system-packages.sh /install-system-packages.sh
# See test-native above for why these are installed fresh instead of relying on
# the /usr/lib copy.
RUN sh /install-system-packages.sh libopenblas0 liblapacke
# See test-native above: keep OpenBLAS single-threaded to avoid crashing when called
# from OpenCV's own parallel_for_ (e.g. stitching's BestOf2NearestMatcher).
ENV OPENBLAS_NUM_THREADS=1
COPY --from=opencvsharp-builder /usr/lib /usr/lib
COPY --from=opencvsharp-builder /artifacts /artifacts

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS final
COPY packaging/docker/install-system-packages.sh /install-system-packages.sh
RUN sh /install-system-packages.sh libopenblas0 liblapacke
# See test-native above: keep OpenBLAS single-threaded to avoid crashing when called
# from OpenCV's own parallel_for_ (e.g. stitching's BestOf2NearestMatcher).
ENV OPENBLAS_NUM_THREADS=1
COPY --from=opencvsharp-builder /usr/lib /usr/lib
COPY --from=opencvsharp-builder /artifacts /artifacts
