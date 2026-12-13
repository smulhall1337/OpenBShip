# OpenBShip: onboarding for LLM contributors

OpenBShip is an incremental reverse-engineering and modernization of
**Battleship: The Classic Naval Warfare Game (1997)** into C# for Windows x64.
Several LLMs (Codex, Claude and others) have worked on it in turn. This folder
is the shared, versioned contract that lets any of them resume without the
previous chat. Keep it current at every handoff.

## Read in this order

1. `AGENTS.md`: repository rules and the user's commit/push preference.
2. This file, then [METHODOLOGY.md](METHODOLOGY.md): the evidence pipeline,
   claim vocabulary and integration shape.
3. [PROGRESS.md](PROGRESS.md): how far the reconstruction is, by subsystem.
4. [HANDOFF.md](HANDOFF.md): the current public state and the exact next
   steps.
5. `README.md`: build, launch, playing, validation and the subsystem sections
   relevant to your task.
6. Private continuity, if present (ignored by Git, only in the original
   workspace or a private transfer bundle):
   - `outputs/Current-Status.txt`: released and private status.
   - The latest `work/checkpoint-*-handoff.txt` (currently
     `work/checkpoint-3342-handoff.txt`): the numbered milestone list,
     technique notes, `Next numbers:` and next candidates.
   - `outputs/Private-Keyboard-Findings-v0214.txt` (detailed findings per
     milestone) and `outputs/Keyboard-Command-Coverage.txt`.

Reports contain historical plans as well as results. Distinguish instructions
from evidence, and never revive an expired time budget or automation run.

## Public versus private material

| Location | Tracked | Contents |
| --- | --- | --- |
| `src/*.cs` | yes | Canonical maintained game source (one project, `FleetLab` namespace). |
| `scripts/`, `Setup.ps1`, `Build.ps1`, `Launch.cmd` | yes | Asset manifests, extraction, build and launch. |
| `docs/*.md` | yes | This shared LLM documentation. |
| `build/` | no | Generated runtimes (`build/current` is the user's game; keep its `UserData`), candidates, research builds. |
| `work/` | no | Analysis recipes (`work/analysis-tools/`), native captures, readers, pinned data, handoffs. |
| `outputs/` | no | Status, findings, sealed recovery archives, guides. |

The allowlist in `.gitignore` and the path check in
`Complete-Git-Checkpoint.ps1` enforce this. Do not force-add ignored files.

## Environment

- Windows x64, Git, and the .NET Framework 4.x compiler at
  `%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe`. The game and models
  are x64; native original-code harnesses are x86.
- Python 3.12+ is used only for private analysis. Discover the interpreter
  locally and run it with `-I`. Absolute paths in old reports (for example a
  Codex runtime under `WindowsApps`) are provenance, not configuration.
- Git commands use `-c safe.directory=<workspace>`; never change the global
  Git configuration.
- The user supplies the original game folder; `Setup.ps1 -OriginalRoot` copies
  and verifies the assets and builds `build/current`.

If your tooling cannot run Windows programs or reach the filesystem, say so,
and ask only for the specific files or runs you need.

## Starting a session

1. Check `git status` and `git log` on `main` and any open `claude/` or
   `codex/` branches. Never reset or discard later work.
2. Read [HANDOFF.md](HANDOFF.md) and the private handoff tail. Note the
   working mode: **automatic** (continue milestones without questions) or
   **guided** (ask before explaining a new block). A new chat keeps the
   saved mode; only the user switches it.
3. Use a separate worktree for source changes. Keep the user's `build/current`
   and settings untouched.

## Finishing a session

Leave the next contributor able to resume without the chat:

1. Private evidence: findings, coverage, status and the numbered handoff entry
   with `Next numbers:` (see METHODOLOGY section 3).
2. Public changes: tested candidate, README and version updated, commit on a
   branch, fast-forward `main`, normal push. Record the outcome in
   `outputs/Git-Checkpoint.txt`.
3. Update [HANDOFF.md](HANDOFF.md) (public state, pending actions, next
   steps) and [PROGRESS.md](PROGRESS.md) when coverage changes.
4. Report what was done, where it lives, what was validated and what remains,
   with the static/bounded/public/physical distinction.

## Conduct

- Do not publish or upload game-derived evidence, original assets,
  executables, settings or scratch work.
- Keep the accepted user-facing choices (cinematic background placement, 30%
  board-surface transparency during turn movies, the debug movie-skip option,
  existing key bindings, settings and saves).
- Educational exchanges with the user stay in chat; only technical findings,
  methods, evidence boundaries and resume addresses go into records.
- AI cinematic upscaling is stretch goal SG01, not a next task.
