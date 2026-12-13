# Current handoff

Updated: December 12, 2026 (Claude session; supersedes the December 11 LLM
handoff prompt for public state). The private technical resume point is the
tail of `work/checkpoint-3342-handoff.txt` (`Next numbers: 4526+`).

## Public state

- Source **v0.216** on `main`: v0.215 (cached direction composition, merged by
  fast-forward from `claude/keyboard-direction-composition`) plus v0.216
  (recovered PCX decoder) and this `docs/` folder.
- Remote: `https://github.com/smulhall1337/OpenBShip.git`. If `main` is ahead
  of `origin/main`, the push is pending the user's approval or credentials;
  push normally (no force).
- The user's runtime `build/current` was not replaced. The tested candidate
  built from the committed source is `build/candidate-v0216R2`
  (Defender-scanned, `--self-check` 1019 passed / 0 failed; previews compared
  in `build/preview-compare-v0216/Compare.txt`). To promote, close the game
  and run `Build.ps1` from the updated `main` checkout.

## What v0.216 changed

`src/OriginalPcxRle.cs` ports the recovered run-length decoder 422D20 and
`Assets.Pcx` now uses it for every PCX image. The original treats 0xC0 as a
literal pixel and lets a final run write up to 0x3E bytes past the requested
length; the previous modern decoder rejected both. Files that loaded before
decode identically. `OriginalPcxRleChecks` regenerates the 3000 seeded native
streams of experiment 4328R3 and matches independently derived input,
destination and path-count digests; a second group pins eight strict
boundaries. The Validation PCX bounds check was updated to the recovered
contract.

## Next steps, in order

1. **Push `main`** if it is still ahead of `origin/main`.
2. **Public integrations with a live consumer** (one per version, METHODOLOGY
   section 5):
   - Classic Fleet Configuration clicks: compare `FleetSetup` with setup ship
     click 430F10 (pick-up, put, drop outside the block with cost refund
     `44E790[k]`). The Classic validator already matches put check 431330 in
     mode 0x14 (overlap only).
   - Front-end screens: list/number/settings screens 432490/432820/432BA0/
     432E80, hit test 430AB0, menu loader 430820 and actions 4321B0..43235E
     against `SoloProgram`/`FleetProgram`.
   - Text: width 4271A0 and the text queue 427290/427410/427230/427250
     against `PracticeUiFont`.
   - Classic grid drawing: grid frame 40BCC0, cell marks 40C4B0/40C620 and
     filled cells 4211A0/420F00/420FC0 against `ClassicGrid` and
     `ClassicCellRaster`.
3. **Composition**: run whole routines with their recovered callees instead
   of stubs, starting with slot cycle 41D2B0 → slot ready 41D240, member pick
   41D0D0, engage dispatch 41D080. Then widen `PracticeFleetMemberPreparation`
   and `PracticeFleetMemberCellRequests` where the new evidence covers more.
4. **Private milestones** from 4526: the engage routines 41CC90, 41CE10 and
   41CFC0 (a 10×10 grid loop calling 41C7F0/41C7A0); 41D810 (random retry loop,
   bound the seeding); 41DA70 (large); 429DD0; 425560 (needs capture of the
   12-byte stack message passed to 426BA0); 41EB00; 428580; 4158C0; 421840;
   433991/4339C2; 433A40..433B7D; 420BE0; 4201F0; 427300/427480; 42D400.
   Check coverage first (METHODOLOGY section 3).
5. **Physical checks** stay with the user: display/DPI, audio and natural
   input acceptance.

## Earlier LLM handoffs

- `outputs/LLM-Handoff-2026-12-11/` (private): Codex transfer prompt, guide and
  manifest at v0.214. Its "kind-2 island" task was completed in private
  milestones 1–9 of checkpoint 3318.
- `outputs/OpenBShip-Manual-Reconstruction-Guide.pdf` (private, checkpoint
  514): the original manual worktree, test-before-edit and two-track method.
These remain consistent with [METHODOLOGY.md](METHODOLOGY.md); where they
disagree on current state, this file and the latest private handoff win.
