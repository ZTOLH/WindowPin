param([string]$MakeNSIS = 'makensis.exe')
$ErrorActionPreference = 'Stop'
$fixture = 'WindowPinTest-' + [Guid]::NewGuid().ToString('N')
$build = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\build\windows'))
$stage = Join-Path $build $fixture
$key = "HKCU:\Software\$fixture"
if ((Test-Path -LiteralPath $stage) -or (Test-Path -LiteralPath $key)) { throw 'Fixture collision' }
& $MakeNSIS '/V2' '/INPUTCHARSET' 'UTF8' "/DSMOKE=$fixture" (Join-Path $PSScriptRoot '..\packaging\windows.nsi')
if ($LASTEXITCODE) { throw 'Test installer compilation failed' }
function RunSetup([string]$exe) {
    $p = Start-Process -FilePath $exe -ArgumentList '/S' -WindowStyle Hidden -PassThru -Wait
    if ($p.ExitCode) { throw "$exe returned $($p.ExitCode)" }
}
$installed = Join-Path $stage 'WindowPin.exe'
$remove = Join-Path $stage 'Uninstall.exe'
try {
    foreach ($step in 'install', 'upgrade') {
        RunSetup (Join-Path $build 'Setup-Test.exe')
        $registration = Get-ItemProperty -LiteralPath "$key\Uninstall"
        if ($registration.UninstallString -ne ('"' + $remove + '"') -or $registration.InstallLocation -ne $stage) { throw 'Uninstall entry mismatch' }
        if ((Get-ItemProperty -LiteralPath "$key\App").Version -ne $registration.DisplayVersion) { throw 'Wrong version' }
        foreach ($name in 'WindowPin.exe', 'WindowPin-Close-x64.dll', 'WindowPin-Close-x86.dll') {
            if ((Get-FileHash -LiteralPath (Join-Path $stage $name)).Hash -ne (Get-FileHash -LiteralPath (Join-Path $build $name)).Hash) { throw "Payload mismatch: $name" }
        }
        if ((Get-FileHash -LiteralPath (Join-Path $stage 'WindowPin-LICENSE.txt')).Hash -ne (Get-FileHash -LiteralPath (Join-Path $PSScriptRoot '..\LICENSE')).Hash) { throw 'License payload mismatch' }
        $shell = New-Object -ComObject WScript.Shell
        foreach ($link in 'menu.lnk', 'desktop.lnk') {
            if ($shell.CreateShortcut((Join-Path $stage $link)).TargetPath -ne $installed) { throw "Bad link: $link" }
        }
        Write-Host "PASS: isolated $step, payload, two shortcuts and both registry entries verified"
    }
} finally {
    if (Test-Path -LiteralPath $remove) { RunSetup $remove }
}
for ($i=0; $i -lt 60 -and (Test-Path -LiteralPath $stage); ++$i) { Start-Sleep -Milliseconds 100 }
if ((Test-Path -LiteralPath $stage) -or (Test-Path -LiteralPath $key)) { throw "Fixture not cleaned up: $fixture" }
Write-Host 'PASS: isolated uninstaller removed test files, links and registry keys'
