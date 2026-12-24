#requires -Version 7.4
<#
.SYNOPSIS
Tests game selection, display restoration and the per-user settings helper.
.DESCRIPTION
With -Desktop, uses a disposable registry key and small stand-in processes.
Run that mode in a regular desktop session with registry virtualization enabled.
No original game is started and no display mode is requested by the tests.
#>
param([Parameter(Mandatory)] [string]$ScratchRoot, [switch]$Desktop)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
. (Join-Path $root 'compat/launcher/Launch.ps1')
$launcherDir = Join-Path $root 'compat/launcher'
Add-Type -Path @((Join-Path $launcherDir 'DisplayModes.cs'), (Join-Path $launcherDir 'DisplayModesTest.cs'))
$checks = [OpenBShip.DisplayModesTest]::Run()

function Assert([bool]$Condition, [string]$Message) {
    if (-not $Condition) { throw $Message }
    $script:checks++
}

$scratch = Join-Path (Resolve-Path -LiteralPath $ScratchRoot).Path ('launch test ' + [guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path (Join-Path $scratch 'Launcher')
$ultimate = New-GameStartInfo Ultimate $scratch
$classic = New-GameStartInfo Classic $scratch
Assert ($ultimate.FileName -eq (Join-Path $scratch 'Bs.exe') -and $ultimate.WorkingDirectory -eq $scratch -and
    $ultimate.ArgumentList.Count -eq 0 -and -not $ultimate.Environment.ContainsKey('__COMPAT_LAYER')) 'Incorrect Ultimate selection.'
Assert ($classic.FileName -eq (Join-Path $scratch 'BShip.Exe') -and $classic.WorkingDirectory -eq $scratch -and
    $classic.ArgumentList.Count -eq 1 -and $classic.ArgumentList[0] -eq 'launch' -and
    $classic.Environment['__COMPAT_LAYER'] -eq '256COLOR 640X480') 'Incorrect Classic selection.'

$productionHelper = Join-Path $root 'build/compat/launcher/openbship-settings.exe'
$pe = [IO.File]::ReadAllBytes($productionHelper)
$header = [BitConverter]::ToInt32($pe, 60)
Assert ([BitConverter]::ToUInt16($pe, $header + 4) -eq 0x14c -and
    [BitConverter]::ToUInt16($pe, $header + 24) -eq 0x10b) 'The settings helper must be a Win32 executable.'
Assert ([BitConverter]::ToUInt32($pe, $header + 24 + 96 + 16) -eq 0) 'The helper must have no embedded resources or application manifest.'

if ($Desktop) {
    $helper = Join-Path $root 'build/compat/obj/openbship-settings-test.exe'
    $probe = Join-Path $root 'build/compat/obj/openbship-launch-probe.exe'
    Copy-Item -LiteralPath $probe -Destination $ultimate.FileName
    Copy-Item -LiteralPath $probe -Destination (Join-Path $scratch 'Launcher/BShipL.exe')

    $fixture = [guid]::NewGuid().ToString('N')
    $key = "OpenBShipSettingsTest-$fixture"
    $virtualKey = "Registry::HKEY_CURRENT_USER\Software\Classes\VirtualStore\MACHINE\SOFTWARE\WOW6432Node\$key"
    $leaseInfo = New-SettingsStartInfo $helper 'C:\Example' 'Q:\'
    $leaseInfo.Environment['OPENBSHIP_SETTINGS_FIXTURE'] = $fixture
    $nestedInfo = New-SettingsStartInfo $helper 'E:\Another Example' 'J:\'
    $nestedInfo.Environment['OPENBSHIP_SETTINGS_FIXTURE'] = $fixture

    function Start-Lease([Diagnostics.ProcessStartInfo]$Info) {
        $process = [Diagnostics.Process]::Start($Info)
        $ready = $process.StandardOutput.ReadLineAsync()
        if (-not $ready.Wait(10000) -or $ready.Result -ne 'READY') {
            $process.StandardInput.Close()
            if ($process.WaitForExit(10000)) { throw $process.StandardError.ReadToEnd() }
            throw 'The registry test helper did not exit.'
        }
        return $process
    }

    function Close-Lease([Diagnostics.Process]$Process) {
        try {
            $Process.StandardInput.Close()
            if (-not $Process.WaitForExit(10000)) { throw 'The registry test helper did not finish restoration.' }
            if ($Process.ExitCode -ne 0) { throw $Process.StandardError.ReadToEnd() }
        } finally { $Process.Dispose() }
    }

    $lease = Start-Lease $leaseInfo
    try {
        $values = Get-ItemProperty -LiteralPath $virtualKey
        Assert ($values.BSDIR -eq '.' -and $values.GRAPATH -eq 'Q:\GRAPHICS' -and
            $values.HWEBPATH -eq '.\HWEBS' -and $values.LWEBPATH -eq '.\LWEBS' -and
            $values.PALFILE -eq 'C:.\Bship.pal' -and $values.PINPPATH -eq '.\PINP' -and
            $values.SFXPATH -eq '.\SFX') 'The virtual registry values did not match the requested settings.'
        $machine = [Microsoft.Win32.RegistryKey]::OpenBaseKey('LocalMachine', 'Registry32')
        try {
            $machineKey = $machine.OpenSubKey("Software\$key")
            try { Assert ($null -eq $machineKey) 'The helper created a machine-wide key.' }
            finally { if ($machineKey) { $machineKey.Dispose() } }
        } finally { $machine.Dispose() }

        $nested = Start-Lease $nestedInfo
        try {
            $values = Get-ItemProperty -LiteralPath $virtualKey
            Assert ($values.GRAPATH -eq 'J:\GRAPHICS' -and $values.PALFILE -eq 'E:.\Bship.pal') 'Incorrect settings on another drive.'
        } finally { Close-Lease $nested }
        $values = Get-ItemProperty -LiteralPath $virtualKey
        Assert ($values.GRAPATH -eq 'Q:\GRAPHICS' -and $values.PALFILE -eq 'C:.\Bship.pal') 'Previous virtual values were not restored.'
    } finally { Close-Lease $lease }
    Assert (-not (Test-Path -LiteralPath $virtualKey)) 'The test fixture key was retained.'

    $fakeDisplay = [pscustomobject]@{ Calls = 0 }
    $fakeDisplay | Add-Member -MemberType ScriptMethod -Name Restore -Value {
        $this.Calls++
        return [pscustomobject]@{ Success = $true; Lines = @() }
    }
    $capture = { $fakeDisplay }.GetNewClosure()
    $exit = Invoke-OriginalSession $ultimate $leaseInfo $capture
    Assert ($exit -eq 0 -and $fakeDisplay.Calls -eq 1 -and -not (Test-Path -LiteralPath $virtualKey)) 'Normal exit cleanup failed.'

    $ultimate.ArgumentList.Add('abnormal')
    $exit = Invoke-OriginalSession $ultimate $leaseInfo $capture
    Assert ($exit -eq -1073741819 -and $fakeDisplay.Calls -eq 2 -and -not (Test-Path -LiteralPath $virtualKey)) 'Abnormal exit cleanup failed.'

    $ultimate.ArgumentList[0] = 'handoff'
    $exit = Invoke-OriginalSession $ultimate $leaseInfo $capture
    Assert ($exit -eq 0 -and (Test-Path -LiteralPath (Join-Path $scratch 'successor-finished')) -and $fakeDisplay.Calls -eq 3 -and
        -not (Test-Path -LiteralPath $virtualKey)) 'The launcher did not wait for the successor.'

    $ultimate.FileName = Join-Path $scratch 'missing.exe'
    $failedToStart = $false
    try { $null = Invoke-OriginalSession $ultimate $leaseInfo $capture }
    catch { $failedToStart = $_.Exception.Message -like '*missing.exe*' }
    Assert ($failedToStart -and $fakeDisplay.Calls -eq 4 -and -not (Test-Path -LiteralPath $virtualKey)) 'Failed start cleanup failed.'

    $leaseInfo.ArgumentList[1] = 'Q:\not-a-drive-root'
    $ultimate.FileName = Join-Path $scratch 'would-have-started.exe'
    $failedSettings = $false
    try { $null = Invoke-OriginalSession $ultimate $leaseInfo $capture 3>$null }
    catch { $failedSettings = $_.Exception.Message -like '*settings helper could not apply*' }
    Assert ($failedSettings -and $fakeDisplay.Calls -eq 5 -and -not (Test-Path -LiteralPath $virtualKey)) 'A settings failure must prevent game start.'
}

"Original launcher: $checks checks, 0 failed."
