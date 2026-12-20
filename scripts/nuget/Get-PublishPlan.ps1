# Build the entire plan before returning any package to the publisher.
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Version,
    [Parameter(Mandatory)] [string] $PackageDirectory,
    [string] $SkipPlatforms = '',
    [switch] $LocalOnly,
    [switch] $AndroidPreview
)

$ErrorActionPreference = 'Stop'
if ($AndroidPreview) {
    if ($Version -cnotmatch '-beta\d*$' -or $SkipPlatforms) { throw 'Android requires a beta version and no skipped platforms.' }
    $platforms = @{ android = @('OpenCvSharp5.runtime.android') }
} else {
    $platforms = Import-PowerShellDataFile "$PSScriptRoot/ReleasePackages.psd1"
}
$skipped = $SkipPlatforms -split ',' | ForEach-Object { $_.Trim() }

function Assert-PackageIdentity($file, $id) {
    $archive = [IO.Compression.ZipFile]::OpenRead($file.FullName)
    try {
        $specs = @($archive.Entries | Where-Object { $_.FullName -match '^[^/]+\.nuspec$' })
        if ($specs.Count -ne 1) { throw "Expected one nuspec in $($file.Name)" }
        $reader = [IO.StreamReader]::new($specs[0].Open())
        try { $metadata = ([xml]$reader.ReadToEnd()).package.metadata }
        finally { $reader.Dispose() }
        if ($metadata.id -cne $id -or $metadata.version -cne $Version) {
            throw "Package identity does not match $($file.Name)"
        }
        if ($AndroidPreview) {
            foreach ($rid in 'android-arm64', 'android-x64') {
                $asset = "runtimes/$rid/native/libOpenCvSharpExtern.so"
                if (!$archive.GetEntry($asset).Length) { throw "Missing or empty $asset" }
            }
        }
        # Stable releases attach linker maps for these two DLLs.
        if ($Version -notmatch '-beta' -and $id -in 'OpenCvSharp5.runtime.win', 'OpenCvSharp5.runtime.win.slim' -and
            !$archive.GetEntry('runtimes/win-x64/native/OpenCvSharpExtern.dll')) {
            throw "Missing Windows x64 DLL in $($file.Name)"
        }
    } finally { $archive.Dispose() }
}

function Get-EntryHashes($path) {
    # NuGet adds a repository signature. Compare the uncompressed files by path,
    # including the nuspec, rather than ZIP order, timestamps or compression.
    $hashes = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
    $archive = [IO.Compression.ZipFile]::OpenRead($path)
    try {
        foreach ($entry in $archive.Entries) {
            if ($entry.FullName -ceq '.signature.p7s' -or !$entry.Name) { continue }
            $stream = $entry.Open()
            try { $hashes.Add($entry.FullName, (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash) }
            finally { $stream.Dispose() }
        }
    } finally { $archive.Dispose() }
    return $hashes
}

function Test-PublishedPackage($base, $registration, $id, $file) {
    $key = $id.ToLowerInvariant()
    $v = $Version.ToLowerInvariant()
    $url = "$base/$key/$v/$key.$v.nupkg"
    $download = [IO.Path]::GetTempFileName()
    try {
        try {
            Invoke-WebRequest -Uri $url -OutFile $download -ErrorAction Stop
        } catch {
            # Authentication, connectivity and service errors must stop the release.
            if ($_.Exception.Response.StatusCode -ne 404) { throw }

            # The registration and package content can become visible at different times.
            # Skipped platforms have no later push that could expose a conflict.
            try {
                $null = Invoke-WebRequest -Uri "$registration/$key/$v.json" -ErrorAction Stop
            } catch {
                if ($_.Exception.Response.StatusCode -eq 404) { return $false }
                throw
            }
            throw "$id $Version is registered but cannot be downloaded. Wait for NuGet indexing and retry."
        }
        if (!$file) {
            throw "$id $Version already exists on a skipped platform. Include it for verification or use a fresh version."
        }
        $local = Get-EntryHashes $file.FullName
        $published = Get-EntryHashes $download
        $paths = [Collections.Generic.HashSet[string]]::new($local.Keys, [StringComparer]::Ordinal)
        $paths.UnionWith($published.Keys)
        foreach ($name in $paths) {
            if ($local[$name] -cne $published[$name]) {
                throw "$id $Version differs from nuget.org at '$name'. Retry the original artifacts or use a fresh version."
            }
        }
        return $true
    } finally {
        if (Test-Path -LiteralPath $download) { Remove-Item -LiteralPath $download -Force }
    }
}

if ($Version -cnotmatch '^5\.\d+\.\d+\.\d{8}(-beta\d*)?$') { throw "Unexpected release version: $Version" }
$packages = @{}
foreach ($platform in $platforms.Keys) {
    foreach ($id in $platforms[$platform]) {
        $path = Join-Path $PackageDirectory "$id.$Version.nupkg"
        $file = Get-Item -LiteralPath $path -ErrorAction SilentlyContinue
        if ($file) {
            Assert-PackageIdentity $file $id
        } elseif ($platform -eq 'windows' -or $platform -notin $skipped) {
            throw "Missing required package: $path"
        }
        # A skipped platform can still have an immutable package from an earlier run.
        $packages[$id] = $file
    }
}
$unexpected = Get-ChildItem -LiteralPath $PackageDirectory -File -Filter '*.nupkg' |
    Where-Object { $_.Name -cnotin $packages.Values.Name }
if ($unexpected) { throw "Unexpected package or mixed release versions: $($unexpected.Name -join ', ')" }
if ($LocalOnly) { return }

$index = Invoke-RestMethod -Uri 'https://api.nuget.org/v3/index.json'
$base = ($index.resources | Where-Object { $_.'@type' -eq 'PackageBaseAddress/3.0.0' } |
    Select-Object -First 1).'@id'
if (!$base) { throw 'nuget.org did not advertise PackageBaseAddress/3.0.0' }
$registration = ($index.resources | Where-Object { $_.'@type' -eq 'RegistrationsBaseUrl/3.6.0' } |
    Select-Object -First 1).'@id'
if (!$registration) { throw 'nuget.org did not advertise RegistrationsBaseUrl/3.6.0' }

$plan = foreach ($id in ($packages.Keys | Sort-Object)) {
    $file = $packages[$id]
    $exists = Test-PublishedPackage $base.TrimEnd('/') $registration.TrimEnd('/') $id $file
    if ($file) {
        [pscustomobject]@{ Name = $file.Name; AlreadyPublished = $exists }
    }
}
return $plan
