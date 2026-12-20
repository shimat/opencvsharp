@{
    windows = @(
        'OpenCvSharp5'
        'OpenCvSharp5.GdipExtensions'
        'OpenCvSharp5.WpfExtensions'
        'OpenCvSharp5.TensorExtensions'
        'OpenCvSharp5.AvaloniaExtensions'
        'OpenCvSharp5.runtime.win'
        'OpenCvSharp5.runtime.win-arm64'
        'OpenCvSharp5.runtime.win-arm64.slim'
        'OpenCvSharp5.runtime.win.slim'
        'OpenCvSharp5.Windows'
        'OpenCvSharp5.Windows.Slim'
    )
    'linux-arm64' = @(
        'OpenCvSharp5.runtime.linux-arm'
        'OpenCvSharp5.runtime.linux-arm64'
    )
    wasm = @('OpenCvSharp5.runtime.wasm')
    manylinux = @(
        'OpenCvSharp5.official.runtime.linux-x64'
        'OpenCvSharp5.official.runtime.linux-x64.headless'
        'OpenCvSharp5.official.runtime.linux-x64.slim'
        'OpenCvSharp5.official.runtime.linux-arm64'
        'OpenCvSharp5.official.runtime.linux-arm64.headless'
        'OpenCvSharp5.official.runtime.linux-arm64.slim'
    )
    macos = @(
        'OpenCvSharp5.runtime.osx.x64'
        'OpenCvSharp5.runtime.osx.arm64'
    )
}
