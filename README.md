# OpenBShip

Play the original **Battleship: The Classic Naval Warfare Game** (Hasbro
Interactive, 1997) on modern Windows.

The disc holds two games, Ultimate Battleship and Classic Battleship. Neither
installs or runs properly on current Windows. OpenBShip supplies what they
lack: working graphics settings, a setup tool, controller support and fixes for
faults. The original programs still do the playing.

**You need your own copy of the game.** Nothing from the game is included here.

## State: early work, no download yet

| | Ultimate Battleship | Classic Battleship |
| --- | --- | --- |
| Starts, right colours | Yes | Yes |
| Menus | Yes | Yes |
| Battle | A practice mission runs, with orders and missiles; longer play is untested | Plays without a fault for the 100 seconds tested; a full battle is untested |
| Sound | Yes | Yes |
| Controller | Planned | Planned |
| Setup and launcher | Started a practice mission and verified settings restoration on repeat | Started a battle with the corrected media paths and verified settings and display restoration |

Tested on one PC with Windows 11 and Intel graphics. See the
[test results](docs/ORIGINAL-GAME-COMPATIBILITY.md) and the
[plan](docs/PLAN.md).

## What you will need

- Windows 11 (Windows 10 is likely to work but is untested).
- The original disc, or an image of it. Ultimate Battleship asks for the disc
  each time it starts, and this project keeps that check.
- PowerShell 7.4 or newer for the current [setup and launcher commands](docs/HANDOFF.md#commands).

## Helping

Developers start with the [documentation map](docs/README.md). When reporting a
problem, say which game, what you did and what happened. Do not attach game
files.

The repository also holds an earlier, paused project: a
[C# reconstruction](docs/reconstruction/README.md) that plays a Classic battle.

Battleship is a trademark of its owner. This project is not connected with or
endorsed by them.
