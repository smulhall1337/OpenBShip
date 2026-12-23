#requires -Version 7
<#
.SYNOPSIS
Checks every relative link and heading link in the tracked documents, and that no personal path slipped in.
#>
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$files = Get-ChildItem $root -Filter *.md -File; $files += Get-ChildItem (Join-Path $root docs) -Filter *.md -File -Recurse
$bad = @(); $links = 0; $anchors = @{}
function Get-Anchors($path) {
    if (-not $anchors.ContainsKey($path)) {
        $seen = @{}
        $anchors[$path] = @(Get-Content $path | Where-Object { $_ -match '^#{1,6}\s' } | ForEach-Object {
            $a = (($_ -replace '^#+\s+', '').ToLowerInvariant() -replace '[^\p{L}\p{N}\s_-]', '').Trim() -replace '\s', '-'
            if ($seen.ContainsKey($a)) { $seen[$a]++; "$a-$($seen[$a])" } else { $seen[$a] = 0; $a }
        })
    }
    $anchors[$path]
}
foreach ($f in $files) {
    $text = Get-Content $f -Raw; $name = [IO.Path]::GetRelativePath($root, $f.FullName)
    if ($text -match '(?i)[a-z]:[\\/]Users[\\/]\w+') { $bad += "${name}: personal path '$($Matches[0])'" }
    foreach ($m in [regex]::Matches($text, '\]\(([^)\s]+)\)')) {
        $u = $m.Groups[1].Value; if ($u -match '^[a-z]+:') { continue }
        $links++; $path, $anchor = $u -split '#', 2
        $target = if ($path) { [IO.Path]::GetFullPath((Join-Path $f.DirectoryName $path)) } else { $f.FullName }
        if (-not (Test-Path $target)) { $bad += "${name}: $u not found"; continue }
        if ($anchor -and $target -like '*.md' -and $anchor -notin (Get-Anchors $target)) { $bad += "${name}: heading #$anchor not found in $path" }
    }
}
$bad; "$($files.Count) documents, $links links, $($bad.Count) problems"
if ($bad) { exit 1 }
