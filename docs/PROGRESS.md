# Reconstruction progress

Snapshot: December 12, 2026, public source v0.216. Update this page when a
milestone or integration changes coverage. Numbers are measurements with
stated limits, not a completion percentage of the game.

## Overall position

| Track | State |
| --- | --- |
| Playable | Classic battle is playable and repeatable from the original menu or Auto-place, with recovered menu/setup presentation, original media readers (PCX, SPH, PAT, clips, sound) and recorded opponent/placement rules. |
| Public Practice studies | Many bounded, separately opened studies (maps and deployment, movement and routes, service tasks, aircraft, AA and combat, clocks, selection, input and software UI). Each is a controlled comparison, not a running Practice battle. |
| Private bounded evidence | 210 numbered milestones since checkpoint 3318 (experiments up to 4525), each sealed and replayed byte-exactly, plus the earlier study evidence behind the README sections. |
| Not yet reconstructed | A naturally running Practice/campaign battle: the full AI loop, missions and tutorial orchestration, network play, original world rendering, natural input and frame scheduling, and active audio/media interplay. |

## Code coverage estimate

Measured over the supported `Bs.exe` code range 0x401000..0x4457C7
(about 280 KB). Functions are the 812 distinct `call` targets in that range;
a function's size runs to the next call target.

| Measure | Functions | Code bytes |
| --- | --- | --- |
| Named in `src/` (ported, or cited as a boundary) | 193 | 90,873 (32%) |
| Standalone private milestone (capture → replay) | 213 | 73,828 (26%) |
| Either | 312 of 812 (38%) | 126,077 (45%) |

Read this as an upper bound on touched code. An address named in `src/` is
often a documented boundary rather than a full port. A private milestone
covers only its recorded input domain with callees stubbed. Many functions are
C runtime or DirectX glue that need not be ported line by line. A measure
of fully integrated, caller-composed behavior would be much lower.

## Private milestones by subsystem (entries 1–210)

| Subsystem | Entries (examples) |
| --- | --- |
| Keyboard, mouse and selection input | 1–9 (raw keys, kind-2 island path, whole keyboard), 15–17, 43–47, 51–53, 152, 180 |
| Networking messages | 12, 21–26 (queue, 28 leaf builders, direct send, receive dispatcher, unit sync, session step), 143–144 |
| Application state machine and front end | 27–41 (menu selection, screen frames, script interpreter, driver, app states, frame bodies), 153–167 (setup clicks, put check, cursor cell map, menu loader, list/number/settings screens, hit test, menu actions) |
| Command panel UI | 98–107, 116–117 (button refresh, slot/tool/child/panel buttons, view buttons) |
| Rendering and text primitives | 11, 34, 42, 49–50, 129–140, 150–151, 168–179 (text queue, width, pixels, lines, rectangles, spans, clippers, PCX decoder, isometric outcode), 186, 192, 198 |
| Scenario setup and spawning | 54–93, 118–128, 145–149 (fleet records, reinforcement, dispatch targets, spawns, fleets, satellites, layout rotation, base build) |
| Unit AI, orders, targeting and weapons | 13–14, 18–20, 94–97, 108–115, 181–210 (fire queue, shots, slot launch, target position, queues, nearest/escort pick, order dispatch and step, group seek, target assign, member list/match/range, slot cycle/ready, member pick, engage dispatch) |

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
