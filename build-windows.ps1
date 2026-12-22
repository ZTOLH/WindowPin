param([switch]$Test, [string]$MakeNSIS = 'makensis.exe', [switch]$SkipSetup)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $csc = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
    $dest = (New-Item -Type Directory -Force 'build\windows').FullName
    $opts = @('/nologo','/platform:anycpu','/codepage:65001','/optimize+','/warnaserror+',
              '/r:System.Windows.Forms.dll','/r:System.Drawing.dll','/win32icon:assets\windowpin.ico',
              '/win32manifest:src\windows\app.manifest')
    $sources = (Get-ChildItem 'src\windows\*.cs').FullName
    & $csc @opts '/target:winexe' "/out:$dest\WindowPin.exe" @sources
    if ($LASTEXITCODE) { throw 'WindowPin.exe build failed' }
    if ($Test) {
        & $csc @opts '/target:exe' '/main:WindowPin.IsolatedTest' "/out:$dest\Test.exe" @sources 'tests\IsolatedTest.cs'
        if ($LASTEXITCODE) { throw 'Test compilation failed' }
        & "$dest\Test.exe" "$dest\WindowPin.exe"
        if ($LASTEXITCODE) { throw 'UI checks failed' }
    }
    if (!$SkipSetup) {
        & $MakeNSIS '/V2' '/INPUTCHARSET' 'UTF8' 'packaging\windows.nsi'
        if ($LASTEXITCODE) { throw 'NSIS build failed' }
    }
} finally { Pop-Location }
