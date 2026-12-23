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

**Hashes and space.** `manifest.tsv.gz` holds the SHA-256, size, time and path of
all 815,359 files, recorded on 23 December 2026. Check the archive against it with
`pwsh -File scripts/Compact-Archive.ps1 -Step Verify` (about 15 minutes). Measured
the same day, in units of 1,073,741,824 bytes:

| Choice | On disk | Basis |
| --- | --- | --- |
| Leave as it is | 113 GB | Measured |
| Store identical files once (`Merge`) | 44 GB | Measured: 531,888 repeats |
| Also compress them (`Compress`) | About 20 GB | Estimated from a sample |

`Merge` replaces repeats with links to one stored copy, so afterwards the files
must be read-only (`Protect`). Neither has been done; ask the user first.

`root/Complete-Git-Checkpoint.ps1` pushes to GitHub by itself. Do not run it.
