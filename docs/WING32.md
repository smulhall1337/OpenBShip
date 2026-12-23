# The `wing32.dll` add-on

Classic Battleship and the launcher load `wing32.dll`, a 1994 Microsoft drawing
library (WinG) that Windows no longer contains. The copy on the disc refuses to
work outside the Windows system folder and stops the game with "WinG is
incorrectly installed". Ultimate Battleship does not use it.

`compat/wing32/` is our own replacement: ten functions with the names, numbers
and behaviour of the original library, written on Windows' normal drawing
functions. It contains no Microsoft or game code.

## Install

Put `wing32.dll` beside `BShip.Exe` and another copy beside
`Launcher\BShipL.exe`. This replaces the disc's file in the playable copy only.

## Build and test

```powershell
pwsh -File scripts/Build-Compat.ps1 -GetCompiler   # first time: downloads the pinned compiler
pwsh -File scripts/Build-Compat.ps1                # builds, then runs 29 checks without the game
```

The result is `build/compat/wing32/wing32.dll` (32-bit). `-Tools <folder>` uses
a compiler folder from somewhere else. The checks cover drawing, stretching,
colour tables, invalid input and leaked handles.

## State

| Checked | Result |
| --- | --- |
| Without the game | 29 checks, 0 failed |
| Classic Battleship | One run, 23 December 2026: correct colours in the menu, setup screen and battle |
| Launcher | Not tried yet |
| On a true-colour desktop without the 256-colour setting | Not tried with a game; Classic refuses to start there |
