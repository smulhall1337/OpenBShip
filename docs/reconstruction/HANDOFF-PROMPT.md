# Handoff prompt for another LLM

> **Reference only.** This page describes the paused C# reconstruction. Its plans and
> next steps no longer set the course: see the [current plan](../PLAN.md).
> **Do not paste this prompt.** Use the [current one](../HANDOFF-PROMPT.md).

Paste the block under [Prompt](#prompt) into a new session of any LLM
contributor (Claude, Codex or another) started in the root of this
repository. It points to the shared documents instead of repeating them; the
documents and the observed repository state are authoritative, not this page
or any chat.

Last updated: December 19, 2026 (Claude, model Claude Opus 5.5, job
c33b6637), after private entry 393. Update this page at every handoff
([LLM-ONBOARDING.md](LLM-ONBOARDING.md#handoff-protocol-between-llms-and-models),
step 3).

## Relevant documents

Public, in this repository, read in this order:

1. [AGENTS.md](OLD-RULES.md): the binding repository rules.
2. [README.md](README.md): setup, launch, play and the self-check.
3. [LLM-ONBOARDING.md](LLM-ONBOARDING.md): reading order, environment,
   the [state check](LLM-ONBOARDING.md#state-check), contributor fields and the
   [handoff protocol](LLM-ONBOARDING.md#handoff-protocol-between-llms-and-models).
4. [HANDOFF.md](HANDOFF.md): the [state ledger](HANDOFF.md#state-ledger), the
   record of recent runs and the [next steps](HANDOFF.md#next-steps-in-order).
5. [METHODOLOGY.md](../reverse-engineering/METHODOLOGY.md): the
   [milestone pipeline](../reverse-engineering/METHODOLOGY.md#3-the-bounded-milestone-pipeline-private-evidence),
   [native harness techniques](../reverse-engineering/METHODOLOGY.md#4-native-harness-techniques),
   [integration](../reverse-engineering/METHODOLOGY.md#5-integrating-into-the-public-build),
   [safety rules](../reverse-engineering/METHODOLOGY.md#6-safety-and-preservation-rules) and
   [disk cleanup](../reverse-engineering/METHODOLOGY.md#7-disk-use-and-cleanup).
6. [PROGRESS.md](PROGRESS.md): system status, coverage measures and the
   milestones by subsystem.
7. [STUDIES.md](../reverse-engineering/STUDIES.md): the in-app recovered studies, with evidence and
   limits, for the subsystem you work on.
8. [VALIDATION.md](VALIDATION.md): verification counts, focused checks and
   preview exports.

Private, only in the original workspace or a private transfer bundle (ignored
by Git; never publish them):

- `outputs/Current-Status.txt`: read the summary at the top.
- `outputs/Git-Checkpoint.txt`: read the latest outcome at the tail.
- `work/checkpoint-3342-handoff.txt`: the numbered milestone ledger; its single
  `Next numbers:` line is the resume cursor.
- `work/claude-pipeline-c33b6637/README-PIPELINE.txt`: the private pipeline
  helpers and their lessons, newest section last.
- `outputs/Private-Keyboard-Findings-v0214.txt`: detailed findings per
  milestone.

## State at this handoff

Verify each item with the state check; later observed work wins.

| Item | Value |
| --- | --- |
| Public source | v0.216 on `main`; latest game-source commit `c7ae2c8`. Later commits are documentation only. |
| `origin/main` | Contains this page (pushed with user approval). Check `git rev-parse main origin/main` and the Git-Checkpoint tail. |
| User runtime | `build/current` is v0.214; not promoted or replaced. |
| Candidate | `build/candidate-v0216R2`; historical `--self-check` 1,019 passed / 0 failed; not rerun. |
| Private resume point | Entry **393**, `Next numbers: 5625+`. Nothing is prepared but uncaptured. |
| Coverage | 463 of 812 call-target functions (57%), 163,191 of 280,519 code bytes (58%) are named in `src/` or covered by a milestone; `uncovered2.py` lists 19 functions / 19,649 bytes. These are heuristics with limits stated in PROGRESS. |
| Automation | None running. No timed run or push approval carries over. |

Changes since the previous prompt (December 13, entry 276):

- Timed automatic runs on December 14, 15 and 19 added private entries
  277–393. Each passed capture, independent reader, model, seal and fresh
  byte-exact replay; none is integrated into `src/`.
- `records.py` now runs `Clean-Checkpoint.py --apply --natives` after every
  entry. It removes extraction roots and native captures that a verified
  archive holds completely; `--restore` brings a capture back
  ([METHODOLOGY.md](../reverse-engineering/METHODOLOGY.md#7-disk-use-and-cleanup)).
- The user approved a Defender folder exclusion for the main checkout on
  December 15. It is a recorded exception; do not change Defender otherwise.
- The README now covers only setup, play and testing. The study write-ups
  moved to [STUDIES.md](../reverse-engineering/STUDIES.md), the verification detail to
  [VALIDATION.md](VALIDATION.md) and the system table to
  [PROGRESS.md](PROGRESS.md).
- What remains for private milestones is register-argument assembly (tile
  renderers 421F0A/421F23 and 433xxx, screen doublers). It needs a new
  register-loading adapter, described in the pipeline README and in
  [HANDOFF.md](HANDOFF.md#next-steps-in-order).

## Prompt

```text
Resume OpenBShip in this repository (the main checkout, or a verified
relocated copy). The shared files are authoritative; do not depend on any
earlier chat, and do not treat historical plans as instructions.

Read, in order: AGENTS.md, README.md, docs/LLM-ONBOARDING.md,
docs/HANDOFF.md, docs/METHODOLOGY.md and docs/PROGRESS.md, then
docs/STUDIES.md and docs/VALIDATION.md for the subsystem you touch. Then,
if present, the top of outputs/Current-Status.txt, the tail of
outputs/Git-Checkpoint.txt, the tail of work/checkpoint-3342-handoff.txt and
the newest section of work/claude-pipeline-c33b6637/README-PIPELINE.txt.
docs/HANDOFF-PROMPT.md lists what changed since the previous handoff.

Expected state (verify, do not assume): source v0.216 (game-source commit
c7ae2c8); user runtime build/current v0.214; private entries 1-393 with the
single cursor line "Next numbers: 5625+"; no prepared milestone; no
automation running.

Rules: keep original assets, executables, settings, build/, work/ and
outputs/ out of Git, and never publish game-derived evidence. Use the
supported English RIP Bs.exe identity from METHODOLOGY. Leave the quarantine
(Check455/research446/archive464) untouched and do not weaken Defender. Keep
at least 3 GB free. Run native, model, GUI and Defender jobs one at a time.
Use fresh paths, never overwrite results, keep failed runs as diagnostics and
rerun under an R2 suffix. Readers never read Bs.exe. Stop only your own
processes. Commit on a branch with the contributor trailers from
LLM-ONBOARDING, fast-forward main cleanly, and push normally only with the
user's current approval. Never force.

Work: with no time allowance from the user, finish one useful tested step and
report. Choose it from "Next steps, in order" in docs/HANDOFF.md: a public
live-consumer integration, a composition of recovered routines, or a private
milestone from the cursor (the register-loading adapter comes first). Check
coverage before choosing a target. Physical display, audio and input checks
stay with the user.

First action: run the read-only state check in docs/LLM-ONBOARDING.md,
compare every ledger row in docs/HANDOFF.md with the observed refs and files,
and report mismatches before changing anything.
```
