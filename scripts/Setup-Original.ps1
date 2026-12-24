#requires -Version 7.4
<#
.SYNOPSIS
Checks an owner's Battleship disc and optionally prepares a new game folder.
.DESCRIPTION
DiscRoot is the root of a disc, mounted image, or previously copied disc folder.
Omit Destination to check the cabinet and three programs without creating files.
To prepare a copy, give a new Destination under an existing writable folder,
the pinned cnc-ddraw ZIP and the wing32.dll built by Build-Compat.ps1.
This command does not start a game or write registry settings.
#>
[CmdletBinding(DefaultParameterSetName = 'Check')]
param(
    [Parameter(Mandatory, Position = 0)]
    [string]$DiscRoot,

    [Parameter(Mandatory, ParameterSetName = 'Prepare')]
    [string]$Destination,

    [Parameter(Mandatory, ParameterSetName = 'Prepare')]
    [string]$WrapperZip,

    [Parameter(Mandatory, ParameterSetName = 'Prepare')]
    [string]$Wing32
)

$ErrorActionPreference = 'Stop'

function Get-BytesHash([byte[]]$Bytes) {
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($Bytes))
}

function Read-PinnedFile([string]$Path, [int]$Length, [string]$Hash, [string]$Description) {
    $item = Get-Item -LiteralPath $Path -ErrorAction SilentlyContinue
    if ($item -isnot [IO.FileInfo]) { throw "Missing $Description." }
    if ($item.Length -ne $Length) { throw "Unsupported or changed $Description (size mismatch)." }
    $bytes = [IO.File]::ReadAllBytes($item.FullName)
    if ((Get-BytesHash $bytes) -ne $Hash) { throw "Unsupported or changed $Description (SHA-256 mismatch)." }
    return ,$bytes
}

function Assert-DirectFolder([IO.DirectoryInfo]$Directory, [string]$Label) {
    for ($ancestor = $Directory; $ancestor; $ancestor = $ancestor.Parent) {
        if ($ancestor.Attributes -band [IO.FileAttributes]::ReparsePoint) {
            throw "Choose a $Label whose parent folders are not links."
        }
    }
}

$cabinetHash = 'a690d4fa391ca8add4ac7c4205f0eadf856a2efdd09bed91b101fa1c71e7e7af'
$programs = [ordered]@{
    'Bs.exe'             = 'afb5d842d4df17d3957ea31560d07113ad61452afd2f1e7a9dc232e2d2c874b4'
    'BShip.Exe'          = '4aa5e3c69874bbb785be96dbec23a080857c1c94214d09e07738c30be0c92088'
    'Launcher\BShipL.exe' = '979b91677b7f99f26c521b4f8249897c72b18924a32dc6e3462710d17ce0ae9e'
}
$disc = Get-Item -LiteralPath $DiscRoot -ErrorAction SilentlyContinue
if ($disc -isnot [IO.DirectoryInfo]) { throw 'DiscRoot must be an existing disc root folder.' }
$cabinetPath = Join-Path $disc.FullName 'data1.cab'
$cabinetBytes = Read-PinnedFile $cabinetPath 55284377 $cabinetHash 'data1.cab from the supported Battleship disc'
if (-not (Test-Path -LiteralPath (Join-Path $disc.FullName 'GRAPHICS') -PathType Container)) {
    throw 'The disc root is missing GRAPHICS. Use the complete disc or its image.'
}

$root = Split-Path $PSScriptRoot
if (-not ('OpenBShip.DiscCabinet' -as [type])) {
    Add-Type -LiteralPath (Join-Path $root 'compat/setup/DiscCabinet.cs')
}
$cabinet = [OpenBShip.DiscCabinet]::new($cabinetBytes)
foreach ($program in $programs.Keys) {
    if ($cabinet.FileHash($program) -ne $programs[$program]) {
        throw "The cabinet does not contain the original $program."
    }
}
$fileCount = @($cabinet.FileNames).Count

if ($PSCmdlet.ParameterSetName -eq 'Check') {
    [pscustomobject]@{ CabinetSha256 = $cabinetHash; ProgramsChecked = $programs.Count; CabinetFiles = $fileCount }
    return
}

$destinationPath = [IO.Path]::TrimEndingDirectorySeparator(
    $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination))
$parent = [IO.Directory]::GetParent($destinationPath)
if (-not $parent -or -not $parent.Exists) { throw 'The destination parent folder must already exist.' }
if (Test-Path -LiteralPath $destinationPath) { throw 'The destination already exists. Choose a new folder.' }

Assert-DirectFolder $disc 'disc root'
Assert-DirectFolder $parent 'destination'
$sourcePrefix = [IO.Path]::TrimEndingDirectorySeparator($disc.FullName) + [IO.Path]::DirectorySeparatorChar
if ($destinationPath.StartsWith($sourcePrefix, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'The destination must be outside the original disc folder.'
}
$drive = [IO.DriveInfo]::new($parent.Root.FullName)
if ($drive.AvailableFreeSpace -lt (3GB + 100MB)) {
    throw 'Setup needs 100 MB for the copy and leaves at least 3 GB free.'
}

$wrapperHash = '85e0f7d530dfda134793a57cb3e76b0287dcc96892ee57162dd68f47283b03a9'
$package = Get-Item -LiteralPath $WrapperZip -ErrorAction SilentlyContinue
if ($package -isnot [IO.FileInfo]) { throw 'Missing the pinned cnc-ddraw 7.1.0.0 ZIP.' }
# Verify and open the same stream, so the package cannot change between those steps.
$stream = [IO.File]::OpenRead($package.FullName)
try {
    if ((Get-FileHash -InputStream $stream).Hash -ne '0b13ab89a64c9918189b1dadd449ef6ed3cb3b7b19cabd96d8adbd95505bb908') {
        throw 'The cnc-ddraw ZIP does not match the pinned release.'
    }
    $stream.Position = 0
    $archive = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Read, $true)
    try {
        $entry = $archive.GetEntry('ddraw.dll')
        if (-not $entry) { throw 'ddraw.dll is missing from the pinned ZIP.' }
        $entryStream = $entry.Open()
        try {
            $wrapper = [byte[]]::new($entry.Length)
            $entryStream.ReadExactly($wrapper, 0, $wrapper.Length)
        } finally { $entryStream.Dispose() }
    } finally { $archive.Dispose() }
} finally { $stream.Dispose() }
if ((Get-BytesHash $wrapper) -ne $wrapperHash) { throw 'ddraw.dll does not match the pinned release.' }
$wingFile = Get-Item -LiteralPath $Wing32 -ErrorAction SilentlyContinue
if ($wingFile -isnot [IO.FileInfo] -or $wingFile.Name -ine 'wing32.dll' -or $wingFile.Length -eq 0) {
    throw 'Point Wing32 at the wing32.dll built by Build-Compat.ps1.'
}
$wingBytes = [IO.File]::ReadAllBytes($wingFile.FullName)
$wingHash = Get-BytesHash $wingBytes
if ($wingHash -eq $cabinet.FileHash('wing32.dll')) {
    throw 'The selected wing32.dll is the original library. Use the OpenBShip build.'
}

$stage = Join-Path $parent.FullName ('.openbship-setup-' + [guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path $stage
try {
    $cabinet.Extract($stage, 'wing32.dll')
    [IO.File]::WriteAllBytes((Join-Path $stage 'ddraw.dll'), $wrapper)
    [IO.File]::WriteAllText((Join-Path $stage 'ddraw.ini'), @'
[ddraw]
windowed=true
fullscreen=false
width=0
height=0
maintas=true
renderer=auto
savesettings=0
'@ + [Environment]::NewLine)
    foreach ($path in 'wing32.dll', 'Launcher\wing32.dll') {
        $target = Join-Path $stage $path
        [IO.File]::WriteAllBytes($target, $wingBytes)
        if ((Get-FileHash -LiteralPath $target).Hash -ne $wingHash) { throw "Copy verification failed for $path." }
    }
    foreach ($program in $programs.Keys) {
        if ((Get-FileHash -LiteralPath (Join-Path $stage $program)).Hash -ne $programs[$program]) {
            throw "Copy verification failed for $program."
        }
    }
    if ((Get-FileHash -LiteralPath $cabinetPath).Hash -ne $cabinetHash) { throw 'The source cabinet changed during setup.' }
    [IO.Directory]::Move($stage, $destinationPath)
} catch {
    throw "Setup could not publish the copy. Staging folder: $stage. $($_.Exception.Message)"
}

[pscustomobject]@{ Destination = $destinationPath; ProgramsChecked = $programs.Count; CabinetFiles = $fileCount }
