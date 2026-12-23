# Reconstruction progress

> **Reference only.** This page describes the paused C# reconstruction. Its plans and
> next steps no longer set the course: see the [current plan](../PLAN.md).

Snapshot: December 19, 2026, public source v0.216, private entries 1–393. Update this page when a
milestone or integration changes coverage. Numbers are measurements with
stated limits, not a completion percentage of the game.

## Overall position

| Track | State |
| --- | --- |
| Playable | Classic battle is playable and repeatable from the original menu or Auto-place, with recovered menu/setup presentation, original media readers (PCX, SPH, PAT, clips, sound) and recorded opponent/placement rules. |
| Public Practice studies | Many bounded, separately opened studies (maps and deployment, movement and routes, service tasks, aircraft, AA and combat, clocks, selection, input and software UI). Each is a controlled comparison, not a running Practice battle. |
| Private bounded evidence | 393 numbered milestones since checkpoint 3318 (experiments up to 5624), each sealed and replayed byte-exactly, plus the earlier study evidence behind the sections of [STUDIES.md](../reverse-engineering/STUDIES.md). |
| Not yet reconstructed | A naturally running Practice/campaign battle: the full AI loop, missions and tutorial orchestration, network play, original world rendering, natural input and frame scheduling, and active audio/media interplay. |

## System status and limits

| System | Current evidence and limits |
| --- | --- |
| Menus, setup and rendering | Runnable presentation using original assets and recovered rendering/text paths, with recorded source comparisons. Modern navigation, scaling, accessibility and input handling are deliberate choices. |
| Classic battle | Playable and repeatable. The reconstruction does not establish complete fidelity to every original mode, rule or orchestration path. |
| Resource and media formats | Maintained readers, pinned extraction manifests and reused original assets. Complete original media orchestration remains separate. |
| First Practice startup and movement | Bounded original comparisons for deployment, terrain, waypoint queues, collisions, fleet batches and carried scheduler state. Other maps and active secondary objects are not generally supported. |
| Aircraft and combat | Verified creation/modes, resources, available-home selection, return/docking, AA requests, launch, impacts, destruction and shared copied histories. A separate prepared yard recovers bounded admission/supply/return calls; general active supply, selected-aircraft UI transfer and complete attack tasks remain guarded or absent. |
| Full original application | Complete AI, missions/tutorial orchestration, network play and original input/application timing remain unfinished. A launched process or one passing study is not acceptance of a whole original battle. |

Source evidence uses the pinned executable identity given in the README. Native probes execute admitted original routines or documented instruction fragments in an owned image with imports fenced; source addresses, copied inputs and adapted endpoints are recorded privately. Complete pool comparisons establish the recorded profiles, not every possible game state. Modern diagnostic presets and schematic UI remain labeled separately from recovered behavior.

AI cinematic upscaling remains stretch goal **SG01**; no upscaled assets are installed.

## Code coverage estimate

Measured over the supported `Bs.exe` code range 0x401000..0x4457C7
(about 280 KB). Functions are the 812 distinct `call` targets in that range;
a function's size runs to the next call target.

| Measure | Functions | Code bytes |
| --- | --- | --- |
| Named in `src/` (ported, or cited as a boundary) | 193 | 90,873 (32%) |
| Standalone private milestone (capture → replay) | 380 | 115,134 (41%) |
| Either | 463 of 812 (57%) | 163,191 (58%) |

Measured December 19 by Claude job c33b6637 after entry 393 with the private
`progress-main.py`, a copy of the historical `progress.py` that reads the main
checkout's `src/` at `7dcc874` (source unchanged since `c7ae2c8`) instead of `yes-wt-v0216/src` (the code range,
call targets and milestone matching are unchanged). The earlier 369 / 133,853
figure was the December 13 audit's reproduction at entry 276. Future runs
must record the actual checkout/ref and script identity, and check its
absolute paths before reusing the figure.

The separate `uncovered2.py` triage scan now reports **19 functions / 19,649
bytes** below its 0x439000 cutoff (34 / 26,443 at entry 374; 75 / 37,221 at
entry 316; 109 / 51,426 at entry 276). It searches
all reader source text, including callees/boundaries, not just recovered
subjects. These are different heuristics, not complementary partitions or a
claim that another function was recovered. Inspect each candidate's evidence before choosing it. Many candidates
are DirectX, sound or file glue, or large drawing routines; the private
pipeline README lists the ones skipped and why.

Read this as an upper bound on touched code. An address named in `src/` is
often a documented boundary rather than a full port. A private milestone
covers only its recorded input domain with callees stubbed. Many functions are
C runtime or DirectX glue that need not be ported line by line. A measure
of fully integrated, caller-composed behavior would be much lower.

## Private milestones by subsystem (entries 1–393)

| Subsystem | Entries (examples) |
| --- | --- |
| Keyboard, mouse and selection input | 1–9 (raw keys, kind-2 island path, whole keyboard), 15–17, 43–47, 51–53, 152, 180 |
| Networking messages and DLL glue | 358–368 (MConnect proc bind, bind, OnMplayer wrapper, shutdown, five setter wrappers, OnMplayer state and start), 12, 21–26 (queue, 28 leaf builders, direct send, receive dispatcher, unit sync, session step), 143–144, 226–236 (MPlayNow and Mpsound loaders, lookups and gates), 230–231, 241–242, 254–260 (unit position, word, pair, type-4/8/10/0x1F/0x2D and status senders), 381 (MConnect MCInit wrapper) |
| Application state machine and front end | 27–41 (menu selection, screen frames, script interpreter, driver, app states, frame bodies), 153–167 (setup clicks, put check, cursor cell map, menu loader, list/number/settings screens, hit test, menu actions), 212–213 (purchase gate, button greying), 247, 262–266 (turn advance, side panel, fleet overview entry, radar map, zoom gauge), 284–285 (preferences writer and loader), 287, 291 (one-shot and stage gates), 295 (panel head), 314 (unit panel) |
| Command panel UI | 98–107, 116–117 (button refresh, slot/tool/child/panel buttons, view buttons), 211, 238–240 |
| Rendering and text primitives | 11, 34, 42, 49–50, 129–140, 150–151, 168–179 (text queue, width, pixels, lines, rectangles, spans, clippers, PCX decoder, isometric outcode), 186, 192, 198, 214, 222–223 (unit redraw, draw queue push/sort), 237, 270–272 (byte-span scalers), 279 (unit draw dispatch), 292 (line mark), 294 (view marks), 297 (clipped cell column), 317–327 (range ring, ring box, sprite blit, bitmap scale, route draw/pass, header word, zoom fit, number/percent/print text), 374 (font text width), 379–380 (island load, frame refresh), 390 (grid marker) |
| DirectDraw and window glue | 339–346 (caps check, surface lost, draw shutdown, DirectX error, scan window, flip wait, video memory check, display mode list callback), 352 (page flip), 357 (window present), 383–388 (DirectDraw init, surface setup, window create, frame present, palette create, DirectDraw release), 391–392 (colour match, colour key set), 393 (WinMain message loop) |
| Scenario setup and spawning | 54–93, 118–128, 145–149 (fleet records, reinforcement, dispatch targets, spawns, fleets, satellites, layout rotation, base build), 274, 276–278 (grid mark, site placement driver, random site placer, site setup), 290 (cargo move), 298 (fleet split), 315 (nearest own block), 316 (dispatch pass), 370–373 (slot insert, slot record clear, grid release, entry find) |
| Unit AI, orders, targeting and weapons | 13–14, 18–20, 94–97, 108–115, 181–210 (fire queue, shots, slot launch, target position, queues, nearest/escort pick, order dispatch and step, group seek, target assign, member list/match/range, slot cycle/ready, member pick, engage dispatch), 224–225, 243–246, 248–253, 261, 267–269, 273 (range and kind range gates, unit cues, contact gate), 280, 283 (cue repeat, cue route), 286 (unit focus), 288–289 (order gate, box notify), 293 (sight scan), 296 (side defeat check), 299–302 (side out, side end, ship sunk, sink cue), 307–312 (salvo hit, hit report, score shift, hit cue, shot landing, miss cue) |
| System, audio, files and errors | 215–221 (file size, shutdown frees, error report, volume, channel volume, fatal sink, error boxes), 275 (display-mode lookup), 281–282 (text-file line and data file loaders), 303 (pattern load), 304–306 (pattern read, text split, version text), 313 (palette load), 328–336 (sound buffer release, unload, slot sweep, stop, pause, play, pause/resume all, shutdown), 337–338, 347–351, 353–356 (wave/RIFF chunk create, seek, read, copy, walk; wave read/write open and close, load, save), 369 (registry value reader), 375–378 (sound poll, sound buffer create, clip voice, CD probe), 382 (mmio buffered write), 389 (sequence file load) |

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
