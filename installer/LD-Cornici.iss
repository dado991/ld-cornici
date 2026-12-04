; Inno Setup script for LD - Cornici.
; Built by scripts\publish.ps1 -Installer. Direct use:
;   ISCC.exe /DAppVersion=2.0.0 /DSourceDir=<published folder> /DOutputDir=<folder> LD-Cornici.iss

#ifndef AppVersion
  #define AppVersion "2.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\artifacts\LD-Cornici-" + AppVersion + "-win-x64-folder"
#endif
#ifndef OutputDir
  #define OutputDir "..\artifacts"
#endif

#define AppName "LD - Cornici"
#define AppExe "LD - Cornici.exe"

[Setup]
; Fixed identifier: lets a new version upgrade the installed one. Do not change it.
AppId={{6F0C3B7E-5D2A-4C5B-9B58-0E2F7A3D41C8}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=LD
AppCopyright=Copyright (c) LD 2026
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
; Per-user install: no administrator rights needed.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; Windows 10 version 1607 or later.
MinVersion=10.0.14393
OutputDir={#OutputDir}
OutputBaseFilename=LD-Cornici-{#AppVersion}-Setup
SetupIconFile=..\src\LD - Cornici\icona.ico
UninstallDisplayIcon={app}\{#AppExe}
UninstallDisplayName={#AppName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
VersionInfoVersion={#AppVersion}
VersionInfoCompany=LD
VersionInfoProductName={#AppName}
VersionInfoDescription={#AppName} setup

[Languages]
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent
