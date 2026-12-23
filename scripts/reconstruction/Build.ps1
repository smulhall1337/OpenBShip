param()
$ErrorActionPreference='Stop'
# The repository's root is two folders up.
$root=Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$output=Join-Path $root 'build\current'
$executable=Join-Path $output 'BattleshipLab.exe'
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if(!(Test-Path -LiteralPath $compiler)){throw 'The Windows .NET Framework 4.x C# compiler is required.'}
foreach($process in @(Get-Process -Name BattleshipLab -ErrorAction SilentlyContinue)){
 if($process.Path -eq $executable){throw 'Close this build before rebuilding. No game was terminated.'}
}
$sources=@(Get-ChildItem -LiteralPath (Join-Path $root 'src') -File -Filter '*.cs' | Sort-Object Name | ForEach-Object {$_.FullName})
if(!$sources.Count){throw 'No C# source files found in src.'}
New-Item -ItemType Directory -Path $output -Force | Out-Null
# A response file avoids Windows' command-line limit in long checkout paths.
# It is generated beside the build, never tracked with the source.
$response=Join-Path $output 'compile.rsp'
$arguments=@('/nologo','/target:winexe','/platform:x64','/optimize+','/debug:pdbonly','/main:FleetLab.Program','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Numerics.dll',('/out:"'+$executable+'"'))
$arguments+=@($sources | ForEach-Object {'"'+$_+'"'})
[IO.File]::WriteAllLines($response,$arguments,(New-Object Text.UTF8Encoding($false)))
& $compiler ('@'+$response)
if($LASTEXITCODE -ne 0){throw 'Build failed.'}
"Built $executable"
