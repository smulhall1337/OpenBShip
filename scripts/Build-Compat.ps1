#requires -Version 7
<#
.SYNOPSIS
Builds and tests the add-ons under compat/.
.DESCRIPTION
Uses a portable Zig compiler, which can make 32-bit Windows libraries without Visual Studio.
-GetCompiler downloads it once into work/tools/ and checks its published SHA-256.
Output goes to build/compat/.
#>
param([switch]$GetCompiler, [switch]$SkipTests, [string]$Tools = (Join-Path $PSScriptRoot '../work/tools'))
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$version = '0.17.1'
$sha256 = 'B03F477A1943673E02ACA0F570E8030DFFD536CE1F45CBC4D3326EC31159562E'
$folder = Join-Path $Tools "zig-$version"
$zig = Join-Path $folder "zig-x86_64-windows-$version/zig.exe"
if (-not (Test-Path $zig)) {
    if (-not $GetCompiler) { throw "Zig $version is missing. Run this script once with -GetCompiler (about 100 MB)." }
    $null = New-Item -ItemType Directory -Force $folder
    $zip = Join-Path $folder 'zig.zip'
    Invoke-WebRequest "https://ziglang.org/download/$version/zig-x86_64-windows-$version.zip" -OutFile $zip
    if ((Get-FileHash $zip).Hash -ne $sha256) { Remove-Item $zip; throw 'The downloaded compiler does not match its published hash.' }
    Expand-Archive $zip $folder; Remove-Item $zip
}
$source = Join-Path $root 'compat/wing32'
$out = (New-Item -ItemType Directory -Force (Join-Path $root 'build/compat/wing32')).FullName
$work = (New-Item -ItemType Directory -Force (Join-Path $root 'build/compat/obj')).FullName
function Invoke-Zig { & $zig @args; if ($LASTEXITCODE) { throw "Compiler failed: $LASTEXITCODE" } }
$common = 'cc', '-target', 'x86-windows-gnu', '-O2', '-Wall', '-Werror', '-s'
Invoke-Zig @common '-shared' (Join-Path $source 'wing32.c') (Join-Path $source 'free_guard.c') (Join-Path $source 'wing32.def') '-lgdi32' '-o' (Join-Path $out 'wing32.dll')
if (-not $SkipTests) {
    $test = Join-Path $work 'wing32-test.exe'
    Invoke-Zig @common (Join-Path $source 'test.c') '-lgdi32' '-luser32' '-o' $test
    & $test (Join-Path $out 'wing32.dll'); if ($LASTEXITCODE) { throw 'wing32 tests failed.' }
    $test = Join-Path $work 'wing32-free-test.exe'
    Invoke-Zig @common (Join-Path $source 'test_free.c') '-o' $test
    # Mark it as a program for Windows 4.0, like the game: Windows ends newer programs at the first sign of heap damage.
    $bytes = [IO.File]::ReadAllBytes($test); $bytes[[BitConverter]::ToInt32($bytes, 60) + 72] = 4; [IO.File]::WriteAllBytes($test, $bytes)
    & $test (Join-Path $out 'wing32.dll'); if ($LASTEXITCODE) { throw 'wing32 free guard tests failed.' }
}
# A helper for real-game tests only. It is not installed with the game.
$catcher = (New-Item -ItemType Directory -Force (Join-Path $root 'build/compat/crash-catcher')).FullName
$source = Join-Path $root 'compat/crash-catcher'
Invoke-Zig @common (Join-Path $source 'crash_catcher.c') '-ldbghelp' '-o' (Join-Path $catcher 'crash_catcher.exe')
if (-not $SkipTests) {
    Invoke-Zig @common (Join-Path $source 'test.c') '-o' (Join-Path $catcher 'test.exe')
    Push-Location $catcher
    try { & ./test.exe; if ($LASTEXITCODE) { throw 'crash-catcher tests failed.' } } finally { Pop-Location }
}
$launcher = (New-Item -ItemType Directory -Force (Join-Path $root 'build/compat/launcher')).FullName
$settings = Join-Path $launcher 'openbship-settings.exe'
$source = Join-Path $root 'compat/launcher/settings.c'
Invoke-Zig @common '-municode' $source '-ladvapi32' '-o' $settings
if (-not $SkipTests) {
    $settingsTest = Join-Path $work 'openbship-settings-test.exe'
    Invoke-Zig @common '-municode' '-DOPENBSHIP_SETTINGS_TEST' $source '-ladvapi32' '-o' $settingsTest
    Invoke-Zig @common '-municode' (Join-Path $root 'compat/launcher/launch_probe.c') '-o' (Join-Path $work 'openbship-launch-probe.exe')
}
Get-Item (Join-Path $out 'wing32.dll'), (Join-Path $catcher 'crash_catcher.exe'), $settings | Select-Object FullName, Length
