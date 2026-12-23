# Handoff

Updated 23 December 2026. Read [AGENTS.md](../AGENTS.md) for the rules and
[PLAN.md](PLAN.md) for the roadmap.

## State

- **Ultimate Battleship** from the disc works: menus, a practice mission, orders,
  missiles with their films, sound, and a clean close.
- **Classic Battleship** plays a battle with sound (2 runs, 70 s and 92 s). It
  crashed because it keeps using memory it has freed. Our first guard stopped the
  crash in battle; one of the two runs still crashed while closing. The finished
  guard covers that too, but has only been tested without the game.
- Our [`wing32.dll`](WING32.md) works in Classic. There is no setup tool,
  launcher or controller support yet. The disc's launcher starts Ultimate at once;
  why it skips its own menu is not known.
- `main` carries this work since 23 December 2026.

Details and evidence: [ORIGINAL-GAME-COMPATIBILITY.md](ORIGINAL-GAME-COMPATIBILITY.md).

## Next step

1. Confirm the finished guard: play Classic for about 90 s and close it, at least
   three times, with `-CatchCrash`. One clean run proves little here.
2. Begin phase 2, the setup tool.
3. Play a Classic battle to its end.

Real-game runs take over the screen. Ask the user before each batch.

Pushing needs the user's approval each time. Older rules that say to push
automatically no longer apply.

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
| `work/reverse-engineering/` | [The research archive](reverse-engineering/README.md#local-archive): one compressed file, 13.0 GB, only on this PC |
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
- **A crash inside a Windows library can still be the game's fault.** Four crashes
  in four places had one cause. Log the game's allocations and frees before
  suspecting the library: `work/compat-lab/tools/heaplog/` holds the logger, and
  `work/compat-lab/tools/dbg.py` runs Windows' own debugger on a dump.
- **Classic changes the primary screen to 640x480 and a crash leaves it so.** With two
  screens, check every screen, not just the first one Windows lists. The test script
  puts each screen back; seen working after two crashes.
- A Windows error box from a failed start stays open and can take later clicks.
  Close it before the next run.
- Only the RIP has full address notes. None of them fit the disc's programs.
