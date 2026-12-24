# Running the original programs on current Windows

What happened when the original programs from the 1997 disc were started on a
current PC, and what each one needs. First tested 23 December 2026: Windows 11
build 26300, Intel UHD Graphics (driver 32.0.101.7088), 1920x1080. No original
files belong in Git. Program names and hashes are in
[PROJECT-ANALYSIS.md](PROJECT-ANALYSIS.md).

## Result

| Program | Started as | Menu | Battle | Controls | Sound | Clean exit |
| --- | --- | --- | --- | --- | --- | --- |
| **Ultimate**, disc `Bs.exe` | `Bs.exe` | Yes, right colours, in 2 s (6 of 6 runs) | Practice mission ran up to 72 s without a fault (4 runs). Orders work; cruise missiles launched, with their films, and hit (1 run) | Mouse and keyboard work | Yes: short sounds with actions, louder with the missiles (2 runs) | Yes (7 of 7) |
| **Classic**, `BShip.Exe` | `BShip.exe launch` | Yes, right colours (9 runs) | With our finished guard, no fault in 4 runs of 90 to 100 s: 13 shots in each of three, and two battles in one session in the fourth. Without a guard: crashed in 3 of 3 | Mouse works | Yes, from the menu on | Yes (4 of 4 with the finished guard) |
| Launcher, `BShipL.exe` | no option, from the game folder | Not seen: it started Ultimate within a second without a key or click from the test (1 run) | | | | Ultimate then quit cleanly from its own menu |
| RIP `Bs.exe` | no option | Not run in this round; it is a modified program | | | | |

**Ultimate Battleship from the disc is the first program to support.** It needs one
well-known wrapper and no repair, and it leaves the desktop alone. Classic comes
second: it now plays and closes cleanly too, but needs our `wing32.dll`, a complete
set of settings and a Windows compatibility setting that changes the screen. No
game has been played to its end yet.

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
  per-user place was ignored. OpenBShip's helper checks that Windows can redirect
  the writes, verifies the redirected values, and restores the previous values
  after play. [Windows registry virtualization](https://learn.microsoft.com/windows/win32/sysinfo/registry-virtualization)
- **`PALFILE` must name `BShip.pal` in the game's own folder.** The game loads its
  `Data`, `Menu` and other folders from there.
- **The media paths need the mounted disc.** `GRAPATH`, `HWEBPATH`, `LWEBPATH`,
  `PINPPATH` and `SFXPATH` name folders present loose on the disc. Those folders
  are absent from the extracted cabinet. Setup checks for them, and the launcher
  points the settings to the verified optical drive.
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
| Classic | The primary screen stays at 640x480 after a crash | The game changes the screen itself and only puts it back when it closes normally. Seen in all 4 crashes since a battle was first reached, on a PC with two screens; after a normal close the screen was right | The test script puts every screen back, seen working 3 times; a launcher must do the same |
| Classic | Crash 27 to 37 s after the start, soon after a battle begins, or later while closing | **The game keeps using memory it has freed.** See below | Fixed by our `wing32.dll`: no crash in 4 of 4 runs, battle and closing |

### Classic's crash in battle

At the start Classic prepares 30 buffers of 4,096 bytes for multiplayer messages.
DirectPlay does not start on this PC, so the game frees them, but it keeps their
addresses. When a solo battle begins it closes multiplayer again and frees them a
second time. By then Windows has given some of that memory to others, and whoever
uses it next crashes. Runs 8, 9 and 10 crashed in battle in three different
places, and run 16 crashed while closing.

- A log of every allocation and free (run 10) shows the second free of eight of
  these blocks, by the same routine (`0050352A`). The MIDI player's data that
  crashed the game lay inside one of them.
- In run 9 the damaged data was Windows' connection to its power settings, used by
  DirectSound's own thread.
- Before each free the game also asks Windows about the old address
  (`GlobalHandle`). To answer, Windows rewrites four bytes in front of it, where
  it expects its own notes. In run 16 those bytes were a pointer of the MIDI
  player, `04AE5790`, and had become `01BDFC92`, which is that value scrambled
  with the key of this run's memory pool. The game crashed on it when it closed.
- The shot and the film have nothing to do with it. That was a wrong guess.

[Our `wing32.dll`](WING32.md) now ignores a second free of the same address and
answers questions about it itself. The first version, used in runs 11 and 16, had
only the first half.
Whether installing Windows' optional DirectPlay would also avoid the crash is not
tested.

The launcher contains the same two start checks as Classic, so it should need the
same settings. That comes from its code only.

## How the tests were run

`scripts/Test-OriginalLaunch.ps1` starts a program from a scratch copy, records
its window, sound level, processor time and pictures, sends input only while the
game is in front, and asks it to close. Runs of up to 80 seconds:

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
| 9 | Classic | Same steps, crash at 34.7 s, dump saved |
| 10 | Classic | Same steps with an allocation log, crash at 27.4 s |
| 11 | Classic | With the first guard: eight shots, 70 s; closed cleanly |
| 12 | Ultimate | Fleet and weapon chosen, target ordered, 90 s; closed cleanly |
| 13 | Ultimate | Target missed on a random map, 80 s; closed cleanly |
| 14 | Ultimate | Missiles launched and landed, 90 s; closed cleanly |
| 15 | Launcher | Started Ultimate at once; Ultimate quit from its menu |
| 16 | Classic | With the first guard: 14 shots, 92 s; crashed while closing |
| 17 to 19 | Classic | With the finished guard: 13 shots each, 90 s; closed cleanly |
| 20 | Classic | Left a battle with Escape, back to the menu, second battle, 100 s; closed cleanly |

The original copy's 4,574 files had the same hashes before and after.

## OpenBShip launcher runs

On 24 December 2026, `Start-Original.ps1` verified the mounted owner's image and
started each game once from the prepared folder. The verified image was on the
second CD-ROM drive. Another disc occupied the first drive. All seven temporary
settings were present during both runs, and both launcher invocations returned
success after a normal close request. Windows logged no application errors for
the games during the batch.

| Game | What appeared | Settings and displays afterward |
| --- | --- | --- |
| Ultimate | Entered the **Clash At Sea** practice mission at about 20 s and responded through the 59 s sample. The audio meter found no active session. | Both displays matched the initial 1920×1080 at 60 Hz modes and the machine-wide settings matched. The full per-user registry snapshot differed. The temporary disc path and palette value were gone, and the six values subsequently read matched the machine defaults. The comparison did not identify the specific pre-run differences. A separate helper-only check preserved the values then present. |
| Classic | Reached setup at 12 s. It warned that the CD was missing for movies. Acknowledging the warning led to the battle board by 59 s, with audio activity recorded. It closed at 60.6 s with code 0. | The per-user and machine-wide settings matched their pre-run snapshots. The primary display ran at 640×480 and returned to 1920×1080 at 60 Hz. The second stayed at 1920×1080 at 60 Hz. The launcher verified both at exit. |
| Ultimate repeat | Reached the same practice mission and responded through the last sample at 59 s. It closed at 60.1 s with code 0. | The saved snapshots matched byte for byte, including all six prior per-user values, the machine-wide values and both display modes. |
| Classic repeat with corrected media paths | Went from setup at 16 s to the battle board at 17 s. The CD movie warning did not appear. Both sides fired and an aircraft attack animation was visible at 46 s. It closed at 60.6 s with code 0, and Windows logged no application error. | All seven temporary values were verified during play. The primary display ran at 640×480. The saved before and after snapshots matched byte for byte, including the per-user and machine-wide values and both 1920×1080 at 60 Hz display modes. |

The first Classic run used local paths for movies and effects. Those folders
existed in the earlier hand-prepared copy, but the cabinet-only setup copy lacked
them. The corrected settings reached all five media folders on the verified
image in a check with the production helper. The image was again on the second
CD-ROM drive in the repeat, when Classic went directly to the battle board.

The Classic run confirmed display state after a normal close. Recovery from an
abnormal game exit has only been exercised with the launcher stand-ins. The
disc image and all 4,574 original files matched their SHA-256 hashes after the
initial batch and both repeats. The image was dismounted after each batch.

## First full Classic battle

On 24 December 2026, Classic started through OpenBShip from the verified prepared
copy with the owner's image mounted. It reached the battle board at 17.3 s.
With 65 shot inputs and 64 observed computer turns, Classic then displayed
**“Computer has won!”** at 375.2 s after launch. After acknowledging the result,
the test opened the score board and returned to the main menu using its X button.

The game's own **Quit** option displayed **“Failed To Launch Battleship
Launcher!”**. After the test dismissed the message, Classic exited with code 0
at 446.3 s. OpenBShip also returned code 0. Windows logged no Battleship
application errors.

OpenBShip restored the primary display from 640×480 to 1920×1080 at 60 Hz. It
also restored the second display's horizontal position from 640 to 1920 while
keeping its 1920×1080 at 60 Hz mode. The saved before and after snapshots
matched byte for byte for both display modes, the per-user settings and the
machine-wide settings. The image was dismounted and it and all 4,574 original
files matched their recorded SHA-256 hashes.

## Not tested

An Ultimate mission to its end, a Classic victory, an hour of continuous play,
per-user settings on a PC without the machine-wide key, a playable copy on a drive
other than C, multiplayer and saved games, the disc launcher's own menu, a
second PC and another graphics card. The second-battle fault recorded for the RIP in
[PROJECT-ANALYSIS.md](PROJECT-ANALYSIS.md) has not been checked in the disc's
program.
