# Where the project stood when its goal changed

Snapshot of 23 December 2026, commit `62795a9`. From this date the project
helps owners of the game run the **original programs** on current Windows. The
C# reconstruction is paused and kept as reference.

## The game: one disc, two games

The 1997 disc holds two separate games and a launcher. The reconstruction only
ever studied Ultimate Battleship.

| Program | Game | Bytes | Built | SHA-256 | How it is started |
| --- | --- | --- | --- | --- | --- |
| `BShipL.exe` (in `Launcher\`) | Launcher | 1,275,392 | 1997-09-03 | `979B9167…CE0AE9E` | Desktop shortcut; games return to it with `relaunch` |
| `BShip.Exe` | Classic Battleship | 1,471,488 | 1997-09-09 | `4AA5E3C6…0C92088` | `BShip.exe launch` |
| `Bs.exe`, disc | Ultimate Battleship | 401,408 | 1996-08-27 | `AFB5D842…2C874B4` | `BS.exe`, no option |
| `Bs.exe`, RIP | Ultimate Battleship | 397,824 | 1996-11-22 | `B9A8AEFD…06A569` | `Bs.exe`, no option |

Dates are the ones stored in the files. The RIP is a folder copy that circulates
without the installer.

**The RIP's `Bs.exe` is a modified program.** Its disc check calls
`GetDriveTypeA`, compares the result with 5 (CD-ROM) and then runs two empty
instructions (`90 90` at `0041FF7C`), so it always passes. The disc's `Bs.exe`
has a working jump at the same place (`75 0E` at `00430B9F`). Work therefore
moves to the disc's programs, used with the owner's disc or an image of it. The
project does not remove or bypass the check.

Addresses do not
carry over between any two of these programs. The disc also contains
`wing32.dll` (WinG), which `BShip.Exe` and `BShipL.exe` need and Windows no
longer supplies.

## What the recovery work covers

`src/` (v0.216, 713 files) is a C# program that plays a Classic-mode battle, plus
bounded studies. 393 private milestones cover 463 of 812 routines (58% of the
code) of the RIP `Bs.exe`. None of it covers `BShip.Exe`.

Findings that serve the new goal, all for the RIP `Bs.exe`:

| Subject | Finding | Standing |
| --- | --- | --- |
| Runs today | With cnc-ddraw 7.1 it was played to a full win and a full loss, and entered a Practice mission, closing cleanly | Observed, November 2026, by scripts posting window messages |
| Graphics | 640x480, 256 colours, DirectDraw only | Confirmed |
| Crash | Read through an empty back-surface pointer (`005CB1EC`) at `004014C0` after skipping the intro without a wrapper | Seen once; why the pointer is empty is not known |
| Second battle | After a battle ends, the next one in the same run accepts no shots: the turn phase (3 after a win, 7 after a loss) is never reset | Observed twice, once per ending |
| Input | Window messages only: mouse move and buttons, key down and up. No joystick code at all | Confirmed from its imports |
| Timing | Waits for 40 ms steps with `timeGetTime`; about 50 loops a second | Measured, three 12-second windows |
| Files | Five folder paths come from `HKLM\Software\Hasbro_Interactive\Battleship` (32-bit view). The drive in `GRAPATH` is the one the disc check tests | Read from its code |
| Fault box | "Unable to load Battleship game options from registry!" when the key is missing | Read from its text |

## What is where

| Place | Contents | Size | Backed up elsewhere |
| --- | --- | --- | --- |
| Git, equal to GitHub | Source, 7 documents, 4 scripts; every local branch is contained in `origin/main` or pushed | 66 MB | Yes |
| The user's original copy | Disc image, disc files, RIP; 4,574 files | 2.1 GB | Unknown |
| `build/` | Research builds 24 GB, public and candidate builds 11 GB, replays and checkpoints 5 GB, the current v0.214 program 1 GB | 47 GB | No |
| `work/` | Continuity snapshots 25 GB, native captures, scripts, the two `Bs.exe` test copies | 59 GB | No |
| `outputs/` | Sealed archives (465 recovery packages) and reports | 15 GB | No |

The three local folders exist only on the development PC. Sizes are apparent
sizes.

## What depends on current paths

- `Setup.ps1`, `Build.ps1`, `Launch.cmd` (since moved to
  `scripts/reconstruction/`) and `scripts/Prepare-Assets.ps1`
  expect `src/`, `scripts/` and `build/current` beside them.
- About 11,300 private scripts sit in `work/analysis-tools`. Some 7,700 find the
  repository from their own location, 1,600 read `work/reference-rip` or
  `work/reference-ddraw`, 600 read `src/`, and 1,400 contain an absolute path.
- Sealed packages record `work/` and `build/` paths with hashes. They are frozen.

So `src/` keeps its place. The three local folders have since moved into one
archive that repeats their layout; see
[its description](reverse-engineering/README.md#local-archive).

## Uncommitted or unpushed work

None. All five checkouts were clean and nothing was ahead of GitHub.
