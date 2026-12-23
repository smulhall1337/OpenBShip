#requires -Version 7
<# .SYNOPSIS
Checks Use-ArchivePath.ps1 in a made-up folder. #>
$ErrorActionPreference = 'Stop'
$root = Join-Path ([IO.Path]::GetTempPath()) "archive path $PID"; $script = Join-Path $PSScriptRoot 'Use-ArchivePath.ps1'
$script:count = 0; $script:bad = 0
function Check($ok, $what) { $script:count++; if (-not $ok) { $script:bad++; "FAILED: $what" } }
function Fails($path) { try { $null = & $script $path -Root $root; $false } catch { $true } }
try {
    foreach ($d in 'work', 'build', 'outputs') { $null = New-Item -ItemType Directory -Force (Join-Path $root $d), (Join-Path $root "work/reverse-engineering/$d/lab [1]/sub") ; 'kept' | Set-Content -LiteralPath (Join-Path $root "work/reverse-engineering/$d/lab [1]/sub/a.txt"); 'file' | Set-Content -LiteralPath (Join-Path $root "work/reverse-engineering/$d/b.txt") }
    foreach ($d in 'work', 'build', 'outputs') {
        $null = & $script "$d/lab [1]", "$d/b.txt" -Root $root
        Check ((Get-Content -LiteralPath (Join-Path $root "$d/lab [1]/sub/a.txt")) -eq 'kept') "$d folder opens at its old path"
        Check ((Get-Content -LiteralPath (Join-Path $root "$d/b.txt")) -eq 'file') "$d file opens at its old path"
        $null = & $script "$d/lab [1]" -Root $root; Check $true 'linking twice is harmless'
        $null = & $script "$d/lab [1]", "$d/b.txt" -Remove -Root $root
        Check (-not (Test-Path -LiteralPath (Join-Path $root "$d/lab [1]")) -and -not (Test-Path -LiteralPath (Join-Path $root "$d/b.txt"))) "$d links are gone"
        Check ((Test-Path -LiteralPath (Join-Path $root "work/reverse-engineering/$d/lab [1]/sub/a.txt")) -and (Test-Path -LiteralPath (Join-Path $root "work/reverse-engineering/$d/b.txt"))) "$d archive is intact"
    }
    Check (Fails 'work/missing') 'an unknown name is refused'
    Check (Fails 'src/lab') 'another folder is refused'
    Check (Fails 'work/../src') 'a path that climbs is refused'
    $null = New-Item -ItemType Directory (Join-Path $root 'work/lab [1]'); 'mine' | Set-Content -LiteralPath (Join-Path $root 'work/lab [1]/own.txt')
    Check (Fails 'work/lab [1]') 'a real folder in the way is refused'
    try { $null = & $script 'work/lab [1]' -Remove -Root $root } catch {}
    Check (Test-Path -LiteralPath (Join-Path $root 'work/lab [1]/own.txt')) 'a real folder is never removed'
} finally { Remove-Item -LiteralPath $root -Recurse -Force -Confirm:$false }
"Use-ArchivePath: $count checks, $bad failed"; if ($bad) { exit 1 }
