# OpenBShip

> **Reference only.** This page describes the paused C# reconstruction. Its plans and
> next steps no longer set the course: see the [current plan](../PLAN.md).

A partial C# reconstruction of **Battleship: The Classic Naval Warfare Game (1997)** for modern Windows x64. Current source: **v0.216**.

You can play a complete Classic battle against the computer, with the recovered menus, setup screens, art, movies and sound. Other parts of the original game (Practice and campaign battles, missions, the tutorial and network play) are not playable yet; some of their systems can be inspected as separate studies from the **Recovered maps** menu.

Original assets and executables are **not included**. You need your own copy of the game.

## Build and launch

Requires Windows x64, Git, and the .NET Framework 4.x compiler at `%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe`. No additional game engine or package manager is needed.

Supply an extracted English game folder containing `Bs.exe`, `GRAPHICS`, `LWEBS`, `HWEBS` and `SFX`:

```powershell
git clone https://github.com/smulhall1337/OpenBShip.git
cd OpenBShip
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\reconstruction\Setup.ps1 -OriginalRoot "C:\Games\Battleship"
.\scripts\reconstruction\Launch.cmd
```

Replace `C:\Games\Battleship` with your extracted game folder. Setup copies and verifies 1,614 assets, including the 121 supplied SCN maps and WORLDDOM.FLT, extracts 50 runtime resources, and builds `build\current\BattleshipLab.exe`. It preserves the supplied files. The rebuild does not require an ISO mount, original installer, registry changes or administrator setup.

The supported RIP executable is **397,824 bytes**, SHA-256:

```text
B9A8AEFD1E5CED839670DF69B47C596175F38A3C99E33E584FFDD32D2006A569
```

The disc installer contains a different, unsupported 401,408-byte `Bs.exe` and a separate `BShip.Exe`. Setup checks the hash and stops with an error if `Bs.exe` is not the supported file.

After setup, double-click `scripts\reconstruction\Launch.cmd`. To rebuild edited source:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\reconstruction\Build.ps1
```

### Updating an existing checkout

After updating from v0.205 or earlier, rerun Setup to copy ICONS01.SPH for the new roster study. After updating from v0.201 or earlier, rerun Setup to copy BIGICONS.SPH, NEWRAD.SPH and MENUBOX.SPH and extract the three additional command UI tables. Close that build before rebuilding it; Build does not terminate games. After updating from v0.180 or earlier, rerun Setup to extract the additional scenario policy table. After updating from v0.144 or earlier, rerun Setup to copy the newly used WORLDDOM.FLT asset. Updates from v0.138 or earlier also need all 50 runtime resources, including the additional reinforcement units and bank-five templates. Build only compiles source. It generates `build/current/compile.rsp` so long checkout paths do not overflow the Windows compiler command line.

### Your data and errors

Settings and saved battles live in **`build\current\UserData`**. Preserve that folder when cleaning or moving the workspace. Only `build/current` is required to play. Temporary builds, private research and older comparison packages are optional. Startup errors are displayed and recorded in `build\current\UserData\last-error.txt`; Launch keeps its console open when setup or required files are missing.

## Playing

Use **Auto-place -> Start battle**, or **Original menu -> Solo -> Classic -> Start Game -> Fleet Configuration -> Start Game**.

| Control | Action |
| --- | --- |
| Mouse, or arrows + Enter | Choose a target |
| Friendly ship or roster entry | Select the firing ship |
| P / Escape | Pause or resume battle |
| Space / Skip stage | Advance the movie stage |
| F2 | Start a new battle |
| Options -> Restart this battle… | Restore this battle's starting deployment |

Restart restores the starting fleets, rule preset, opponent setting and random streams, including manual placements and shuffles. Display and audio preferences retain their current values. The restart snapshot lasts while that battle is open.

**Options -> Debug -> Skip turn cinematics (debug)** resolves shots without loading turn videos while preserving damage, turn order and random choices. The setting persists and defaults off. Intro/result sequences and the clip library remain available. Normal turn movies appear behind the boards; board surfaces use the accepted 30% transparency during playback while grid lines, ships, markers and controls stay opaque.

## What works and what does not

| Area | State |
| --- | --- |
| Classic battle | Playable and repeatable from **Auto-place** or the original menu, with recovered menu/setup presentation, original media and recorded opponent/placement rules. Complete fidelity to every original rule and mode is not established. |
| Menus, setup and display | They use the original assets and recovered rendering. Navigation, window scaling, accessibility and input handling are deliberate modern choices. |
| Recovered studies | Under **Recovered maps**: separate, mostly view-only comparisons of Practice systems (deployment, movement, aircraft, combat, service tasks). They do not run a Practice battle. See [docs/STUDIES.md](../reverse-engineering/STUDIES.md). |
| Not yet available | Practice and campaign battles with the full AI, missions and tutorial, network play, original world rendering and timing. |

More detail: [docs/PROGRESS.md](PROGRESS.md).

## Testing a build

Run the self-check from PowerShell after Setup. Use `Start-Process -Wait` because the game is a GUI-subsystem executable:

```powershell
$exe = Join-Path $PWD 'build\current\BattleshipLab.exe'
$report = Join-Path $PWD 'build\validation.txt'
Start-Process -FilePath $exe -ArgumentList @('--self-check', ('"{0}"' -f $report)) -Wait
Get-Content $report
```

The automated checks simulate events in offscreen windows. They cannot confirm what only a person can: the display at your DPI and window sizes, audible sound and music, and natural mouse and keyboard input. Those are the most useful things to test by hand. Focused checks, previews and per-version counts are listed in [docs/VALIDATION.md](VALIDATION.md).

## Reporting a problem

Include:

- the version shown in the window title;
- what you did, what you expected and what happened (a screenshot helps);
- `build\current\UserData\last-error.txt`, if it exists, and the `--self-check` report;
- whether your `Bs.exe` is the supported 397,824-byte file with the SHA-256 above.

Do not attach original game files.

## Repository layout

- `src/`: canonical maintained C# source.
- `docs/`: studies, validation and progress, plus contributor documentation (onboarding, methodology and the current handoff).
- `scripts/`: asset manifests and preparation/extraction scripts.
- `scripts/reconstruction/` (`Setup.ps1`, `Build.ps1`, `Launch.cmd`): reproducible setup, build and launch.
- `build/`: ignored generated runtime and local settings.
- `work/` and `outputs/`: ignored. The analysis files, evidence and reports they held are now in the [local archive](../reverse-engineering/README.md#local-archive).

Original media, binaries, user settings, historical builds and research artifacts are excluded from Git.

## Documentation

- [docs/STUDIES.md](../reverse-engineering/STUDIES.md): every recovered study, its controls, evidence and limits.
- [docs/VALIDATION.md](VALIDATION.md): verification counts, focused checks and preview exports.
- [docs/PROGRESS.md](PROGRESS.md): what is reconstructed, by system, with coverage measures.
- For contributors: [AGENTS.md](OLD-RULES.md), [docs/LLM-ONBOARDING.md](LLM-ONBOARDING.md), [docs/METHODOLOGY.md](../reverse-engineering/METHODOLOGY.md) and [docs/HANDOFF.md](HANDOFF.md).
- The old [handoff prompt](HANDOFF-PROMPT.md) for this program. For the current work use the [new one](../HANDOFF-PROMPT.md).

On 23 December 2026 the setup, build and launch scripts moved to
`scripts/reconstruction/`. A fresh setup from there passed the same self-check as
before the move, line for line: 894 passed, 0 failed, 125 skipped for want of
private research data. It takes about 15 minutes.

## Code nothing uses

A name search on 23 December 2026 found these in `src/` with no other mention.
They are listed, not removed, because the paused source stays as it was tested.
`InspectAssets` may be a separate entry point.

| Name | File |
| --- | --- |
| `InspectAssets` | `src/InspectAssets.cs` |
| `CopyLastCreatedSlots` | `src/PracticeAircraftOrderStudyState.cs` |
| `CopySecondaryObjects` | `src/PracticeAircraftWorldStudyState.cs` |
| `CanFireAtKind2` | `src/PracticeFiringEligibility.cs` |
| `EaseOnce` | `src/PracticeMode6Camera.cs` |
| `CopyPlanes` | `src/PracticeScaleCommandState.cs` |
| `CopyLastLaunchSlots` | `src/PracticeTimedStudyState.cs` |
| `RegisterMetadata` | `src/PracticeUiFont.cs` |
| `FleetLabel` | `src/Presentation.cs` |
