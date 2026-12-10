<#
.SYNOPSIS
    Builds, tests and packs LD - Cornici (.NET Framework 4.8) as a zip, and optionally as a Setup.exe.
.DESCRIPTION
    Needs the .NET SDK (see global.json). The package needs .NET Framework 4.8 on the target PC:
    it is already part of Windows 10 version 1903 or later and Windows 11.
    The version is read from src\LD - Cornici\Properties\AssemblyInfo.cs (AssemblyInformationalVersion).
    Steps: build, run the tests, copy the program files, add the notes, make the zip.
.PARAMETER Installer
    Also build the Setup.exe installer (needs Inno Setup 6: winget install JRSoftware.InnoSetup).
.PARAMETER SkipTests
    Do not run the unit tests.
.PARAMETER Output
    Folder for the results. Default: artifacts, in the root of the repository.
.EXAMPLE
    .\scripts\publish.ps1
.EXAMPLE
    .\scripts\publish.ps1 -Installer
#>
[CmdletBinding()]
param(
    [switch]$Installer,
    [switch]$SkipTests,
    [string]$Output
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
if (-not $Output) { $Output = Join-Path $root 'artifacts' }
$src      = Join-Path $root 'src'
$solution = Join-Path $src 'LD - Cornici.sln'
$appDir   = Join-Path $src 'LD - Cornici'
$notes    = Join-Path $PSScriptRoot 'README.txt'

function Invoke-Dotnet {
    param([string[]]$Arguments)
    Write-Host ">> dotnet $($Arguments -join ' ')" -ForegroundColor DarkGray
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($Arguments[0]) failed (exit code $LASTEXITCODE)" }
}

# 1. SDK and version
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK was not found. Install it from https://dotnet.microsoft.com/download and run this script again.'
}
Write-Host "Using .NET SDK $(& dotnet --version)"
$assemblyInfo = Get-Content (Join-Path $appDir 'Properties\AssemblyInfo.cs') -Raw
if ($assemblyInfo -notmatch 'AssemblyInformationalVersion\("([^"]+)"\)') { throw 'AssemblyInformationalVersion not found in AssemblyInfo.cs' }
$Version = $Matches[1]
Write-Host "Version $Version"

# 2. Build and tests
Invoke-Dotnet @('build', $solution, '-c', 'Release')
if (-not $SkipTests) {
    Invoke-Dotnet @('test', $solution, '-c', 'Release', '--no-build')
}

# 3. Copy the program files
$buildDir = Join-Path $appDir 'bin\Release\net48'
$name = "LD-Cornici-$Version"
$packageDir = Join-Path $Output $name
$zipPath = "$packageDir.zip"
if (Test-Path $packageDir) { Remove-Item $packageDir -Recurse -Force }
if (Test-Path $zipPath)    { Remove-Item $zipPath -Force }
New-Item -ItemType Directory -Path $packageDir -Force | Out-Null
Get-ChildItem $buildDir -File | Where-Object { $_.Extension -notin '.pdb', '.xml' } |
    Copy-Item -Destination $packageDir
if (Test-Path $notes) { Copy-Item $notes (Join-Path $packageDir 'README.txt') }
Compress-Archive -Path (Join-Path $packageDir '*') -DestinationPath $zipPath -CompressionLevel Optimal

function Write-Sha256 {
    param([string]$Path)
    $sha = [System.Security.Cryptography.SHA256]::Create()
    $stream = [System.IO.File]::OpenRead($Path)
    try { $h = ([System.BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLower() } finally { $stream.Dispose(); $sha.Dispose() }
    Set-Content -Path "$Path.sha256" -Value "$h  $(Split-Path $Path -Leaf)" -Encoding ascii
    return $h
}
$hash = Write-Sha256 $zipPath

# 4. Installer (optional)
$setupPath = $null
if ($Installer) {
    $iscc = @(
        (Get-Command ISCC.exe -ErrorAction SilentlyContinue | ForEach-Object Source),
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
        (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe')
    ) | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
    if (-not $iscc) { throw 'Inno Setup 6 was not found. Install it with: winget install JRSoftware.InnoSetup' }
    $script = Join-Path (Join-Path $root 'installer') 'LD-Cornici.iss'
    Write-Host ">> ISCC $script" -ForegroundColor DarkGray
    & $iscc "/DAppVersion=$Version" "/DSourceDir=$packageDir" "/DOutputDir=$Output" $script
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed (exit code $LASTEXITCODE)" }
    $setupPath = Join-Path $Output "LD-Cornici-$Version-Setup.exe"
    $setupHash = Write-Sha256 $setupPath
}

$files = Get-ChildItem $packageDir -Recurse -File
$unpackedMb = [math]::Round((($files | Measure-Object Length -Sum).Sum) / 1MB, 1)
$zipMb = [math]::Round((Get-Item $zipPath).Length / 1MB, 1)
Write-Host ''
Write-Host "Ready: $zipPath" -ForegroundColor Green
Write-Host "  zip: $zipMb MB, unpacked: $unpackedMb MB, files: $($files.Count)"
Write-Host "  sha256: $hash"
Write-Host "  run: $(Join-Path $packageDir 'LD - Cornici.exe')"
if ($setupPath) {
    Write-Host "Installer: $setupPath" -ForegroundColor Green
    Write-Host "  size: $([math]::Round((Get-Item $setupPath).Length / 1MB, 1)) MB, sha256: $setupHash"
}
