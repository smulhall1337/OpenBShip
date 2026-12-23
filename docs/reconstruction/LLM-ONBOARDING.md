# OpenBShip: onboarding for LLM contributors

> **Reference only.** This page describes the paused C# reconstruction. Its plans and
> next steps no longer set the course: see the [current plan](../PLAN.md).

OpenBShip is an incremental reverse-engineering and modernization of
**Battleship: The Classic Naval Warfare Game (1997)** into C# for Windows x64.
Several LLMs (Codex, Claude and others) have worked on it in turn. This folder
is the shared, versioned contract that lets any of them resume without the
previous chat. Keep it current at every handoff.

## Read in this order

1. `AGENTS.md`, `README.md` and [STUDIES.md](../reverse-engineering/STUDIES.md): repository rules,
   build/launch and the relevant study sections ([VALIDATION.md](VALIDATION.md)
   for checks).
2. This file, then [HANDOFF.md](HANDOFF.md): the state ledger and resume point.
3. [METHODOLOGY.md](../reverse-engineering/METHODOLOGY.md): evidence, claims and integration.
4. [PROGRESS.md](PROGRESS.md): coverage and subsystem position.
5. Private continuity, if present (ignored by Git, only in the original
   workspace or a private transfer bundle):
   - `outputs/Current-Status.txt`: released and private status.
   - The latest `work/checkpoint-*-handoff.txt` (currently
     `work/checkpoint-3342-handoff.txt`): the numbered milestone list,
     technique notes, `Next numbers:` and next candidates.
   - `outputs/Private-Keyboard-Findings-v0214.txt` (detailed findings per
     milestone) and `outputs/Keyboard-Command-Coverage.txt`.

Reports contain historical plans as well as results. Distinguish instructions
from evidence, and never revive an expired time budget or automation run.
Current user instructions take precedence over saved process preferences.
For factual state, use observed files/refs and the newest explicit correction
in HANDOFF or the private tail; preserve and explain disagreements. Do not
silently pick between conflicting current instructions or discard later work.

## Public versus private material

| Location | Tracked | Contents |
| --- | --- | --- |
| `src/*.cs` | yes | Canonical maintained game source (one project, `FleetLab` namespace). |
| `scripts/`, `Setup.ps1`, `Build.ps1`, `Launch.cmd` | yes | Asset manifests, extraction, build and launch. |
| `docs/*.md` | yes | This shared LLM documentation. |
| `build/` | no | Generated runtimes (`build/current` is the user's game; keep its `UserData`), candidates, research builds. |
| `work/` | no | Analysis recipes (`work/analysis-tools/`, including the cleaner `Clean-Checkpoint.py`), native captures (sealed ones are removed automatically and restorable), readers, pinned data, handoffs. |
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

1. Run the state check below and compare it with the state ledger at the top
   of [HANDOFF.md](HANDOFF.md). Report every mismatch before changing
   anything; a mismatch usually means another contributor worked after the
   handoff, and their work wins. Never reset or discard later work.
2. Read [HANDOFF.md](HANDOFF.md) and the private handoff tail. Preserve any
   saved guided/automatic preference within the current user's authorized
   scope. With no active time allowance, complete one useful tested step and
   report. A saved mode or expired run does not start another timed run.
3. Use a separate worktree for source changes. Keep the user's `build/current`
   and settings untouched.

## State check

Read-only commands, run from the workspace root (`git` with
`-c safe.directory=<workspace>`; Python with `-I`):

| Check | Command | Compare with |
| --- | --- | --- |
| Branch, cleanliness, remote | `git status -sb`, `git log --oneline -3`, `git rev-parse main origin/main` | ledger rows `main`, `origin/main` |
| Actual remote (when reachable) | `git ls-remote --heads origin main` | `origin/main` is only a cached local ref; record remote verification time or unavailable |
| Worktrees and branches | `git worktree list`, `git branch -a` | ledger row "Open branches and worktrees" |
| Private resume point | find `^Next numbers:` in the handoff named by the ledger (exactly one match); read the last numbered entry and appended corrections | ledger row "Private resume point" |
| Latest replay | open the exact replay receipt named by that entry; compare archive SHA-256 with its archive JSON and handoff | the entry's PASS id; timestamps alone do not identify the current milestone |
| Runtime / source / candidate | compare runtime hash, README/source version, candidate scan hash and validation receipt | three separate ledger rows; no launch or rebuild required |
| Original identity | SHA-256 of `work/reference-rip/Bs.exe` | METHODOLOGY section 2 |
| Free disk | free space on the workspace drive; tail of `outputs/Cleanup-Auto.txt` | at least 3 GB before a milestone; post-checkpoint cleanup and restore in [METHODOLOGY.md](../reverse-engineering/METHODOLOGY.md) section 7 |

Retained scan/PASS records are historical receipts, not a fresh scan or test.
Record paths, hashes, commands and limits privately. A public checkout still
builds without private records, but original-code comparisons require their
specific archive/inputs and the supported original. Discover interpreter and
workspace paths afresh; frozen scripts may need a reviewed relocation recipe.

## Shared records and contributor identity

`outputs/Current-Status.txt` starts with a current summary naming **source**
(version/ref), **user runtime** (version/path/hash), **candidate** (path and
validation receipt), private resume point and pending publication/promotion.
Keep older release sections labeled historical; append corrections instead of
rewriting their evidence. A v0.214 runtime heading does not imply v0.214 source.

The private handoff owns the experiment cursor and detailed evidence.
`Run-Checkpoint-*.json`, when used, records a run's scope, closure and receipts;
it neither starts a new run nor replaces the handoff. `outputs/Git-Checkpoint.txt`
records exact post-commit refs and push outcome. A documentation-only audit
does not consume experiment numbers, bump the game version or require a game
build. Review all four shared docs; change only those needing correction.

Keep the configured Git author; do not change global identity or invent a
person's email. Use these commit trailers and the same identity in private
receipts: `LLM-Agent: <tool>`, `LLM-Model: <exact exposed model or not-exposed>`,
`LLM-Session: <job/chat id or explicitly local audit id>`. Existing
`Co-Authored-By` trailers remain valid history; they are optional for new work.

## Handoff protocol between LLMs and models

The state must not depend on any chat, job folder or model. At every handoff:

1. Finish applicable validation and private records (findings, coverage,
   status, numbered entry and exactly one cursor line). An audit without new
   reconstruction appends an unnumbered dated note and leaves the cursor.
   Index new helpers in the pipeline README (METHODOLOGY section 3).
2. Review all four docs. Update methodology/progress/onboarding as needed;
   write the HANDOFF ledger **last**, describing the state being left and
   separating pending actions from observed outcomes. Commit on a branch,
   check the main checkout is clean and unchanged, then fast-forward `main`.
   Record the resulting hash privately; do not make another docs commit just
   to insert its own hash. The handoff revision is the commit containing it.
   Push normally only under current user authorization. A request for
   approval overrides the standing auto-push preference until approval arrives;
   do not run the combined auto-push script while approval is pending.
3. Update the paste-ready prompt [HANDOFF-PROMPT.md](HANDOFF-PROMPT.md) for the
   next LLM. It links these files rather than repeating them, states what
   changed since the previous handoff, and ends with the expected first action
   (the state check). It is public: no game-derived evidence, personal paths or
   private file contents. Machine-specific detail can go in a fresh private
   `outputs/LLM-Handoff-<date>[-R2]/HANDOFF-PROMPT.txt`.
4. Use the contributor fields above. Record exact commit/push outcome in
   `outputs/Git-Checkpoint.txt` after Git operations, then recheck clean main,
   unchanged runtime/settings and the single private cursor. If push happens
   later, append its outcome; never report it as complete in advance.
5. Mark anything provisional as provisional: a prepared but uncaptured
   milestone, a pending push, a draft. Do not describe it as done.

## Finishing a session

Leave the next contributor able to resume without the chat:

Follow the handoff protocol above as the single finish procedure. For game
source changes, also apply METHODOLOGY section 5's candidate/version checks;
documentation-only changes need document/link/consistency checks instead.
Report exact file/launcher links, validation and limits, pending push/promotion,
and the next action. Keep static/bounded/public/physical claims separate.
Leave no necessary instruction only in chat.

## Conduct

- Do not publish or upload game-derived evidence, original assets,
  executables, settings or scratch work.
- Keep the accepted user-facing choices (cinematic background placement, 30%
  board-surface transparency during turn movies, the debug movie-skip option,
  existing key bindings, settings and saves).
- Educational exchanges with the user stay in chat; only technical findings,
  methods, evidence boundaries and resume addresses go into records.
- AI cinematic upscaling is stretch goal SG01, not a next task.
