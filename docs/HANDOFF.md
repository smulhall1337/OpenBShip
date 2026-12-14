# Current handoff

Updated: December 13, 2026 (Claude, job c33b6637). Supersedes the December 12
version. Where an older report disagrees on current state, this file and the
tail of the private handoff win.

## State ledger

Every handoff updates this table first. A contributor starting a session
checks each row against the workspace (commands in
[LLM-ONBOARDING.md](LLM-ONBOARDING.md#state-check)) and reports any mismatch
before doing anything else.

| Item | Value at this handoff |
| --- | --- |
| Public source on `main` | v0.216 (722cc99) plus this documentation commit |
| `origin/main` | 722cc99. The documentation commit is pending a normal push (user approval). |
| Open branches and worktrees | `claude/handoff-refresh-1213` (this commit, `../yes-wt-docs1213`). `claude/keyboard-direction-composition` (`../yes-wt-v0215`) and `claude/original-pcx-rle` (`../yes-wt-v0216`) are merged into `main` and kept only as history. |
| User runtime `build/current` | v0.214 (not replaced) |
| Tested candidate of `main` source | `build/candidate-v0216R2` (Defender-scanned, `--self-check` 1019 passed / 0 failed) |
| Private resume point | `work/checkpoint-3342-handoff.txt`, last entry **276**, `Next numbers: 4923+` |
| Prepared, not run | 4923: random site placer 4050B0 (`work/analysis-tools/OwnedSiteRandom4923.cs.txt`, generator in the pipeline folder) |
| Private pipeline helpers | `work/claude-pipeline-c33b6637/README-PIPELINE.txt` (December 13 update section) |
| Automation | None active. The last timed automatic run ended at entry 276 when free disk fell below 3.0 GB. |
| Working mode | Automatic when the user starts a timed run; otherwise complete one tested milestone and report. |
| Disk | Keep at least 3 GB free before a milestone (a milestone adds about 10 MB). The 2026-12-13 cleanup restored about 9 GB; 16 GB free at this handoff. |

## Public state

- `main` holds v0.215 (cached direction composition), v0.216 (recovered PCX
  decoder 422D20) and `docs/`. Remote:
  `https://github.com/smulhall1337/OpenBShip.git`. Push normally, never force.
- To promote v0.216 for the user: close the game, then run `Build.ps1` from
  the `main` checkout. Keep `build/current/UserData`.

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

1. **Push** the documentation commit after the user approves.
2. **Public integrations with a live consumer** (one per version,
   [METHODOLOGY.md](METHODOLOGY.md) section 5):
   - Classic Fleet Configuration clicks against setup ship click 430F10.
   - Front-end screens 432490/432820/432BA0/432E80, hit test 430AB0 and menu
     loader 430820 against `SoloProgram`/`FleetProgram`.
   - Text width 4271A0 and the text queue against `PracticeUiFont`.
   - Classic grid drawing 40BCC0/40C4B0/40C620 against `ClassicGrid`.
3. **Composition**: run whole routines with their recovered callees instead
   of stubs. For example, slot cycle 41D2B0 with 41D240/41D0D0/41D080, or the
   site placement driver 404D80 with the grid mark 404970.
4. **Private milestones from 4923.** Run the prepared 4050B0 first. Then pick
   targets with `uncovered2.py`: 110 uncovered non-runtime functions,
   51,586 bytes, many of them DirectX/sound glue or large drawing routines.
   Small remaining ones include 404BF0 and 40CCA0. The December 12 candidate
   list is superseded; check coverage before any target
   ([METHODOLOGY.md](METHODOLOGY.md) section 3).
5. **Physical checks** stay with the user: display/DPI, audio and natural
   input acceptance.

## Handoff prompts

Prompts for pasting into another LLM are kept privately, one folder per date:

- `outputs/LLM-Handoff-2026-12-13/HANDOFF-PROMPT.txt`: current, for resuming
  in the original workspace.
- `outputs/LLM-Handoff-2026-12-11/`: the Codex transfer prompt, guide and
  manifest at v0.214. Its kind-2 task was completed in checkpoint 3318.
- `outputs/OpenBShip-Manual-Reconstruction-Guide.pdf`: the original manual
  method (checkpoint 514).
