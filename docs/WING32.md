# The `wing32.dll` add-on

Classic Battleship and the launcher load `wing32.dll`, a 1994 Microsoft drawing
library (WinG) that Windows no longer contains. The copy on the disc refuses to
work outside the Windows system folder and stops the game with "WinG is
incorrectly installed". Ultimate Battleship does not use it.

`compat/wing32/` is our own replacement: ten functions with the names, numbers
and behaviour of the original library, written on Windows' normal drawing
functions. It contains no Microsoft or game code.

It also contains one repair. Classic keeps using some memory after freeing it: it
frees it a second time, and asks Windows about it first. On current Windows both
damage memory that belongs to someone else, and the game crashes
([details](ORIGINAL-GAME-COMPATIBILITY.md#classics-crash-in-battle)). When the
library loads, it points the program's own `GlobalAlloc`, `GlobalReAlloc`,
`GlobalFree`, `GlobalHandle` and `GlobalSize` imports at a guard. The guard
remembers what the program has freed. Until such an address is handed out again,
freeing it does nothing and asking about it answers "no such block".

Only the running program's memory is changed. The guard sits here because Classic
always loads this library. If it is ever wrong, a block stays allocated until the
game closes.

## Install

Put `wing32.dll` beside `BShip.Exe` and another copy beside
`Launcher\BShipL.exe`. This replaces the disc's file in the playable copy only.

## Build and test

```powershell
pwsh -File scripts/Build-Compat.ps1 -GetCompiler   # first time: downloads the pinned compiler
pwsh -File scripts/Build-Compat.ps1                # builds, then runs 107 checks without the game
```

The result is `build/compat/wing32/wing32.dll` (32-bit). `-Tools <folder>` uses
a compiler folder from somewhere else. The checks cover drawing, stretching,
colour tables, invalid input, leaked handles and the guard: a stale free
and a stale question as the game does them (each shown to do damage without the
guard), ordinary use, movable blocks, leaks and eight threads at once.

## State

| Checked | Result |
| --- | --- |
| Without the game | 107 checks, 0 failed |
| Classic Battleship | 23 December 2026: correct colours in the menu, setup screen and battle (4 runs). With the first version of the guard, no crash in battle (2 runs, 70 s and 92 s), but one of them crashed while closing. The finished guard has not been in the game |
| Launcher | It loads and starts Ultimate (1 run); its own menu was not seen |
| On a true-colour desktop without the 256-colour setting | Not tried with a game; Classic refuses to start there |
