# Handoff

Updated 24 December 2026. Read [AGENTS.md](../AGENTS.md) for the rules and
[PLAN.md](PLAN.md) for the roadmap. To pass the work to another LLM, paste
[HANDOFF-PROMPT.md](HANDOFF-PROMPT.md).

## State

- **Ultimate Battleship** from the disc works: menus, a practice mission, orders,
  missiles with their films, sound, and a clean close.
- **Classic Battleship** plays battles with sound, returns to its menu, starts
  another battle and closes cleanly (4 of 4 runs of 90 to 100 s). It used to
  crash because it keeps using memory it has freed; our `wing32.dll` guards that.
- **The disc's launcher** started Ultimate at once in its only run. Why it skips its
  own menu is not known.
- **Built:** [`wing32.dll`](WING32.md) (107 checks), a crash catcher for tests
  (17 checks), setup (10 checks with the disc), and the launcher (20 checks in the
  desktop account).
  The setup output matched all 1,120 unchanged files from the earlier extraction
  and includes the verified cnc-ddraw library and our two `wing32.dll` copies.
  The launcher verifies the prepared programs and mounted media, uses temporary
  per-user settings and restores Classic's display modes. The registry helper was
  checked in the desktop account, and process exit and display restoration
  were tested with stand-ins. Controller support is still to do.
- **Real launcher batch:** Ultimate reached a practice mission. Classic reached
  the battle board after a CD movie warning. Both sessions returned success and
  both displays matched their initial modes. Classic's registry comparison
  matched. Ultimate's full per-user comparison differed even though the
  temporary disc path and palette value were gone. The repeat Ultimate run
  reached the same mission and its saved registry and display snapshots matched
  byte for byte after 60.1 s.
- **Media settings:** The cabinet omits the loose disc folders for movies,
  effects and picture-in-picture assets. The helper now points all five media
  paths to the verified disc. Classic went directly to the battle board at 17 s
  without the movie warning and showed an aircraft attack animation. It closed
  at 60.6 s. Its before and after snapshots matched byte for byte for the
  registry and both displays.
- **Phase 3 verified:** One full Classic battle ended with “Computer has won!”
  at 375.2 s after launch. Classic returned to the main menu. Quit reported a
  failure to start the disc launcher. After acknowledging it, the game and
  OpenBShip exited with code 0 at the end of the 446.3 s session. OpenBShip
  restored the primary mode and the second display's position. Both display
  and registry snapshots matched. There have been 25 real-game runs, five
  through OpenBShip's launcher.
- Phase 2 implementation is on `compat/original-on-modern-windows`. Fast-forward
  `main` after approval to push.

Details and evidence: [ORIGINAL-GAME-COMPATIBILITY.md](ORIGINAL-GAME-COMPATIBILITY.md).

## Next step

1. Play a longer Ultimate mission through OpenBShip's launcher. Ask before
   the run. Capture mission progress, check the return to its menu, and compare
   the settings and display modes afterward.
2. Phase 4 is the controller work. The Classic Quit handoff is also open.

`work/compat-lab/tools/classic-run.ps1 -Name <new name> -Seed <number>` plays 90 s
of Classic with shots at random cells and prints one line. It contains the full path
of this PC's work checkout.

Real-game runs take over the screen. Ask the user before each batch.

Pushing needs the user's approval each time. Older rules that say to push
automatically no longer apply.

## Commands

From the root of the main checkout, in PowerShell 7. `work/` exists only there; from
another worktree, give `-Tools` and `-GameDir` the main checkout's folders. Build the
add-ons first: `-CatchCrash` uses the crash catcher in `build/compat/`.

```powershell
pwsh -File scripts/Build-Compat.ps1 -GetCompiler   # once: downloads the pinned compiler
pwsh -File scripts/Build-Compat.ps1                # build and test the add-ons
pwsh -File scripts/Test-Docs.ps1                   # check the documents' links

# Disc check and preparation. These do not start the games.
# $disc is the disc root, mounted image root, or a complete disc folder.
pwsh -File scripts/Setup-Original.ps1 -DiscRoot $disc
pwsh -File scripts/Setup-Original.ps1 -DiscRoot $disc -Destination work/compat-lab/game-prepared `
  -WrapperZip work/compat-lab/downloads/cnc-ddraw-7.1.0.0.zip -Wing32 build/compat/wing32/wing32.dll
pwsh -File scripts/Test-OriginalSetup.ps1 -ScratchRoot work/compat-lab -DiscRoot $disc
pwsh -File scripts/Test-OriginalLauncher.ps1 -ScratchRoot work/compat-lab -Desktop

# OpenBShip launcher. These starts need approval.
# $drive is the mounted disc's drive root, such as 'X:\'.
pwsh -File scripts/Start-Original.ps1 -GameDir work/compat-lab/game-prepared -DiscRoot $drive
pwsh -File scripts/Start-Original.ps1 -GameDir work/compat-lab/game-prepared -DiscRoot $drive -Game Classic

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

Setup needs PowerShell 7.4 or newer. Choose a new destination under an existing
folder. Setup publishes it after extraction and verification. If a write fails
after staging begins, setup reports the staging folder. The tests retain their
fixtures in the scratch folder. Omit `-DiscRoot` from `Test-OriginalSetup.ps1` to
run the seven checks that need no original media.

The launcher tests without `-Desktop` cover selection, the helper binary, and
simulated display restoration. `-Desktop` adds the registry and process tests in
a standard desktop account with Windows virtualization enabled. The sandbox
account denied the registry write on this PC. The production helper was also
tested against the Battleship registry key. The per-user and machine-wide values
matched their snapshots after releasing the settings. A separate read of the
active display modes succeeded without changing them.

### Before and after a real-game batch

1. Mount the owner's disc image with `Mount-DiskImage` and note its drive.
2. Check the original hashes against `work/compat-lab/original-before.sha256`.
3. For the OpenBShip launcher, run in a standard desktop account. It writes and
   restores the per-user values itself. For the older instrumentation script,
   the scratch `setv.exe` writes individual per-user values. Record and restore
   the earlier values when using that route.
4. Dismount the image after the batch and check the original hashes again.

## Local folders

All are ignored by Git.

| Folder | Contents |
| --- | --- |
| `work/compat-lab/game-disc/` | Playable copy made from the disc: both games, the launcher, cnc-ddraw, our `wing32.dll` |
| `work/compat-lab/game-rip/` | Copy of the RIP. Not used |
| `work/compat-lab/disc-files/` | The 1,121 files unpacked from the disc's cabinet, unchanged |
| `work/compat-lab/setup-verified-*/` | Copy prepared by `Setup-Original.ps1` and checked against the earlier extraction |
| `work/compat-lab/tests/` | One folder per run: results, pictures |
| `work/compat-lab/tests/phase2-launcher-*/` | Observations and screenshots from the first launcher batch, including every display mode before, during and after |
| `work/compat-lab/tests/phase2-ultimate-registry-*/` | The Ultimate repeat, with separate machine-wide, per-user and display snapshots from before and after play |
| `work/compat-lab/tests/phase2-classic-media-*/` | The Classic repeat with corrected media paths, pictures of the transition to battle, and exact before and after snapshots |
| `work/compat-lab/tests/phase3-classic-*/` | The full Classic battle, result and menu pictures, the Quit warning, and exact registry and display snapshots |
| `work/compat-lab/tools/phase3/` | Local observer and runner used for the full Classic battle. The runner mounts the original image and takes over the desktop, so ask before running it |
| `work/compat-lab/tools/` | Settings writer (`setv`), crash dump debugger (`dbg.py`), allocation logger (`heaplog/`), Classic test run (`classic-run.ps1`) |
| `work/compat-lab/*.py`, `summary.ps1` | Cabinet reader (`extract_disc.py`), dump reader, run summary |
| `work/compat-lab/bship.asm`, `bshipl.asm` | Disassembly of Classic and the launcher |
| `work/compat-lab/downloads/` | The pinned cnc-ddraw download, and Microsoft's public debugging symbols |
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
  puts each screen back; seen working after three crashes.
- A Windows error box from a failed start stays open and can take later clicks.
  Close it before the next run.
- Only the RIP has full address notes. None of them fit the disc's programs.
