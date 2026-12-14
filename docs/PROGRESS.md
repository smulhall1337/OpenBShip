# Reconstruction progress

Snapshot: December 13, 2026, public source v0.216, private entries 1–276. Update this page when a
milestone or integration changes coverage. Numbers are measurements with
stated limits, not a completion percentage of the game.

## Overall position

| Track | State |
| --- | --- |
| Playable | Classic battle is playable and repeatable from the original menu or Auto-place, with recovered menu/setup presentation, original media readers (PCX, SPH, PAT, clips, sound) and recorded opponent/placement rules. |
| Public Practice studies | Many bounded, separately opened studies (maps and deployment, movement and routes, service tasks, aircraft, AA and combat, clocks, selection, input and software UI). Each is a controlled comparison, not a running Practice battle. |
| Private bounded evidence | 276 numbered milestones since checkpoint 3318 (experiments up to 4922), each sealed and replayed byte-exactly, plus the earlier study evidence behind the README sections. |
| Not yet reconstructed | A naturally running Practice/campaign battle: the full AI loop, missions and tutorial orchestration, network play, original world rendering, natural input and frame scheduling, and active audio/media interplay. |

## Code coverage estimate

Measured over the supported `Bs.exe` code range 0x401000..0x4457C7
(about 280 KB). Functions are the 812 distinct `call` targets in that range;
a function's size runs to the next call target.

| Measure | Functions | Code bytes |
| --- | --- | --- |
| Named in `src/` (ported, or cited as a boundary) | 193 | 90,873 (32%) |
| Standalone private milestone (capture → replay) | 277 | 82,852 (30%) |
| Either | 369 of 812 (45%) | 133,853 (48%) |

The December 13 Codex audit reproduces the table above. The historical
`progress.py` reads `yes-wt-v0216/src`, verified identical to `main/src` for
this measurement. Future runs must record the actual checkout/ref and script
identity, and check its absolute paths before reusing the figure.

The separate `uncovered2.py` triage scan now reports **109 functions / 51,426
bytes** below its 0x439000 cutoff, versus the earlier 110 / 51,586. It searches
all reader source text, including callees/boundaries, not just recovered
subjects. These are different heuristics, not complementary partitions or a
claim that another function was recovered. No milestone was added by the
audit. Inspect each candidate's evidence before choosing it. Many candidates
are DirectX, sound or file glue, or large drawing routines. The exact commands
and results are retained privately in `outputs/Cross-LLM-Audit-20261213.json`.

Read this as an upper bound on touched code. An address named in `src/` is
often a documented boundary rather than a full port. A private milestone
covers only its recorded input domain with callees stubbed. Many functions are
C runtime or DirectX glue that need not be ported line by line. A measure
of fully integrated, caller-composed behavior would be much lower.

## Private milestones by subsystem (entries 1–276)

| Subsystem | Entries (examples) |
| --- | --- |
| Keyboard, mouse and selection input | 1–9 (raw keys, kind-2 island path, whole keyboard), 15–17, 43–47, 51–53, 152, 180 |
| Networking messages and DLL glue | 12, 21–26 (queue, 28 leaf builders, direct send, receive dispatcher, unit sync, session step), 143–144, 226–236 (MPlayNow and Mpsound loaders, lookups and gates), 230–231, 241–242, 254–260 (unit position, word, pair, type-4/8/10/0x1F/0x2D and status senders) |
| Application state machine and front end | 27–41 (menu selection, screen frames, script interpreter, driver, app states, frame bodies), 153–167 (setup clicks, put check, cursor cell map, menu loader, list/number/settings screens, hit test, menu actions), 212–213 (purchase gate, button greying), 247, 262–266 (turn advance, side panel, fleet overview entry, radar map, zoom gauge) |
| Command panel UI | 98–107, 116–117 (button refresh, slot/tool/child/panel buttons, view buttons), 211, 238–240 |
| Rendering and text primitives | 11, 34, 42, 49–50, 129–140, 150–151, 168–179 (text queue, width, pixels, lines, rectangles, spans, clippers, PCX decoder, isometric outcode), 186, 192, 198, 214, 222–223 (unit redraw, draw queue push/sort), 237, 270–272 (byte-span scalers) |
| Scenario setup and spawning | 54–93, 118–128, 145–149 (fleet records, reinforcement, dispatch targets, spawns, fleets, satellites, layout rotation, base build), 274, 276 (grid mark, site placement driver) |
| Unit AI, orders, targeting and weapons | 13–14, 18–20, 94–97, 108–115, 181–210 (fire queue, shots, slot launch, target position, queues, nearest/escort pick, order dispatch and step, group seek, target assign, member list/match/range, slot cycle/ready, member pick, engage dispatch), 224–225, 243–246, 248–253, 261, 267–269, 273 (range and kind range gates, unit cues, contact gate) |
| System, audio, files and errors | 215–221 (file size, shutdown frees, error report, volume, channel volume, fatal sink, error boxes), 275 (display-mode lookup) |

## Public integrations of private milestones

| Version | Integration |
| --- | --- |
| v0.215 | Cached direction-key composition backend (4864 cases). |
| v0.216 | `OriginalPcxRle` (422D20) now decodes every PCX asset: 0xC0 is a literal and a final run may overshoot; 3000 native streams are checked portably. |

The other milestones remain private evidence. Several Practice modules already
port earlier recoveries of the same routines (for example the slot cycle
41D2B0, member/range lists 41BDA0/41BFB0, group seek 41E540 and order dispatch
41D9B0). The newer milestones re-derive them independently with broader
seeding and can widen those modules' supported domains.

## Next steps

See [HANDOFF.md](HANDOFF.md) for the ordered list. In short:

1. Integrate milestones that have a live consumer, one at a time, with
   portable goldens.
2. Compose recovered routines in caller order. For example, run the whole
   slot cycle 41D2B0 with its now-recovered callees 41D240, 41D0D0 and
   41D080 instead of stubs.
3. Continue private milestones from the handoff's next candidates.
4. Keep physical acceptance (display, audio, natural input) as separate,
   user-performed checks.
