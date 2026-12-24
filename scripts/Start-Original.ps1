#requires -Version 7.4
<#
.SYNOPSIS
Starts Ultimate or Classic Battleship from a prepared OpenBShip folder.
.DESCRIPTION
Omit Game to choose at the prompt. DiscRoot must be the root of the original
disc or a mounted image. Classic can temporarily change the desktop display mode.
#>
param(
    [Parameter(Mandatory)] [string]$GameDir,
    [Parameter(Mandatory)] [string]$DiscRoot,
    [ValidateSet('Ultimate', 'Classic')] [string]$Game
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
. (Join-Path $root 'compat/launcher/Launch.ps1')
if (-not $Game) {
    switch (Read-Host "1  Ultimate Battleship`n2  Classic Battleship`nChoose 1 or 2, or press Enter to cancel") {
        '1' { $Game = 'Ultimate' }
        '2' { $Game = 'Classic' }
        '' { return }
        default { throw 'Choose 1 for Ultimate or 2 for Classic.' }
    }
}

$dir = Get-Item -LiteralPath $GameDir
$disc = Get-Item -LiteralPath $DiscRoot
if ($dir -isnot [IO.DirectoryInfo] -or $dir.FullName -notmatch '^[A-Za-z]:\\' -or
    (Test-Path -LiteralPath (Join-Path $dir.FullName 'data1.cab'))) {
    throw 'GameDir must be a separate game folder made by Setup-Original.ps1.'
}
if ($disc -isnot [IO.DirectoryInfo] -or $disc.FullName -notmatch '^[A-Za-z]:\\$' -or
    [IO.DriveInfo]::new($disc.FullName).DriveType -ne [IO.DriveType]::CDRom) {
    throw 'DiscRoot must be the drive root of the original disc or mounted image.'
}
$null = & (Join-Path $PSScriptRoot 'Setup-Original.ps1') -DiscRoot $disc.FullName
$media = Import-PowerShellDataFile -LiteralPath (Join-Path $root 'compat/setup/OriginalMedia.psd1')
foreach ($name in $media.Programs.Keys) {
    $path = Join-Path $dir.FullName $name
    if (-not (Test-Path -LiteralPath $path -PathType Leaf) -or
        (Get-FileHash -LiteralPath $path).Hash -ne $media.Programs[$name]) {
        throw "The prepared copy is missing the verified original $name. Run Setup-Original.ps1 into a new folder."
    }
}
foreach ($name in 'Bship.pal', 'ddraw.dll', 'ddraw.ini', 'wing32.dll', 'Launcher\wing32.dll') {
    if (-not (Test-Path -LiteralPath (Join-Path $dir.FullName $name) -PathType Leaf)) {
        throw "The prepared copy is missing $name. Run Setup-Original.ps1 into a new folder."
    }
}
$helper = Join-Path $root 'build/compat/launcher/openbship-settings.exe'
if (-not (Test-Path -LiteralPath $helper -PathType Leaf)) { throw 'Build the settings helper with Build-Compat.ps1 first.' }

$displayCapture = $null
if ($Game -eq 'Classic') {
    if (-not ('OpenBShip.DisplayModes' -as [type])) { Add-Type -LiteralPath (Join-Path $root 'compat/launcher/DisplayModes.cs') }
    $displayCapture = { [OpenBShip.DisplayModes]::Capture() }
}
$gameInfo = New-GameStartInfo $Game $dir.FullName
$settingsInfo = New-SettingsStartInfo $helper $dir.FullName $disc.FullName
$gameExit = Invoke-OriginalSession $gameInfo $settingsInfo $displayCapture
if ($gameExit -ne 0) { throw ('{0} exited with code 0x{1:X8}.' -f $Game, $gameExit) }
