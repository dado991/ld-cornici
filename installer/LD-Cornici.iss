; Inno Setup script for LD - Cornici (.NET Framework 4.8).
; Built by scripts\publish.ps1 -Installer. Direct use:
;   ISCC.exe /DAppVersion=3.0.1 /DSourceDir=<package folder> /DOutputDir=<folder> LD-Cornici.iss
#ifndef AppVersion
  #define AppVersion "3.0.1"
#endif
#ifndef SourceDir
  #define SourceDir "..\artifacts\LD-Cornici-" + AppVersion
#endif
#ifndef OutputDir
  #define OutputDir "..\artifacts"
#endif
#define AppName "LD - Cornici"
#define AppExe "LD - Cornici.exe"

[Setup]
; Fixed identifier: lets a new version upgrade the installed one (also 2.0.0). Do not change it.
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
; .NET Framework 4.8 runs on Windows 7 SP1 or later (it must be installed first on builds before Windows 10 1903).
MinVersion=6.1sp1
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

[CustomMessages]
italian.Net48Missing=LD - Cornici richiede .NET Framework 4.8, che non e' installato su questo PC.%n%nInstallalo da:%nhttps://dotnet.microsoft.com/download/dotnet-framework/net48%n%npoi avvia di nuovo questa installazione.
english.Net48Missing=LD - Cornici needs .NET Framework 4.8, which is not installed on this PC.%n%nInstall it from:%nhttps://dotnet.microsoft.com/download/dotnet-framework/net48%n%nthen run this setup again.

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[Code]
// .NET Framework 4.8 is installed when the Release value is 528040 or higher.
function Net48Installed: Boolean;
var
  Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release)
            and (Release >= 528040);
end;

function InitializeSetup: Boolean;
begin
  Result := Net48Installed;
  if not Result then
    SuppressibleMsgBox(CustomMessage('Net48Missing'), mbCriticalError, MB_OK, IDOK);
end;
