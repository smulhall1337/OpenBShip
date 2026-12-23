#requires -Version 7
<# .SYNOPSIS
Exercises every step of Pack-Archive.ps1 in a temporary folder. The real archive is not touched. #>
$ErrorActionPreference = 'Stop'; $checks = 0
function Assert([bool]$Ok, [string]$Why) { $script:checks++; if (!$Ok) { throw $Why } }
function Fails([scriptblock]$Do, [string]$Text) { try { $null = & $Do; $false } catch { "$_" -like "*$Text*" } }
$tool = Join-Path $PSScriptRoot 'Pack-Archive.ps1'
$scratch = [IO.Directory]::CreateTempSubdirectory('OpenBShip Pack ').FullName; $outside = [IO.Directory]::CreateTempSubdirectory('OpenBShip-Outside-').FullName
function Step([string]$Name, [string[]]$Item = @()) { & $tool -Step $Name -Folder $scratch -Threads 3 -Item $Item | Select-Object -Last 1 }
function Snapshot { $h = @{}; foreach ($g in 'root', 'work', 'build', 'outputs') { $d = "$scratch\$g"; if ([IO.Directory]::Exists($d)) { foreach ($f in [IO.Directory]::EnumerateFiles($d, '*', [IO.EnumerationOptions]@{ RecurseSubdirectories = $true; AttributesToSkip = 'ReparsePoint' })) { $h[$f] = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([IO.File]::ReadAllBytes($f))) + [IO.File]::GetLastWriteTimeUtc($f).Ticks } } }; $h }
function Same($a, $b) { $a.Count -eq $b.Count -and -not ($a.Keys | Where-Object { $a[$_] -cne $b[$_] }) }
try {
    $deep = "$scratch\work\lab\" + (('d' * 60 + '\') * 5) + 'end'
    foreach ($d in $deep, "$scratch\build\one", "$scratch\outputs", "$scratch\root", "$scratch\work\empty\inner") { $null = [IO.Directory]::CreateDirectory($d) }
    $text = 'the same words again and again ' * 4000
    [IO.File]::WriteAllText("$deep\a.json", $text); [IO.File]::WriteAllText("$scratch\build\one\b.json", $text); [IO.File]::WriteAllText("$scratch\build\one\ünï [1] 'q' & é.txt", 'names')
    foreach ($n in 80, 120, 200, 236) { $d = [IO.Directory]::CreateDirectory("$scratch\work\long\" + 'e' * 40).FullName; [IO.File]::WriteAllText("$d\$('f' * ($n - 52)).txt", "path $n"); [IO.File]::WriteAllText("$d\$('g' * ($n - 52)).txt", "path $n") }
    [IO.File]::WriteAllText("$scratch\outputs\zero.txt", ''); [IO.File]::WriteAllText("$scratch\outputs\only.txt", 'only'); (Get-Item "$scratch\outputs\only.txt").IsReadOnly = $true
    $big = [byte[]]::new(9MB); [Random]::new(1).NextBytes($big); [IO.File]::WriteAllBytes("$scratch\outputs\big.bin", $big)
    1..1005 | ForEach-Object { [IO.File]::WriteAllText("$scratch\build\one\many-$_.txt", 'm' * 2000) }
    [IO.File]::SetLastWriteTimeUtc("$scratch\build\one\b.json", [DateTime]::new(2001, 2, 3, 4, 5, 6, 789, [DateTimeKind]::Utc))
    [IO.File]::WriteAllText("$outside\mine.txt", 'outside'); $null = New-Item -ItemType Junction -Path "$scratch\work\lab\link" -Target $outside
    Assert ("$deep\a.json".Length -gt 300) 'The test needs a path longer than 260 characters'
    $before = Snapshot

    Assert ((Step Record) -like 'recorded 1019 files*') 'Record must list every file and not follow links'
    Assert (Fails { Step Record } 'already exists') 'The first manifest must not be replaced'
    Assert (Fails { Step RemoveLoose } 'not been verified') 'Nothing may be removed before there is an archive'
    [IO.File]::WriteAllText("$scratch\work\new.txt", 'new'); Assert (Fails { Step Pack } 'not in the manifest') 'An unrecorded file must stop packing'; [IO.File]::Delete("$scratch\work\new.txt")
    $time = [IO.File]::GetLastWriteTimeUtc("$deep\a.json"); [IO.File]::WriteAllText("$scratch\build\one\b.json", $text.Substring(1) + 'Y')
    Assert (Fails { Step Pack } 'Changed since') 'A changed file must stop packing'
    Assert (!(Test-Path "$scratch\research.tar.zst*")) 'A failed pack must leave nothing behind'
    [IO.File]::WriteAllText("$scratch\build\one\b.json", $text); [IO.File]::SetLastWriteTimeUtc("$scratch\build\one\b.json", [DateTime]::new(2001, 2, 3, 4, 5, 6, 789, [DateTimeKind]::Utc))

    Assert ((Step Pack) -like 'packed 1019 files*as 11 stored files and 1008 links*') 'Repeats must be stored once'
    Assert (Fails { Step Pack } 'already exists') 'An archive must not be replaced'
    Assert (Fails { Step RemoveLoose } 'not been verified') 'Nothing may be removed before Verify'
    # Damage must be found, and must take the permission to remove away.
    $archive = "$scratch\research.tar.zst"; $bytes = [IO.File]::ReadAllBytes($archive); $broken = [byte[]]$bytes.Clone(); $broken[$broken.Length / 2] = $broken[$broken.Length / 2] -bxor 255
    [IO.File]::WriteAllBytes($archive, $broken); Assert (Fails { Step Verify } '') 'Verify must notice a damaged archive'; Assert (Fails { Step RemoveLoose } 'not been verified') 'A damaged archive must not allow removal'
    [IO.File]::WriteAllBytes($archive, $bytes[0..($bytes.Length / 2)]); Assert (Fails { Step Verify } '') 'Verify must notice a cut-off archive'
    [IO.File]::WriteAllBytes($archive, $bytes); Assert ((Step Verify) -like 'verified 1019 files: 11 stored and 1008 links*') 'A good archive must verify'
    [IO.File]::WriteAllBytes($archive, $broken); Assert (Fails { Step RemoveLoose } 'changed since') 'An archive changed after Verify must not allow removal'; [IO.File]::WriteAllBytes($archive, $bytes)
    Assert (Same $before (Snapshot)) 'Packing and verifying must not change the loose files'

    # Windows' own tar must be able to unpack everything, including the links.
    $plain = [IO.Directory]::CreateDirectory("$outside\plain").FullName; & "$env:SystemRoot\System32\tar.exe" -xf $archive -C $plain; Assert ($LASTEXITCODE -eq 0) 'tar.exe must unpack the archive'
    Assert ([IO.File]::ReadAllText("$plain\build\one\many-777.txt") -ceq 'm' * 2000 -and [IO.File]::ReadAllText("$plain\build\one\ünï [1] 'q' & é.txt") -ceq 'names') 'Unpacked files must read back'

    [IO.File]::WriteAllText("$scratch\work\late.txt", 'late'); [IO.File]::WriteAllText("$scratch\outputs\zero.txt", 'changed')
    Assert ((& $tool -Step RemoveLoose -Folder $scratch -Threads 3 | Out-String) -like '*removed 1018 loose files; kept 2*') 'Removal must keep new and changed files'
    Assert ([IO.File]::ReadAllText("$scratch\work\late.txt") -ceq 'late' -and [IO.File]::ReadAllText("$scratch\outputs\zero.txt") -ceq 'changed') 'Kept files must be intact'
    Assert ([IO.File]::ReadAllText("$outside\mine.txt") -ceq 'outside') 'A linked folder outside must be untouched'
    Assert (!(Test-Path "$scratch\build")) 'Emptied folders must go'
    [IO.File]::Delete("$scratch\work\late.txt"); [IO.File]::Delete("$scratch\outputs\zero.txt")

    Assert (Fails { Step Restore 'work/missing' } 'Not in the archive') 'An unknown item is refused'
    Assert (Fails { Step Restore 'build/on' } 'Not in the archive') 'Part of a name is not a match'
    Assert ((Step Restore 'outputs/only.txt') -eq 'restored 1 files') 'One file can come back'
    Assert (Fails { Step Restore 'outputs' } 'never overwritten') 'Restore must not overwrite'
    [IO.File]::Delete("$scratch\outputs\only.txt"); $null = Step Restore 'work,build\one', 'outputs'
    Assert (Same $before (Snapshot)) 'Everything restored must equal the original, times included'
    Assert (Test-Path "$scratch\work\empty\inner") 'Empty folders must come back'
    "Pack-Archive: $checks checks passed"
} finally {
    if (Test-Path "$scratch\work\lab\link") { [IO.Directory]::Delete("$scratch\work\lab\link", $false) }
    foreach ($d in $scratch, $outside) { [IO.Directory]::EnumerateFiles($d, '*', 'AllDirectories') | ForEach-Object { [IO.File]::SetAttributes($_, 'Normal') }; [IO.Directory]::Delete($d, $true) }
}
