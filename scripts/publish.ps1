<#
.SYNOPSIS
    Builds, tests and packs LD - Cornici as a self-contained Windows package (win-x64).

.DESCRIPTION
    Needs the .NET 10 SDK (see global.json). The result is a zip file in the "artifacts" folder
    that runs on Windows 10 and 11 (64-bit) without installing anything.

    Steps: restore and build, run the tests, publish self-contained with ReadyToRun, add the
    release notes, make the zip.

.PARAMETER Version
    Version written in the program (title bar and file properties). Default: 2.0.0

.PARAMETER SingleFile
    Publish one single .exe instead of a folder. The single file starts a little differently
    (it may unpack files on the first start), so try both on the weakest laptop.

.PARAMETER SkipTests
    Do not run the unit tests.

.PARAMETER Output
    Folder for the results. Default: artifacts, in the root of the repository.

.EXAMPLE
    .\scripts\publish.ps1

.EXAMPLE
    .\scripts\publish.ps1 -SingleFile
#>
[CmdletBinding()]
param(
    [string]$Version = '2.0.0',
    [switch]$SingleFile,
    [switch]$SkipTests,
    [string]$Output
)

$ErrorActionPreference = 'Stop'

$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
if (-not $Output) { $Output = Join-Path $root 'artifacts' }

$src      = Join-Path $root 'src'
$solution = Join-Path $src 'LD - Cornici.sln'
$project  = Join-Path (Join-Path $src 'LD - Cornici') 'LD - Cornici.csproj'
$notes    = Join-Path $PSScriptRoot 'README.txt'

function Invoke-Dotnet {
    param([string[]]$Arguments)
    Write-Host ">> dotnet $($Arguments -join ' ')" -ForegroundColor DarkGray
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($Arguments[0]) failed (exit code $LASTEXITCODE)" }
}

# 1. SDK
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK was not found. Install the .NET 10 SDK from https://dotnet.microsoft.com/download and run this script again.'
}
Write-Host "Using .NET SDK $(& dotnet --version)"

# 2. Tests
if (-not $SkipTests) {
    Invoke-Dotnet @('test', $solution, '-c', 'Release')
}

# 3. Publish
$kind = if ($SingleFile) { 'singlefile' } else { 'folder' }
$name = "LD-Cornici-$Version-win-x64-$kind"
$publishDir = Join-Path $Output $name
$zipPath = "$publishDir.zip"

if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
if (Test-Path $zipPath)    { Remove-Item $zipPath -Force }

$arguments = @(
    'publish', $project,
    '-c', 'Release',
    '-r', 'win-x64',
    '--self-contained', 'true',
    '-p:PublishReadyToRun=true',
    "-p:Version=$Version",
    '-o', $publishDir
)
if ($SingleFile) {
    $arguments += '-p:PublishSingleFile=true'
    $arguments += '-p:IncludeNativeLibrariesForSelfExtract=true'
}
Invoke-Dotnet $arguments

# 4. Notes and zip
if (Test-Path $notes) { Copy-Item $notes (Join-Path $publishDir 'README.txt') }
Compress-Archive -Path (Join-Path $publishDir '*') -DestinationPath $zipPath -CompressionLevel Optimal
$sha = [System.Security.Cryptography.SHA256]::Create()
$stream = [System.IO.File]::OpenRead($zipPath)
try { $hash = ([System.BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLower() } finally { $stream.Dispose(); $sha.Dispose() }
Set-Content -Path "$zipPath.sha256" -Value "$hash  $(Split-Path $zipPath -Leaf)" -Encoding ascii

$files = Get-ChildItem $publishDir -Recurse -File
$unpackedMb = [math]::Round((($files | Measure-Object Length -Sum).Sum) / 1MB, 1)
$zipMb = [math]::Round((Get-Item $zipPath).Length / 1MB, 1)

Write-Host ''
Write-Host "Ready: $zipPath" -ForegroundColor Green
Write-Host "  zip: $zipMb MB, unpacked: $unpackedMb MB, files: $($files.Count)"
Write-Host "  sha256: $hash"
Write-Host "  run: $(Join-Path $publishDir 'LD - Cornici.exe')"
