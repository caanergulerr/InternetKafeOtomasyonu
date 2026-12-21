; Galaxy Net kurulum sihirbazı. Önce hazirla.ps1 çalıştırılır, o da bu dosyayı derler.
#define AppName "Galaxy Net"
#define AppVersion "1.0"

[Setup]
AppId={{6B0E1B0A-6E5C-4B7B-9E39-9C1D6F0B2A15}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Caner Güler
DefaultDirName={autopf}\GalaxyNet
DefaultGroupName={#AppName}
PrivilegesRequired=lowest
DisableWelcomePage=no
DisableProgramGroupPage=yes
OutputDir=cikti
OutputBaseFilename=GalaxyNet-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\Yonetim\GalaxyNet.Yonetim.exe

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "Masaüstüne kısayol ekle"

[Files]
Source: "yayin\Yonetim\*"; DestDir: "{app}\Yonetim"; Flags: recursesubdirs ignoreversion
Source: "yayin\Web\*"; DestDir: "{app}\Web"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{group}\Galaxy Net Yönetim"; Filename: "{app}\Yonetim\GalaxyNet.Yonetim.exe"
Name: "{group}\Galaxy Net Web Sitesi"; Filename: "{app}\Web\WebSitesiniAc.cmd"; WorkingDir: "{app}\Web"
Name: "{autodesktop}\Galaxy Net Yönetim"; Filename: "{app}\Yonetim\GalaxyNet.Yonetim.exe"; Tasks: desktopicon
Name: "{autodesktop}\Galaxy Net Web Sitesi"; Filename: "{app}\Web\WebSitesiniAc.cmd"; WorkingDir: "{app}\Web"; Tasks: desktopicon

[Run]
Filename: "{app}\Yonetim\GalaxyNet.Yonetim.exe"; Description: "Galaxy Net Yönetim uygulamasını başlat"; Flags: nowait postinstall skipifsilent

[Code]
function LocalDbInstalled: Boolean;
begin
  Result := RegKeyExists(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions');
end;

function InitializeSetup: Boolean;
begin
  Result := True;
  if not LocalDbInstalled then
    Result := SuppressibleMsgBox('Bu bilgisayarda SQL Server LocalDB bulunamadı. Program veritabanı için LocalDB kullanır.' + #13#10#13#10 +
      'Kuruluma devam edebilirsiniz, ancak programı açmadan önce Microsoft SQL Server Express LocalDB kurulmalıdır. Devam edilsin mi?',
      mbConfirmation, MB_YESNO, IDYES) = IDYES;
end;
