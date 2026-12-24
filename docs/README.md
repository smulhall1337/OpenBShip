# Documentation map

## Current work: the original games on modern Windows

1. [Handoff](HANDOFF.md): state, next step, commands, local folders and lessons.
   Start here to continue the work.
2. [Plan](PLAN.md): goal, rules, roadmap, decisions and pinned downloads.
3. [Handoff prompt](HANDOFF-PROMPT.md): text to paste into a new session of any LLM.
4. [Compatibility](ORIGINAL-GAME-COMPATIBILITY.md): what each original program
   needs and how it behaves.
5. [`wing32.dll` add-on](WING32.md): the library Classic Battleship and the
   launcher need.
6. [Where the project stood](PROJECT-ANALYSIS.md) when its goal changed.

## Reference

| Folder | Contents |
| --- | --- |
| [reverse-engineering/](reverse-engineering/README.md) | Facts about the original programs, and the methods used to find them |
| [reconstruction/](reconstruction/README.md) | The paused C# program: building, playing, tests, progress and its old handoffs |

## Where new pages go

- Needed for the current work: this folder.
- A fact about an original program: `reverse-engineering/`, with the program's
  name and hash.
- Nothing new belongs in `reconstruction/` unless that code changes.

## Moved on 23 December 2026

| Old path | New path |
| --- | --- |
| `README.md` | [docs/reconstruction/README.md](reconstruction/README.md) |
| `AGENTS.md` | [docs/reconstruction/OLD-RULES.md](reconstruction/OLD-RULES.md) |
| `docs/HANDOFF.md` | [docs/reconstruction/HANDOFF.md](reconstruction/HANDOFF.md) |
| `docs/HANDOFF-PROMPT.md` | [docs/reconstruction/HANDOFF-PROMPT.md](reconstruction/HANDOFF-PROMPT.md) |
| `docs/LLM-ONBOARDING.md` | [docs/reconstruction/LLM-ONBOARDING.md](reconstruction/LLM-ONBOARDING.md) |
| `docs/PROGRESS.md` | [docs/reconstruction/PROGRESS.md](reconstruction/PROGRESS.md) |
| `docs/VALIDATION.md` | [docs/reconstruction/VALIDATION.md](reconstruction/VALIDATION.md) |
| `docs/METHODOLOGY.md` | [docs/reverse-engineering/METHODOLOGY.md](reverse-engineering/METHODOLOGY.md) |
| `docs/STUDIES.md` | [docs/reverse-engineering/STUDIES.md](reverse-engineering/STUDIES.md) |
| `Setup.ps1`, `Build.ps1`, `Launch.cmd` | `scripts/reconstruction/` |

`README.md`, `AGENTS.md`, `docs/HANDOFF.md` and `docs/HANDOFF-PROMPT.md` now hold new
pages for the current work. Private notes written before this date mean the old ones.
