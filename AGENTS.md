# OpenBShip: rules for every agent

These rules bind Codex, Claude, Gemini and any other model. `CLAUDE.md` and
`GEMINI.md` only point here.

## Current work

The project runs the **original 1997 Battleship programs on modern Windows**,
using the user's own copy and only this project's own code.

1. Read [docs/HANDOFF.md](docs/HANDOFF.md) for the state, next step, commands and
   lessons, then [docs/PLAN.md](docs/PLAN.md) for the goal, rules and roadmap.
2. Open a topic page as needed: [compatibility](docs/ORIGINAL-GAME-COMPATIBILITY.md)
   or the [`wing32.dll` add-on](docs/WING32.md).
3. A new conversation or `continue` means the **Next step** in the handoff.

Rules:

- Never commit original game files, disc images, extracted data or pictures of
  the game.
- Never change the user's original copy. Hash it before testing, test on a
  playable copy under `work/compat-lab/`, and check the hashes afterwards.
- Add compatibility beside the game: settings, then a replacement library, then
  changes in memory at start. Never edit the game's files. Do not write
  replacement game code, new recovery milestones or routine-by-routine
  specifications.
- Check every screen's resolution after a test and put it back if the game left it
  changed.
- Keep the game's disc check. The RIP's `Bs.exe` is altered; do not build on it.
- Ask first before deleting anything, replacing files with links, running a test
  that takes over the screen, installing software, or **pushing**.
- Real-game tests run one at a time, for about a minute. Look at the pictures and
  the program's state; "still running" is not proof.
- Report what was seen, how often, and what is still a guess.
- Keep personal details, local user paths and credentials out of tracked files
  and web requests.
- Never weaken Windows Defender. Leave the Check455, research446 and archive464
  quarantine alone. Keep at least 3 GB of disk space free.
- `docs/` itself is for current work. Facts about the original programs go in
  `docs/reverse-engineering/`, with the program's name and hash.
- Update the documents, handoff included, in the same commit as the work. Record decisions and
  findings, not conversations. Run `pwsh -File scripts/Test-Docs.ps1`.

Code: `compat/` (add-ons, one folder each), `scripts/Build-Compat.ps1` (build and
test) and `scripts/Test-OriginalLaunch.ps1` (real-game test). Compiled output
goes to `build/compat/`.

## Reference: the paused C# reconstruction

`src/` stopped at v0.216 and private entry 393. Start with
[docs/reconstruction/README.md](docs/reconstruction/README.md) for the program and
[docs/reverse-engineering/README.md](docs/reverse-engineering/README.md) for the
findings. Do not resume it, delete it or rewrite its findings. About 11,300
private scripts and the sealed packages expect `src/`, `work/`, `build/` and
`outputs/` where they are, so leave those names and places alone.
