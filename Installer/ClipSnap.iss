#ifndef AppFiles
  #error AppFiles must point to a complete ClipSnap application folder
#endif

[Setup]
AppId=ClipSnap.Desktop
AppName=ClipSnap
AppVersion=0.1.0
AppPublisher=ClipSnap
DefaultDirName={localappdata}\Programs\ClipSnap
DefaultGroupName=ClipSnap
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
DisableProgramGroupPage=yes
SetupIconFile={#AppFiles}\ClipSnap.ico
UninstallDisplayIcon={app}\ClipSnap.exe
OutputDir=Output
OutputBaseFilename=ClipSnapSetup
Compression=lzma2/fast
SolidCompression=yes
WizardStyle=modern
ArchiveExtraction=basic
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
Source: "{#AppFiles}\ClipSnap.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#AppFiles}\ClipSnap.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#AppFiles}\Logo.png"; DestDir: "{app}"; Flags: ignoreversion
Source: "{tmp}\media\ffmpeg.exe"; DestDir: "{app}"; ExternalSize: 105423872; Flags: external skipifsourcedoesntexist onlyifdoesntexist
Source: "{tmp}\media\ffprobe.exe"; DestDir: "{app}"; ExternalSize: 105221120; Flags: external skipifsourcedoesntexist onlyifdoesntexist
Source: "{tmp}\yt-dlp.exe"; DestDir: "{app}"; ExternalSize: 23575744; Flags: external skipifsourcedoesntexist onlyifdoesntexist
Source: "{#AppFiles}\FFmpeg-LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#AppFiles}\FFmpeg-README.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#AppFiles}\FFmpeg-SOURCES.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#AppFiles}\yt-dlp-LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\ClipSnap"; Filename: "{app}\ClipSnap.exe"; WorkingDir: "{app}"
Name: "{autodesktop}\ClipSnap"; Filename: "{app}\ClipSnap.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\ClipSnap.exe"; Description: "{cm:LaunchProgram,ClipSnap}"; WorkingDir: "{app}"; Flags: nowait postinstall skipifsilent

[Code]
var
  DownloadPage: TDownloadWizardPage;

function InitializeSetup(): Boolean;
var
  Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release) and (Release >= 528040);
  if not Result then
    SuppressibleMsgBox(CustomMessage('DotNetRequired'), mbError, MB_OK, IDOK);
end;

procedure InitializeWizard();
begin
  DownloadPage := CreateDownloadPage(CustomMessage('MediaTools'), CustomMessage('DownloadingTools'), nil);
  DownloadPage.ShowBaseNameInsteadOfUrl := True;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  NeedsFFmpeg, NeedsDownloader: Boolean;
  ExtractTo: String;
begin
  Result := '';
  NeedsFFmpeg := not FileExists(ExpandConstant('{app}\ffmpeg.exe')) or
                 not FileExists(ExpandConstant('{app}\ffprobe.exe'));
  NeedsDownloader := not FileExists(ExpandConstant('{app}\yt-dlp.exe'));
  if not (NeedsFFmpeg or NeedsDownloader) then
    exit;

  DownloadPage.Clear;
  if NeedsFFmpeg then
    DownloadPage.Add('https://www.gyan.dev/ffmpeg/builds/packages/ffmpeg-9.0.2-essentials_build.7z',
      'ffmpeg.7z', '4705843ccaaf54257c16ad90f3e952ece33c17df964ecf7bfdbb0f49c7171077');
  if NeedsDownloader then
    DownloadPage.Add('https://github.com/yt-dlp/yt-dlp/releases/download/2026.10.26/yt-dlp.exe',
      'yt-dlp.exe', 'f5389d3698ecde4ef06f4e6b1ce0294fe9ac1396228c8990b8d3416d6d177a7d');
  DownloadPage.Show;
  try
    try
      DownloadPage.Download;
      if NeedsFFmpeg then
      begin
        ExtractTo := ExpandConstant('{tmp}\media');
        if not ForceDirectories(ExtractTo) then
          RaiseException(CustomMessage('MediaToolsError'));
        ExtractArchive(ExpandConstant('{tmp}\ffmpeg.7z'), ExtractTo, '', False, nil);
        if not FileExists(ExtractTo + '\ffmpeg.exe') or not FileExists(ExtractTo + '\ffprobe.exe') then
          RaiseException(CustomMessage('MediaToolsError'));
      end;
    except
      Result := CustomMessage('MediaToolsError') + #13#10 + GetExceptionMessage;
    end;
  finally
    DownloadPage.Hide;
  end;
end;

[CustomMessages]
russian.DotNetRequired=Для запуска ClipSnap требуется .NET Framework 4.8 или новее.
english.DotNetRequired=ClipSnap requires .NET Framework 4.8 or later.
russian.MediaTools=Компоненты ClipSnap
english.MediaTools=ClipSnap components
russian.DownloadingTools=Загрузка FFmpeg и yt-dlp для скачивания и обработки видео.
english.DownloadingTools=Downloading FFmpeg and yt-dlp for video downloads and processing.
russian.MediaToolsError=Не удалось подготовить компоненты ClipSnap. Проверьте подключение к интернету и повторите установку.
english.MediaToolsError=Could not prepare the ClipSnap components. Check your internet connection and retry Setup.
