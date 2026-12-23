#requires -Version 7
<#
.SYNOPSIS
Makes an old work/, build/ or outputs/ path work again for the archived research.
.DESCRIPTION
The research of the paused reconstruction moved from work/NAME, build/NAME and outputs/NAME to
work/reverse-engineering/work, /build and /outputs. Its scripts were frozen with the old paths. This
puts a link at the old place: a junction for a folder, a hard link for a file. Nothing is copied, so a
change made through the link changes the archive. -Remove takes the link away, never the archived item.
.EXAMPLE
pwsh -File scripts/Use-ArchivePath.ps1 work/analysis-tools
.EXAMPLE
pwsh -File scripts/Use-ArchivePath.ps1 work/analysis-tools -Remove
#>
param([Parameter(Mandatory, Position = 0)][string[]]$Path, [switch]$Remove, [string]$Root = (Join-Path $PSScriptRoot '..'))
$ErrorActionPreference = 'Stop'
$Root = (Resolve-Path -LiteralPath $Root).Path
foreach ($old in $Path) {
    if ($old -notmatch '^(work|build|outputs)[\\/]([^\\/:*?"<>|]+)$' -or $Matches[2] -in '.', '..') { throw "Give an old path such as work/NAME, not: $old" }
    $link = Join-Path $Root $Matches[1] $Matches[2]
    $kept = Join-Path $Root 'work/reverse-engineering' $Matches[1] $Matches[2]
    $kept = [IO.Path]::GetFullPath($kept); $link = [IO.Path]::GetFullPath($link)
    if (-not (Test-Path -LiteralPath $kept)) { throw "Not unpacked, or never archived: $old. Try first: pwsh -File scripts/Pack-Archive.ps1 -Step Restore -Item $old" }
    $folder = Test-Path -LiteralPath $kept -PathType Container
    $there = Get-Item -LiteralPath $link -Force -ErrorAction Ignore
    $ours = $there -and $(if ($folder) { $there.LinkType -eq 'Junction' -and $there.LinkTarget -eq $kept }
        else { $there.LinkType -eq 'HardLink' -and (fsutil hardlink list $link) -contains $kept.Substring(2) })
    if ($there -and -not $ours) { throw "$old exists and is not a link to the archive" }
    if ($Remove) {
        # Deleting a junction this way removes the link only.
        if ($ours) { if ($folder) { [IO.Directory]::Delete($link, $false) } else { [IO.File]::Delete($link) } }
        "removed the link $old"
    } else {
        if (-not $there) { $null = New-Item -ItemType $(if ($folder) { 'Junction' } else { 'HardLink' }) -Path $link -Target $kept }
        "$old -> $([IO.Path]::GetRelativePath($Root, $kept))"
    }
}
