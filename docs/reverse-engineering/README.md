# What is known about the original programs

| Page | Program | Contents |
| --- | --- | --- |
| [ORIGINAL-PROGRAMS.md](ORIGINAL-PROGRAMS.md) | All programs on the disc | Identity, start-up checks, settings and files, for compatibility work |
| [STUDIES.md](STUDIES.md) | RIP `Bs.exe` | Every recovered study of Ultimate Battleship: behaviour, evidence and limits |
| [METHODOLOGY.md](METHODOLOGY.md) | RIP `Bs.exe` | How the evidence was gathered and what its words mean |

Addresses do not carry over between programs, not even between the two builds of
`Bs.exe`. Check the hash before using one. Coverage of the RIP's code is in
[reconstruction/PROGRESS.md](../reconstruction/PROGRESS.md).

## Local archive

The raw research is on the development PC only, not in Git, with no other known
copy. On 23 December 2026 it moved into one folder, `work/reverse-engineering/`,
which repeats the old layout:

| Folder | Holds what used to be in | Items | Files | Size |
| --- | --- | --- | --- | --- |
| `work/` | `work/` | 5,085 | 337,649 | 62.1 GB |
| `build/` | `build/`, except `build/current` | 1,944 | 467,042 | 48.4 GB |
| `outputs/` | `outputs/` | 8,724 | 10,665 | 15.9 GB |
| `root/` | Three loose files from the repository's root | 3 | 3 | |

Every item had the same file count and size after the move. `moves.tsv` lists each
old and new path.

**Old scripts still work.** Most find their base folder two levels above
themselves, so inside the archive they find `work/`, `build/` and `outputs/`
beside each other as before. Six were rerun after the move and gave identical
files. One that needs `src/` or `build/current`, or a full old path, needs a link
back:

```powershell
pwsh -File scripts/Use-ArchivePath.ps1 work/analysis-tools           # the old path works again
pwsh -File scripts/Use-ArchivePath.ps1 work/analysis-tools -Remove   # takes the link away, not the folder
```

**Left in place:** `build/current` (the last C# program and its settings), and the
quarantined `build/research446`, `work/defender-463` and
`outputs/Battleship-Startup-464.zip`, which must not be opened, renamed or moved.

`root/Complete-Git-Checkpoint.ps1` pushes to GitHub by itself. Do not run it.
