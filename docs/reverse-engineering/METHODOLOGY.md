# OpenBShip reverse-engineering methodology

> **Reference.** Findings and methods recorded during the C# reconstruction, for the RIP
> `Bs.exe` (SHA-256 `B9A8AEFD…06A569`) unless a line says otherwise. Its next steps no
> longer set the course: see the [current plan](../PLAN.md).

This is the shared method for every human or LLM contributor (Codex, Claude or
another model). It standardizes the course the project has followed since the
first Codex checkpoints (manual guide of checkpoint 514, the December 11
handoff prompt) and the bounded-milestone pipeline used since checkpoint 3342.
Read [LLM-ONBOARDING.md](../reconstruction/LLM-ONBOARDING.md) first for read order and rules.

## 1. Goal and the two tracks

The goal is maintainable C# source that reproduces the original game, not a
decompiler listing or a generic Battleship remake. Every claim is kept on one
of two explicit tracks:

- **Reconstruction**: behavior established against the original code.
- **Modernization**: deliberate modern choices (window layout, scaling, study
  windows, schematic markers, debug options). These stay configurable and
  labeled.

Evidence claims use four distinct words. Never upgrade one to another.

| Claim | Meaning |
| --- | --- |
| Static | Read from disassembly or data only; a worksheet prediction. |
| Bounded | Original code executed on supplied inputs and matched by an independent reader and a maintained model. True only inside the recorded input domain. |
| Public | Integrated into `src/`, built and checked by the self-check suite (portable checks pass on a fresh checkout without private files). |
| Physical | Observed by a person: display, DPI, audio, natural input. Only the user can supply this. |

A bounded prototype, a fixture sweep, or a passing study is never "the
complete subsystem" or "the original game".

## 2. Identity of the original

All addresses refer to the English RIP `Bs.exe`: 397,824 bytes, SHA-256
`B9A8AEFD1E5CED839670DF69B47C596175F38A3C99E33E584FFDD32D2006A569`, image base
0x400000, code 0x401000..0x4457C7. Verify this hash before using any recorded
address. The 401,408-byte installer build is a different layout; never
transfer addresses or offsets to it. The original executable and assets are
supplied by the user and never committed.

## 3. The bounded milestone pipeline (private evidence)

New standalone private milestones use six consecutive numbers N..N+5 for one
routine (or a tight group). Older Codex checkpoints have other valid groupings:
preserve their IDs and receipts rather than renumbering them. The next free number is recorded in the
private handoff as `Next numbers: N+`. Each step writes to a fresh path; an
existing destination is a stop condition, never something to delete.

| Step | Number | Script (in `work/analysis-tools/`) | Output |
| --- | --- | --- | --- |
| Generate the owned harness | N | `genN.py` → `Owned<Name>N.cs.txt` | harness source |
| Capture | N | `Stage-<Name>N.py`, `Capture-<Name>N.ps1` | `build/researchN/`, `work/native-<slug>N/` (`Cases.csv`, `Calls.csv`, `Code.txt`, `Result.txt`) |
| Pin static bytes | N+1 | `Pin-<Name>StaticN+1.py` | `work/<slug>-staticN+1/` (code bytes, relocations, pinned data tables with SHA-256) |
| Independent reader | N+1 | `Inspect-<Name>N+1.py` | `work/<slug>-readerN+1/` (`Cases.csv`, `Result.json` with path counts) |
| Maintained model | N+2 | `Practice<Name>N+2.cs.txt`, `Check<Name>N+2.cs.txt`, `Run-<Name>ModelN+2.ps1` | `build/researchN+2/` (x64 model, Defender-scanned, byte-identical to the reader) |
| Seal | N+3 | `Seal-<Name>N+3.py` | `outputs/<Name>N+3-Recovery.zip` (must contain 0 `.exe` entries) and its archive JSON |
| Extract | N+4 | `Extract-<Name>N+4.py` | fresh extraction root |
| Fresh replay | N+5 | `Replay-<Name>N+5.ps1 -PythonPath <python>` | `PASSN+5` byte-identical replay of reader and model outputs from the sealed archive only |

Then append the findings, coverage, status and handoff entry (one numbered
line per milestone: scripts, archive SHA-256, PASS id, next candidates).
The milestone's first number must equal the handoff's current
`Next numbers:` value; the entry advances it by six. Numbers are never
reused: a draft abandoned before capture keeps its number and is noted in the
next entry; advance the cursor explicitly past that draft before beginning a
new block. Reruns use suffixes rather than a second block. If a records update
stops part-way, check which files it already changed and apply only the rest;
never apply an entry twice. The helper writes files sequentially, not
transactionally: preflight every replacement and entry ID before applying,
then verify all records and the single cursor line.

Once the entry is recorded, `records.py` runs the automatic post-checkpoint
cleanup, `python -I work/analysis-tools/Clean-Checkpoint.py --apply --natives`
(section 7). It removes the checkpoint's fresh extraction root and every native
capture that a verified sealed archive holds completely, logging each removal
in `outputs/Cleanup-Auto.txt`. It touches nothing else.

The existing pipeline derives scripts from reviewed predecessors with
asserted text replacements. Review the generated addresses, calling convention,
scope guards and independent prediction; substitution alone is not validation.
If no predecessor fits, document and review a new recipe against the same
acceptance criteria. The generators and
shared helpers (register/relocation dump, cross-references, coverage scan,
model staging, seal derivation, records update) are kept privately in
`work/claude-pipeline-c33b6637/`. Its index, `README-PIPELINE.txt`, has dated
update sections from December 13 to the December 19 second run. Earlier Codex helpers are in
`work/analysis-tools/`. Whoever adds a helper adds it to that index in the same
session, so the next contributor never depends on a deleted chat or job
folder.

### Acceptance of a milestone

Original-code capture with pinned function identity and explicit supplied
inputs → independent reader predicting full endpoints and net bytes →
maintainable immutable model with malformed/out-of-scope rejection guards →
focused checks → sealed source/data archive → fresh byte-exact replay that
does not execute original, native or older model binaries.

### Reruns and corrections

A failed or wrong step is kept as a diagnostic. The rerun takes the same
number with an `R2`, `R3` suffix (for example `4328R3`). A script may be
edited or regenerated only while its output does not exist. Corrections to
recorded findings are appended as explicit "Correction:" notes; history is
not rewritten.

### Choosing the next target

1. Start from the "Next candidates" of the last handoff entry.
2. Check coverage before committing to a target: the handoff milestone list,
   the reader docstrings (`grep -l "ADDR(" work/analysis-tools/Inspect-*.py`)
   and `src/` comments. An address only mentioned as a callee or boundary is
   not covered.
3. Prefer leaf or near-leaf routines whose callers are already recovered, and
   bound large routines by stubbing their callees.
4. Defer routines that need capabilities the harness does not have (for
   example message buffers handed to a callee need buffer capture).

## 4. Native harness techniques

The capture runs admitted original code in an owned, loaded copy of the
image with every OS import fenced to an owned no-access page. Established
techniques (details and history are in the private handoff "Technique notes"):

- **Relocated copy**: copy the routine's bytes to owned memory, rebase inner
  relocations onto the copy, normalize outer relocations to the image, and
  re-point every `call rel32` to a managed cdecl recording stub. The reader
  rebuilds the normalized copy (stub fields zeroed) independently.
- **Stack-fill adapter**: the adapter fills 0x800 bytes below the stack with a
  per-case fill byte before the call, so uninitialized locals are
  deterministic (`fill * 0x01010101`) and become explicit model inputs. The
  caller's EDI is a stack pointer whose high half is constant.
- **Stub return shaping**: stubs return a seeded value shaped to the callee's
  real range (for example `(r >> 8) % 2` for a boolean helper) so that every
  caller branch is reached; the log keeps the reader independent.
- **Seeding**: write seeds only after `VirtualQuery` confirms a committed,
  writable page; unseeded BSS reads 0. Seed with a deterministic per-case LCG
  so a portable check can regenerate the same inputs later.
- **Jump tables, tail jumps, imports**: rebase table pointers and entries
  into the copy; aim `E9` tail jumps at the recording stubs; re-point
  stdcall import slots to owned stdcall stubs instead of editing the IAT.
- **Pinned data**: tables the routine reads are pinned with their SHA-256 and
  embedded in the model check as hex, so the sealed replay never reads
  `Bs.exe`.
- **x87 math**: model with explicit float/double stores and truncation; CRT
  helpers such as `_ftol` are pinned and called in place.
- **Zero evidence**: an independent reader never opens `Bs.exe` (the sealed
  replay does not contain it). When a reader must rely on unseeded memory
  reading 0, a separate static step records that the range lies in `.data`
  beyond the raw bytes or is zero in the file and carries no relocation
  fixup. The reader accepts unseeded reads only inside such recorded ranges,
  and the seal includes the step's script and output.

- **Out-parameters**: a stub may write through its pointer arguments to stand
  in for a callee's outputs (derive the written values from the stub's logged
  return so that the reader can recompute them).
- **Small seeds for big tables**: alias table entries when cells cannot
  collide (for example 64 grid columns placed 16 bytes apart, or all on one
  base) so that only the cells a case can read need seeding.

Harness limits: the shared stack-fill adapter restores the stack with
`add esp` and `pop`, so a callee-popped (stdcall, `ret N`) routine cannot run
under it. Describe it statically or build an adapter that restores `esp` from
`ebp`. A routine whose loop count comes from its inputs must be seeded so
that every access stays inside seeded or known-zero memory.

Common pitfalls recorded during the run: assert exact instruction encodings
in readers (for example `66 39 47 06` versus `66 3B 47 06`, imm8 versus
imm32 forms, SIB bytes); keep reader variable names distinct from case
columns; a boundary-guard address must really lie outside the image; a
boundary guard must reach the rejection (a zero image often takes an early
return first); a forbidden-word scan must not match substrings of unrelated
identifiers; a seeding helper that returns 32 bits must be masked before it
is shifted into a 16-bit half; a `src/` hit for an address can be a SHA-256
digest coincidence, so read the hit. The generated stub hook may already
shape a callee's return (check it for every callee and mirror it in the
reader); track the returned `eax` through every exit, including upper halves
left by 16-bit moves; absolute constants that carry relocations are
image-base relative in the reader; count relocations from the region list,
not its line count; harness seed variables must not reuse template names.

## 5. Integrating into the public build

A sealed milestone becomes public only when it has a live caller or a clear
maintained consumer. The established shape (v0.215 cached directions, v0.216
PCX decoder):

1. Work in a separate worktree on a `claude/` or `codex/` branch.
2. Add an immutable or static class in `src/` (`Original<Name>.cs` for a
   direct port, `Practice<Name>.cs` for Practice systems) with a header
   comment naming the RIP addresses, the experiment ids, the supported domain
   and what is not modelled. Reject unsupported input explicitly.
3. Add `<Name>Goldens.cs` with digests derived **independently** from the
   native case records by a separate script, never by the C# code under test.
4. Add `<Name>Checks.cs`: regenerate the original seeded inputs with the
   capture's LCG, run the maintained code, and compare input, output and path
   count digests; add a strict-boundary group.
5. Register the checks in `Validation.Run` or the relevant check suite; wire
   the class into its live caller; update the study section in [STUDIES.md](STUDIES.md) and
   the counts in [VALIDATION.md](../reconstruction/VALIDATION.md), the version in `README.md` and
   `MainForm.cs`, and [PROGRESS.md](../reconstruction/PROGRESS.md).
6. Build a side-by-side candidate (`build/candidate-vNNNN`, copying Assets,
   Programs, Evidence and UserData), Defender-scan it with a hash re-check,
   then run `--self-check` and the relevant focused and UI checks. Compare
   previews with the previous build when presentation can change.
7. Commit with a message stating the change and validation, then fast-forward
   clean, unchanged `main`. Follow the onboarding handoff protocol for current
   push authorization, contributor trailers and the final ledger. Never force-push.

## 6. Safety and preservation rules

- Never add original media, executables, user settings, research or
  game-derived fixtures to Git. Sealed archives contain no `.exe`.
- Fresh paths only; never overwrite or delete earlier results, originals,
  settings or history, except the cleanup that section 7 allows. Preserve `build/current/UserData`.
- Leave the Check455 / research446 / archive464 quarantine untouched. Never
  restore, recreate, rename or exclude a quarantined helper; never weaken
  Defender or remove its availability guard.
- Compile with the signed `csc.exe`; Defender-scan every compiled helper and
  re-check its hash before running it. Run native, model, GUI and Defender
  jobs serially.
- Stop only processes you started. Do not terminate a user's running game.
- Keep at least 3 GB free before starting a milestone; estimate room for its
  capture, archive and fresh replay as well. A harness's lower 1.5 GB refusal
  threshold does not authorize work below the project minimum. Report measured
  free bytes/GiB; do not assume every milestone has the same disk cost.
- Cleanup follows section 7. It is the only exception to "never delete
  earlier results" above.
- Ask the user only for material decisions, missing dependencies or
  physical observations.

## 7. Disk use and cleanup

Disk is the project's tightest resource. A recent milestone adds about 9 MB:
fresh extraction 3.6 MB, native capture 2.8 MB, research 0.7 MB and sealed
archive 0.9 MB. Older milestones took up to several hundred MB. A timed run
can add several GB, and space on the drive also changes for reasons outside the
project. Measure free bytes before each milestone (section 6 minimum: 3 GB).
The cleanup has three layers.

1. **Automatic, after every recorded milestone.** `records.py` runs
   `python -I work/analysis-tools/Clean-Checkpoint.py --apply --natives`, which
   removes:
   - each fresh extraction root `build/<slug>-recovery<K>` with an
     `Archive-Package.json`, when exactly one sealed archive
     `outputs/<Name><K-1>-Recovery.zip` holds the same package manifest,
     passes the CRC test and matches the SHA-256 in its archive JSON, and
     `outputs/<Name><K+1>-Replay.txt` starts with `PASS`;
   - each native capture `work/native-*` that one sealed archive under
     `outputs/` holds completely: every file is present at the same relative
     path, with the same size and the same CRC-32 computed from the file on
     disk. That archive must also pass the CRC test and match its archive
     JSON SHA-256 (user decision of 2026-12-15). A capture that is still being
     written, is not yet sealed or gained files after sealing stays.

   Each removal is appended to `outputs/Cleanup-Auto.txt`
   (`Path,Bytes,Archive,UTC[,PrefixInArchive]`) before the folder is deleted.
   Without `--apply` the tool only lists what it would remove. `--only <folder>`
   limits a run to one folder; a native folder also needs `--natives`.
2. **Restoring.** Rerunning an extraction root's Extract and Replay scripts
   recreates it. `python -I work/analysis-tools/Clean-Checkpoint.py --restore
   work/native-<name>` extracts a removed native capture from the archive
   named in the log back to its original path. Sealed replays read the archive
   and need no restore. A step that reads an earlier capture's folder restores
   it first.
3. **On the user's request only.** Other regenerable or superseded folders:
   older fresh-replay extraction folders whose sealed archive passes a CRC
   test, candidate builds replaced by a validated rerun, and scratch compile
   folders. Write a `Path,Bytes` manifest to `outputs/Cleanup-<date>.txt`
   first.

No layer ever removes:
- sealed archives, their archive JSON or replay records;
- `build/research*`;
- readers, models, pins or zero-evidence steps;
- records and handoffs;
- the promoted build `build/current` and the retained checkpoints;
- assets, settings or the quarantine;
- a native capture that no verified archive holds completely.

Local maintenance keeps the current runtime and one previous comparison build,
preserving user data and checked recovery paths when retiring temporary copies.

Continuity snapshots (`work/continuity*`), research builds and public proof
builds are the remaining large areas. Reducing them needs a user decision.
