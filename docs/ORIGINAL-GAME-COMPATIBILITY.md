# Running the original programs on current Windows

What happened when the original programs from the 1997 disc were started on a
current PC, and what each one needs. First tested 23 December 2026: Windows 11
build 26300, Intel UHD Graphics (driver 32.0.101.7088), 1920x1080. No original
files belong in Git. Program names and hashes are in
[PROJECT-ANALYSIS.md](PROJECT-ANALYSIS.md).

## Result

| Program | Started as | Menu | Battle | Controls | Sound | Clean exit |
| --- | --- | --- | --- | --- | --- | --- |
| **Ultimate**, disc `Bs.exe` | `Bs.exe` | Yes, right colours, in 2 s (3 of 3 runs) | Practice mission ran 32 s without a fault (1 run); orders and firing not tried | Mouse and keyboard work | Unknown: a sound session opened but every reading was silent | Yes (4 of 4) |
| **Classic**, `BShip.Exe` | `BShip.exe launch` | Yes, right colours (1 run) | Starts; **crashes about 5 s after the first shot** (1 run) | Mouse works | Yes, from the menu on | Not seen yet |
| Launcher, `BShipL.exe` | no option | Not tried | | | | |
| RIP `Bs.exe` | no option | Not run in this round; it is a modified program | | | | |

**Ultimate Battleship from the disc is the first program to support.** It is the
only one that has entered a battle and closed cleanly, it needs one well-known
wrapper, and it leaves the desktop alone. Classic comes second: it needs our
`wing32.dll`, a complete set of settings and a Windows compatibility setting,
and its crash is still open.

## What each program needs

| Need | Ultimate | Classic |
| --- | --- | --- |
| The game disc or a mounted image of it | Yes. The drive named in `GRAPATH` must be a CD-ROM drive | Not needed in the run that reached a battle, apart from any disc music |
| Settings in the registry | `GRAPATH`, `HWEBPATH`, `LWEBPATH`, `PINPPATH`, `SFXPATH`, `BSDIR` | `PALFILE`, `HWEBPATH`, `LWEBPATH`, `SFXPATH`, `BSDIR` |
| Graphics | [cnc-ddraw](https://github.com/FunkyFr3sh/cnc-ddraw) 7.1 as `ddraw.dll`, `windowed=true` | Windows' compatibility settings `256COLOR 640X480`; the primary screen changes to 640x480 while it runs |
| Extra library | None | [Our `wing32.dll`](WING32.md) |

The disc image was mounted for every run, so whether Classic starts without it is
not proven.

### Settings

Both games read `HKLM\Software\Hasbro_Interactive\Battleship` in the 32-bit view.
The original installer writes all the values above.

- **Per-user settings work without administrator rights.** When an ordinary
  32-bit program without a manifest writes to that key, Windows keeps the value
  for that user only, and both games read it back. A key made by hand in the same
  per-user place was ignored. This suits a setup tool.
- **`PALFILE` must name `BShip.pal` in the game's own folder.** The game loads its
  `Data`, `Menu` and other folders from there.
- **Keep that folder short.** From its code, Classic copies the folder part into a
  space of 56 bytes, so more than 55 characters would overwrite other data.
  `C:.\Bship.pal`, meaning the current folder on drive C, avoids the limit when
  the game is started in its own folder, and is the value that worked.

## Faults

| Program | Fault | Cause | State |
| --- | --- | --- | --- |
| Ultimate | "Battleship requires the original CD-ROM" | `GRAPATH` pointed at a hard disk | Setting: point it at the disc |
| Ultimate | The first click does nothing | cnc-ddraw uses it to capture the mouse when windowed | Known; wrapper setting not chosen yet |
| Ultimate | One processor core is fully used | It draws without waiting | Measured in every run; not fixed |
| Classic | "WinG is incorrectly installed" | The disc's 1994 `wing32.dll` | Fixed by our own library |
| Classic | Crash after 3 s, before any window (`c0000005` in `FindFirstFileA`) | `PALFILE` was missing, so the game searched all of drive C for the file. It does not notice when it may not enter a folder, searched `$Recycle.Bin` 161 levels deep and overwrote its own memory | Confirmed from the crash dump; fixed by setting `PALFILE` |
| Classic | "BattleShip can't run in the current video mode" | The desktop itself must be 640x480, 800x600 or 1024x768 in 256 colours before the game starts | Confirmed from its code; Windows' compatibility settings satisfy it |
| Classic | The primary screen stays at 640x480 after a crash | The game changes the screen itself and only puts it back when it closes normally. Seen once, in run 8, on a PC with two screens | The test script now records every screen's mode and puts it back; a launcher must do the same |
| Classic | Crash about 5 s after the first shot | Unknown. The processor was sent to address `77BD9240`, which belonged to no loaded library. No sound was playing in the last reading. The game shows a short film after a shot, so the film code is the first suspect, which is a guess | **Open** |

The launcher contains the same two start checks as Classic, so it should need the
same settings. That comes from its code only.

## How the tests were run

`scripts/Test-OriginalLaunch.ps1` starts a program from a scratch copy, records
its window, sound level, processor time and pictures, sends input only while the
game is in front, and asks it to close. Eight runs of up to 80 seconds:

| Run | Program | Outcome |
| --- | --- | --- |
| 1 | Ultimate | Disc message (settings not read); closed cleanly |
| 2 | Ultimate | Main menu, Escape opens the quit question; closed cleanly |
| 3 | Ultimate | "Start New Solo Game" screen; closed cleanly |
| 4 | Ultimate | "Clash At Sea" practice mission, live by 18 s, ran to 50 s; closed cleanly |
| 5 | Classic | WinG message; stopped by the script |
| 6 | Classic | Crash in the file search |
| 7 | Classic | Video mode message; closed |
| 8 | Classic | Menu, setup, battle, one shot, crash at 36.8 s |

The original copy's 4,574 files had the same hashes before and after.

## Not tested

Orders, firing and a finished battle in Ultimate from the disc; Ultimate's sound;
films, multiplayer and saved games in either; the launcher; a second PC; another
graphics card. The second-battle fault recorded for the RIP in
[PROJECT-ANALYSIS.md](PROJECT-ANALYSIS.md) has not been checked in the disc's
program.
