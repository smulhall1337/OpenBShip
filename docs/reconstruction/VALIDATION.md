# Validation

> **Reference only.** This page describes the paused C# reconstruction. Its plans and
> next steps no longer set the course: see the [current plan](../PLAN.md).

Release verification counts, focused checks and the preview exports of the maintained build. The quick check for testers is in the README (**Testing a build**). Moved here unchanged from the README.

For v0.216, verification includes **1,019 model groups** (two new portable PCX decoder groups, and the PCX bounds check updated to the recovered contract) on a side-by-side candidate built from the committed source. All 42 fleet-selection previews match v0.215 byte-for-byte. In all 53 form previews (menus, setup, battle, movies, results), the only changed pixels are the version digit in the window title; every game-area pixel matches, so shipped PCX assets decode identically. The fresh public checkout, form suites and owned captures were not rerun for this decoder-only change.

For v0.215, verification includes **1,017 model groups** (two new portable cached-direction groups), targeted runs of **113 cycle-form and six startup-form groups**, and a fresh public checkout built with the documented Setup that passes **892 model groups** with **125 explicit skips** for optional private evidence. All 42 fleet-selection previews match the reviewed v0.214 previews byte-for-byte; this version adds no visible interface change. Counts describe grouped checks and overlapping controlled numeric corpora, rather than distinct battles.

Run checks from PowerShell after Setup. Use `Start-Process -Wait` because these are GUI-subsystem executables:

```powershell
$exe = Join-Path $PWD 'build\current\BattleshipLab.exe'
$report = Join-Path $PWD 'build\validation.txt'
Start-Process -FilePath $exe -ArgumentList @('--self-check', ('"{0}"' -f $report)) -Wait
Get-Content $report
```

Use `--queued-presentation-check` for five focused queued model groups and `--queued-presentation-ui-check` for its three form groups. Use `--source-input-check` for the ten focused input model groups and `--source-input-ui-check` for its five form groups. Use `--command-controls-check` for the 12 focused command model groups. Use `--scenario-cycle-ui-check` and `--scenario-startup-ui-check` for the targeted form runs, or `--ui-check` for the broader legacy form suite (including its optional private palette comparison), with different report paths. Those checks simulate events and use offscreen windows; they do not confirm physical input, audible playback or desktop focus behavior.

Recent private comparisons include 432 request-phase histories with 57,528 complete ten-pool observations, 126 broader airfield histories with 48,960 observations, and shorter manual/AA return fixtures. UI checks cover manual and generated requests, pause, reset, counter wrap, return, docking, resource expiry, pending settings and clean owner shutdown. Numeric sweeps and recorded observations are not counts of distinct gameplay scenarios.

A software comparison PNG can be exported with `--render-software-preview` and an output path. Other named comparison exports are listed in `src/Program.cs`. Use `--render-service-waypoints` with a fresh directory for eleven copied-study form captures, including default/minimum sizes, scrolling and the signed-coordinate preset.

Use `--render-navigation-movement` with a fresh directory for ten copied-study previews, including actual position changes, completion, blocked input and minimum-size scrolling.

Use `--render-map-yard-study` with a new output directory to export seven copied-yard form previews at default and minimum sizes. This uses the normal game executable, preserves existing output, and saves no settings. The previews establish layout and copied transitions, not physical display/input acceptance.

`--render-yard-approach-study` similarly exports the nearby approach, contact and received yard copy at default and minimum sizes.

`--render-yard-phase-study` exports the entered-yard phase, pause, return and scrolling controls through the same application.

`--render-fleet-service-study` exports the selective service task, queue completion and two-bay cases.

`--render-initialized-service-study` exports initialized dispatcher admission, return, lone-task-12 behavior, bay markers and scrolling layouts.

`--render-service-phase-study` exports phase-gated admission, separate return and queue-completion points, pause and wrap at default and minimum sizes.

`--render-fleet-candidates` exports original/supplied eligibility, the missing-equipment task effect and base alignment, including minimum-size controls and details.

`--render-member-preparation` exports equipment choice, deadline checks, the guarded firing boundary and supplied comparison-word cases at default and minimum sizes.

`--render-member-requests` exports prepared and queued request rows, alternate selectors and F3 behavior, including minimum-size controls and lists.

`--render-member-launch` exports copied request consumption and numeric allocation for empty, nearly full and full projectile pools, including minimum-size controls and details. It does not animate flight or impacts.

`--render-member-flight` exports F2/F3 launch positions, 32 supplied updates, the last pre-impact clock and minimum-size details. Impact remains guarded.

`--render-member-misses` exports the copied F2 water impacts, schematic effects, completion and diagnostic deadline timing, including minimum-size controls and details.

`--render-owner-visibility` exports copied-map visibility, local no-selection behavior, supplied sensor/range fixtures and minimum-size controls/details.

`--render-visible-candidates` exports the joined child entry, natural owner results, retained-history candidates and minimum-size controls/details.

`--render-visible-preparation` exports the candidate continuation entry, original-equipment preparation, before/at-deadline states and minimum-size controls/details. Firing remains guarded.

`--render-visible-requests` exports the joined request entry, original F2/F3 request cells, global-field/full-queue diagnostics and minimum-size controls/details. No shot is executed.

`--render-produced-launch` exports the natural-distance consumer entry, held timers, F2 range denial, F3 allocation/capacity cases and minimum-size controls/details.

`--render-produced-flight` exports the weapon-22 continuation entry, launch positions, 32 updates, pre-impact boundary, reset and minimum-size controls/details.
