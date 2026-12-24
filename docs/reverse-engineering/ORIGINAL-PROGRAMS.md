# The programs on the 1997 disc

Facts found while making the originals run, 23 and 24 December 2026. "Seen" means
observed while the program ran or in its crash dump. "Read" means taken from its
code only.

| Short name | File | SHA-256 |
| --- | --- | --- |
| Classic | `BShip.Exe`, 1,471,488 bytes | `4AA5E3C6…0C92088` |
| Ultimate | `Bs.exe` from the disc, 401,408 bytes | `AFB5D842…2C874B4` |
| Launcher | `Launcher\BShipL.exe`, 1,275,392 bytes | `979B9167…CE0AE9E` |

Full SHA-256 values, for checking a user's disc:

```text
afb5d842d4df17d3957ea31560d07113ad61452afd2f1e7a9dc232e2d2c874b4  Bs.exe
4aa5e3c69874bbb785be96dbec23a080857c1c94214d09e07738c30be0c92088  BShip.Exe
979b91677b7f99f26c521b4f8249897c72b18924a32dc6e3462710d17ce0ae9e  Launcher\BShipL.exe
a690d4fa391ca8add4ac7c4205f0eadf856a2efdd09bed91b101fa1c71e7e7af  data1.cab (the cabinet on the disc)
```

These come from the one disc examined. Another pressing may differ.

## The disc

- The programs are in `data1.cab`, an InstallShield cabinet, version
  `0x01000004`: 1,121 files, packed in 10,240-byte blocks. Tools that expect
  version 5 cabinets reject it. (Seen: all files unpacked; 994 of them also lie
  loose on the disc and are identical.)
- The installer writes `BSDIR`, `GRAPATH`, `HWEBPATH`, `LWEBPATH`, `PALFILE`,
  `PINPPATH`, `SFXPATH` and a path name to
  `HKLM\SOFTWARE\Hasbro_Interactive\Battleship`, and DirectPlay entries for
  network play. (Read from `setup.ins`.)

## Starting

- The launcher starts `BShip.exe launch` and `BS.exe`. Classic returns with
  `Launcher\BShipL.exe relaunch`. (Read.)
- No program contains joystick or DirectInput names. (Read from imports and text.)

## Ultimate

| Fact | Address | Basis |
| --- | --- | --- |
| Asks for the CD-ROM when the drive in `GRAPATH` is not a CD-ROM drive | jump at `00430B9F` | Seen and read |
| `GRAPATH` is kept in memory | `005006C0` | Seen |

## Classic

| Fact | Address | Basis |
| --- | --- | --- |
| Refuses a second copy of itself (mutex `Battleship`) | `0041D529` | Read |
| Reads `PALFILE`, then uses that file's folder for `Data`, `Menu` and others | `0041D59B` | Read; the setting was seen to work |
| Reads `HWebPath`, `LWebPath` and `SFXPATH` for its movie and effects paths | `004F386D`, `004F38CE`, `004F3939` | Read. The matching loose folders are present on the disc and absent from the cabinet |
| That folder is copied to a 56-byte space, with pointers right after it | `00545178` to `005451B0` | Read |
| Without `PALFILE` it searches every folder of each fixed drive for `BSHIP.PAL` | `0042640E`, `004A7C1D` | Seen |
| The search ignores a failed change of folder, so a folder it may not enter is searched again and again. Each level writes three more spaces to a 500-byte space | `004A7BAD`, `004A752A` | Seen: 161 levels in the crash dump |
| Requires a desktop of 640x480, 800x600 or 1024x768 | `004393AE` | Seen and read |
| Requires 8 bits a pixel and one plane | `0043654A` | Read |
| Checks both before it changes the mode itself to 640x480 in 256 colours | `00436483`, then `004F7ECA` | Read |
| Keeps 30 multiplayer message buffers of 4,096 bytes, in an array of records of `0x1024` bytes; each record's pointer is at `+0x20` | array at `005A3070`, allocated by the loop at `0050348F` | Seen and read |
| Frees them without clearing the pointers, so a second call frees them again | `0050352A` | Seen in an allocation log and read |
| The flag that says multiplayer was set up is set at its start and never cleared, so closing it again repeats the frees | flag `0055A5F8`; start `005044FD`, close `005045F3` | Read; the repeated frees were seen |
| `UseDirDraw` in an `.INI` file beside the program selects a DirectDraw path. The disc has no such file | `0043643F` | Read; never tried |

## Launcher

Contains the same desktop-size check (`0045FA36`) and 256-colour check
(`0045CB96`) as Classic, and loads `wing32.dll`. (Read.)

- The routine at `00405716` acts on the menu's answer: 1 starts `BShip.exe launch`,
  2 starts `BS.exe`, 3 leaves. Both games are started from the folder in `BSDIR`.
  (Read.)
- In its only run it started Ultimate within a second with no key or click. Why is not
  known. (Seen once.)
