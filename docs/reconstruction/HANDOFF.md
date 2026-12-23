# Current handoff

> **Reference only.** This page describes the paused C# reconstruction. Its plans and
> next steps no longer set the course: see the [current plan](../PLAN.md).

Updated: December 19, 2026 (Claude, model Claude Opus 5.5, job c33b6637),
at the close of the second timed automatic run of the day (started 16:32Z),
after entry 393. Supersedes the ledger written at 11:40Z the same day. Observed later work and explicit
corrections in this file/private handoff tail take precedence over older
state reports; current user instructions govern actions.

## State ledger

Every handoff writes this table last, before committing, to describe the
state being left. The revision is the commit containing this file; exact
post-commit refs/outcomes go in ignored `outputs/Git-Checkpoint.txt`, avoiding
a follow-up commit just to name the ledger's own hash. A starting contributor
checks each row against the workspace (commands in
[LLM-ONBOARDING.md](LLM-ONBOARDING.md#state-check)) and reports any mismatch
before doing anything else.

| Item | Value at this handoff |
| --- | --- |
| Public source on `main` | v0.216; latest game-source commit `c7ae2c8`. Documentation through `d311fb3` plus this docs-only checkpoint (branch `claude/auto-run-1214`, fast-forwarded into `main`). Exact final hash: Git-Checkpoint tail / commit containing this file. |
| `origin/main` | This checkpoint, pushed December 19 after the second run at the user's request (`d311fb3`, the first run's close, before it). The Git-Checkpoint tail records the verified hash. |
| Open branches and worktrees | `claude/auto-run-1214` (`../yes-wt-run1214`) holds this checkpoint and is merged into `main`. Retained merged history: `claude/handoff-refresh-1213` (`../yes-wt-docs1213`), `claude/keyboard-direction-composition` (`../yes-wt-v0215`), `claude/original-pcx-rle` (`../yes-wt-v0216`); `codex/handoff-audit-20261213` (no worktree). |
| User runtime `build/current` | v0.214 (not replaced) |
| Tested candidate of `main` source | `build/candidate-v0216R2` (unchanged; historical `--self-check` 1019 passed / 0 failed; not rerun). |
| Private resume point | `work/checkpoint-3342-handoff.txt`, last entry **393**, `Next numbers: 5625+` |
| Prepared, not run | None. |
| Private pipeline helpers | `work/claude-pipeline-c33b6637/README-PIPELINE.txt` (December 14, December 15, December 19 and December 19 second update sections: reg.py, enc.py, progress-main.py, R2 seal post-edits, zero-evidence steps, jump-table readers, frame slots from the log, the mkmk-src harness chain, compile checks, stdcall delegates, `clone_setter.py`, out-pointer delegates, data pins loaded by the model, stdcall adapter pop, reloc counting, RVA seeds, R-suffix seal paths, the register-adapter plan). Cleaner `work/analysis-tools/Clean-Checkpoint.py` ([METHODOLOGY.md](../reverse-engineering/METHODOLOGY.md) section 7), run by the pipeline's `records.py` with `--apply --natives`. |
| Automation | None. Both December 19 timed runs of Claude job c33b6637 are closed; no process of it is running. |
| Working mode | Automatic when the user starts a timed run; otherwise complete one tested milestone and report. |
| Disk | 102 GB free at the close of the second December 19 run (106 GB after the first; 129.7 GB at 22:20Z December 15, after removing 725 sealed native captures). The automatic cleaner ran after every entry of the run. Keep at least 3 GB free. |
| Defender | User-approved folder exclusion for the main checkout folder (added December 15 at the user's request; an exception to METHODOLOGY section 6). Quarantine and availability guard untouched. |

## Public state

- `main` holds v0.215 (cached direction composition), v0.216 (recovered PCX
  decoder 422D20) and `docs/`. Remote:
  `https://github.com/smulhall1337/OpenBShip.git`. Push normally, never force.
- To promote v0.216 for the user: close the game, then run `Build.ps1` from
  the `main` checkout. Keep `build/current/UserData`.

## December 13 cross-LLM audit

- Supplied `77259d3`/`722cc99` refs were superseded: initial local main,
  cached origin and actual GitHub main all equaled `48a24e4`. Later work was
  preserved. No source, runtime, settings, quarantine or old result was changed;
  no cleanup or native/model/GUI/Defender job ran.
- Entries 274–276 passed archive SHA-256/CRC/every-payload checks against
  retained source/capture/model files and PASS4910/PASS4916/PASS4922 receipts.
  This is an evidence spot check, not a rerun or review of all 276 entries.
- The coverage table reproduces; the candidate heuristic now yields 109 /
  51,426 (see PROGRESS). Entry 276 and cursor 4923+ remain unchanged. Prepared
  4923 still needs its reviewed capture and remaining pipeline; static identity
  is not capture acceptance. Do not regenerate over its existing source.
- Shared procedure now separates source/runtime/candidate status, supports
  older checkpoint numbering, handles partial record writes, uses contributor
  trailers, and closes with a ledger-last, approval-aware Git handoff.
- Private audit/validation: `outputs/Cross-LLM-Audit-20261213.json`,
  `outputs/Cross-LLM-Docs-20261213-Validation.json`, and final closure
  `outputs/Cross-LLM-Docs-20261213-Final.json`. `Current-Status.txt` starts with
  a current summary; its v0.214 release detail is retained as historical.

## December 14 automatic run (Claude job c33b6637)

A timed six-hour automatic run started 2026-12-14T03:52Z from entry 276 /
cursor 4923. Entries 277–303 (experiments 4923–5084) each passed capture,
independent reader, model, seal and fresh byte-exact replay. None is
integrated:

- Placement and fleets: random site placer 4050B0 (the prepared 4923), site
  setup 404BF0, cargo move 42A0E0, fleet split 42CCA0.
- Side and ship loss: side out 419650, side end 4196F0, ship sunk 424130,
  sink cue 419270 (with its jump and index tables).
- Drawing: unit draw dispatch 408540, line mark 4163E0, view marks 40CCA0,
  panel head 40D350, clipped cell column 421270.
- Units and cues: cue repeat 4224D0 (with wrappers), cue route 42E5D0, unit
  focus 4140D0, order gate 41C360, box notify 419BC0, sight scan 4097A0, side
  defeat check 419440.
- Files and settings: text-file line loader 430450, data file loader 407710,
  preferences writer/loader 42E600/42E680, pattern load 402AD0.
- Gates: one-shot gate 4066C0, stage gate 406790.

Corrections, each kept as a fresh `R2` path with the stopped folder
annotated: 4977R2 (wrong row stride), 4986R2–4988R2 (the first reader read
`Bs.exe`; the sealed replay failed as intended, and a zero-evidence step was
added), 4989R2 and 5037R2 (harness variable clashes, compile only), 5021R2
(a model guard that never reached its rejection), 5025R2 (relocation count),
5073R2 and 5073R3 (sink cue: a harness variable clash, then a hand-counted
relocation total; count relocation lines with `grep -c`, never by eye).
Readers now take every static fact from pinned or zero-evidence steps
(METHODOLOGY section 4). Free disk fell from about 16.6 to 6.0 GB during the
run while this run's own outputs grew by tens of MB; the source of the drop
is outside the project and was not investigated further or touched. The
session was paused during entry 303 (after its capture) and resumed near 15:40Z,
past the planned 09:52Z end; it finished entry 303 and closed without starting
another target.

## December 15 automatic run (Claude job c33b6637)

The user approved a push of `7dcc874` (done 05:24Z) and a six-hour automatic
run from 2026-12-15T05:25Z, from entry 303 / cursor 5085, with a push at the
end. Entries 304–316 (experiments 5085–5162) each passed capture, independent
reader, model, seal and fresh byte-exact replay. None is integrated:

- Files: pattern read 402B30, text split 430520, version text 42A490,
  palette load 4026E0.
- Shots and hits: salvo hit 4182E0, hit report 417E20 (six arguments), score
  shift 41A220, hit cue 419CE0 and miss cue 4177A0 (each with its jump and
  index tables), shot landing 423FB0.
- Units and blocks: unit panel 40F190 (three jump/index table pairs; a
  stack text buffer), nearest own block 41BB70, dispatch pass 41D3D0 (with
  its jump and index tables).

Correction: 5157R2 (dispatch pass). Capture 5157 stopped before any case
because its cell seeds reached a read-only page; the rerun packs the column
pointers one byte apart. The harness header comment of 5157/5157R2 lists the
wrong running modes; the pinned index table (modes 5, 8, 9, 10, 12 and above
0x11) governs the reader, model and record.

At the user's request during the run, a Windows Defender folder exclusion
was added for the main checkout folder of this repository. This is a
user-approved exception to METHODOLOGY section 6 ("never weaken Defender").
The Check455 / research446 / archive464 quarantine and the availability
guard were not touched. Remove the exclusion only on the user's instruction.

Free disk fell again for reasons outside the project: from about 6.1 GB at
the start to 4.30 GB at 07:57Z, in bursts of up to about 250 MB a few minutes
apart, while this run's own outputs grew by tens of MB. The run therefore
closed early, at 07:57Z after entry 316, about 3.5 hours before its planned
11:25Z end, to keep a margin above the 3 GB minimum.

## December 19 automatic run (Claude job c33b6637)

The user asked for a six-hour automatic run from 2026-12-19T06:47Z, from
entry 316 / cursor 5163, without a push approval. Entries 317–374
(experiments 5163–5510) each passed capture, independent reader, model,
seal and fresh byte-exact replay. None is integrated:

- Drawing and display: range ring 409710, ring box 421CF0, sprite blit
  407D70, bitmap scale 408300, route draw 40D130, route pass 40D0B0, zoom fit
  409D80, page flip 402070, window present 401ED0, font text width 4305F0
  (a variant of the text width 4271A0 with the font from DWORD 496F90).
- Text: header word 426EB0, number text 40BC20, percent text 40BB60, print
  text 427030.
- DirectDraw glue: caps check 401950, surface lost 401D00, draw shutdown
  401820, DirectX error 401740, scan window 401FE0, flip wait 402310, video
  memory check 402340, display mode list callback 402390.
- Sound: buffer release 41A8C0, sound unload 41A590, slot sweep 41A900,
  sound stop 41A720, pause 41A790, play 41A7F0, pause all 41A840, resume all
  41A880, sound shutdown 41A4F0.
- Wave and RIFF files: chunk create 407050, chunk seek 406DC0, buffered
  chunk read 406E00, chunk copy 4072B0, RIFF chunk walker 4071E0, wave read
  open/close 406C30/406EC0, wave write open/close 406F00/4070F0, wave load
  407390, wave save 407490.
- Network DLL glue (MConnect): proc bind 438570, bind 4385D0, shutdown
  4387B0, the OnMplayer wrapper 4387E0, state setter 4389B0 and start
  4389F0, and the SetHost, SetSessionName, SetLanguage, SetMaxPlayers and
  SetMyPlayerName wrappers 438810/438840/438870/4388D0/4388A0.
- System and units: registry value reader 439060, slot insert 419B20, slot
  record clear 419AF0, grid release 4030B0, entry find 41C110.

Corrections, each kept as a fresh `R2` path with the stopped folders
retained as diagnostics: 5231R2 (the first model also range-checked a
native function pointer), 5247R2 (the capture's object page was read-only),
5284R2 (the first reader's Limits text was wrong) and 5409R2 (the harness
gave the region start as 8570 instead of the RVA 38570, so the capture
stopped on its identity check). Several harness and model compile errors
were caught by compile checks before staging. Reader 5470 (entry 368) is kept
as sealed, but its Limits text wrongly calls 42B940 covered; the entry
records the correction.

Free disk stayed above 100 GB, and the cleaner removed each entry's
extraction root and sealed native capture. The run closed at about 11:40Z,
before its planned 12:47Z end. Every remaining small target was either
trivial or too large for the time left (see Next steps).

## December 19 second automatic run (Claude job c33b6637)

The user asked for a four-hour automatic run from 2026-12-19T16:32Z, from
entry 374 / cursor 5511, without a push approval. Entries 375–393
(experiments 5511–5624) each passed capture, independent reader, model,
seal and fresh byte-exact replay. None is integrated:

- Sound and media: sound poll 41AF00, sound buffer create 41AD30, clip voice
  422320, CD probe 41FF30.
- Tables and maps: island load 42B0F0, frame refresh 42B270, grid marker
  409C40 (x87, with `_ftol` run in the loaded image).
- Files: mmio buffered write 407090 (six arguments), sequence file load
  402560 (fgets/strchr acting stubs and a data pin loaded by the model).
- DirectDraw, window and the application entry: DirectDraw init 4018E0,
  surface setup 4019A0, window create 401590, frame present 4020D0, palette
  create 402180, DirectDraw release 402200, colour match 4108E0, colour key
  set 4109C0 and WinMain 401360 (message loop with PeekMessageA/GetMessageA
  and surface Lock/Unlock delegates; the 4B000h-byte copy branch is
  unreachable and static only).
- Network DLL glue: MConnect MCInit wrapper 438760.

Corrections, all recorded in the private findings with the stopped folders
kept: the 5595 generator derivation failed on quoting (intermediates
regenerated) and its first reader shadowed the call index; 5601's first
study name GridMark collided with entry 274 and the generator's residue
check; 5607's first harness did not compile (a parameter named `cs`
shadowed a template local); WinMain capture 5619 stopped on a relocation
miscount (37 against 35) and 5619R2 on two seeds given as VAs instead of
RVAs, so the passing capture is 5619R3. The sealed WinMain scope text says
it has no direct callers; it is called from the CRT start 43A0C6, which the
entry records.

Free disk stayed at about 102 GB, and the cleaner removed each entry's
extraction root and sealed native capture. The run closed at about 18:45Z,
before its planned 20:32Z end: everything left in the triage scan is a bare
stub or register-argument asm that needs a new adapter (see Next steps).

## Private evidence since the last handoff

Entries 211–393 (experiments 4526–5624) were each completed through capture,
independent reader, model, seal and fresh byte-exact replay. None of them is
integrated into `src/`. Highlights by area:

- Front end and UI: purchase gate and button greying, side panel, fleet
  overview entry, radar map, zoom gauge, GDI text draw, text style, slot mark.
- Rendering primitives: draw queue push/sort, unit redraw, three byte-span
  scalers 408260/4082B0/4081C0.
- Units and targeting: range gates 418560 and 4186B0, own-side contact gate
  40CF80, id/target/nearest picks, cell scan/check, turn advance 4319F0,
  unit cues 4193B0/4184E0.
- Placement: grid mark 404970, site placement driver 404D80.
- Network: 2-byte to type-0x2D senders 424EF0..425500, MPlayNow and Mpsound
  DLL loaders and gates.
- System: shutdown frees, error/fatal reporting, volume, display-mode lookup
  402410.

Corrections recorded in the private handoff: reruns 4834R2, 4838R2 and
4895R2; draft 4892 dropped before capture; capture folder renamed at 4832;
two entries with weaker random seeding (documented, not rerun).

## Housekeeping on 2026-12-15

At the user's request, `outputs/Cleanup-20261215.txt` lists 239 removed
fresh-replay extraction folders under `build/` (29.81 GB): 41 new-format
(`Archive-Package.json`) and 198 older-format replay/recovery folders. Each
was created by a `Replay-*` or `Extract-*` script from sealed `outputs/*.zip`
archives that exist and passed a CRC test just before deletion; rerunning
that script recreates the folder. Kept: every `build/research*`, native
capture, reader, model, pin, sealed archive and record, the builds and
checkpoints, 86 `public-v*-proof` builds, study/focus/native builds without a
regenerating archive, and 51 replay-named folders without a verified archive.

Later the same day, at the user's request, the native captures that a sealed
archive already holds were removed: 725 of 1,170 `work/native-*` folders
(46.47 GB), listed in `outputs/Cleanup-Native-20261215.txt` and logged per
folder in `outputs/Cleanup-Auto.txt`. Each was held completely (same paths,
sizes and CRC-32) by one archive under `outputs/` that passed the CRC test and
its archive JSON SHA-256. The 445 that stay (27.9 GB) are either in no archive
(295, 14.2 GB, mostly older studies) or only partly held or changed after
sealing (150, 13.8 GB). A live round trip (`--restore`, recheck, remove) of
`native-zoom-step4196` passed.

The private helper `work/analysis-tools/Clean-Checkpoint.py` now runs after
every recorded milestone ([METHODOLOGY.md](../reverse-engineering/METHODOLOGY.md) section 7). It
removes the checkpoint's verified extraction root and every sealed native
capture. `--restore work/native-<name>` brings a capture back. Remaining disk
use of the workspace is about 130 GB; the largest areas:

| Area | Size |
| --- | --- |
| `work/native-*` | 27.9 GB (445 folders, not removable automatically) |
| `work/continuity*` | 25.8 GB (137 snapshots) |
| `build/research*` | 25.5 GB |
| `outputs/` | 15.9 GB |
| Proof builds | 8.2 GB |
| Candidate builds | 3.3 GB |

Reducing those needs a user decision; see the 2026-12-15 entries in
`outputs/Current-Status.txt`.

## Housekeeping on 2026-12-13

`outputs/Cleanup-20261213.txt` lists 315 removed folders (9.12 GB):
- 288 fresh-replay extraction folders under `build/` (regenerable from the
  retained sealed archives by rerunning their Replay scripts);
- the superseded `build/candidate-v0216`;
- 11 old `build/release-v01xx-candidate` folders;
- scratch compile folders.

No sealed archive, research build, native capture or record was removed.

## Next steps, in order

Pushing this docs-only checkpoint needs the user's approval; earlier approvals
do not carry over. Local commit and fast-forward main do not imply a push.

1. **Public integrations with a live consumer** (one per version,
   [METHODOLOGY.md](../reverse-engineering/METHODOLOGY.md) section 5):
   - Classic Fleet Configuration clicks against setup ship click 430F10.
   - Front-end screens 432490/432820/432BA0/432E80, hit test 430AB0 and menu
     loader 430820 against `SoloProgram`/`FleetProgram`.
   - Text width 4271A0 and the text queue against `PracticeUiFont`.
   - Classic grid drawing 40BCC0/40C4B0/40C620 against `ClassicGrid`.
2. **Composition**: run whole routines with their recovered callees instead
   of stubs. For example, slot cycle 41D2B0 with 41D240/41D0D0/41D080, or the
   site placement driver 404D80 with the grid mark 404970.
3. **Private milestones from the ledger's cursor.** Pick targets with
   `uncovered2.py` (19 functions / 19,649 bytes after entry 393, heuristic
   limits in PROGRESS); the private pipeline README lists skipped targets and
   why (DirectX/DirectSound/DirectInput COM, x87 grids, string/stdio glue, CD
   check). Not worth a milestone: 418020, 420160 and 4201E0 are a bare `ret`,
   407630 is a `jmp` to 41A4F0 (entry 336) and 4383D0 is an import thunk.
   The rest is register-argument asm that needs a new register-loading
   adapter (save ebx/esi/edi/ebp, load esi/edi from arguments, restore by
   esp only): the tile renderers 421F0A/421F23 (esi = tile stream, edi = a
   320-byte-pitch destination, jump table 448CA2 indexed by the unscaled tile
   byte, so the seeded stream must hold multiples of 4) and 433920/433AA5/
   433B2D/433B7D (the same shape plus VGA banking), then 437B8D, 437D3C,
   433C3D, 433CB9 and 433DAD, and the screen doublers 437F9B/437FDE/438026,
   which write about 300 KB. Check coverage before any target
   ([METHODOLOGY.md](../reverse-engineering/METHODOLOGY.md) section 3).
4. **Physical checks** stay with the user: display/DPI, audio and natural
   input acceptance.

## Handoff prompts

The current prompt for pasting into another LLM is public:
[HANDOFF-PROMPT.md](HANDOFF-PROMPT.md) (December 19, after entry 393). It links
the relevant documents, lists what changed since the previous prompt and ends
with the state check.

Earlier prompts are kept privately, one folder per date, as history:

- `outputs/LLM-Handoff-2026-12-13-R2/HANDOFF-PROMPT.txt`: the December 13 audit
  handoff at entry 276; final refs/outcome are in Git-Checkpoint's tail.
- `outputs/LLM-Handoff-2026-12-13/HANDOFF-PROMPT.txt`: earlier Claude-to-Codex
  audit request; preserved as history.
- `outputs/LLM-Handoff-2026-12-11/`: the Codex transfer prompt, guide and
  manifest at v0.214. Its kind-2 task was completed in checkpoint 3318.
- `outputs/OpenBShip-Manual-Reconstruction-Guide.pdf`: the original manual
  method (checkpoint 514).
