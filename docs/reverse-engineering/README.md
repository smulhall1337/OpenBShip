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
copy. It is one compressed file, `work/reverse-engineering/research.tar.zst`
(13.0 GB), packed on 23 December 2026. Beside it:

| File | Contents |
| --- | --- |
| `manifest.tsv.gz` | SHA-256, size, time and path of each of the 815,359 files |
| `moves.tsv` | Where each item was before the archive was made |
| `verified.txt` | Hashes of the archive and manifest when they were last compared |

Inside, the old layout is kept:

| Folder | Holds what used to be in | Items | Files | Unpacked |
| --- | --- | --- | --- | --- |
| `work/` | `work/` | 5,085 | 337,649 | 62.1 GB |
| `build/` | `build/`, except `build/current` | 1,944 | 467,042 | 48.4 GB |
| `outputs/` | `outputs/` | 8,724 | 10,665 | 15.9 GB |
| `root/` | Three loose files from the repository's root | 3 | 3 | |

Identical files are stored once and the repeats are links. Every file was read back
from the archive and matched its hash before the loose copies were removed.

**Find something** by searching the manifest, which takes seconds. **Take it out**
with the tool, which checks each file's hash. It reads through the whole archive
(about 1.5 minutes, longer for thousands of files), so name everything needed in one go:

```powershell
pwsh -File scripts/Pack-Archive.ps1 -Step Restore -Item 'work/analysis-tools,outputs/IdSend4643-Recovery.zip'
pwsh -File scripts/Pack-Archive.ps1 -Step RemoveLoose   # removes unpacked copies; keeps anything new or changed
pwsh -File scripts/Pack-Archive.ps1 -Step Verify        # compares the archive with the manifest (about 3 minutes)
```

Windows' own `tar.exe` can also open the file. Unpacking all of it takes about 126 GB
without links, or 46 GB with them.

**Old scripts still work once unpacked.** Most find their base folder two levels above
themselves, so they find `work/`, `build/` and `outputs/` beside each other as
before. Unpack what the script reads as well. One that needs `src/` or
`build/current`, or a full old path, needs a link back:

```powershell
pwsh -File scripts/Use-ArchivePath.ps1 work/analysis-tools           # the old path works again
pwsh -File scripts/Use-ArchivePath.ps1 work/analysis-tools -Remove   # takes the link away, not the folder
```

`links.tsv` inside the archive lists 21 folder links that some old items had to
`build/current` and `build/checkpoints/v0.37`. They are not recreated.

**Left in place:** `build/current` (the last C# program and its settings), and the
quarantined `build/research446`, `work/defender-463` and
`outputs/Battleship-Startup-464.zip`, which must not be opened, renamed or moved.

`root/Complete-Git-Checkpoint.ps1` pushes to GitHub by itself. Do not run it.
