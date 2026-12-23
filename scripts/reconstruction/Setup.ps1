param([Parameter(Mandatory=$true)][string]$OriginalRoot)
$ErrorActionPreference='Stop'
& (Join-Path $PSScriptRoot '..\Prepare-Assets.ps1') -OriginalRoot $OriginalRoot
& (Join-Path $PSScriptRoot 'Build.ps1')
'Ready. Run scripts\reconstruction\Launch.cmd to play.'
