#define AppVer "1.5.3.0"
#define AppVerShort "1.5.3"

[Setup]
AppId={{C833898F-2127-4229-98A6-880053916964}
AppName=ProperDim
AppVersion={#AppVer}
AppVerName=ProperDim
AppPublisher=crustyoldhuman
AppPublisherURL=https://www.twitch.tv/crustyoldhuman
DisableWelcomePage=no
; Stop Inno from automatically skipping the folder selection page
DisableDirPage=no
; Optional: Don't use settings from the previous install
UsePreviousAppDir=no
DirExistsWarning=no
; 64-BIT MODE
ArchitecturesInstallIn64BitMode=x64compatible

; --- LICENSE PAGE CONFIGURATION ---
LicenseFile=License.txt

; --- VISUALS ---
WizardStyle=modern

; CUSTOM IMAGES
; The big image on the left (164x314)
WizardImageFile=SideImage.bmp
; The small logo in the top right (55x55)
WizardSmallImageFile=TopImage.bmp

; High DPI settings
WizardSizePercent=100
Compression=lzma2
SolidCompression=yes
OutputDir=Output
OutputBaseFilename=ProperDim_v{#AppVer}_Full_Setup

; Icon Paths
SetupIconFile=ProperDim\ProperDimIcon.ico
UninstallDisplayIcon={app}\ProperDimIcon.ico

; Install Location
DefaultDirName={autopf}\ProperDim
DisableProgramGroupPage=yes

; Admin Rights
PrivilegesRequired=admin

[Files]
; EXE and Config
Source: "ProperDim\bin\Release\Full\ProperDim.exe"; DestDir: "{app}"; Flags: ignoreversion

; ICON
Source: "ProperDim\ProperDimIcon.ico"; DestDir: "{app}"; Flags: ignoreversion

; DLLs & Settings
Source: "ProperDim\bin\Release\Full\*.dll"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
Source: "ProperDim\bin\Release\Full\*.json"; DestDir: "{app}"; Excludes: "settings.json"; Flags: ignoreversion recursesubdirs skipifsourcedoesntexist
Source: "ProperDim\bin\Release\Full\ProperDim_README.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\ProperDim"; Filename: "{app}\ProperDim.exe"
Name: "{autodesktop}\ProperDim"; Filename: "{app}\ProperDim.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "Additional icons:"; Flags: unchecked

[Messages]
SetupWindowTitle=ProperDim v{#AppVerShort} Full Installation Guru
WelcomeLabel1=Get ready to dim. Properly!
WelcomeLabel2=Today is a momentous day.%nUsing this installer is the first step towards changing your life. Towards dimming your display – properly – with ProperDim.%nMark the calendars. Your new life begins right meow.%n₍^. .^₎⟆%nBy the way...I know no one ever does this, but you should close other programs before using this installer. I know you won't. I see you.
ClickNext=%nBash "Next" until ProperDim is ready to install. ↓↓↓
WizardLicense=Enemy Encountered: License Agreement
LicenseLabel=Here's a page of legal jargon regarding usage rights. To defeat the agreement page, you must accept the terms before continuing with the installation.
LicenseLabel3=TL;DR: "ProperDim is free to use. You just can't sell it or use it to power a commercial service."
LicenseAccepted=Accept license agreement
LicenseNotAccepted=Reject license agreement
WizardSelectDir=Where should we put ProperDim?
SelectDirDesc=The darn thing has to go somewhere!
SelectDirLabel3=This spot looks nice. Is the default location below okay? Click "Next" below when you're content with the location.
SelectDirBrowseLabel=If you have some other weird folder you want to put it in, click "Browse" here. ↓↓↓
BrowseDialogTitle=Where are we puttin' this puppy? 
BrowseDialogLabel=ProperDim needs a home. Select where it will live from the folders below, then click OK. 
DiskSpaceMBLabel=ProperDim needs at least [mb] MB of disk space to be happy. 
CannotInstallToNetworkDrive=ProperDim does not like Network drives.
CannotInstallToUNCPath=ProperDim does not like UNC paths. 
DirExists=Looks like the folder you picked %1 already exists! If you're trying to reinstall/update ProperDim, this is probably fine. But if you're not...I'm not responsible for what was in that folder before (like your old settings!)%n%nContinue installing ProperDim to that folder anyway?
WizardSelectTasks=The Blessing of Icon
SelectTasksDesc=Thou hast the power to bestow thy desktop with an icon for ProperDim.
SelectTasksLabel2=For thee to receive thy desktop icon %nthou must ensure the box below is checked...
ReadyLabel1=The installer is good-to-go! Our teamwork make the dreamwork. 
ReadyLabel2a=If you're ready to inject ProperDim into your computing machine, click "Install" below to let 'er rip.%n%nHopefully, nothing explodes! O.O It'll probably be just fine.
WizardInstalling=Here we go...installing ProperDim files...ow...OW....
InstallingLabel=01001001 01101110 01110011 01110100 01100001 01101100 01101100 01101001 01101110 01100111 00100000 01010000 01110010 01101111 01110000 01100101 01110010 01000100 01101001 01101101 00101110 00101110 00101110 
WizardPreparing=Hmmm....what's this now? 
PreparingDesc=It looks like ProperDim is already opened. We'll need to fix that to continue with installation.
ApplicationsFound=This is the thing that's gotta be shut down to continue with the installation. It's likely ProperDim itself. I can shut it down for you, so we can get on with this. Would you like that?
CloseApplications=EEW! Kill it!!
DontCloseApplications=Keep it open. I enjoy failure.
WizardReady=Preparations completed! Ready to install!
FinishedHeadingLabel=ProperDim, acquired!
FinishedLabel=Successfully transferred 1's and 0's.%nProperDim installation is now complete! I suggest taking a moment to appreciate how you have upgraded your life here today. It is a good day.
ClickFinish=Hit the "Finish" button below to start using ProperDim immediately.%nHappy dimming! 
ExitSetupTitle=Hold your horses! ProperDim isn't installed yet!
ExitSetupMessage=Exiting the installation now will leave you alone.%nWithout ProperDim.%nAre you really turning your back on this life-altering process? You don't really want to quit now, do you?
ConfirmUninstall=Gasp! I hope everything is okay!%n%nClick "Yes" to uninstall ProperDim%nClick "No" to keep ProperDim
UninstallAppFullTitle=You're getting rid of ProperDim!?
UninstalledAll=You did it! ProperDim is all gone.%nI hope you're pleased with yourself.
WizardUninstalling=Removing ProperDim...I'm just so sad :(
UninstallStatusLabel=I'll never forget the fun we had. Dimming your screen.
StatusUninstalling=Deleting myself..ow...OWWW....
ButtonOK=Bye
SetupAlreadyRunning=The ProperDim Installation Guru is already running.

[CustomMessages]
CreateDesktopIcon=Gimme that shortcut!

[Run]
Filename: "{app}\ProperDim.exe"; Description: "Launch ProperDim"; Flags: nowait postinstall skipifsilent runasoriginaluser
Filename: "https://www.twitch.tv/crustyoldhuman"; Description: "Check out Crustyoldhuman's Twitch?"; Flags: shellexec runasoriginaluser postinstall unchecked
Filename: "https://www.youtube.com/@crustyoldhuman"; Description: "Check out Crustyoldhuman's YouTube?"; Flags: shellexec runasoriginaluser postinstall unchecked

[UninstallRun]
Filename: "{app}\ProperDim.exe"; Parameters: "reset"; Flags: runhidden; RunOnceId: "ResetGamma"