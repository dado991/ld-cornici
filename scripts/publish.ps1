<#
.SYNOPSIS
    Builds, tests and packs LD - Cornici as self-contained Windows packages (win-x64).
.DESCRIPTION
    Needs the .NET 10 SDK (see global.json) and Inno Setup 6. One run produces three files in
    the "artifacts" folder, each with a .sha256 file next to it. All run on Windows 10 and 11
    (64-bit) without installing anything else:
      LD-Cornici-<version>-win-x64-folder.zip   zipped folder package
      LD-Cornici-<version>-Setup.exe            installer (per-user, no administrator rights)
      LD-Cornici-<version>-win-x64.exe          single exe file
    Steps: restore and build, run the tests, publish the folder (ReadyToRun), zip it, build the
    installer from the folder, publish the single exe.
.PARAMETER Version
    Version written in the program (title bar and file properties). Default: 2.0.1
.PARAMETER SkipTests
    Do not run the unit tests.
.PARAMETER Output
    Folder for the results. Default: artifacts, in the root of the repository.
.EXAMPLE
    .\scripts\publish.ps1
#>
[CmdletBinding()]
param(
    [string]$Version = '2.0.1',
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
function Write-Sha256 {
    param([string]$Path)
    $sha = [System.Security.Cryptography.SHA256]::Create()
    $stream = [System.IO.File]::OpenRead($Path)
    try { $h = ([System.BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLower() } finally { $stream.Dispose(); $sha.Dispose() }
    Set-Content -Path "$Path.sha256" -Value "$h  $(Split-Path $Path -Leaf)" -Encoding ascii
    return $h
}
function Get-SizeMb {
    param([string]$Path)
    return [math]::Round((Get-Item $Path).Length / 1MB, 1)
}
# 1. SDK and Inno Setup
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK was not found. Install the .NET 10 SDK from https://dotnet.microsoft.com/download and run this script again.'
}
Write-Host "Using .NET SDK $(& dotnet --version)"
$iscc = @(
    (Get-Command ISCC.exe -ErrorAction SilentlyContinue | ForEach-Object Source),
    (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'),
    (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
    (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe')
) | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 was not found. Install it with: winget install JRSoftware.InnoSetup' }
# 2. Tests
if (-not $SkipTests) {
    Invoke-Dotnet @('test', $solution, '-c', 'Release')
}
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$commonArguments = @(
    'publish', $project,
    '-c', 'Release',
    '-r', 'win-x64',
    '--self-contained', 'true',
    '-p:PublishReadyToRun=true',
    "-p:Version=$Version"
)
# 3. Folder package and zip
$folderName = "LD-Cornici-$Version-win-x64-folder"
$folderDir  = Join-Path $Output $folderName
$zipPath    = "$folderDir.zip"
if (Test-Path $folderDir) { Remove-Item $folderDir -Recurse -Force }
if (Test-Path $zipPath)   { Remove-Item $zipPath -Force }
Invoke-Dotnet ($commonArguments + @('-o', $folderDir))
if (Test-Path $notes) { Copy-Item $notes (Join-Path $folderDir 'README.txt') }
Compress-Archive -Path (Join-Path $folderDir '*') -DestinationPath $zipPath -CompressionLevel Optimal
$zipHash = Write-Sha256 $zipPath
# 4. Installer (built from the folder package)
$script = Join-Path (Join-Path $root 'installer') 'LD-Cornici.iss'
Write-Host ">> ISCC $script" -ForegroundColor DarkGray
& $iscc "/DAppVersion=$Version" "/DSourceDir=$folderDir" "/DOutputDir=$Output" $script
if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed (exit code $LASTEXITCODE)" }
$setupPath = Join-Path $Output "LD-Cornici-$Version-Setup.exe"
$setupHash = Write-Sha256 $setupPath
# 5. Single exe file
$singleDir  = Join-Path $Output "LD-Cornici-$Version-win-x64-singlefile-build"
$singlePath = Join-Path $Output "LD-Cornici-$Version-win-x64.exe"
if (Test-Path $singleDir)  { Remove-Item $singleDir -Recurse -Force }
if (Test-Path $singlePath) { Remove-Item $singlePath -Force }
Invoke-Dotnet ($commonArguments + @('-p:PublishSingleFile=true', '-p:IncludeNativeLibrariesForSelfExtract=true', '-o', $singleDir))
Copy-Item (Join-Path $singleDir 'LD - Cornici.exe') $singlePath
Remove-Item $singleDir -Recurse -Force
$singleHash = Write-Sha256 $singlePath
# 6. Summary
$files = Get-ChildItem $folderDir -Recurse -File
Write-Host ''
Write-Host "Release $Version ready in $Output" -ForegroundColor Green
Write-Host "  zip:       $zipPath"
Write-Host "             $(Get-SizeMb $zipPath) MB, unpacked $([math]::Round((($files | Measure-Object Length -Sum).Sum) / 1MB, 1)) MB, $($files.Count) files, sha256 $zipHash"
Write-Host "  installer: $setupPath"
Write-Host "             $(Get-SizeMb $setupPath) MB, sha256 $setupHash"
Write-Host "  single exe: $singlePath"
Write-Host "             $(Get-SizeMb $singlePath) MB, sha256 $singleHash"
