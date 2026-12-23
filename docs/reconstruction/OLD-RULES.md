# Old rules of the reconstruction

> **Not in force.** These were the repository rules until 23 December 2026. The current
> rules are in the root `AGENTS.md`. In particular, nothing is pushed automatically any more.
> Paths below are the old ones; the [documentation map](../README.md) shows the new places.

## Project continuity

Read `README.md` (setup, play and testing) and `docs/STUDIES.md` (the recovered
studies) before resuming. `src/` is the canonical current game source;
`scripts/` and the root setup/build/launch scripts reproduce its runnable build.
Keep generated files under ignored `build/`. Do not add original game assets,
executables, user settings, historical builds or research artifacts to Git.

If present locally, read `outputs/Current-Status.txt` and the latest
`work/checkpoint-*-handoff.txt` for reconstruction evidence and pending work.
These private comparison records are optional for building a fresh checkout.

Any LLM contributor (Codex, Claude or other) starts with
`docs/LLM-ONBOARDING.md`, then `docs/METHODOLOGY.md` (shared evidence
pipeline and integration shape), `docs/PROGRESS.md` (overall position) and
`docs/HANDOFF.md` (current public state and next steps). Keep those four
files current at every handoff; they are tracked and contain no
game-derived evidence.

User preference, updated November 9, 2026: automatically commit and push after each completed, tested checkpoint. Use a message describing the completed work. Include authorized pending project work; keep generated media, binaries, settings and scratch files excluded through the repository rules. Push the current branch to `origin` at `https://github.com/smulhall1337/OpenBShip.git` using a normal push, without force. Record the resulting commit and push outcome in the ignored local `outputs/Git-Checkpoint.txt`. If a push fails, preserve the local commit and report the failure; do not overwrite remote history.
