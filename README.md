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
| Battle | A practice mission runs, with orders and missiles; longer play is untested | Up to 14 shots without a fault; closing it crashed once in two runs, and a remedy is waiting for its game test |
| Sound | Yes | Yes |
| Controller | Planned | Planned |
| Setup tool | Planned | Planned |

Tested on one PC with Windows 11 and Intel graphics. See the
[test results](docs/ORIGINAL-GAME-COMPATIBILITY.md) and the
[plan](docs/PLAN.md).

## What you will need

- Windows 11 (Windows 10 is likely to work but is untested).
- The original disc, or an image of it. Ultimate Battleship asks for the disc
  each time it starts, and this project keeps that check.

## Helping

Developers start with the [documentation map](docs/README.md). When reporting a
problem, say which game, what you did and what happened. Do not attach game
files.

The repository also holds an earlier, paused project: a
[C# reconstruction](docs/reconstruction/README.md) that plays a Classic battle.

Battleship is a trademark of its owner. This project is not connected with or
endorsed by them.
