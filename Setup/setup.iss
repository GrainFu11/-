; 小满的网址管理器 安装脚本
; 使用 Inno Setup 编译此脚本生成 setup.exe

#define MyAppName "小满的网址管理器"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "小满"
#define MyAppExeName "小满的网址管理器.exe"

[Setup]
; 应用程序基本信息
AppId={{8F3D9A2E-7B4C-4E8F-A1D3-5C6B7E8F9A2D}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
; 输出设置
OutputDir=Output
OutputBaseFilename=小满的网址管理器_Setup
; 如需自定义图标，取消下行注释并放置 cat.ico 到小满的网址管理器目录
; SetupIconFile=..\小满的网址管理器\cat.ico
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
; 权限
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog
; 界面
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
; 许可协议（可选）
; LicenseFile=license.txt

[Languages]
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: checkedonce

[Files]
; 复制所有Release目录下的文件
Source: "..\小满的网址管理器\bin\Release\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
; 开始菜单快捷方式
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\卸载 {#MyAppName}"; Filename: "{uninstallexe}"
; 桌面快捷方式
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
; 安装完成后运行
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; 卸载时删除数据库文件
Type: filesandordirs; Name: "{app}"
