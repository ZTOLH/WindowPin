Unicode true
!include MUI2.nsh
!include LogicLib.nsh
!include x64.nsh
!include WinVer.nsh
Name "WindowPin · 窗口置顶"
RequestExecutionLevel user
SetCompressor /SOLID lzma
ManifestDPIAware true
VIProductVersion "2.1.0.21"
VIAddVersionKey "ProductName" "WindowPin"
VIAddVersionKey "ProductVersion" "2.1.0"
BrandingText "WindowPin  2.1.0"
VIAddVersionKey "FileDescription" "WindowPin 安装程序"
VIAddVersionKey "FileVersion" "2.1.0"
VIAddVersionKey "LegalCopyright" "ZTOLH"
!define VERSION "2.1.0"
!define MUI_ICON "..\assets\windowpin.ico"
!define MUI_UNICON "..\assets\windowpin.ico"
!define MUI_WELCOMEFINISHPAGE_BITMAP "..\assets\wizard.bmp"
!define MUI_UNWELCOMEFINISHPAGE_BITMAP "..\assets\wizard.bmp"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "安装 WindowPin"
!define MUI_WELCOMEPAGE_TEXT "将窗口持续置顶，或让它无边框铺满所在的显示器。连按两次 Esc 即可还原窗口并返回列表。$\r$\n$\r$\n仅为当前用户安装，创建开始菜单和桌面快捷方式。可从 Windows 的“已安装的应用”中卸载。$\r$\n$\r$\n安装前请在正在运行的 WindowPin 中选择“退出”；点击窗口的 × 只会收起到托盘。"
!define MUI_FINISHPAGE_RUN "$INSTDIR\WindowPin.exe"
!define MUI_FINISHPAGE_RUN_TEXT "打开 WindowPin"
!define MUI_FINISHPAGE_RUN_NOTCHECKED
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_UNPAGE_FINISH
!insertmacro MUI_LANGUAGE "SimpChinese"

; A test build redirects both shortcuts, all files and both keys to a unique fixture.
!ifdef SMOKE
    OutFile "..\build\windows\Setup-Test.exe"
    !define HOME "$EXEDIR\${SMOKE}"
    !define KEY "Software\${SMOKE}\App"
    !define ARP "Software\${SMOKE}\Uninstall"
    !define MENU "$INSTDIR\menu.lnk"
    !define DESK "$INSTDIR\desktop.lnk"
!else
    OutFile "..\build\windows\WindowPin-Setup.exe"
    !define HOME "$LOCALAPPDATA\Programs\WindowPin"
    !define KEY "Software\ZTOLH\WindowPin"
    !define ARP "Software\Microsoft\Windows\CurrentVersion\Uninstall\ZTOLH.WindowPin"
    !define MENU "$SMPROGRAMS\WindowPin.lnk"
    !define DESK "$DESKTOP\WindowPin.lnk"
!endif
!macro Environment
    SetShellVarContext current
    ${If} ${RunningX64}
        SetRegView 64
    ${EndIf}
    ; The isolated smoke installer never touches the live copy or its files.
    !ifdef SMOKE
        System::Call 'kernel32::OpenMutexW(i 0x100000, i 0, w "Local\${SMOKE}") p.r0'
    !else
        System::Call 'kernel32::OpenMutexW(i 0x100000, i 0, w "Local\WindowPin.Codex.743390AA") p.r0'
    !endif
    ${If} $0 != 0
        System::Call 'kernel32::CloseHandle(p r0)'
        MessageBox MB_ICONEXCLAMATION|MB_OK "请先右键托盘中的 WindowPin 图标，选择“退出”，再重试。" /SD IDOK
        SetErrorLevel 2
        Abort
    ${EndIf}
!macroend

Function .onInit
    !insertmacro Environment
    ${IfNot} ${AtLeastWin10}
        MessageBox MB_ICONSTOP|MB_OK "需要 Windows 10 或更新版本。" /SD IDOK
        Abort
    ${EndIf}
    StrCpy $INSTDIR "${HOME}"
    ReadRegStr $1 HKCU "${KEY}" "InstallLocation"
    ${If} $1 != $INSTDIR
        IfFileExists "$INSTDIR\WindowPin.exe" conflict
        IfFileExists "$INSTDIR\WindowPin-Close-x64.dll" conflict
        IfFileExists "$INSTDIR\WindowPin-Close-x86.dll" conflict
        IfFileExists "$INSTDIR\Uninstall.exe" conflict
        IfFileExists "$INSTDIR\WindowPin-LICENSE.txt" conflict
        IfFileExists "${MENU}" conflict
        IfFileExists "${DESK}" conflict
    ${EndIf}
    Return
    conflict:
        MessageBox MB_ICONSTOP|MB_OK "已有同名文件或快捷方式，请将它移走后重试。" /SD IDOK
        SetErrorLevel 3
        Abort
FunctionEnd

Function un.onInit
    !insertmacro Environment
    ReadRegStr $0 HKCU "${KEY}" "InstallLocation"
    ${If} $0 != $INSTDIR
        MessageBox MB_ICONSTOP|MB_OK "安装位置不匹配，请从 Windows 设置中卸载。" /SD IDOK
        SetErrorLevel 4
        Abort
    ${EndIf}
FunctionEnd

Section "WindowPin"
    SetOutPath "$INSTDIR"
    File "..\build\windows\WindowPin.exe"
    File "..\build\windows\WindowPin-Close-x64.dll"
    File "..\build\windows\WindowPin-Close-x86.dll"
    File /oname=WindowPin-LICENSE.txt "..\LICENSE"
    ClearErrors
    WriteUninstaller "$INSTDIR\Uninstall.exe"
    WriteRegStr HKCU "${KEY}" "InstallLocation" "$INSTDIR"
    WriteRegStr HKCU "${KEY}" "Version" "${VERSION}"
    WriteRegStr HKCU "${ARP}" "DisplayName" "WindowPin · 窗口置顶"
    WriteRegStr HKCU "${ARP}" "DisplayVersion" "${VERSION}"
    WriteRegStr HKCU "${ARP}" "Publisher" "ZTOLH"
    WriteRegStr HKCU "${ARP}" "DisplayIcon" "$INSTDIR\WindowPin.exe,0"
    WriteRegStr HKCU "${ARP}" "InstallLocation" "$INSTDIR"
    WriteRegStr HKCU "${ARP}" "UninstallString" '$\"$INSTDIR\Uninstall.exe$\"'
    WriteRegStr HKCU "${ARP}" "QuietUninstallString" '$\"$INSTDIR\Uninstall.exe$\" /S'
    WriteRegDWORD HKCU "${ARP}" "NoModify" 1
    WriteRegDWORD HKCU "${ARP}" "NoRepair" 1
    CreateShortcut "${MENU}" "$INSTDIR\WindowPin.exe"
    CreateShortcut "${DESK}" "$INSTDIR\WindowPin.exe"
    IfErrors 0 done
        MessageBox MB_ICONSTOP|MB_OK "安装未完成，请检查当前用户的注册表和快捷方式权限。" /SD IDOK
        SetErrorLevel 5
        Abort
    done:
SectionEnd

Section "Uninstall"
    Delete "$INSTDIR\WindowPin.exe"
    IfFileExists "$INSTDIR\WindowPin.exe" 0 +4
        MessageBox MB_ICONSTOP|MB_OK "请先通过托盘菜单或“更多操作”退出 WindowPin，然后重试。" /SD IDOK
        SetErrorLevel 6
        Abort
    Delete "$INSTDIR\WindowPin-Close-x64.dll"
    Delete "$INSTDIR\WindowPin-Close-x86.dll"
    IfFileExists "$INSTDIR\WindowPin-Close-x64.dll" locked
    IfFileExists "$INSTDIR\WindowPin-Close-x86.dll" locked
    Goto clean
    locked:
        MessageBox MB_ICONSTOP|MB_OK "A managed application still has the close-to-tray component loaded. Close it and retry." /SD IDOK
        SetErrorLevel 6
        Abort
    clean:
    Delete "${MENU}"
    Delete "${DESK}"
    DeleteRegKey HKCU "${ARP}"
    DeleteRegKey HKCU "${KEY}"
    !ifdef SMOKE
        DeleteRegKey /ifempty HKCU "Software\${SMOKE}"
    !else
        DeleteRegKey /ifempty HKCU "Software\ZTOLH"
    !endif
    Delete "$INSTDIR\Uninstall.exe"
    Delete "$INSTDIR\WindowPin-LICENSE.txt"
    RMDir "$INSTDIR"
SectionEnd


