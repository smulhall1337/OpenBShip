# The `wing32.dll` add-on

Classic Battleship and the launcher load `wing32.dll`, a 1994 Microsoft drawing
library (WinG) that Windows no longer contains. The copy on the disc refuses to
work outside the Windows system folder and stops the game with "WinG is
incorrectly installed". Ultimate Battleship does not use it.

`compat/wing32/` is our own replacement: ten functions with the names, numbers
and behaviour of the original library, written on Windows' normal drawing
functions. It contains no Microsoft or game code.

It also contains one repair. Classic frees some memory twice, which on current
Windows crashes it soon after a battle begins
([details](ORIGINAL-GAME-COMPATIBILITY.md#classics-crash-in-battle)). When the
library loads, it points the program's own `GlobalAlloc`, `GlobalReAlloc` and
`GlobalFree` imports at a guard that ignores a second free of the same address.
Only the running program's memory is changed. The guard sits here because Classic
always loads this library. If it is ever wrong, a block stays allocated until the
game closes; nothing is freed that should not be.

## Install

Put `wing32.dll` beside `BShip.Exe` and another copy beside
`Launcher\BShipL.exe`. This replaces the disc's file in the playable copy only.

## Build and test

```powershell
pwsh -File scripts/Build-Compat.ps1 -GetCompiler   # first time: downloads the pinned compiler
pwsh -File scripts/Build-Compat.ps1                # builds, then runs 63 checks without the game
```

The result is `build/compat/wing32/wing32.dll` (32-bit). `-Tools <folder>` uses
a compiler folder from somewhere else. The checks cover drawing, stretching,
colour tables, invalid input, leaked handles and the guard: a stale free as the
game does it (with proof that Windows takes the memory away without the guard),
ordinary use, leaks and eight threads at once.

## State

| Checked | Result |
| --- | --- |
| Without the game | 63 checks, 0 failed |
| Classic Battleship | 23 December 2026: correct colours in the menu, setup screen and battle (4 runs). With the guard, 70 s and eight shots without a crash (1 run) |
| Launcher | Not tried yet |
| On a true-colour desktop without the 256-colour setting | Not tried with a game; Classic refuses to start there |
