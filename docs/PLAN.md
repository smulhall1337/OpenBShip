# Plan: the original games on modern Windows

Course set 23 December 2026. [HANDOFF.md](HANDOFF.md) says where the work stands.

## Goal

Let anyone who owns *Battleship: The Classic Naval Warfare Game* (1997) play the
**original programs** on current Windows, through an open-source project that
contains only its own code. The original programs do the playing. This project
supplies what a 1997 game lacks today: working graphics settings, controller
support, a setup tool or launcher, and fixes for faults on current systems.

## Rules

1. **No original files in Git.** No programs, art, sound, disc images or
   captures of the game. Users bring their own copy.
2. **The user's copy is never changed.** Hash it, work on a separate playable
   copy, and check the hashes again.
3. **Fix problems beside the game.** Settings first, then a replacement library
   or wrapper, then changes in memory at start. Never edit the game's files.
4. **The disc check stays.** The user's disc, or an image of it, must be present
   where the game asks for it. No bypass, and no use of the altered RIP program.
5. **Analysis serves a compatibility need.** Record the finding, not a rewrite of
   the routine.
6. **Every claim is tested in the real game.** Say what was seen, how often, and
   what is still a guess.

## Roadmap

| Phase | Result | State | How it is tested |
| --- | --- | --- | --- |
| 1. Baseline | Each program tried; needs, faults and first target known | **Done**, 23 December 2026 | `Test-OriginalLaunch.ps1`, about a minute a run, with pictures, sound level and the game's own values |
| 2. Setup and launcher | Check the user's disc, make a playable copy, add compatibility libraries and launch either game with the right settings | **Verified for normal launches**. Ultimate and Classic each restored their registry and display snapshots on repeat. Classic reached battle without the CD movie warning after the media paths were corrected | Setup checks with synthetic folders and the owner's disc. Launcher checks with stand-ins and real starts of each game |
| 3. Classic's crash | A finished Classic battle | **Verified**, 24 December 2026. One full battle reached the computer's victory, returned to the menu and closed. The original disc launcher failed to start from Quit, and OpenBShip restored the settings and both displays | [First full Classic battle](ORIGINAL-GAME-COMPATIBILITY.md#first-full-classic-battle) |
| 4. Controller | Both games played from the sofa with an Xbox controller | Not started | Automatic checks of the pointer movement and buttons; then a person tries the feel |
| 5. Long play | Full battles, Practice, missions, campaign, saves, films, an unbroken hour, a second PC | One full Classic battle checked in Phase 3. Extended Ultimate play and the other cases are open | A person plays; the script records faults |
| 6. Fixes | Second-battle fault, processor use, full-screen shape and anything phase 5 finds | Not started | Each fault reproduced first, then a test without the game and one with it |
| 7. First release | Download, user guide, licence, automated build | Not started | Installed from the download on a clean PC |

Setup comes before the controller because every later test needs the same
correct settings, and both faults that stopped Classic at first came from an
incomplete setup.

### Phase 2 in detail

| The tool must | What is known |
| --- | --- |
| Check the user's disc | Built. `Setup-Original.ps1` checks the cabinet and the three programs by [hash](reverse-engineering/ORIGINAL-PROGRAMS.md) and requires the five media folders used from the disc. Only the examined pressing is accepted |
| Make a playable copy | Built. The reader in `compat/setup/` opens the verified `data1.cab` and publishes a new folder after verifying the copy. 1,120 unmodified files matched the earlier extraction; the original WinG library is omitted |
| Add the libraries | Built. Setup takes the pinned cnc-ddraw ZIP as input and checks both its hash and that of `ddraw.dll`. It sets `windowed=true` and adds our built `wing32.dll` beside `BShip.Exe` and in `Launcher\` |
| Write the settings | Built. The 32-bit helper verifies the seven [per-user values](ORIGINAL-GAME-COMPATIBILITY.md#settings) in Windows' virtual store and through the legacy registry key. Five media paths use the disc drive. `BSDIR` and `PALFILE` use the prepared game's folder |
| Start either game | Built. `Start-Original.ps1` offers a choice or takes `-Game`, validates the mounted disc and the prepared executables, then uses the game's own folder. Classic gets `launch` and `256COLOR 640X480` |
| Clean up | Built. The helper restores the previous per-user values after the session. The launcher saves and verifies the mode of each attached display around a Classic session, including a handoff to the disc launcher. Registry tests passed on the desktop account, and normal exit, abnormal exit, failed start, handoff, and display restoration were checked with stand-ins |

Still open, to settle while building it:

- Whether a game reads the settings on a PC without the machine-wide key. A
  disposable key with no machine-wide counterpart redirected, verified, and was
  restored on this PC. The production helper was verified with this PC's
  existing game key.
- Whether Classic reads `PALFILE` from a prepared copy on a drive other than C.
  The helper produced the corresponding drive-relative setting in a registry
  test. The game was previously run only from C.
- Why Classic's Quit option failed to start the disc launcher in the full
  battle test. Its code asks for `Launcher\BShipL.exe relaunch`. Acknowledging
  the error allowed Classic to exit with code 0.
- Why Ultimate's whole per-user registry snapshot differed after its first real
  launcher run. It did not recur on the recorded repeat, which started with
  six existing per-user values and preserved all of them.
- Desktop restoration after an abnormal game exit through the launcher. The
  stand-in tests passed. The full battle verified actual display restoration
  after Classic exited with code 0.
- How to package the launcher for release. The current launcher is a PowerShell
  console menu with a native settings helper.

## Decisions

| Decision | Reason |
| --- | --- |
| Support **Ultimate Battleship from the disc** first | It reaches a mission, closes cleanly, leaves the desktop alone and needs only settings and one wrapper |
| Support Classic second, from the same setup | It is on the same disc and shares its settings. Our `wing32.dll` stops its crash in battle |
| Use the disc's programs, not the RIP | The RIP's `Bs.exe` was altered to skip the disc check |
| Use cnc-ddraw 7.1.0.0, downloaded from its official releases and checked by hash | It is the version tested. Its licence is MIT, so shipping it with its notice is allowed too; downloading keeps this repository to our own code |
| Write our own `wing32.dll` | The disc's copy refuses to run beside the game, and it is Microsoft's |
| Put the freed-memory guard in `wing32.dll` | Classic always loads it, so the repair needs no extra file, no edit of the game and no fixed addresses |
| Store settings per user, through Windows' own redirection | Needs no administrator and leaves the machine-wide settings alone. Both games were seen to read them |
| Use Windows' `256COLOR 640X480` setting for Classic for now | It works today with no code. It changes the primary screen, and a crash leaves it changed, so the launcher must put the screen back. A window of its own may replace this later |
| Make the controller act as mouse and keyboard | Neither game nor the launcher contains any joystick code; they read mouse and keyboard only |
| Build 32-bit code with a pinned, portable Zig compiler | The games load only 32-bit libraries. It needs no Visual Studio and is checked by hash |
| Use PowerShell 7.4 or newer with a C# cabinet reader for development setup | Uses the runtime's SHA-256, ZIP and deflate support and runs without the 1997 installer. How to package the eventual launcher is still open |
| Pause the C# reconstruction at v0.216 | Running the originals gives both complete games sooner. The findings stay useful |

## Pinned downloads

| File | Version | SHA-256 |
| --- | --- | --- |
| `cnc-ddraw.zip` | 7.1.0.0 | `0b13ab89a64c9918189b1dadd449ef6ed3cb3b7b19cabd96d8adbd95505bb908` |
| `ddraw.dll` inside it | 7.1.0.0 | `85e0f7d530dfda134793a57cb3e76b0287dcc96892ee57162dd68f47283b03a9` |
| Zig for Windows x64 | 0.17.1 | `b03f477a1943673e02aca0f570e8030dffd536ce1f45cbc4d3326ec31159562e` |

## The earlier reconstruction

The C# program in `src/`, its scripts and all findings stay in the repository as
**reference**. Their own plans and "next steps" no longer set the course.
