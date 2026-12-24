#requires -Version 7.4
<#
.SYNOPSIS
Checks disc setup without original media or starting a game.
.DESCRIPTION
ScratchRoot is an existing writable folder. The tests leave their fixtures under it.
Pass DiscRoot for additional checks against the supported disc.
#>
param(
    [Parameter(Mandatory)] [string]$ScratchRoot,
    [string]$DiscRoot
)

$ErrorActionPreference = 'Stop'
$setup = Join-Path $PSScriptRoot 'Setup-Original.ps1'
$scratch = Join-Path (Resolve-Path -LiteralPath $ScratchRoot).Path ('setup-test-' + [guid]::NewGuid().ToString('N'))
$null = New-Item -Path $scratch -ItemType Directory
$checks = 0

function Assert-Throws([scriptblock]$Action, [string]$Expected) {
    try { $null = & $Action } catch {
        if ($_.Exception.Message -notlike "*$Expected*") { throw }
        return
    }
    throw "Expected error: $Expected"
}

Assert-Throws { & $setup -DiscRoot $scratch } 'Missing data1.cab'
$checks++
$cabinetPath = Join-Path $scratch 'data1.cab'
[IO.File]::WriteAllBytes($cabinetPath, [byte[]]@(1, 2, 3))
Assert-Throws { & $setup -DiscRoot $scratch } 'size mismatch'
$checks++
$disk = [IO.DriveInfo]::new([IO.Path]::GetPathRoot($scratch))
if ($disk.AvailableFreeSpace -lt (3GB + 56MB)) { throw 'Insufficient space for a test cabinet.' }
$file = [IO.File]::OpenWrite($cabinetPath)
try { $file.SetLength(55284377) } finally { $file.Dispose() }
[IO.File]::SetAttributes($cabinetPath, [IO.FileAttributes]::ReadOnly)
$hashBefore = (Get-FileHash -LiteralPath $cabinetPath).Hash
Assert-Throws { & $setup -DiscRoot $scratch } 'SHA-256 mismatch'
if ((Get-FileHash -LiteralPath $cabinetPath).Hash -ne $hashBefore) { throw 'Setup changed the read-only source.' }
$checks++

if (-not ('OpenBShip.DiscCabinet' -as [type])) {
    Add-Type -LiteralPath (Join-Path $PSScriptRoot '../compat/setup/DiscCabinet.cs')
}

# One root directory, one compressed file and a raw deflate stored block.
# The file's three arbitrary bytes are followed by an empty sync-flush block.
$fixture = [byte[]]::new(268)
foreach ($field in @{
    0 = 0x28635349; 4 = 0x01000004; 12 = 32; 20 = 255;
    44 = 48; 60 = 1; 72 = 1;
    80 = 60; 84 = 8;
    88 = 61; 98 = 3; 102 = 13; 126 = 255
}.GetEnumerator()) {
    [BitConverter]::GetBytes([int]$field.Value).CopyTo($fixture, [int]$field.Key)
}
$fixture[96] = 4
[Text.Encoding]::ASCII.GetBytes('test.bin').CopyTo($fixture, 141)
([byte[]]@(0, 3, 0, 252, 255, 65, 66, 67, 0, 0, 0, 255, 255)).CopyTo($fixture, 255)
$reader = [OpenBShip.DiscCabinet]::new($fixture)
$expectedHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([byte[]]@(65, 66, 67)))
if ($reader.FileHash('test.bin') -ne $expectedHash) { throw 'Cabinet fixture hash mismatch.' }
$checks++
Assert-Throws { $reader.FileHash('absent.bin') } 'Required file missing'
$checks++

$corrupt = $fixture.Clone()
$corrupt[267] = 0
Assert-Throws { [OpenBShip.DiscCabinet]::new($corrupt).FileHash('test.bin') } 'Cannot expand cabinet block'
$checks++
$badPath = $fixture.Clone()
[Text.Encoding]::ASCII.GetBytes('..\x.bin').CopyTo($badPath, 141)
Assert-Throws { [OpenBShip.DiscCabinet]::new($badPath) } 'Invalid cabinet path component'
$checks++

if ($DiscRoot) {
    $checked = & $setup -DiscRoot $DiscRoot
    if ($checked.ProgramsChecked -ne 3 -or $checked.CabinetFiles -ne 1121) { throw 'Unexpected disc contents.' }
    $checks++
    Assert-Throws {
        & $setup -DiscRoot $DiscRoot -Destination $cabinetPath -WrapperZip 'unused.zip' -Wing32 'unused.dll'
    } 'The destination already exists'
    if ((Get-FileHash -LiteralPath $cabinetPath).Hash -ne $hashBefore) { throw 'Setup overwrote the read-only destination.' }
    $checks++

    if ($disk.AvailableFreeSpace -lt (3GB + 56MB)) { throw 'Insufficient space for an incomplete-disc fixture.' }
    $partialDisc = Join-Path $scratch 'partial-disc'
    $null = New-Item -ItemType Directory -Path (Join-Path $partialDisc 'GRAPHICS')
    $null = New-Item -ItemType Directory -Path (Join-Path $partialDisc 'HWEBS')
    [IO.File]::WriteAllText((Join-Path $partialDisc 'GRAPHICS/test.txt'), 'Fixture')
    Copy-Item -LiteralPath (Join-Path $DiscRoot 'data1.cab') -Destination $partialDisc
    Assert-Throws { & $setup -DiscRoot $partialDisc } 'disc root is missing files in HWEBS'
    $checks++
}

"Original setup: $checks checks, 0 failed. Scratch folder: $scratch"
