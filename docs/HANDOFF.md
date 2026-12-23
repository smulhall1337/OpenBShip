# Handoff

Updated 23 December 2026. Read [AGENTS.md](../AGENTS.md) for the rules and
[PLAN.md](PLAN.md) for the roadmap.

## State

- **Ultimate Battleship** from the disc works through the menus and into a
  practice mission, and closes cleanly. Orders, firing and sound are unconfirmed.
- **Classic Battleship** reaches a battle with sound, then crashes about five
  seconds after the first shot. The cause is unknown.
- Our [`wing32.dll`](WING32.md) works in Classic. There is no setup tool,
  launcher or controller support yet. The disc's own launcher is untried.
- Branch `compat/original-on-modern-windows`, not pushed.

Details and evidence: [ORIGINAL-GAME-COMPATIBILITY.md](ORIGINAL-GAME-COMPATIBILITY.md).

## Next step

1. **Catch Classic's crash with a dump.** Windows kept none for the last run, so
   the test script can now save one itself (`-CatchCrash`). Repeat run 8 with it:
   menu, Solo, tick, one shot. Read the calling routine from the dump. If the film code is to
   blame, one more run with films switched off in Classic's setup screen shows it.
2. Finish the baseline: fire a shot in Ultimate and listen for sound; start the
   disc's launcher once with `wing32.dll` and the `256COLOR 640X480` setting.
3. Begin phase 2, the setup tool.

Steps 1 and 2 take over the screen. Ask the user before each batch of runs.

Waiting for the user: more real-game runs, whether to shrink the
[archive](reverse-engineering/README.md#local-archive), and pushing or merging this
branch. Until it is merged, `main` still carries the old rules, which say to push
automatically. They no longer apply.

## Commands

From the repository's root, in PowerShell 7:

```powershell
pwsh -File scripts/Build-Compat.ps1 -GetCompiler   # once: downloads the pinned compiler
pwsh -File scripts/Build-Compat.ps1                # build and test the add-ons
pwsh -File scripts/Test-Docs.ps1                   # check the documents' links

# Real-game tests. These take over the screen.
pwsh -File scripts/Test-OriginalLaunch.ps1 -GameDir work/compat-lab/game-disc -Exe Bs.exe `
  -OutDir work/compat-lab/tests/<new name> -Seconds 50 -Activate -Clicks '3:600x20,5:320x240,9:75x445,15:75x445'
pwsh -File scripts/Test-OriginalLaunch.ps1 -GameDir work/compat-lab/game-disc -Exe BShip.Exe -GameArgs launch `
  -OutDir work/compat-lab/tests/<new name> -Seconds 60 -CaptureEvery 2 -Activate `
  -CompatLayer '256COLOR 640X480' -CatchCrash -Clicks '10:320x254,16:453x448,24:434x162'
```

The first runs Ultimate into "Clash At Sea". The second runs Classic to its first
shot. `-CommandFile <file>` accepts more clicks and keys while the game runs, so
an agent can look at a picture and answer it.

### Before and after a real-game batch

1. Mount the owner's disc image with `Mount-DiskImage` and note its drive.
2. Write the per-user settings with `work/compat-lab/tools/setv.exe <name> <value>`
   (it must be a 32-bit program without a manifest):
   `GRAPATH` = `<drive>:\GRAPHICS`, `PALFILE` = `C:.\Bship.pal`.
3. Afterwards dismount the image, remove
   `HKCU\Software\Classes\VirtualStore\MACHINE\SOFTWARE\WOW6432Node\Hasbro_Interactive`,
   and compare the original copy with `work/compat-lab/original-before.sha256`.

Both were undone after the last batch. The other settings are in the
machine-wide key, which was made by hand in November and has not been changed.

## Local folders

All are ignored by Git.

| Folder | Contents |
| --- | --- |
| `work/compat-lab/game-disc/` | Playable copy made from the disc: both games, the launcher, cnc-ddraw, our `wing32.dll` |
| `work/compat-lab/game-rip/` | Copy of the RIP. Not used |
| `work/compat-lab/disc-files/` | The 1,121 files unpacked from the disc's cabinet, unchanged |
| `work/compat-lab/tests/` | One folder per run: results, pictures |
| `work/compat-lab/tools/`, `*.py`, `summary.ps1`, `bship.asm` | Settings writer, cabinet reader, dump reader, run summary, Classic's disassembly |
| `work/compat-lab/downloads/` | The pinned cnc-ddraw download |
| `work/tools/` | The pinned compiler |
| `work/reverse-engineering/` | [The research archive](reverse-engineering/README.md#local-archive): about 126 GB, only on this PC |
| `build/current/` | The last C# program and its settings |
| `build/research446`, `work/defender-463`, `outputs/Battleship-Startup-464.zip` | Quarantined. Do not open, rename or move |

## Lessons

- **The hand-made registry key from November is incomplete.** It has no
  `PALFILE`, which crashed Classic. Compare with what the installer writes before
  looking for a deeper fault.
- **A per-user registry key made by hand is ignored.** Only values written through
  Windows' own redirection count.
- In Ultimate, cnc-ddraw uses the first click to capture the mouse. Send one spare
  click first.
- `256COLOR` can be checked without a game: a program started with it sees an
  8-bit palette display. `WIN98` asks for administrator rights.
- **Classic changes the primary screen to 640x480 and a crash leaves it so.** With two
  screens, check every screen, not just the first one Windows lists. The test script
  now puts each screen back, but that has only been dry-run: confirm it in the
  `displays` part of the next Classic result.
- A Windows error box from a failed start stays open and can take later clicks.
  Close it before the next run.
- Only the RIP has full address notes. None of them fit the disc's programs.
