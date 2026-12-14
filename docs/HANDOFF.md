# Current handoff

Updated: December 13, 2026 (Codex, model not-exposed; local audit ID
`codex-handoff-audit-20261213`), after Claude job c33b6637. Supersedes the
earlier December 13 ledger. Observed later work and explicit corrections in
this file/private handoff tail take precedence over older state reports;
current user instructions govern actions.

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
| Public source on `main` | v0.216; latest game-source commit `c7ae2c8`. Documentation through `48a24e4` plus this docs-only checkpoint. Exact final hash: Git-Checkpoint tail / commit containing this file. |
| `origin/main` | Actual GitHub and cached ref verified `48a24e4` at audit start. This docs checkpoint is local; normal push awaits current user approval. Recheck the Git-Checkpoint tail for a later outcome. |
| Open branches and worktrees | `codex/handoff-audit-20261213` is the docs branch fast-forwarded to `main` in the main checkout (no new worktree). The three retained Claude worktrees/branches remain merged history: `claude/handoff-refresh-1213` (`../yes-wt-docs1213`), `claude/keyboard-direction-composition` (`../yes-wt-v0215`), `claude/original-pcx-rle` (`../yes-wt-v0216`). |
| User runtime `build/current` | v0.214 (not replaced) |
| Tested candidate of `main` source | `build/candidate-v0216R2`: retained scan hash matches executable; historical `--self-check` 1019 passed / 0 failed. Neither scan nor executable tests rerun by this docs audit. |
| Private resume point | `work/checkpoint-3342-handoff.txt`, last entry **276**, `Next numbers: 4923+` |
| Prepared, not run | 4923: random site placer 4050B0 (`work/analysis-tools/OwnedSiteRandom4923.cs.txt`, generator in the pipeline folder) |
| Private pipeline helpers | `work/claude-pipeline-c33b6637/README-PIPELINE.txt` (December 13 update section) |
| Automation | None active. The last timed automatic run ended at entry 276 when free disk fell below 3.0 GB. |
| Working mode | Automatic when the user starts a timed run; otherwise complete one tested milestone and report. |
| Disk | About 12.1 GiB free at audit (exact bytes in private receipt), versus the older 16 GB estimate. Keep at least 3 GB free and budget capture/archive/replay growth before any milestone. |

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

## Private evidence since the last handoff

Entries 211–276 (experiments 4526–4922) were each completed through capture,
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

## Housekeeping on 2026-12-13

`outputs/Cleanup-20261213.txt` lists 315 removed folders (9.12 GB):
- 288 fresh-replay extraction folders under `build/` (regenerable from the
  retained sealed archives by rerunning their Replay scripts);
- the superseded `build/candidate-v0216`;
- 11 old `build/release-v01xx-candidate` folders;
- scratch compile folders.

No sealed archive, research build, native capture or record was removed.

## Next steps, in order

Publication of this docs-only checkpoint awaits user approval; local commit
and fast-forward main do not imply a push. Do not use the combined automatic
checkpoint/push script while approval is pending. No timed run is active.

1. **Public integrations with a live consumer** (one per version,
   [METHODOLOGY.md](METHODOLOGY.md) section 5):
   - Classic Fleet Configuration clicks against setup ship click 430F10.
   - Front-end screens 432490/432820/432BA0/432E80, hit test 430AB0 and menu
     loader 430820 against `SoloProgram`/`FleetProgram`.
   - Text width 4271A0 and the text queue against `PracticeUiFont`.
   - Classic grid drawing 40BCC0/40C4B0/40C620 against `ClassicGrid`.
2. **Composition**: run whole routines with their recovered callees instead
   of stubs. For example, slot cycle 41D2B0 with 41D240/41D0D0/41D080, or the
   site placement driver 404D80 with the grid mark 404970.
3. **Private milestones from 4923.** Run the prepared 4050B0 first. Then pick
   targets with `uncovered2.py`: current triage output is 109 functions /
   51,426 bytes, with the heuristic limits in PROGRESS; many are DirectX/sound
   glue or large drawing routines.
   Small remaining ones include 404BF0 and 40CCA0. The December 12 candidate
   list is superseded; check coverage before any target
   ([METHODOLOGY.md](METHODOLOGY.md) section 3).
4. **Physical checks** stay with the user: display/DPI, audio and natural
   input acceptance.

## Handoff prompts

Prompts for pasting into another LLM are kept privately, one folder per date:

- `outputs/LLM-Handoff-2026-12-13-R2/HANDOFF-PROMPT.txt`: current audit handoff,
  for the original workspace; final refs/outcome are in Git-Checkpoint's tail.
- `outputs/LLM-Handoff-2026-12-13/HANDOFF-PROMPT.txt`: earlier Claude-to-Codex
  audit request; preserved as history.
- `outputs/LLM-Handoff-2026-12-11/`: the Codex transfer prompt, guide and
  manifest at v0.214. Its kind-2 task was completed in checkpoint 3318.
- `outputs/OpenBShip-Manual-Reconstruction-Guide.pdf`: the original manual
  method (checkpoint 514).
