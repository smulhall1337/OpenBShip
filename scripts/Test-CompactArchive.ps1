#requires -Version 7
# Exercise every archive step in a temporary folder; the real archive is not touched.
$ErrorActionPreference = 'Stop'; $checks = 0
function Assert([bool]$Ok, [string]$Why) { $script:checks++; if (!$Ok) { throw $Why } }
function Fails([scriptblock]$Do, [string]$Text) { try { $null = & $Do; $false } catch { "$_" -like "*$Text*" } }
$tool = Join-Path $PSScriptRoot 'Compact-Archive.ps1'
$scratch = [IO.Directory]::CreateTempSubdirectory('OpenBShip-Archive-').FullName
function Step([string]$Name) { & $tool -Step $Name -Folder $scratch -Threads 3 | Select-Object -Last 1 }
try {
    $deep = Join-Path $scratch ('work/' + (('d' * 60 + '/') * 5) + 'deep'); $studies = Join-Path $scratch 'build'; $ghidra = Join-Path $scratch 'live'
    foreach ($d in $deep, $studies, $ghidra) { $null = [IO.Directory]::CreateDirectory($d) }
    $text = 'the same words again and again ' * 4000
    [IO.File]::WriteAllText("$deep/a.json", $text); [IO.File]::WriteAllText("$studies/b.json", $text); [IO.File]::WriteAllText("$ghidra/live.json", $text)
    [IO.File]::WriteAllText("$studies/same-size.json", $text.Substring(1) + 'X')
    [IO.File]::WriteAllText("$studies/small.txt", 'tiny'); [IO.File]::WriteAllText("$studies/empty.txt", '')
    [IO.File]::WriteAllText("$studies/locked.json", $text); (Get-Item "$studies/locked.json").IsReadOnly = $true
    1..1005 | ForEach-Object { [IO.File]::WriteAllText("$studies/many-$_.txt", 'm' * 2000) }
    $old = [DateTime]::new(2001, 2, 3, 4, 5, 6, [DateTimeKind]::Utc); [IO.File]::SetLastWriteTimeUtc("$studies/b.json", $old)
    Assert ("$deep/a.json".Length -gt 300) 'The test needs a path longer than 260 characters'

    Assert ((Step Record) -like 'recorded 1011 files*') 'Record must list the archive folders only'
    Assert (Fails { Step Record } 'already exists') 'The first manifest must not be replaced'
    $null = New-Item -ItemType Junction -Path (Join-Path $studies 'link') -Target $ghidra
    Assert ((Step Measure) -like '1011 files list as*merging 1006 repeats*') "Measure must count repeats: $(Step Measure)"
    # A repeat that changed after Record must stop the merge and keep its new contents.
    $changed = $text.Substring(1) + 'Y'; [IO.File]::WriteAllText("$studies/b.json", $changed)
    Assert (Fails { Step Merge } 'Changed since') 'A changed repeat must stop the merge'
    Assert ([IO.File]::ReadAllText("$studies/b.json") -ceq $changed) 'A changed repeat must be kept'
    [IO.File]::WriteAllText("$studies/b.json", $text); [IO.File]::SetLastWriteTimeUtc("$studies/b.json", $old)
    $null = Step Merge
    $names = @(fsutil hardlink list "$studies/b.json")
    Assert ($names.Count -eq 3) "Three equal files must share one copy, found $($names.Count)"
    Assert (@(fsutil hardlink list "$ghidra/live.json").Count -eq 1) 'A folder outside the groups must not be merged'
    Assert (@(fsutil hardlink list "$studies/many-1.txt").Count -eq 1000) 'Very common files must stay under the link limit'
    Assert ((Step Merge) -like 'merged 0 repeats*') 'Merging twice must change nothing'
    Assert (!(Get-ChildItem $scratch -Recurse -Filter '*.merge')) 'No temporary names may remain'

    Assert ((Step Compress) -like 'compressed 2 of 2*') 'Both large stored files must compress'
    Assert ([IO.File]::ReadAllText("$deep/a.json") -ceq $text) 'Compressed files must read normally'
    $null = Step Protect
    Assert (Fails { [IO.File]::WriteAllText("$studies/b.json", 'x') } 'denied') 'Merged files must refuse changes'
    Assert ((Step Verify) -like 'verified 1011 files*0 files are newer*') 'A finished archive must verify'
    $null = Step Compress; $null = Step Merge
    Assert ((Step Verify) -like 'verified 1011 files*') 'Repeating the steps must be harmless'

    [IO.File]::SetAttributes("$studies/same-size.json", 'Normal'); [IO.File]::WriteAllText("$studies/same-size.json", $text)
    Assert (Fails { Step Verify } '1 files do not match') 'Verify must notice changed contents'
    [IO.File]::Delete("$studies/same-size.json")
    Assert (Fails { Step Verify } '1 files do not match') 'Verify must notice a missing file'
    "$checks archive checks passed."
} finally {
    if (Test-Path -LiteralPath (Join-Path $studies 'link')) { [IO.Directory]::Delete((Join-Path $studies 'link'), $false) }
    Get-ChildItem -LiteralPath $scratch -Recurse -File -Force | ForEach-Object { [IO.File]::SetAttributes($_.FullName, 'Normal') }
    [IO.Directory]::Delete($scratch, $true)
}
