# Offline regression tests. Only the NuGet HTTP calls are replaced.
$ErrorActionPreference = 'Stop'
$check = Join-Path $PSScriptRoot 'Get-PublishPlan.ps1'
$manifest = Import-PowerShellDataFile "$PSScriptRoot/ReleasePackages.psd1"
$ids = @($manifest.Values | ForEach-Object { $_ })
$root = [IO.Directory]::CreateTempSubdirectory('opencvsharp-nuget-').FullName
$feed = @{}

function Invoke-RestMethod($Uri) {
    return @{ resources = @(
        @{ '@type' = 'PackageBaseAddress/3.0.0'; '@id' = 'https://example.invalid/feed/' }
        @{ '@type' = 'RegistrationsBaseUrl/3.6.0'; '@id' = 'https://example.invalid/registration/' }
    ) }
}

function Invoke-WebRequest($Uri, $OutFile) {
    if ($feed.ContainsKey($Uri)) {
        if ($feed[$Uri] -eq 'offline') { throw 'Network unavailable' }
        if ($feed[$Uri] -eq 'registered') { return }
        Copy-Item -LiteralPath $feed[$Uri] -Destination $OutFile -Force
        return
    }
    $response = [Net.Http.HttpResponseMessage]::new([Net.HttpStatusCode]::NotFound)
    throw [Microsoft.PowerShell.Commands.HttpResponseException]::new('Not found', $response)
}

function New-TestPackage($path, $id, $version, $payload, [switch] $Signed) {
    $archive = [IO.Compression.ZipFile]::Open($path, 'Create')
    try {
        $files = [ordered]@{
            "$id.nuspec" = "<package><metadata><id>$id</id><version>$version</version></metadata></package>"
        }
        $asset = switch ($id) {
            'OpenCvSharp5' { 'lib/net8.0/OpenCvSharp.dll' }
            'OpenCvSharp5.runtime.osx.arm64' { 'runtimes/osx-arm64/native/libOpenCvSharpExtern.dylib' }
            default { 'runtimes/win-x64/native/OpenCvSharpExtern.dll' }
        }
        $files[$asset] = $payload
        if ($id -eq 'OpenCvSharp5.runtime.android') {
            $files.Remove($asset)
            $files['runtimes/android-arm64/native/libOpenCvSharpExtern.so'] = $payload
            $files['runtimes/android-x64/native/libOpenCvSharpExtern.so'] = $payload
        }
        if ($Signed) { $files['.signature.p7s'] = 'repository signature' }
        foreach ($name in $files.Keys) {
            $writer = [IO.StreamWriter]::new($archive.CreateEntry($name).Open())
            try { $writer.Write($files[$name]) }
            finally { $writer.Dispose() }
        }
    } finally { $archive.Dispose() }
}

function Assert-Rejected([scriptblock] $action, $expected) {
    $partial = [Collections.Generic.List[object]]::new()
    try { & $action | ForEach-Object { $partial.Add($_) } }
    catch {
        if ($partial.Count -or $_.Exception.Message -notlike "*$expected*") { throw }
        return
    }
    throw "Expected rejection: $expected"
}

try {
    foreach ($version in '5.1.0.20261201', '5.1.0.20261201-beta') {
        $dir = (New-Item -ItemType Directory -Path "$root/$version").FullName
        $options = @{ PackageDirectory = $dir; Version = $version }
        foreach ($id in $ids) {
            New-TestPackage "$dir/$id.$version.nupkg" $id $version 'current'
        }

        $plan = & $check @options
        if ($plan.Count -ne $ids.Count -or $plan.AlreadyPublished -contains $true) {
            throw 'A fresh version should publish the complete set.'
        }

        $mac = 'OpenCvSharp5.runtime.osx.arm64'
        $url = "https://example.invalid/feed/opencvsharp5.runtime.osx.arm64/$version/opencvsharp5.runtime.osx.arm64.$version.nupkg"
        $feed[$url] = "$root/old-$version.nupkg"
        New-TestPackage $feed[$url] $mac $version 'pre-ABI'
        Assert-Rejected { & $check @options } 'differs from nuget.org'

        $feed[$url] = "$root/signed-$version.nupkg"
        New-TestPackage $feed[$url] $mac $version 'current' -Signed
        $plan = & $check @options
        $verified = @($plan | Where-Object AlreadyPublished)
        if ($verified.Count -ne 1 -or $verified[0].Name -cne "$mac.$version.nupkg") {
            throw 'Only the matching macOS runtime should be skipped.'
        }

        # A matching binary alone is insufficient if dependencies or other assets differ.
        $changed = "$root/extra-$version.nupkg"
        Copy-Item -LiteralPath $feed[$url] -Destination $changed
        $archive = [IO.Compression.ZipFile]::Open($changed, 'Update')
        try { $null = $archive.CreateEntry('buildTransitive/unexpected.targets') }
        finally { $archive.Dispose() }
        $feed[$url] = $changed
        Assert-Rejected { & $check @options } 'unexpected.targets'

        $feed[$url] = 'offline'
        Assert-Rejected { & $check @options } 'Network unavailable'
        $feed[$url] = "$root/signed-$version.nupkg"
        $managed = "https://example.invalid/feed/opencvsharp5/$version/opencvsharp5.$version.nupkg"
        $feed[$managed] = "$root/managed-$version.nupkg"
        New-TestPackage $feed[$managed] 'OpenCvSharp5' $version 'old managed assembly'
        Assert-Rejected { & $check @options } 'OpenCvSharp.dll'
        $feed.Remove($managed)

        $extra = "$dir/unexpected.nupkg"
        New-TestPackage $extra 'OpenCvSharp5' $version 'unexpected'
        Assert-Rejected { & $check @options -LocalOnly } 'Unexpected package'
        Remove-Item -LiteralPath $extra
        Remove-Item -LiteralPath "$dir/$mac.$version.nupkg"
        Assert-Rejected { & $check @options -SkipPlatforms macos } 'skipped platform'
        $feed.Clear()
        $leaf = "https://example.invalid/registration/opencvsharp5.runtime.osx.arm64/$version.json"
        $feed[$leaf] = 'registered'
        Assert-Rejected { & $check @options -SkipPlatforms macos } 'registered but cannot be downloaded'
        $feed[$leaf] = 'offline'
        Assert-Rejected { & $check @options -SkipPlatforms macos } 'Network unavailable'
        $feed.Clear()
        $plan = & $check @options -SkipPlatforms macos
        if ($plan.Count -ne $ids.Count - 1) { throw 'Missing platform should be optional.' }
        Assert-Rejected { & $check @options -LocalOnly } 'Missing required package'
        New-TestPackage "$dir/$mac.$version.nupkg" $mac '5.1.0.20261130' 'current'
        Assert-Rejected { & $check @options -LocalOnly } 'identity does not match'
    }
    $dir = (New-Item -ItemType Directory -Path "$root/android").FullName
    $id = 'OpenCvSharp5.runtime.android'
    $version = '5.1.0.20261220-beta'
    $options = @{ PackageDirectory = $dir; Version = $version; AndroidPreview = $true }
    $path = "$dir/$id.$version.nupkg"
    New-TestPackage $path $id $version 'current'
    $plan = @(& $check @options)
    if ($plan.Count -ne 1 -or $plan[0].AlreadyPublished) { throw 'Expected one new Android preview.' }
    $url = "https://example.invalid/feed/opencvsharp5.runtime.android/$version/opencvsharp5.runtime.android.$version.nupkg"
    $feed[$url] = "$root/signed-android.nupkg"
    New-TestPackage $feed[$url] $id $version 'current' -Signed
    if (!(& $check @options).AlreadyPublished) { throw 'Expected a matching Android preview.' }
    $feed[$url] = "$root/old-android.nupkg"
    New-TestPackage $feed[$url] $id $version 'pre-ABI'
    Assert-Rejected { & $check @options } 'differs from nuget.org'
    $archive = [IO.Compression.ZipFile]::Open($path, 'Update')
    try { $archive.GetEntry('runtimes/android-x64/native/libOpenCvSharpExtern.so').Delete() }
    finally { $archive.Dispose() }
    Assert-Rejected { & $check @options -LocalOnly } 'Missing or empty runtimes/android-x64'
    $options.Version = '5.1.0.20261220'
    Assert-Rejected { & $check @options } 'requires a beta version'
    Write-Host 'NuGet publish plan tests passed.'
} finally {
    # Only this test's unique, newly created fixture directory is removed.
    [IO.Directory]::Delete($root, $true)
}
