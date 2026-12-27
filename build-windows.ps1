param([switch]$Test, [string]$MakeNSIS = 'makensis.exe', [switch]$SkipSetup, [string]$NativeSdkRoot)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $csc = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
    $dest = (New-Item -Type Directory -Force 'build\windows').FullName
    & "$PSScriptRoot\build-close-to-tray.ps1" -Output $dest -SdkRoot $NativeSdkRoot
    $opts = @('/nologo','/platform:anycpu','/codepage:65001','/optimize+','/warnaserror+',
              '/r:System.Windows.Forms.dll','/r:System.Drawing.dll','/win32icon:assets\windowpin.ico',
              '/win32manifest:src\windows\app.manifest',
              '/resource:assets\window-hidden.ico,WindowPin.WindowHidden.ico',
              '/resource:assets\windowpin-tray.ico,WindowPin.RunningTray.ico')
    $sources = (Get-ChildItem 'src\windows\*.cs').FullName
    & $csc @opts '/target:winexe' "/out:$dest\WindowPin.exe" @sources
    if ($LASTEXITCODE) { throw 'WindowPin.exe build failed' }
    if ($Test) {
        # The integration fixture must not contend with a user running WindowPin on their desktop.
        & $csc @opts '/define:ISOLATED_TEST' '/target:winexe' "/out:$dest\WindowPin-Isolated.exe" @sources
        if ($LASTEXITCODE) { throw 'Isolated app compilation failed' }
        & $csc @opts '/target:exe' '/main:WindowPin.IsolatedTest' "/out:$dest\Test.exe" @sources 'tests\IsolatedTest.cs'
        if ($LASTEXITCODE) { throw 'Test compilation failed' }
        & "$dest\Test.exe" "$dest\WindowPin-Isolated.exe"
        if ($LASTEXITCODE) { throw 'UI checks failed' }
    }
    if (!$SkipSetup) {
        & $MakeNSIS '/V2' '/INPUTCHARSET' 'UTF8' 'packaging\windows.nsi'
        if ($LASTEXITCODE) { throw 'NSIS build failed' }
    }
} finally { Pop-Location }
