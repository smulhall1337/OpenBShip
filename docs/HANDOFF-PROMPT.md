# Handoff prompt for another LLM

Paste the block below into a new session of any LLM agent (Codex, Claude, Gemini or
another) opened in this repository's root. It points to the shared documents, which
win if they disagree with it. Checked 24 December 2026.

The agent reads these, in this order:

1. [AGENTS.md](../AGENTS.md): the rules
2. [HANDOFF.md](HANDOFF.md): state, next step, commands, local folders, lessons
3. [PLAN.md](PLAN.md): goal, roadmap, [phase 2](PLAN.md#phase-2-in-detail), decisions
4. As needed: [compatibility](ORIGINAL-GAME-COMPATIBILITY.md),
   [`wing32.dll`](WING32.md), [facts about the programs](reverse-engineering/ORIGINAL-PROGRAMS.md)

## Prompt

```text
Continue OpenBShip in this repository.

GOAL
Let people who own Battleship: The Classic Naval Warfare Game (Hasbro
Interactive, 1997) play the ORIGINAL programs on current Windows. Users bring
their own copy. This project contains only its own code: a setup tool and
launcher, graphics settings, controller support and fixes for faults. The disc
holds two games, Ultimate Battleship (Bs.exe) and Classic Battleship
(BShip.Exe), and a launcher.

An earlier plan to rebuild the game in C# is stopped. src/, docs/reconstruction/
and most of docs/reverse-engineering/ are reference. Do not resume that work, and
do not follow the plans, rules or prompts in docs/reconstruction/. Do not write
replacement game code or routine-by-routine specifications. If a request belongs
to the old work, say so and suggest what would serve the new goal.

READ FIRST, IN ORDER
1. AGENTS.md: the rules. They bind you.
2. docs/HANDOFF.md: state, next step, commands, local folders and lessons.
3. docs/PLAN.md: roadmap, "Phase 2 in detail" and decisions.
Open docs/ORIGINAL-GAME-COMPATIBILITY.md, docs/WING32.md and
docs/reverse-engineering/ORIGINAL-PROGRAMS.md when the task needs them.

STATE ON 24 DECEMBER 2026 (check it, do not assume it)
- Ultimate, from the disc, works with cnc-ddraw 7.1.0.0: menus, a practice
  mission, orders, missiles, sound, clean close (7 of 7 runs).
- Classic works with our wing32.dll: battles, sound, a second battle, clean close
  (4 of 4 runs of 90 to 100 seconds). Its crash came from memory it uses after
  freeing it; wing32.dll guards that.
- One full Classic battle ended in a computer victory at 375.2 seconds and
  returned to the main menu. Classic's Quit reported that it could not start
  the disc launcher. After acknowledging the warning it exited with code 0.
  OpenBShip restored both display modes and the registry snapshots matched.
- Not tested: a completed Ultimate mission, a Classic victory, an unbroken
  hour, saves, multiplayer, a second PC, the disc launcher's own menu.
- Setup checks the pinned disc and three programs and makes a verified copy
  with cnc-ddraw and our wing32.dll. Our launcher and 32-bit settings helper
  passed 20 checks in the desktop account. Ultimate and Classic each started
  once from the prepared folder and closed with both displays back at their
  initial modes. The Ultimate repeat preserved all six prior per-user values
  and both displays. Classic's repeat with the corrected disc paths went
  straight into battle without the CD movie warning. Both registry snapshots
  and both display modes matched afterward. Controller support is still to do.

NEXT STEP
Play a longer Ultimate mission through the launcher. Follow docs/HANDOFF.md
for the setup, launcher and test commands. Ask before the run. Check mission
progress and the return to the menu. Keep the registry snapshots and every
display mode.

RULES THAT ARE EASY TO BREAK
- Ask the user first before: deleting anything, replacing files with links,
  running a game (it takes over the screen), installing software, or pushing.
  Earlier approvals are used up and do not carry over to you.
- Never commit game files, disc images, extracted data or pictures of the game.
  Never put personal details, local user paths or credentials in tracked files or
  web requests.
- Never change the user's original copy or edit the game's files. Work on the
  playable copy in work/compat-lab/. Fix faults beside the game: settings, then a
  replacement library, then changes in memory at start.
- Keep the disc check. The RIP copy's Bs.exe is altered; do not build on it.
- work/reverse-engineering/research.tar.zst is the only copy of the old research.
  Never delete or replace it.
- Leave the quarantined build/research446, work/defender-463 and
  outputs/Battleship-Startup-464.zip alone. Never weaken Windows Defender. Keep at
  least 3 GB of disk space free.

HOW TO WORK
- For each problem: reproduce it, measure until the cause is known, make the
  smallest add-on or setting that fixes it, and test it without the game,
  failures included. Then test it in the real game with approval: one run at a
  time, about a minute each. Look at the pictures; "still running" is not proof.
  Afterwards check every screen's resolution.
- Ask the user to try what a script cannot judge, such as sound and feel.
- Commit each finished step on compat/original-on-modern-windows, with the
  documents updated in the same commit. After approval to push, fast-forward main
  to it and push both. Never force.
- Keep docs/HANDOFF.md and docs/HANDOFF-PROMPT.md true. Record decisions and
  findings, not conversations.
- End each report with what you did, what you checked, what is not tested, and any
  decision you need. Say what you saw, how often, and what is still a guess.

FIRST ACTIONS
1. Read the three documents.
2. Check the state: git status, git log -5, and whether work/compat-lab/ exists. It
   is not in Git. Without it you can write and test the add-ons and the setup tool
   but cannot run the games.
3. Run: pwsh -File scripts/Test-Docs.ps1
   and:  pwsh -File scripts/Build-Compat.ps1
   Expected: 0 problems; 29, 78 and 17 checks with 0 failed. If the compiler is
   missing, -GetCompiler downloads it (about 100 MB, checked by hash). Ask first.
4. Report any difference from the documents, then start the next step.
```
