param([Parameter(Mandatory=$true)][string]$Output, [string]$SdkRoot)
$ErrorActionPreference = 'Stop'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (!(Test-Path -LiteralPath $vswhere)) { throw 'Install Visual Studio C++ Build Tools to build the tray close handler.' }
$vs = & $vswhere -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (!$vs) { throw 'Visual Studio C++ Build Tools (x86 and x64) are required.' }
$toolset = Get-ChildItem -LiteralPath "$vs\VC\Tools\MSVC" -Directory | Sort-Object { [version]$_.Name } -Descending | Select-Object -First 1
if (!$SdkRoot) { $SdkRoot = (Get-ItemProperty 'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows Kits\Installed Roots').KitsRoot10 }
if (!$SdkRoot -or !(Test-Path -LiteralPath "$SdkRoot\Include")) { throw 'Windows SDK headers not found; set -NativeSdkRoot.' }
$sdk = Get-ChildItem -LiteralPath "$SdkRoot\Include" -Directory | Where-Object { Test-Path -LiteralPath "$($_.FullName)\um\Windows.h" } | Sort-Object { [version]$_.Name } -Descending | Select-Object -First 1
if (!$sdk) { throw 'Windows SDK headers not found.' }
$src = Join-Path $PSScriptRoot 'src\windows\CloseToTray.c'
foreach ($arch in 'x86', 'x64') {
    $bin = Join-Path $toolset.FullName "bin\Hostx64\$arch"
    $obj = Join-Path $Output "CloseToTray-$arch.obj"
    $dll = Join-Path $Output "WindowPin-Close-$arch.dll"
    $lib = "$SdkRoot\Lib\$($sdk.Name)\um\$arch"
    if (!(Test-Path -LiteralPath "$lib\User32.Lib")) { $lib = "$SdkRoot\um\$arch" } # NuGet SDK layout
    if (!(Test-Path -LiteralPath "$lib\User32.Lib")) { throw "Windows SDK libraries not found for $arch." }
    $export = if ($arch -eq 'x86') { 'InstallCloseToTrayV2=_InstallCloseToTrayV2@4' } else { 'InstallCloseToTrayV2' }
    $include = $sdk.FullName
    & "$bin\cl.exe" /nologo /TC /c /W4 /WX /O2 /GS- /Zl "/I$include\um" "/I$include\shared" "/I$include\ucrt" "/I$($toolset.FullName)\include" "/Fo$obj" $src
    if ($LASTEXITCODE) { throw "Tray close handler compilation failed ($arch)." }
    & "$bin\link.exe" /nologo /DLL /NOENTRY /NODEFAULTLIB "/EXPORT:$export" "/OUT:$dll" "/IMPLIB:$Output\CloseToTray-$arch.lib" $obj "$lib\kernel32.Lib" "$lib\User32.Lib" "$lib\Comctl32.Lib"
    if ($LASTEXITCODE) { throw "Tray close handler link failed ($arch)." }
}
