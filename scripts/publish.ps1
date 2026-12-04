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

.PARAMETER Installer
    Also build the Setup.exe installer (needs Inno Setup 6: winget install JRSoftware.InnoSetup).
    Not used together with -SingleFile.
.PARAMETER SkipTests
    Do not run the unit tests.

.PARAMETER Output
    Folder for the results. Default: artifacts, in the root of the repository.

.EXAMPLE
    .\scripts\publish.ps1

.EXAMPLE
    .\scripts\publish.ps1 -Installer
.EXAMPLE
    .\scripts\publish.ps1 -SingleFile
#>
[CmdletBinding()]
param(
    [string]$Version = '2.0.0',
    [switch]$SingleFile,
    [switch]$Installer,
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
function Write-Sha256 {
    param([string]$Path)
    $sha = [System.Security.Cryptography.SHA256]::Create()
    $stream = [System.IO.File]::OpenRead($Path)
    try { $h = ([System.BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLower() } finally { $stream.Dispose(); $sha.Dispose() }
    Set-Content -Path "$Path.sha256" -Value "$h  $(Split-Path $Path -Leaf)" -Encoding ascii
    return $h
}
$hash = Write-Sha256 $zipPath
# 5. Installer (optional)
$setupPath = $null
if ($Installer -and -not $SingleFile) {
    $iscc = @(
        (Get-Command ISCC.exe -ErrorAction SilentlyContinue | ForEach-Object Source),
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
        (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe')
    ) | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
    if (-not $iscc) { throw 'Inno Setup 6 was not found. Install it with: winget install JRSoftware.InnoSetup' }
    $script = Join-Path (Join-Path $root 'installer') 'LD-Cornici.iss'
    Write-Host ">> ISCC $script" -ForegroundColor DarkGray
    & $iscc "/DAppVersion=$Version" "/DSourceDir=$publishDir" "/DOutputDir=$Output" $script
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed (exit code $LASTEXITCODE)" }
    $setupPath = Join-Path $Output "LD-Cornici-$Version-Setup.exe"
    $setupHash = Write-Sha256 $setupPath
}
$files = Get-ChildItem $publishDir -Recurse -File
$unpackedMb = [math]::Round((($files | Measure-Object Length -Sum).Sum) / 1MB, 1)
$zipMb = [math]::Round((Get-Item $zipPath).Length / 1MB, 1)

Write-Host ''
Write-Host "Ready: $zipPath" -ForegroundColor Green
Write-Host "  zip: $zipMb MB, unpacked: $unpackedMb MB, files: $($files.Count)"
Write-Host "  sha256: $hash"
Write-Host "  run: $(Join-Path $publishDir 'LD - Cornici.exe')"
if ($setupPath) {
    Write-Host "Installer: $setupPath" -ForegroundColor Green
    Write-Host "  size: $([math]::Round((Get-Item $setupPath).Length / 1MB, 1)) MB, sha256: $setupHash"
}
