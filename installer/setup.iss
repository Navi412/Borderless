; Script de Inno Setup para generar el instalador de Borderless Tool.
; Compilar con: ISCC.exe setup.iss  (desde esta carpeta)
; Requiere que antes se haya publicado el ejecutable autocontenido:
;   dotnet publish -c Release -r win-x64 --self-contained true ^
;     -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true

#define MyAppName "Borderless Tool"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Navi412"
#define MyAppURL "https://github.com/Navi412/Borderless"
#define MyAppExeName "BorderlessTool.exe"

[Setup]
; Identificador fijo de la app: no cambiar entre versiones, es lo que
; permite a Inno detectar una instalación previa y actualizarla en vez
; de duplicarla.
AppId={{E945E4EF-D7E1-4CDD-969B-783E8C420770}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}/releases

; Instalación por usuario (sin admin/UAC): más fricción baja para una
; herramienta de escritorio que se descarga de GitHub sin firmar.
DefaultDirName={localappdata}\Programs\{#MyAppName}
PrivilegesRequired=lowest
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes

OutputDir=..\dist
OutputBaseFilename=BorderlessTool-Setup
SetupIconFile=..\BorderlessTool\icon.ico
UninstallDisplayIcon={app}\{#MyAppExeName}

Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\BorderlessTool\bin\Release\net8.0-windows\win-x64\publish\BorderlessTool.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent
