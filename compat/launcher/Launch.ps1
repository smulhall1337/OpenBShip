function New-GameStartInfo {
    param([ValidateSet('Ultimate', 'Classic')][string]$Game, [string]$GameDir)

    $info = [Diagnostics.ProcessStartInfo]::new()
    $info.UseShellExecute = $false
    $info.WorkingDirectory = $GameDir
    $null = $info.Environment.Remove('__COMPAT_LAYER')
    if ($Game -eq 'Classic') {
        $info.FileName = Join-Path $GameDir 'BShip.Exe'
        $info.ArgumentList.Add('launch')
        $info.Environment['__COMPAT_LAYER'] = '256COLOR 640X480'
    } else {
        $info.FileName = Join-Path $GameDir 'Bs.exe'
    }
    return $info
}

function Wait-OriginalSession {
    param([Diagnostics.Process]$GameProcess, [string]$GameDir)

    $started = $GameProcess.StartTime
    $GameProcess.WaitForExit()
    $exitCode = $GameProcess.ExitCode
    $originals = 'Bs.exe', 'BShip.Exe', 'Launcher\BShipL.exe' | ForEach-Object { Join-Path $GameDir $_ }
    # Classic can hand off to the disc's launcher. Keep the settings and
    # display snapshot until any of this copy's successor programs exit too.
    do {
        $waiting = $false
        foreach ($candidate in [Diagnostics.Process]::GetProcesses()) {
            try {
                if ($candidate.ProcessName -notin 'Bs', 'BShip', 'BShipL' -or $candidate.Id -eq $GameProcess.Id) { continue }
                if ($candidate.StartTime -lt $started -or $candidate.MainModule.FileName -notin $originals) { continue }
                $waiting = $true
                $candidate.WaitForExit()
            } catch [InvalidOperationException], [ComponentModel.Win32Exception] {
                # A candidate may finish while Windows is enumerating processes.
            } finally { $candidate.Dispose() }
        }
    } while ($waiting)
    return $exitCode
}

function Invoke-OriginalSession {
    param(
        [Diagnostics.ProcessStartInfo]$GameInfo,
        [Diagnostics.ProcessStartInfo]$SettingsInfo,
        [scriptblock]$CaptureDisplays
    )

    $mutex = [Threading.Mutex]::new($false, 'Local\OpenBShipOriginalSession')
    $locked = $false
    $settings = $null
    $game = $null
    $displays = $null
    $cleanup = [Collections.Generic.List[string]]::new()
    try {
        try { $locked = $mutex.WaitOne(0) } catch [Threading.AbandonedMutexException] { $locked = $true }
        if (-not $locked) { throw 'Another OpenBShip session is already running on this desktop.' }
        if ($CaptureDisplays) { $displays = & $CaptureDisplays }

        $settings = [Diagnostics.Process]::Start($SettingsInfo)
        $errors = $settings.StandardError.ReadToEndAsync()
        $line = $settings.StandardOutput.ReadLineAsync()
        if (-not $line.Wait([TimeSpan]::FromSeconds(10))) { throw 'The settings helper did not report ready.' }
        if ($line.Result -ne 'READY') {
            $detail = if ($errors.IsCompletedSuccessfully) { $errors.Result.Trim() } else { '' }
            throw "The settings helper could not apply the per-user settings. $detail"
        }
        $game = [Diagnostics.Process]::Start($GameInfo)
        $gameExit = Wait-OriginalSession $game $GameInfo.WorkingDirectory
    } finally {
        try {
            if ($game) {
                # An interrupted wait must not restore the desktop while the game still owns it.
                $game.WaitForExit()
                $game.Dispose()
            }
            if ($displays) {
                $report = $displays.Restore()
                foreach ($entry in $report.Lines) { Write-Host $entry }
                if (-not $report.Success) { $cleanup.Add('One or more display modes could not be restored.') }
            }
        } finally {
            try {
                if ($settings) {
                    $settings.StandardInput.Close()
                    if (-not $settings.WaitForExit(10000)) {
                        $cleanup.Add('The settings helper has not confirmed restoration of the per-user values.')
                    } elseif ($settings.ExitCode -ne 0) {
                        $detail = $errors.GetAwaiter().GetResult().Trim()
                        $cleanup.Add("Settings helper exited with code $($settings.ExitCode). $detail")
                    }
                    $settings.Dispose()
                }
            } finally {
                if ($locked) { $mutex.ReleaseMutex() }
                $mutex.Dispose()
                foreach ($issue in $cleanup) { Write-Warning $issue }
            }
        }
    }
    if ($cleanup.Count) { throw 'OpenBShip session cleanup was incomplete.' }
    return $gameExit
}

function New-SettingsStartInfo {
    param([string]$Helper, [string]$GameDir, [string]$DiscRoot)

    $info = [Diagnostics.ProcessStartInfo]::new($Helper)
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardInput = $true
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $null = $info.Environment.Remove('__COMPAT_LAYER')
    $info.ArgumentList.Add($GameDir)
    $info.ArgumentList.Add($DiscRoot)
    return $info
}
