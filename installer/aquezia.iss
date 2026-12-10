#ifndef AppVersion
  #define AppVersion "0.1.0"
#endif

[Setup]
AppId={{6F2C8A14-3D7B-4E59-9A1C-5B8E0D2F7A31}
AppName=AQUEZIA Manager
AppVersion={#AppVersion}
AppPublisher=Cabinet AQUEZIA
DefaultDirName={autopf}\AQUEZIA Manager
DefaultGroupName=AQUEZIA Manager
PrivilegesRequired=lowest
OutputDir=Output
OutputBaseFilename=AQUEZIA-Manager-Setup-{#AppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "desktopicon"; Description: "Créer un raccourci sur le bureau"

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{autoprograms}\AQUEZIA Manager"; Filename: "{app}\AquEziaManager.exe"
Name: "{autodesktop}\AQUEZIA Manager"; Filename: "{app}\AquEziaManager.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\AquEziaManager.exe"; Description: "Lancer AQUEZIA Manager"; Flags: nowait postinstall skipifsilent
