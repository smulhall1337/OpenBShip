# OpenBShip

A partial C# reconstruction of **Battleship: The Classic Naval Warfare Game (1997)** for modern Windows x64. Current source: **v0.216**.

The project has a playable Classic battle, recovered menu and setup presentation, original media readers, and separate studies of recovered Practice systems. The studies include aircraft flight and AA on a supplied clock, plus a copied original installation with explicit recovery steps, inventory lookup and a separate prepared yard admission/supply/return study. Aircraft viewing includes a copied AWACS airfield, an optional recovered request-phase gate and bounded playback.

Original assets and executables are **not included**. This is an incremental reconstruction, with explicit limits on the original behavior established so far.

## Build and launch

Requires Windows x64, Git, and the .NET Framework 4.x compiler at `%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe`. No additional game engine or package manager is needed.

Supply an extracted English game folder containing `Bs.exe`, `GRAPHICS`, `LWEBS`, `HWEBS` and `SFX`:

```powershell
git clone https://github.com/smulhall1337/OpenBShip.git
cd OpenBShip
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Setup.ps1 -OriginalRoot "C:\Games\Battleship"
.\Launch.cmd
```

Replace `C:\Games\Battleship` with your extracted game folder. Setup copies and verifies 1,614 assets, including the 121 supplied SCN maps and WORLDDOM.FLT, extracts 50 runtime resources, and builds `build\current\BattleshipLab.exe`. It preserves the supplied files. The rebuild does not require an ISO mount, original installer, registry changes or administrator setup.

The supported RIP executable is **397,824 bytes**, SHA-256:

```text
B9A8AEFD1E5CED839670DF69B47C596175F38A3C99E33E584FFDD32D2006A569
```

The disc installer contains a different, unsupported 401,408-byte `Bs.exe` and a separate `BShip.Exe`. Their code and data layouts differ; addresses and extracted tables must not be transferred between builds.

After setup, double-click **Launch.cmd**. To rebuild edited source:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Build.ps1
```

After updating from v0.205 or earlier, rerun Setup to copy ICONS01.SPH for the new roster study. After updating from v0.201 or earlier, rerun Setup to copy BIGICONS.SPH, NEWRAD.SPH and MENUBOX.SPH and extract the three additional command UI tables. Close that build before rebuilding it; Build does not terminate games. After updating from v0.180 or earlier, rerun Setup to extract the additional scenario policy table. After updating from v0.144 or earlier, rerun Setup to copy the newly used WORLDDOM.FLT asset. Updates from v0.138 or earlier also need all 50 runtime resources, including the additional reinforcement units and bank-five templates. Build only compiles source. It generates `build/current/compile.rsp` so long checkout paths do not overflow the Windows compiler command line.

Settings and saved battles live in **`build\current\UserData`**. Preserve that folder when cleaning or moving the workspace. Only `build/current` is required to play. Temporary builds, private research and older comparison packages are optional. Startup errors are displayed and recorded in `build\current\UserData\last-error.txt`; Launch keeps its console open when setup or required files are missing.

## Playing

Use **Auto-place -> Start battle**, or **Original menu -> Solo -> Classic -> Start Game -> Fleet Configuration -> Start Game**.

| Control | Action |
| --- | --- |
| Mouse, or arrows + Enter | Choose a target |
| Friendly ship or roster entry | Select the firing ship |
| P / Escape | Pause or resume battle |
| Space / Skip stage | Advance the movie stage |
| F2 | Start a new battle |
| Options -> Restart this battle… | Restore this battle's starting deployment |

Restart restores the starting fleets, rule preset, opponent setting and random streams, including manual placements and shuffles. Display and audio preferences retain their current values. The restart snapshot lasts while that battle is open.

**Options -> Debug -> Skip turn cinematics (debug)** resolves shots without loading turn videos while preserving damage, turn order and random choices. The setting persists and defaults off. Intro/result sequences and the clip library remain available. Normal turn movies appear behind the boards; board surfaces use the accepted 30% transparency during playback while grid lines, ships, markers and controls stay opaque.

## Source input sequence study

Open **Recovered maps → Source input sequence (study)…**. This separate copied BSSB205 / seed 0 comparison starts at core 512 with player Unit 175 in Fleet 91. **Next source poll** applies move, left down, held move and left up in that order. The first down queues weapon 18 at Fleet 80's local cell 4,7. Holding adds no second request; release preserves the queue. No world time, projectile, sound or movie advances here. The canvas is view-only; the gold pointer is a modern inspection cue.

Choose original or nearby copied fleet positions, one of three source pick scales, the original or middle target pixel, a popup state, and either a stationary pointer or a held move onto the command row. Use **Load selected sequence** to apply those selectors. Moving onto that row while held changes hover drawing without selecting another weapon in this compared context. **Complete remaining input polls** stops at the fourth poll. **Reset loaded sequence** retains the loaded choices; the history selector inspects earlier snapshots without rewinding the applied state. Enter advances once per fresh press; Escape closes. Held Enter and Escape are suppressed after focus return. Fixed footer buttons reach actions, scrolling details and Close at the minimum size.

After all four polls, **Open matched world continuation…** checks all four complete shared pools, then opens the existing separate world study at its queued 512 endpoint. That copy retains the actual parent random state and its supplied 40 ms updates through 603. The input snapshots and parent stay unchanged. This is a verified join between two bounded comparisons, rather than a recovered whole application frame.

Evidence includes actual original mouse-message handling, picking, press/held/release dispatch, the queue-clear UI callback, and software redraw. Direct original hashes cover **48 supplied pointer routes, 192 input visits, 960 complete pool states and 576 indexed drawing stages**. The queue-clear callback refreshes UI flags before the new coordinate commits; the study preserves that order instead of inventing a post-enqueue refresh or blink cadence. These counts describe controlled numeric comparisons. The clock, camera, selection, empty hover list and diagnostic leaf random value are supplied inputs. Only the command's sound request is counted and suppressed. Original world rendering, natural OS delivery and frame pacing, other command dispatch and full Practice remain incomplete. Run `--source-input-check` for focused model checks, `--source-input-ui-check` for focused form checks, or `--render-source-input` with a fresh directory for eight previews. The existing command-controls view below remains an inspector.

## Queued command presentation study

In **Source input sequence**, open **Queued rows / counter (separate copy)…**. This child uses its own compared original-position / 9/6-scale baseline: four input polls create a request, then an explicit source UI refresh marks the pending row. It preserves the parent input history and its loaded choices. The selected weapon stays 18 with stock 30. **Pending kind 15** changes only a copied queue DWORD; it is an inspection comparison, not a captured weapon-selection action.

**Supply counter 0** hides the pending row's text and sprites; **Supply counter 4** shows them. With the popup and pending-row probe enabled, the hidden row remains pickable and its cyan hover bar can remain visible without text. The gold probe, enlargement and blank background are modern inspection aids. The optional pattern reproduces the supplied capture background. These controls apply to this separate presentation copy.

**Advance source presentation prefix** applies the recovered five-instruction prefix: reset the sprite count, then increment the raw DWORD only if the supplied pause WORD is zero. Nonzero pause values hold the counter, and 4294967295 wraps to zero when unpaused. The details distinguish the count reset from the subsequent redraw's newly queued sprites; the source prefix leaves descriptor backing bytes intact. The counter is not milliseconds. Enter applies one prefix per fresh press; held Enter and Escape are suppressed after focus return. Escape closes. Reset restores counter 4, pending kind 18, popup/probe on and the enlarged view. Fixed footer buttons reach actions and scrolling details at the minimum size.

Direct original comparisons cover **32 queued-row counter/popup/probe cases** with complete metadata, queues and three indexed drawing stages, plus **48 counter-prefix observations** including pause and wrap boundaries. The ordinary command painter and the four-poll input study keep their earlier comparison limits. The native counter proof stops at an explicit exit fence before network calls, clock waiting, world/input phases and drawing. The maintained build executes C# only. This establishes the bounded counter and row behavior; natural blink cadence, the complete original application frame, world rendering, other commands and full Practice remain incomplete. Use `--queued-presentation-check` for five focused model groups, `--queued-presentation-ui-check` for three form groups, or `--render-queued-presentation` with a fresh directory for eight previews.

## Fleet roster study

Open **Recovered maps -> Fleet roster (study)...** directly, or use **Source input sequence -> Fleet roster (separate copy)...**. This independent copy prepares the compared weapon-15 transition, builds the original count-2 roster and draws its owner-0 entries. It keeps the parent input history and world unchanged. It is a bounded Practice comparison, rather than a live Practice battle.

Click an icon or its border to inspect the recovered hit result. **Probe Fleet 91 centre** supplies a precise example. A roster hit reports code -4 and a fleet index; other results retain the previous roster index as the original does. Right/bottom rectangle edges are exclusive. The probe reports a hit and does not dispatch a fleet-selection order.

**Next compared counter (0..15)** supplies the next diagnostic counter value. It cycles 15 back to 0 as a modern inspection control; this does not establish original frame pacing or unsigned counter wrap. Selected Fleet91's normal icon can blink off while its active hit flag stays1. Probe it at counters0 and4 to compare. **Copied Fleet92 status** changes an order-record coordinate field or a fleet status byte on copied data; it does not issue an order. Width420 is a supplied source comparison, independent of resizing the window. Selectors apply with **Load selected copy**; **Reset loaded copy** restores the loaded width/counter/status and clears the probe.

The blank background, source crop, magnifier and gold probe/outline are modern inspection aids. **Show full source surface** changes only the display. Source hover remains on prepared Fleet60; probing does not update that source hover field. Enter supplies one counter per fresh press; Escape closes. Held Enter/Escape are suppressed after focus return, and fixed footer buttons reach actions, drawing/hit details and Close at the minimum size.

Direct original comparisons cover **192 roster draws**, including complete flags, latches, queues and all three indexed drawing stages. **24 producer-to-picker contexts /20,472 numeric boundary queries** match projected coordinates, hits, retained indices and every changed image byte. Separate copied negative fixtures establish flag0/255 rejection, overlap priority, mode3 skipping and command-control precedence. These counts are controlled comparisons, not completed battles. Fresh sealed source/data replays reproduce the independent and C# outputs without running the original executable.

The compared camera205,65, current scales147/98, desired zoom27, owner0 and zero-height gate stay fixed. The source media-disabled path is retained; no audio is played by this study. Roster labels, service/extra-target overlays, fleet-selection click dispatch, natural frame scheduling, original world rendering and full Practice remain incomplete. Use `--roster-study-check`, `--roster-study-ui-check`, or `--render-roster-study` with a fresh preview directory.

## Fleet selection study

Open **Recovered maps -> Fleet selection (study)...**, or **Source input sequence -> Fleet selection (separate copy)...**. This independent copy starts with selected Fleet91 / Unit175. Choose compared target Fleet91 or92, source width640 or420 and supplied counter0 or4, then **Load selected copy**. The main map dropdown does not configure it.

The action button applies three bounded compared press/release endpoints:

1. **Apply first compared press + release** selects the fleet's stored active member, centres the camera at its origin +5 and opens the weapon popup in mode9. Fleet92 selects Unit179, whose two segments produce a different weapon list from Unit175's five.
2. **Apply same-fleet press + release** keeps the popup open, enters mode1 and shows fleet orders. Desired zoom changes from27 to147.
3. **Open ship weapon controls (compared press)** presses Fire Weapons in the painted fleet-orders menu. It opens the selected ship's weapon controls, with its type in the title: Battleship or Destroyer. Mode1, popup1, selection, camera, ammunition and desired147 stay held. This opens a menu and does not launch a shot.

After ship controls open, choose a **Stocked weapon**, then click **Select stocked weapon (compared press)**. This separate fourth action uses the original row centre for the loaded ship. Battleship offers Medium Guns, Large Guns, Ultra Large Guns and Cruise Missile; Destroyer offers Medium Guns and Medium Missile. Pending fleet selectors do not change the loaded ship's list.

The fourth action refreshes controls once in mode9 before writing the chosen weapon. It closes the popup, retains control WORD1 and changes desired zoom to27,15 or9. **It selects a weapon without firing**: ammunition, order records and the world clock stay held. The closed drawing subset retains the inherited font cursor and stock cache, draws the roster followed by one eligible radar sprite, and adds no panel text.

Projection starts at147/98. After choosing a stocked weapon, **Zoom study** in the footer reaches **Source zoom calls (copied option)**. **One source zoom call** applies the recovered scale routine once; **Reach target + stable call** continues to the desired scale and applies one further call to check that it holds.

Supplied **option0** converges within one call. **Option1** changes the paired scales by6/4 per call. Changing this selector restarts only the copied scale variant at147/98, clears its call count and query, and preserves the chosen weapon and world. These are controlled source function visits with no established time unit. The original startup option and natural frame cadence are not established by these supplied variants.

Picking uses the current scales after each explicit call. With Destroyer's Medium Missile, option1 changes147/98 to141/94 on the first call; convergence plus the stable call takes24 calls in total and ends at9/6. Option0 reaches9/6 in one call. At source pixel300,480, the settled projection gives world58,608. Roster and command controls remain positioned in screen space; the study does not draw a world scene that visibly zooms.

After choosing, reset or load another compared copy to repeat the weapon transition. Enter advances the first three compared actions once per fresh press; weapon and zoom actions use their separate buttons. Escape closes. Held confirmation keys are suppressed after focus return. A zoom call clears the drawn query and preserves its retained roster index.

**Pick query** in the fixed footer reaches source-pixel controls and the result. **Inspect entered pixel**, **Probe first available menu row**, or a click inside the drawn surface inspects picking without issuing an order. Hit -4 identifies a roster entry, -2 an admitted world result and -1 a rejection; other hits are command indices. A miss retains the last roster index. The gold cross and source-pixel controls are modern inspection aids. Probing changes no source selection, hover, clock or orders.

At source pixel300,480, compare the first and second endpoints. Mode9 / desired27 retains the general world result. Mode1 / desired147 rejects cells outside the selected fleet's local10x10 area. Menu and roster hits take priority. Picking uses the painted close rectangle and reports all three projected height planes; source width420 still uses the supplied320,240 projection centre. Queries are enabled after the first press. After choosing a weapon, the closed popup uses the original bit8 eligibility rule: invisible close control83 can still be picked. The menu-row shortcut is disabled at this endpoint; source-pixel queries remain available. At300,480 the general world result is admitted again with the new desired zoom. Near/far projected planes change at the selection endpoint while current scales remain held; subsequent explicit zoom calls update projection from the new current scales.

**Inspection view** switches between the combined crop, an enlarged command panel and the full source surface. Recovered roster drawing precedes the command panel. At counter4, the newly selected fleet's normal icon blinks off while its active flag stays1. Counter values are supplied diagnostics, rather than elapsed time or recovered live cadence. The blank background, cropping, scaling and optional comparison pattern are modern inspection aids.

Selectors apply with **Load**, which restarts the copy. **Reset loaded copy** restores its loaded choices and clears the query. Fixed footer buttons reach actions, picking, scrolling source details and Close at the minimum size. Parent input history and world remain unchanged.

Drawing's metadata stays separate from the first/second press comparison. The third action consumes the painted second endpoint. The fourth consumes the painted third endpoint, including its retained cache and font cursor. This is an endpoint inspection sequence rather than a complete original frame. Source hover remains Fleet60 with its latch retained; no new audio request occurs.

Original comparisons cover eight first-press, eight same-fleet second-press and eight Fire Weapons contexts, with complete UI/world boundaries and shared-surface drawing subsets. Independent readers and C# reproduce the selected ammunition, unit-kind caption/layout, queues, cursor and indexed pixels. **24 actual selection/draw/picker contexts /59,066 numeric boundary queries** match all projected planes, hits and retained indices. Independent checks predict every changed byte in those query message/picker calls. Every new Fire Weapons press byte is independently matched; its other action message/pick and renderer writes remain classified evidence where noted. Fresh sealed source/data replays require no original executable or previous compiled helper.

A further **24 stocked ship weapon choices** compare actual press, held and release calls from that painted third endpoint, then closed drawing and picking. Independent readers match every changed image byte in these action, roster, panel and query calls, plus complete world/UI boundaries, retained cache/cursor, queues and indexed pixels. The maintained implementation joins those complete states and reproduces all **59,052 closed-popup boundary queries** and twelve malformed/unsupported-input guards. A fresh sealed source/data replay reproduces every output without running the original executable or an older compiled helper. The source mode1 path makes one mode9 refresh and no cursor request; older mode6 assumptions do not establish this branch.

The following comparison joins **24 actual painted weapon choices** to **48 supplied zoom-option variants**, **596 original scale calls** and **6,556 original move/pick queries**. Independent readers predict every changed image byte in these scale and query calls, all three projected planes and retained indices, plus complete parent/world/UI joins. The native experiment guards the owned screen buffer after each call/query; independent before/after buffers match the closed drawing. The maintained chain also matches the earlier selection/menu/closed drawing and every subsequent scale/pick record. A sealed fresh source/data replay reproduces its outputs without an original executable, native helper or previous model binary.

These counts describe controlled numeric comparisons, rather than completed battles. Arbitrary order dispatch, world rendering, effects, live zoom presentation, call420170, device calls, natural input/frame timing and full Practice remain incomplete. Use `--fleet-selection-check` for twenty-four model groups, `--fleet-selection-ui-check` for twelve form groups, or `--render-fleet-selection` with a fresh directory for thirty-five previews.

### Edge-pan and camera copy

After selecting a stocked weapon and reaching its zoom target, **Edge pan / camera (separate copy)…** opens an independent comparison. The button remains unavailable until those prerequisites are met. Closing it returns to the exact parent selection/zoom state; world, ammunition and input history remain held at 512.

Choose one of five supplied goals, fourteen source pointer presets and four raw button masks. **Load selected case** applies those selectors. **Apply supplied pan + camera** runs one bounded tail/camera/pick comparison and then disables itself. **Reset loaded case** restores the loaded choices; pending selectors do not change an already loaded case. Enter applies once per fresh press; Escape closes. Actions and Source details in the fixed footer remain available at the minimum size.

The source edge rules use a step of 2 when desired zoom is at least 27 and 10 below 27. Right X > 630 adds both goal coordinates; left X < 10 subtracts both; top Y < 10 with X < 466 adds X and subtracts Y; bottom Y > 470 subtracts X and adds Y. **Each admitted edge clamps both goals to 0..640 before the next edge is considered.** With Destroyer's Medium Missile, goal 0,0 and pointer 9,9 produce 10,0; goal 640,640 and pointer 631,471 produce 630,640. These results depend on the original branch order.

Mask bit 2 blocks the edge rules. The explicit camera call still copies the supplied goal, which can differ from the starting camera. To compare simple suppression, keep **Selected fleet centre**, pointer 631,240, and compare mask 0 with mask 2: the former changes 185,495 to 195,505 for Destroyer's Medium Missile; the latter holds 185,495. Supplying the left bit does not execute a left-button command in this study.

The diagram and its colours are **modern inspection aids in world-coordinate space**. They show selected centre, supplied goal, resulting camera and the middle-plane source pick when within the plot. They do not reproduce the original world scene. Numeric details include all three source projection planes and retained roster index. A world pick result does not fire a weapon.

The original order after the pan tail is cached keyboard dispatch 4224F0, camera 408C30 and rendering 408D50. This comparison measures the tail and then calls the camera producer explicitly. **Keyboard dispatch, button commands, rendering and a natural complete frame are outside its entry/exit boundary.** The original picker at 410EA5 precedes input. The additional picker call here is a diagnostic query of the resulting camera, not the recovered complete-frame order. This does not establish physical mouse panning or a rate per second.

Original comparisons cover **24 actual stocked-selection/settled-scale parents and 6,720 supplied goal/pointer/mask cases**. Independent readers match 33,600 scalar snapshots, every changed image byte and all source pick planes/hits/indices. Complete world/UI/font regions and the owned screen buffer remain unchanged. The maintained third/fourth/closed-drawing/pan/camera/pick chain matches the complete joins, scalar records and malformed/unsupported guards. A fresh sealed source/data replay reproduces its outputs without the original executable, native helper or an older compiled model. These are controlled numeric cases, not completed battles.

### Keyboard event histories

After stocked selection and source zoom convergence, **Keyboard histories (separate copy)...** opens a finite comparison. **Key histories** in the parent footer reaches this entry, including at the minimum window size. The child copies the settled endpoint and returns to the exact parent selection, zoom and input history. It does not send keyboard input to Windows or issue battle orders.

Choose one of nine supplied histories, then **Load selected history**. Pending selectors leave the current history alone. **One supplied visit** applies that visit's messages, aging, keyboard dispatch, camera producer and diagnostic query. **Complete remaining visits** stops at the declared endpoint. **Reset loaded history** restores the loaded choice. Enter advances once per fresh press; Escape closes. The Actions and Source details footer buttons reach the scrolling controls at the minimum size.

The **Cache** and **Held** columns are separate source data. Keydown writes cache 2. A fresh press sets held 1; a repeat leaves held unchanged. Keyup clears held without clearing a pending event. Each supplied aging visit decrements signed-positive cached bytes, so 2 becomes 1, then 0 without another keydown. Thus a recent event can act after release, and held state can persist after cached movement stops. These controlled visits do not establish a physical repeat rate or OS scheduling.

The default **Fresh hold without repeats** history for Destroyer's Medium Missile starts at goal/camera 185,495. Its first visit reaches 195,505 with cache 1 and held 1; the second holds that position with cache 0 and held 1. **Release before keyboard visit** starts at 0,0 and reaches 10,10 with held 0. **Repeat without a fresh keydown** moves with held 0. **Raw game state 20 suppression** retains its initial goal despite the supplied cached direction events. Keyboard step is 5 when desired zoom is at least 27 and 10 below it; mouse-edge panning uses 2 and 10.

The last-visit phase selector is read-only. Inspect **Message0** to see cache 2 before aging, then **Age**, **Keyboard**, **Camera** or **Pick** without advancing. The coordinate diagram, colours and completed-visit list are modern inspection aids. Magenta shows the last completed query when inside the plot; that result stays retained in earlier phases until another query runs. The diagram does not reproduce the original world scene.

Evidence includes the entire original 1,699-byte cached-keyboard function, original keydown/up producers and a verified 28-byte cache-aging loop delimited by one return instruction in the owned experiment. Seventeen other tested cached-key bytes remain zero. **216 supplied histories across 24 actual stocked-selection/settled-scale parents cover 984 visits and 5,472 scalar snapshots**, with independent predictions for every changed image byte and full cache/held blocks. A separate signed-aging vector covers all 256 byte values. The maintained model and fresh sealed source/data replay match. These are controlled comparisons, not completed battles.

The public gateway matches all dynamic phase, query and final key-block digests from that evidence. It deliberately excludes the native experiment's two held clock/RNG sentinel columns from its gateway digest; those values are not transplanted into the parent simulation. The existing parent world, pools and history are checked separately and remain held.

Original whole-frame picking at 410EA5 precedes input. The post-camera picker here is diagnostic. Arbitrary keyboard command branches, physical repeat/focus behavior, OS scheduling, original world rendering and a natural complete frame remain outside the study. Study Enter/Escape controls are separate from the supplied raw source messages. No movie or sound is played.

## Scale-key command comparison

In **Fleet selection (study)**, choose a stocked weapon and reach its source zoom target, then click **Scale keys...** in the fixed footer. The child supplies its own initial scales and cached events; the parent selection, zoom, world history and ammunition stay unchanged.

Six plans compare increasing from the weapon scale, decreasing 27 to 21, both keys at the upper bound, option-0 convergence, camera recentering without a key, and the strict 27 boundary. Choose raw state 2 or 20, then **Load selected plan**. Pending choices do not alter the loaded comparison; Reset restores its choices. **Apply cached keys**, successive scale calls, the camera call and the centre query are separate actions. **Complete comparison** reaches the finite endpoint. The phase selector inspects immutable earlier states without rewinding the applied result.

The source processes cached 0x58 before 0x5C. At option 1, both events at desired 147 produce 141. A decrease below 27 enters mode 0, clears the opaque/shadow fields and rebuilds the fleet controls; at 27 it keeps mode 9. Those mode changes preserve current scale until the explicit scale routine runs. Raw state 20 does not suppress these branches. Mode-9 camera at desired 147 can recenter goals even without a cached event.

The maintained backend matches two independent original-code corpora: **2,304 increasing-key cases** and **5,376 ordered-key cases**, including complete UI metadata and every recorded scale visit. These are controlled numeric fixtures with overlapping contexts, rather than distinct battles. The larger scale means more pixels per world unit. Calls have no established time unit; option 0 converging within one call does not establish physical instantaneous motion.

The diagram and controls are modern inspection aids. No OS message injection, natural input aging/frame scheduling, original world rendering or complete Practice battle is claimed. Enter advances once per fresh press; Escape closes, with held confirmations suppressed after focus return. Actions, details and Close remain reachable at the minimum size. Use the existing `--fleet-selection-check`, `--fleet-selection-ui-check` and `--render-fleet-selection` developer commands for this comparison too.

## Recovered cached-command backends

The source now includes three immutable command modules with portable original-code fixtures: `PracticeCachedRosterCycle`, `PracticeRosterCandidates` and `PracticeCachedFleetAlert`. Run `--fleet-selection-check` for their focused checks. The existing keyboard-history viewer retains its nine direction histories; these additional command modules currently run through model checks.

Candidate production reads the copied fleet pool and the six source projected coordinates. It preserves unused words and adjacent bytes, scans in source order, uses margin zero followed by 15 below desired zoom 27, retains duplicates and stops at ten entries. Resolution returns an index. The separate cached raw-0x0D command changes the retained index word; a full table with a missing current index can produce a different result from the resolver. The captured unpopulated prepared table is an explicit test fixture, rather than a default initialization policy.

The four compared alert branches update fleet byte 485 and run the recovered UI metadata refresh. That refresh can replace stale selected-weapon flags left after choosing a weapon. The covered cases use local kind-1 fleets, raw states 2/20, and settled source scales. Evidence includes 4,608 raw-cycle cases, 3,072 alert/full-metadata cases and 5,760 candidate/resolver/command cases, with independently derived hashes embedded in source. These are numeric comparisons. Selected-pointer commits, the owner-wrapper path, later AI response, kind-9 alert handling, network propagation, physical-key dispatch, cache scheduling and a natural complete frame remain outside this coverage. Original world rendering and full Practice remain incomplete.

## Recovered cached direction composition

`PracticeCachedKeyboardDirections` is an immutable backend for one whole keyboard call over cached raw 0x0D and the four direction keys. It reuses `PracticeCachedRosterCycle` for 0x0D, then applies 0x25, 0x27, 0x26 and 0x28 in source order. The step is read once: 5 at desired zoom 27 or above, otherwise 10. Each direction clamps **both** goal words immediately after its own update, so a value below 0 becomes 0 and a value of 640 or more becomes 640. Because each key clamps before the next, a result at an edge can differ from adding the keys first and clamping once. A goal outside the range is left alone when no direction key is cached. Raw state 20 holds every byte. Run `--fleet-selection-check` for the two focused groups.

The fixtures cover all 32 combinations of the five keys on two actual settled local kind-1 parents, with 19 supplied goal pairs (the 0/3/637/640 grid, an interior pair and two out-of-range pairs), desired zoom 9/27, raw states 2/20 and four retained-table variants, for three consecutive calls each: **4,864 cases and 14,592 calls**. The original run changed only the two goal words and the retained word. Independently derived input, endpoint and net-write digests are embedded in source. These are controlled numeric comparisons. The raw-0x53 network return, the scale/menu keys in the same call, physical key delivery and aging, the following camera call and original rendering are not part of this module.

## Recovered PCX decoder

`OriginalPcxRle` ports the original run-length decoder 422D20, and `Assets.Pcx` uses it for every PCX picture in the game. Reading starts past the 128-byte header. A byte above 0xC0 repeats the next byte (byte − 0xC0) times; any other byte, **0xC0 included**, is one literal pixel. Decoding continues while fewer than the requested bytes are written, so a final run may write up to 0x3E bytes past the plane; the loader decodes the whole stride × height plane into a buffer with that margin, then crops each row to the image width. The previous modern decoder rejected a 0xC0 literal and an overshooting final run. Every file it accepted decodes identically. A stream that ends before the plane is complete is still rejected, a modern guard the original lacks.

Portable checks regenerate the 3000 seeded streams of the original-code capture and match independently derived input, destination-byte and path-count digests (none 311, literal-only 8, runs 154, final-run overshoot 2527), plus eight strict boundaries. The original's return value and the two picture loaders that call 422D20 are not modelled.

## Weapon selection study

In **Source input sequence**, open **Weapon selection (separate copy)…**. This independent comparison prepares four source input polls, then an explicit menu refresh. Choose weapon 15, 16, 18 or 22 and click **Apply one source weapon press**, or press Enter once. The default copy retains a pending weapon-18 order. An admitted press changes the selected weapon, closes the popup, centers the camera on selected Fleet 91 and sets the desired zoom. The current projection scales remain 147 / 98 during this operation. Selecting another weapon leaves the pending order unchanged.

Selectors apply with **Load selected copy**. Normal-stock comparisons allow original or nearby fleet positions, an empty or retained queue, and raw UI WORD 0 or 1. The two rejection profiles constrain those selectors to their compared context: an empty clicked-weapon stock or hidden popup closes the popup without changing weapon, mode or camera. **Reset loaded copy** restores the loaded selectors and removes the applied result. Enter applies once per fresh press; Escape closes. Held Enter and Escape are suppressed after focus return. The footer reaches actions, scrolling state details and Close at the minimum size.

The canvas retains the **before-click recovered menu** on a blank inspection background. The blank background, gold click probe and camera diagram are modern inspection aids. After-click drawing is not reconstructed in this study. Original mode 6 → 1 → 9 dispatch refreshes menu records twice **before** storing the new weapon, so retained selected/pending flags can still refer to weapon 18. The study preserves that order and the inactive geometry left by the intermediate menu.

Direct original comparisons cover **40 supplied cases: 32 admitted and eight rejected**. Complete prepared and final pools, menu records, camera/zoom state and every changed dispatch-image byte agree with independent readers and the maintained model. Fresh sealed source/data replay reproduces 183 output files without running the original executable or reusing a compiled helper. The cursor resource/OS operation is counted and suppressed; no audio request occurs in the measured dispatch. Release, the next frame, natural cursor/timing, other command contexts, original world rendering and full Practice remain incomplete. Use `--weapon-selection-check`, `--weapon-selection-ui-check`, or `--render-weapon-selection` with a fresh preview directory.

## Recovered command controls study

Open **Recovered maps → Recovered command controls (study)…**. This separate inspection view reconstructs the original command popup for the compared active unit 175 / fleet 91 after core update 512. Hover over the weapon rows, or click them to inspect the recovered hit code and world coordinates. **Inspect corrected close corner** probes the close rectangle established during drawing. Clicks in this study report targets; they do not issue battle orders or close the popup. Use **Close study** or a fresh Escape press to leave.

Compare **Original: weapon 18, stock 30**, **Empty weapon 18 stock**, and **Select weapon 15**. Empty stock changes the source disabled styling and prevents that weapon row from being picked. **Show source popup** controls the supplied popup byte. **Temporary paint gate** is a separate diagnostic: the original painter hides drawing temporarily and restores the popup byte, so the subsequent picker can still report a hidden command. This is a controlled source comparison, not a normal menu transition.

**Enlarge command panel** improves readability while keeping source coordinates for picking. The blank background, scaling and scrolling controls are modern inspection aids. The optional patterned background reproduces the supplied software-capture input. Raw source bounds are diagnostics, independent of window size; the narrow case retains the original in-buffer line wrapping. **Reset inspection** restores the baseline. Actions and drawing/hit details remain reachable through the fixed footer.

Evidence covers original resource/font registration, mode-6 flags, layout, command paint, sprite/text software flushes, and picking after drawing. The maintained painter matches **288 controlled cases** in its complete queues and three indexed pixel stages (**75,340,800 pixels per stage**). Post-render picking matches **34,992 boundary samples and 32 complete 640 × 480 grids**, across 96 supplied contexts and three scale pairs. These are numeric comparisons, not that many gameplay scenarios. Source row edges overlap; the first eligible record wins. Ammunition digits occupy fixed columns, and painting updates the close rectangle.

No original executable runs in the rebuild. The copied parent world, clock and random state stay at 512. Original world rendering, natural frame/input dispatch, command execution from this panel, physical display/palette behavior and a full Practice game remain incomplete. The view uses the existing patched ISLAND palette with documented modern Windows reserved endpoints. Export ten form previews with `--render-command-controls` and a fresh directory; run its focused model checks with `--command-controls-check` and an output text path.

## Scenario startup and first AI decision

Open **Recovered maps -> Scenario startup and first decision (study)...**. This separate tool loads its own pinned BSSB205 map and WORLDDOM fleet records; the main map dropdown does not change it. Choose one of four compared seeds, then use **Initialize roster + AI -> Finish eight arrivals -> Run first AI decision -> Complete first world core -> Next source phase**. **Next arrival boundary** lets you inspect one arrival at a time.

Initialization creates the recovered carrier groups, completes the participant roster, selects source Fleet 91 / Unit 175, initializes AI records and schedules eight convoys. Each arrival action records three polls: exact deadline, deadline + 1 ms, and same-clock repeat. Equality leaves the event pending; +1 ms creates it; repeating that clock creates no duplicate. These clock jumps are diagnostic inputs, rather than elapsed gameplay.

The first decision applies recovered visibility, neutral planning, the CPU owner dispatcher, member preparation, aircraft activation, service destinations and goal handling. With seed 0, it finishes at clock 834346, random state 3090934934, after eight arrivals. Inspect Fleets 120 and 122 to see the CPU AWACS groups change from stored kind 8 to active kind 5. Task targets and emitted waypoints are decisions; this study does not advance travel or fire weapons.

After the first decision, optional **Complete first world core** advances the fleet scheduler from slot 0 to 8 and applies the local owner’s visibility pass. Phase stays `0x13579BE0`, and the clock and random state hold. With seed 0, Fleet 62 changes from visibility 0 in the CPU decision record to visibility 1 in the local view. Five fleets change visibility in three compared starts; seven change in the fourth. The first eight scheduler slots are installations, so this does not establish ship motion.

**Next source phase** applies one compared unaligned AI pass. The phase changes from `0x13579BE0` to `0x13579BE1`; the game clock, random state and compared world/AI buffers hold. This is the deliberate end of the study. It does not advance movement.

**Recorded view** inspects any of the 29 records when the core is included (28 on the earlier decision-only path) without rewinding the applied state. **Inspect fleet**, or a world marker, changes the modern inspector; the original source selection remains separate. Gold highlights the inspected fleet and, when selected, its target. World X points right and Y down; local grid rows are X and columns are Y. Overlapping groups can be selected from the fleet list. **Reset applied start** keeps the loaded seed; selector changes remain pending until **Load selected start**, or a fresh Enter press. Escape closes. Fixed footer buttons reach the controls, fleet details, source observations and Close at the supported minimum size.

Direct original-capture SHA256 goldens cover 120 complete startup buffers, 480 convoy-poll buffers and 56 first-decision/map buffers across four supplied seed histories. These are buffer comparisons, not hundreds of gameplay scenarios. The original RIP identity is recorded above; the study executes maintained C# and extracted data, with no original-code execution in the game build. Existing formation, reinforcement, visibility, member, aircraft, service and goal implementations are reused.

The joined original core comparison covers 136 complete core/following buffers across the same four histories. Its 352-byte source range retains 24 call sites and their gates, ending before the selection-cache update and remaining presentation work. The real 375 terrain objects, 64 secondary objects, full 65 SCN columns and observed AI backing are preserved. The original comparison uses an exact 40 ms tick endpoint and owned pixel buffers; this modern schematic study advances neither a wall-clock wait nor the original pixel-copy path. This remains a bounded first-core comparison, with natural frame pacing and full Practice still incomplete.

The comparison supplies clock 12345 and initial phase `0x13579BDF`, retained through startup and arrivals. The recovered source prefix advances it to `0x13579BE0` for the first decision and `0x13579BE1` for the following unaligned return; no post-startup phase replacement is used. Direct original captures verify 64 complete first-decision buffers and 68 following-pass buffers across the same four histories. The comparison backing includes 16 supplied A7 guard bytes and 544 zero tail bytes; this is an observed fixture, not a recovered natural movement allocation. Neutral numbering word 0 and CD-filled diagnostic AI rows remain supplied inputs. Game state 5, view context 7 and local owner 0 are distinct inputs; difficulty is 3. File, clock, UI and allocation endpoints were explicit original-comparison adapters. The default raw owner-control value 1 admits neutral and CPU participant 1; human participant 0 and empty slots 2–3 skip. Natural application/frame timing, later aligned decisions, movement/combat integration, full campaign and playable Practice remain incomplete. Classic battles retain their accepted presentation and rules. `--render-scenario-startup` exports fifteen previews; the focused UI check covers six form groups, including simulated released/still-held Enter and Escape behavior on focus return. Physical keyboard/scaling acceptance remains a separate check.

## Player command, flight and expiry

Open **Recovered maps → Player command and shot admission (study)... → Follow command through expiry (512-603)...**. This uses the fixed BSSB205.SCN / seed0 comparison. Choose original or nearby copied positions, then step by40 ms or advance to the next checkpoint: **544 →559 →576 →603**. The history selector inspects earlier applied states; reset returns to the queued command at512.

The separate maintained sequence compares all18 pools and caller headers at each of91 updates in each of two supplied histories:3,276 pool states and182 caller headers. At original positions the request is rejected without spending stock. Moving only copied Fleet91's origin to370,380 admits the shot at513, changes stock30→29 and selects movie3 from the actual world RNG. AI passes544 and576 and their selected-weapon18 ammunition checks are included.

At559 an older AI projectile expires through a nonship-cell result and creates an effect in both histories. At603 the newer player projectile expires only in the nearby history, also through a nonship-cell result, creating an effect without a ship/fleet data change in that update. The original-position history has no player projectile to expire. This establishes these supplied outcomes; other targets and inputs need separate comparisons.

The diagrams, magenta effect marker, timeline and controls are modern inspection aids. Source callbacks are counted and suppressed; this study plays no movies or audio. Natural mouse admission, live frame pacing, complete source presentation, full Practice, campaign, save and network behavior remain incomplete. The earlier world-history544 and tail559 APIs retain their limits; the longer flight sequence has its own guarded entry.

After setup, write the three-group focused report with:

```powershell
$report = Join-Path $PWD 'build\current\UserData\player-flight-check.txt'
Start-Process .\build\current\BattleshipLab.exe -ArgumentList @('--player-flight-check', ('"{0}"' -f $report)) -Wait
Get-Content $report
```

The earlier **--player-world-check** command still stops at544 and compares1,152 pool states across two32-update histories. Replace the argument above with that command to repeat the earlier boundary. Counts describe state comparisons. The older interactive one-shot study below retains its supplied BADC0FFE random input/movie123; the longer world sequence uses actual parent RNG/movie3.

## Player command and shot admission

Open **Recovered maps -> Player command and shot admission (study)...**. This separate copied seed0/core512 study has two explicit position comparisons. **Load original fleet positions -> Queue command -> Run consumer (+40 ms)** shows a successfully queued request being rejected by the later firing consumer, without spending ammunition or creating a projectile. The source fleet remains at200,60 and the target at390,380.

**Load nearby copied fleet positions** changes only copied Fleet91's origin to370,380; it does not run movement. Queue and consume again to create one numeric projectile in timed slot1, spend one round (30 ->29), clear the queued cell and update its firing timer. The details show the chosen movie and shared random value. Media/UI requests are counted and suppressed; no clip is played. The schematic range square, gold source/cursor, cyan queue ring and magenta created-object marker are modern inspection aids. Local rows are X and columns are Y.

Both comparisons stop after one supplied consumer update. **Reset applied position comparison** preserves the loaded positions. **Inspect loaded input** changes only the view. Enter advances one stage per fresh press; Escape closes. Actions/details footer buttons reach the scrolling controls at the minimum window size.

Whole original ship, fleet, order and timed buffers support these two bounded command/consumer profiles. Original admission is a boolean observation; any named rejection reason is the maintained evaluator's classification. The parent18-region world, history, clock, phase and random state remain at the original512 endpoint; the consumer uses a separate supplied+40ms time and explicit random input. This does not establish natural mouse admission, projectile travel/impact, a whole513frame, full playable Practice or campaign. Existing world-consumer admission limits and earlier studies remain intact.

## Cached player firing command

Open **Recovered maps -> Cached player firing command (study)...**. This separate view starts from the original-compared seed0/core512 state, with player0 Unit175 selected in Fleet91. **Apply cached command** queues local cell4,7 on enemy Fleet80 using weapon18. Stock remains30 and the world stays at512: this is a request, without a shot, movie or simulation update. The details show one cannon1 request and one selected-unit UI refresh request; their original presentation callbacks are counted and suppressed.

**Load selected comparison fixture** explicitly applies supplied target60/80, equipment17/18, stock0/7, four orientations, five cursor offsets and nine queue cases. Merely changing the controls leaves the applied copy alone. The original handler checks target ownership, then the last queue X slot before changing weapon or target. A first-slot hole or weapon change therefore does not bypass an occupied last slot. Accepted ordinary requests subtract the target origin, inverse-rotate and call the recovered raw queue store. That branch does not clamp, deduplicate or check ammunition/range; it can store an X=-1 empty sentinel. Upstream screen/selection admission is not established by those raw cases.

The grid uses rows=X and columns=Y. Gold marks the supplied cursor and cyan marks in-grid queued cells, as modern inspection aids. **Inspect input queue** is view-only; Reset retains the applied context, while **Load untouched original512 input** restores the30-round input. One command is permitted per loaded copy. Enter applies once per fresh press; Escape closes, with held keys suppressed after focus changes.

Independent original-code capture and a fresh data reader compare1,440 supplied command contexts plus one untouched original512 input, including whole order pools and counted callbacks. A fresh maintained-source replay regenerates the512 state and matches both output files. These are bounded cached mode6 ordinary-command comparisons. The preceding input dispatch/screen projection, special weapons31/32/33, network, live UI/audio, firing consumer/world continuation and complete playable Practice remain separate work. Earlier512/480/400/365 world limits and Classic controls/cinematics remain unchanged.

## Expiry and next owner decision

Open **Recovered maps -> Expiry and next owner decision (study)...**. This separate copied BSSB205 study preloads core480 and stops512. **Prepare expiry: seed0 / core489**, then **One frame** shows core490 retiring one projectile and creating one copied effect on Fleet80 local cell X4,Y7. The cell stays empty. A blue ring is a modern inspection marker for the effect record; it is not the original effect artwork or a turn movie. The gold outline remains on the fixed inspected cell.

At489, the positive remaining time divided by40 truncates to zero and returns before later timed slots. At490, the expiry callback runs before that same zero-quotient return; at491 the later slot resumes. The details show active projectile positions and effect fields. Use recorded history to compare without rewinding applied state.

**Prepare selected seed at511** applies the chosen start and reaches the next owner boundary. **One frame** reaches512/phaseDE0/cursor72/cycles16. Owner details distinguish raw member-state changes from firing requests: queue bytes remain unchanged in all four compared decisions. Seed0 shows twelve0->1 and forty-seven1->2 state changes; seed731 shows twelve and forty. Neutral planning, equipment-empty service tasks and nearest-yard selection reuse the recovered leaves. Their order matters because service selection can replace the earlier planned coordinates.

Independent original data and a fresh sealed maintained-source replay match four513-record histories:36,936 complete pools,2,048 caller headers and the new DE0 producer pools. These are four controlled histories under supplied40ms samples and startup rate1000, not513 turns or natural application timing. Previous480/400/365 APIs retain their limits. Full playable Practice, human-command admission and campaign remain incomplete. The schematic UI, pending seed/reset480, history and fixed footer are modern inspection aids. Classic controls and accepted cinematic presentation remain unchanged.

## Installation hit and later volleys

Open **Recovered maps -> Installation hit and later volleys (study)...**. This separate copied BSSB205 study preloads core400 and stops at480. Use **Prepare expiry: seed143514006 / core454**, then **One frame**: core455 clears local cell X1,Y5, reduces installation unit144 from HP2 to1 and deducts150 from player0's source score field. No explosion effect or destruction occurs. The gold outline marks that fixed inspected cell; it is a modern aid.

For the repeated volley, load seed0, set **Target core** to462, run, then advance one frame. Core463 creates one timed object. The producer details at416/448/480 distinguish requested cells from the following firing consumer. Recorded history changes the view; Reset restores the loaded400 copy. Essential controls, scrolling details, Enter/Escape edge handling and clean close follow the earlier studies.

The local grid uses original cell codes and coordinates: rows are X and columns are Y. Its colors and labels are schematic. The score readout shows the change since400 because the controlled initial score bytes are diagnostic fill. The recovered nonlethal installation path reuses the segment calculation with an explicit adapter for the full participant records' +16 score fields; existing damage APIs retain their earlier admission limits.

Independent original captures, sealed data replays and a fresh maintained source replay agree across four481-record histories:34,632 complete buffers,1,920 caller headers and the separately captured producer boundaries. These records use fixed40ms samples and an explicit startup timing value; they do not establish481 turns, natural pacing, full playable Practice or a completed game. The earlier365 study keeps its stopping point. Classic controls and accepted cinematic presentation remain unchanged.

## World cycles and continuing volley

Open **Recovered maps -> First world cycle (study)...**. It creates a separate copy of the pinned BSSB205 start, completes its setup, eight arrivals, first AI decision and first world core, then starts at **visit 0 / phase `0x13579BE0` / cursor 8 / cycle 0**. After completing the first core in the startup study, its **First world cycle (study)...** button opens a copy of that applied start. Advancing the child leaves the parent and its following-pass action unchanged.

**One source core (+40 ms)** supplies one diagnostic clock step and advances two recovered fleet batches. **Advance to active fleets** stops at visit 15: with seed 0, neutral Fleet 126 moves from 350,220 to 350,222, and the two CPU AWACS groups consume member resource WORD 96 from 2000 to 1995. Inspect Fleet 120 or 122 and choose **Fleet details** to see that resource. One more core reaches the next neutral batch. Seed 731's Fleet 129 retains flag 1 and takes the recovered even-cycle return, so its stationary marker is expected. Movement occurs when a fleet's scheduler slot runs, rather than on every 40 ms input.

**Finish first cycle** stops at **visit 31 / phase `0x13579BFF` / cursor 4 / cycle 1**. The last two batches visit slots 248–249, wrap, then visit 0–3. Seed 0 ends at supplied clock 835586 with unchanged random state 3090934934. This first-cycle action stops before the next aligned AI decision. A separate optional action completes that decision. There is no live timer or automatic turn cinematic.

After visit 31, **Complete next AI (+40 ms)** enables once. It applies the next aligned owner decision and remaining installation scheduler slots 4-11, then local visibility. The new record is **visit 32 / phase `0x13579C00` / cursor 12 / cycle 1**. Seed 0 ends at supplied clock 835626, random state 4102282076 and two route callbacks. The other three starts keep their independently compared random states and callback totals. The 33-record history now includes before and after views of this decision; Reset returns to the same loaded start. This action stops after that single core.

After that decision, optional **One following core (+40 ms)** and **Finish following cycle** advance visits 33–63. The endpoint is **visit 63 / phase `0x13579C1F` / cursor 8 / cycle 2**, with 64 immutable history records. Seed 0 ends at supplied clock 836866; its random state remains 4102282076. The following cycle adds 19 scheduled neutral movements and eight AWACS member-resource updates across the four starts. The two CPU AWACS members now show resource 1990. The scheduler wraps between visits 62 and 63; the following-cycle actions disable, and a separate third-decision request action becomes available. Reset or Load starts another comparison.

After visit 63, optional **Third AI + requests (+40 ms)** applies one core at **visit 64 / phase `0x13579C20` / cursor 16 / cycle 2**, with 65 history records. The owner visits prepared members, generates request rows, runs the original-derived firing consumer, then applies local visibility. With seed 0, 470 requested cells are produced in 47 rows and all 47 rows are rejected; no projectile is created. An empty final queue therefore does not mean the AI made no requests.

The fourth compared seed, **143514006**, produces 350 cells in 35 rows from 46 member visits; eleven visits have visibility zero and produce no row. The consumer rejects 34 rows and consumes one head, leaving nine queued cells and one weapon-18 projectile from unit 323 against fleet 60. Select fleet 129 and choose **Fleet details** to inspect it. The record ends at clock 815906, random state 1092028899; its producer random state was 2612310432. A view-7 media selection consumes that last shared random draw. The study records the choice without playing a movie. Projectile construction itself does not establish a hit or miss. Separate continuing-volley actions advance the later callbacks.

This controlled original setup retains **timing scale 0 at `4FB3D0`**. Both the firing timer and projectile deadline use it. The captured current-clock deadline is caused by that scale; the source-to-target distance is nonzero. Existing public creation/launch APIs keep their normal 1000 default. These finite comparisons neither calibrate flight time nor establish natural frame pacing. Direct original captures, independent byte accounting and fresh sealed replays agree on all **24 producer pools and 72 final pools**, both random-state boundaries and launch scalars. Across four 65-core histories, 4,680 complete final-buffer comparisons agree, plus the 24 producer observations. Source hashes never drive the simulation.

After C20, optional **One volley core (+40 ms)** and **Finish third cycle** advance visits **65–95 / C21–C3F**. The endpoint is **visit 95 / cursor 12 / cycle 3**, with 96 history records. The other three compared starts have no queued shots or effects. In the fourth start, nine more launches consume the remaining queue and ten expiry callbacks create ten effects. All timed objects and queued cells are gone by visit 74; two effects remain at visit 95. Unit 323's weapon-18 ammunition is 20. Select fleet 129 and use **Fleet details**, scrolling inside that text box to the last roster entry if needed.

At recorded visit **66**, details show a **ScatteredMiss** against map-object unit 144, with two scatter attempts. Its HP stays 2. This exact type-25 defense case has a separate admitted entry; ordinary impact calls retain their earlier type bounds, and unverified type-25 damage still fails clearly. The diagram shows fleet positions and numeric projectile/effect details, rather than animating the original impact artwork.

These future steps explicitly supply **prior-frame duration 40 ms at `4AE824`**. The original quotient is computed before expiry; the earlier controlled capture with a zero duration faulted and is retained as evidence. Timing scale `4FB3D0` remains zero. The new continuation reuses movement, timed impact, firing consumption, visual aging and local visibility in recovered order. Fifteen impact random draws and nine firing-media draws explain the fourth start's final random state **2848138203** at clock **817146**. It stops before the fourth aligned decision. No natural frame clock or actual turn movie runs.

Independent accounting covers all **770 changed mapped-image bytes**, **2,232 additional complete buffer comparisons** and 124 frame descriptors. Sealed data and maintained source replays agree byte for byte. Across the four 96-core histories, **6,912 complete final-buffer comparisons** agree, plus the earlier 24 producer observations. These are controlled histories and buffer comparisons, not thousands of distinct gameplay scenarios.

Fleet details include member preparation state, due clock and target. Inactive state-0 due/target fields are labeled explicitly while preserving their raw values. Across the four starts, 47/40/45/46 members change from wait state 1 to request state 2. At the C00 boundary, state 2 is reached; the separate C20 action executes those later request visits. The owner engine shares the first and second decision rules through separately constructed contexts: the earlier first-visit factory still rejects nonzero member states. Random task-2 destinations retry both random draws on exact occupied kind-2 fleet or kind-1 terrain coordinates. A lost task-4 contact in the fourth start pops the queue with the recovered field updates; that pop itself emits no route callback.

Direct original captures compare all **72 complete final world/AI buffers** for the next decision (four starts x 18 pools), plus the clock, phase, random state, route callbacks, source selection and scheduler. Independent native-data accounting and a freshly rebuilt sealed source-only replay agree. The goldens contain hashes rather than state playback data. The following 31 cores additionally match 2,232 full original buffers and 124 clock/phase/scheduler/random descriptors, independently read and freshly replayed from sealed data. Across the full 64-core histories, 4,608 complete buffers agree. These are four supplied histories, not thousands of gameplay scenarios. The source caller's empty-waypoint return and ungated aircraft resource visit are preserved without broadening the movement leaf API. This remains a bounded continuation; later request generation is available only through the separate C20 action described above.

The history selector and gold fleet inspector leave the applied state and source selection F91/U175 unchanged. Compare visits 0 and 15 to inspect Fleet 126's earlier and later positions. **Reset applied cycle** keeps the loaded seed; a pending selector edit needs **Load selected start**, or a fresh Enter press. Held Enter does not reload repeatedly; Escape closes. Fleet details, source observations, return-to-controls and Close stay in the fixed footer at the supported minimum window size.

Direct original-code captures cover **2,304 complete buffer comparisons**: 32 visits × four supplied starts × 18 pools. These include the earlier 16-visit comparison and are not thousands of gameplay scenarios. Forty-four original-derived pool hashes and 128 frame descriptors test the maintained state; recorded snapshots never drive the simulation. Across those four starts, 19 neutral movements and eight AWACS member-resource updates occur. The source caller's flag-1/even-cycle return follows the healthy repair visit; it does not broaden the existing movement API's admitted modes.

The real 375 terrain objects, 64 secondary objects, 65 map columns, initialized AI data and observed guard tail remain. Positive enemy secondary contacts, positive repairs and aircraft return/retirement are explicitly outside this bounded profile. The original 362-byte core span through `410EAA` retains 26 call sites and their gates; this managed schematic compares the 18 world/AI pools while omitting original pixel copying, waits, cache/pointer presentation and remaining input/render work. Each +40 ms game-clock input is supplied separately from the original comparison's scripted system-tick endpoint. Natural frame pacing, aligned decisions after C3F, type-25 damage, later combat, campaign and full Practice gameplay remain incomplete. `--render-scenario-cycle` exports thirty-six schematic previews; thirty-four focused form groups include the modal parent copy and simulated focus/key edges. Physical display, keyboard/controller and audio acceptance remain separate checks.

## Controlled caller-clock study

Open **Recovered maps -> First world cycle (study)… -> Frame caller study…**. This opens an independent copy at core 0, even if the parent has advanced. The parent and Classic battle are preserved.

**One caller frame (+40 ms)** runs the recovered caller order around the existing bounded world model. The clock readout shows **previous / current / game / delta** before the body, inside it, and after completion. The first body sees delta **0**; its completion derives **40**, which the following body observes. The later volley consequently receives its prior duration from the preceding caller completion in this child.

Use **Advance through requests (64)**, **Advance through core 66**, or **Finish through core 95**. The fourth seed, **143514006**, shows the previously compared request and scatter events. The endpoint stays **95 / C3F / cursor 12 / cycle 3**, before the fourth aligned AI. Selecting a recorded view changes inspection only. Click a world marker, or choose **Inspect fleet** for overlapping groups, to move the gold inspector; original selection **F91 / U175** stays distinct. Reset retains the applied seed, while Load applies a pending seed choice. The controls, clock rows, map, details and source observations scroll at the supported minimum size.

The supported original's **112-byte mode-0 header at `4109F0`**, **3-byte epilogue at `410D04`**, and the existing 362-byte world body were compared together. Across four 96-core histories, all **6,912 complete world buffers** match the earlier study and **380 caller clock records** match the reconstructed clock. Independent accounting covers all **6,407 changed mapped-image bytes**, including **1,332 caller-clock bytes**. A sealed data replay and a fresh maintained-source replay agree. Hashes validate the model; captured states never drive it.

This profile still supplies explicit **40 ms samples**, **primary mode 0**, **network mode 0** and captured **timing scale 0**. Core 0 is already complete when the caller comparison begins, and its current clock is seeded explicitly. It does not establish complete initialization, arbitrary sample histories, natural frame pacing, original input/rendering or full Practice gameplay. The isolated source clock model retains its zero-duration quirk; this child admits only the compared fixed-40-ms sequence. The earlier parent actions keep their existing supplied-clock behavior.

## Source startup timing value

In **Frame caller study...**, enable **Use startup timing scale 1000** and then **Load selected start**. The checkbox is a pending choice; the clock heading records the applied profile. Reset keeps the applied seed and profile. The original zero-scale history remains available and unchanged.

For seed **143514006**, advance through requests (64), then finish through core 95. The normal startup value spaces the next firing by **4,000 ms** and sets the first projectile deadline **12,000 ms** after its request. At core 95 the clock is **817146**, with **9 queued cells**, **1 active timed object**, **no transient effects**, and ammunition **29** for source unit 323. Its next firing is **819906** and its deadline is **827906**. The copied source speed is the WORD **15**, whose integer half is 7; the source formula uses truncated distance 84. Early movement rounds to the same integer position **232,355**. This is a source timing comparison, not a calibrated physical speed.

The supported executable's exact ten-byte writer at `42A518` stores **1000** at `4FB3D0`. Only that instruction was applied after the already-completed baseline core, under the same explicit 40 ms samples and primary/network modes 0. All 6,912 complete world buffers and 380 caller records per profile were independently compared. There are **147 changed buffers**, confined to the fourth seed from core 64 onward; all 24 producer observations remain equal. A fresh source-only rebuild checks both timing profiles. This does not establish the rest of initialization, natural frame pacing, general projectile expiry or complete Practice combat. The older parent actions retain their supplied zero-scale contract.

## Fourth aligned AI visit

With **Use startup timing scale 1000** applied, finish the caller study through core 95 and choose **Complete fourth AI (+40 ms)**. This separate finite action reaches **96 / C40 / cursor 20 / cycle 3**, then stops. Earlier core-95 actions keep their bounds; the zero-scale profile does not enable this new visit.

The recovered owner pass renews **178 waiting members** across the four starts (47 / 40 / 45 / 46). Each compared owner pass consumes seven recovered random draws, while route callbacks total 2 / 3 / 2 / 2. These counts describe state renewals, not new shots. For seed **143514006**, the new clock is **817186**, RNG **1763578984**, and the existing nine cells / one unexpired projectile remain, without transient effects. Its firing and deadline remain in the future. The details show the member list, route requests and before/body/completed clock values. History core 95 and the gold inspector remain independent of the applied core 96. Reset retains the applied profile even if the checkbox has a different pending selection.

All 6,912 prior buffers and 380 prior clock records remain exact. The new visit independently matches **72 final pools**, **24 producer pools**, **4 caller headers** and **721 changed mapped-image bytes**, with no unexplained changed image bytes in this bounded comparison. Fresh maintained-source and native form checks cover the separate action. The separate bounded caller runner below extends this controlled history through core 165. General later AI/combat, natural input/render pacing and full Practice remain incomplete.

## Route continuation through core 223

Open **Recovered maps -> First world cycle (study)... -> Frame caller study...**. Enable **Use startup timing scale 1000**, click **Load selected start**, then use **Run to selected core** to reach 165. **Route continuation (223)** opens a separate child copy. The existing caller stays at 165.

In the child, **One frame (+40 ms)** advances once. **Run to target core** advances through the selected core, with a maximum of 223. Target edits and history viewing do not change the applied copy. Equal or earlier targets disable Run. **Reset applied copy to165** preserves the applied seed and pending target. Close returns to the unchanged caller. This is a manual comparison, with no background simulation or video playback.

For **seed 0**, choose target **202** and Run. Fleet **98** is selected automatically. Its copied 64×64 pathfinding grid changes from the supplied `CD` fill, with navigation flag 1. Advance once to **203** to inspect the next waypoint. Gold marks the inspected fleet; cyan marks its retained route target; white shows queued points. Gray cells are blocked (`FF`), dark blue cells are open/unvisited (`FE`), and colored cells show the original search costs. The grid is X-major, with world X increasing right and Y increasing down. These colors and controls are modern inspection aids.

Select an earlier **Recorded view** to inspect it without rewinding. Choose **fleet 100** for the submarine or **120/122** for AWACS movement and resource values. Seed 4294967295 starts its route grid at submarine fleet 100; seed 143514006 uses fleet 96. Seed 731 retains its uninitialized grid through this boundary. The original selection remains Fleet 91 / Unit 175.

The continuation adds **4,176 whole-pool observations and 232 caller headers** across the same four supplied histories. Combined with the retained prefix, **16,128 pools and 892 headers** match independently captured original data through 223. The seventh aligned AI at 192 renews 178 member waits with actual-clock +1250 deadlines and retained targets; this does not imply 178 shots. Three 4,096-byte route grids change at 202. Submarine and AWACS movement, aircraft resource use, and selected-other arrival effects are preserved by the maintained routines. No timed-object expiry occurs in this range.

The child stops **before core 224**, where additional AI and task behavior needs reconstruction. The fixed 40 ms samples, startup timing instruction, diagnostic starting phase, allocator fill and supplied map are comparison inputs. This does not establish natural initialization, frame pacing, full Practice, arbitrary AI histories or a completed game.

## Helicopter support and first projectile expiry

Open **Recovered maps -> Helicopter support and first expiry (study)...**. This direct entry loads a separate BSSB205 comparison at **core 223**, using one of four compared seeds. **Next comparison boundary** visits activation, flight, AI and expiry boundaries; **One frame (+40 ms)** and **Run to target core** allow finer inspection. The tool stops at **365**. **Reset applied copy to223** retains the loaded seed; seed changes take effect only with **Load selected start** or a fresh Enter press. Escape closes.

At **224**, inspect Fleets **145, 149 and 153**: their stored helicopters become active, receive five patrol points and resource 400. At **238/239**, scheduled resource use and movement begin. Gold marks the inspected fleet, cyan numbers show queued points, and white squares mark active timed objects. History inspection changes the viewed record without rewinding the applied simulation or the original selection, which remains Fleet 91 / Unit 175. **Actions** and **Fleet / event details** remain available in the fixed footer at the supported minimum size.

At **288**, the details distinguish the AI producer from the following consumer: each compared start emits **12 helicopter request rows / 120 cells**, which are rejected without creating a new shot. Later compared AI boundaries **320** and **352** retain member waits, request phases and task-stack effects. Separately admitted navigation handles the observed late terrain and installation collisions; earlier navigation and route-study limits remain intact.

For the first expiry, click **Prepare expiry: seed143514006 / core 363**, then **One frame** twice. Core 363 holds the projectile. At **364 / clock 827906**, exact deadline equality retires slot 0 with **NonshipCell**, one impact random draw and one effect. A zero interpolation quotient returns the whole projectile pass; other objects resume at 365. This event establishes no ship damage. Seed 0 instead has a repeat launch at 362; the other compared seeds need not show an expiry here.

The new continuation matches **10,224 additional whole-pool observations and 568 caller headers**, plus all 366 per-frame clock/phase/cursor/cycle/random states in each of the same four histories. Including the earlier prefix gives 26,352 pool observations and1,460 headers; 120 selected AI producer buffers are checked separately. These are observations from four diagnostic histories, not 26,352 gameplay scenarios. The source uses maintained C# and supplied data. Timing scale 1000, phase initialization and 40ms endpoints are explicit comparison inputs. Natural application pacing, general AI, original effect artwork, full Practice and campaign remain incomplete. `--render-scenario-support` exports twelve schematic previews; native owned-window captures and physical input acceptance are separate checks.

## Bounded caller history through core 165

Open **Recovered maps -> First world cycle (study)... -> Frame caller study...**. Apply **Use startup timing scale 1000** with **Load selected start**. A separate **Compared core (0-165)** row offers **Next compared frame** and **Run to selected core**. These are manual inspection controls over the compared sequence, with a supplied 40 ms sample per update. They do not start a background game loop.

The target must be later than the applied core. Editing it does not advance or rewind anything. At core 165 both actions disable. A pending seed or timing checkbox change applies only with Load; Reset keeps the applied seed and timing profile while retaining the pending target. The zero-scale baseline remains available with its old core-95 bound, and does not enable the new runner. Enter retains its existing Load shortcut.

The earlier buttons keep their endpoints. **Finish through core 95** stops at 95; **Complete fourth AI** stops at 96. **Next fourth-cycle frame** advances within 97-127, **Finish fourth cycle (127)** stops before the next decision, and **Complete fifth AI** performs only core 128. The separate compared runner can cross those boundaries and continue through core 165. History viewing changes inspection rather than the applied copy. Gold identifies the inspected fleet, separately from source Fleet 91 / Unit 175.

The later controlled decisions show preparation waits becoming ready at **128 / C60**, then request execution at **160 / C80**. Across the four compared starts, 178 member records change at each boundary; these are state transitions, not 178 shots. Seed 0 creates an additional class-1 / weapon-18 timed object from unit 328 at C80. Its media choice is derived from the recovered selector; no movie plays in this study.

For seed **143514006**, set the target to **164** and run, then use **Next compared frame**. Open **Clock / world details** to compare:

| Core | Game clock | Queued cells | Active timed objects | Tracked unit 323 ammo | Next firing timer |
| --- | --- | --- | --- | --- | --- |
| 164 | 819906 | 10 | 1 | 29 | 819906 |
| 165 | 819946 | 9 | 2 | 28 | 823946 |

Equality holds at core 164. The first update strictly after the timer fires once, and sets the next firing to **actual clock 819946 + 4000**, rather than adding the period to the old timer. The first projectile's separate deadline **827906** remains unexpired; no transient effect is created in these two updates. Tracked-unit diagnostics are independent of the gold fleet inspector. Select history 164 after applying 165 to inspect that earlier state without rewinding the copy.

The reconstructed sequence independently matches **11,952 complete pool observations** and **660 caller headers** across four 166-record histories. Running each history in one operation or in twelve chunks gives the same computed state. These are repeated observations from four histories, not thousands of gameplay scenarios; recorded hashes validate the simulation and do not supply its runtime state.

The comparison begins after an already-complete core 0. Its phase counter is seeded with the diagnostic tag `0x13579BDF` before that core, and reaches `0x13579BE0` afterward. Primary/network modes 0, the chosen timing profile, allocator/context inputs and explicit 40 ms samples are supplied. Narrow UI/owner fields remain opaque where their meaning is unresolved. This does not establish natural startup/pacing, arbitrary sample histories, general later AI, hits/damage, projectile expiry, original input/rendering or a complete Practice mission.

## Ordinary setup and selective reset

Open **Recovered maps -> Ordinary setup and repeat (study)...**. This compares a reconstructed ordinary **game-state 2** setup with a controlled second invocation. It reuses the existing map loader, sparse reset and formation code. It is a separate inspection tool; Classic battles retain their current behavior.

Choose one of four compared first seeds and click **Load selected first setup**. **Prepare supplied input** adds diagnostic values to unused Ship 1499 and Fleet 249, advances a supplied phase marker by 65 and supplies unsigned game clock `0xFFFFFFF0`. **Run second setup** applies the recovered reset and resource sequence. The comparison shows which unused fields survive and which clear: the inactive HP field remains 4660 and fleet owner remains -7, while links, grid cells and reset flags clear. Both slots stay inactive. **Reset applied study** keeps the loaded first seed; pending selector changes require Load. The view selector inspects first/input/second records without rewinding the applied state. Enter applies the selected seed once per press; Escape closes.

The original comparison executes whole `42B940` under an explicit ordinary game-state-2 profile: reset `42B5A0`, initialization `42B780`, resource wrapper `402D40` and the source return. Game state 2 (`4E3868`) and view context 7 (`4FB3D8`) are distinct. The active filename is BSSB201.SCN while this resource selector loads BSSB202.SCN. Camera initialization is 320,320 with scales 9,6 and target zoom 9. The map contains no kind-5 cells, so positive kind-5 construction remains unsupported.

Four controlled original seed pairs cover eight invocations, **88 complete before-regions and 88 complete after-regions**, eight preset tables and 216 scalar observations. Separate reset/initialize evidence covers 20 numeric cases, 220 complete regions and 540 scalar observations. These counts describe supplied numeric comparisons, not gameplay scenarios. Public goldens come directly from sealed original captures; private independent readers and fresh data-only replays verify the full buffers. The study exposes no native original-code execution.

Original file access, seed-clock sampling, UI callbacks and heap compaction were explicit adapters. Recorded source allocation/UI counts are observations, not a renderer or the managed build's actual allocations. The source map path allocates 65 columns but frees 64 plus its table on repeat, retaining one unused old column in the supplied allocator; the harness releases all owned blocks afterward. The modern study uses managed buffers. The earlier map-teardown tool covers a separate cleanup slice. This ordinary-state-2 study does not establish two completed original battles, natural application startup, arbitrary active warm-state merging, original CRT heap behavior, SCN column mutation, remaining mapped globals, live AI or playable Practice. The separate scenario study above covers the compared game-state-5 startup and first decision. Unsupported continuation fails clearly. `--render-ordinary-setup` exports eight previews; the focused UI check covers four form groups.

## Selection cache and frame history

Open **Recovered maps -> Equipment damage and continuing salvo (study)...**. The new **Selection cache (after visibility)** option depends on **Post-combat local visibility**. It defaults off. When visibility is off, the cache checkbox is disabled and retains its preferred check state; **Load selected copy** applies only the enabled combination. **Reset applied copy** keeps the loaded modes and leaves pending controls alone. Existing core-only and visibility-only modes retain their behavior.

The recovered `4141A0` path runs after visibility under the separately recorded **view context 5** (`4FB3D8`). This is distinct from the startup **game state 5** (`4E3868`), even though both values are 5 in this fixture. It copies the unsigned byte at offset 468 of selected Fleet 14 into a separate integer cache. The summary shows applied value and visit count; the history table and viewed details show the selected historical record. The visit count is a modern diagnostic. After **Load -> Place copied target -> 1 source frame**, the cache is 0 and visits 1. At frame 422 it is still 0 with 422 visits; selecting frame 1 in history leaves the applied frame at 422 while showing one historical visit.

The controlled original composition records **844 separate cache observations** across the two 422-frame histories. Its **850 existing complete world packets** match the visibility-only baseline exactly. The cache DWORD is outside that packet format, so separate native sidecar records and a complete mapped-image write guard establish its behavior. A standalone original numeric experiment covers all 256 byte values at six supplied fleet addresses with two prior-cache patterns; the public checks retain twelve independent boundary records, including 128 and 255. Those numeric cases are not gameplay scenarios. The actual joined world has cache 0 throughout. Static selection-repair code can write a roster index to this byte, but this cache path copies the raw value without validating an index.

This option reconstructs one context-dependent cache update in a bounded study. Other view contexts, selection input, actual original UI/media, tracking, camera/pointer startup, the whole frame caller and full Practice gameplay remain incomplete. No duplicate firing/movement implementation or changed Classic battle behavior was added. The existing world-packet format and earlier profile limits remain intact. `--render-continuing-salvo` exports twenty-six previews; its focused UI check covers seven form groups.

## Post-combat visibility comparison

Open **Recovered maps -> Equipment damage and continuing salvo (study)...**. The new **Post-combat local visibility (recovered)** checkbox defaults off, preserving the v0.177 core-only baseline. Changes stay pending until **Load selected copy**; **Reset applied copy** retains the applied mode and leaves pending controls alone. This comparison option belongs to the separate study and does not change Classic battles.

When enabled, the already recovered original `4282C0` visibility producer runs after timed objects, primary firing and effects, before clock completion, at the position used by the original frame routine. The compared context has owner 0, local owner 0 and context value 5, which takes its unfiltered branch. The summary and viewed-record details show the applied mode, Fleet 15's current level and Fleet 16's far-contact flag. After **Place copied target -> 1 source frame**, the baseline shows level 3 / far flag 1; the post-pass mode shows 0 / 0. This fixture has no positive human-observer radius experiment, so this is not a complete fog-of-war presentation.

The two modes have separate original-code datasets of **850 complete packets each**, covering two 422-frame histories and release per mode. An independent byte comparison of both native runs changes only the visibility fields in this fixture; combat, timing, score, UI-count and random-state bytes remain identical. That result must not be generalized to different worlds, owners or sensor setups. The post-enabled source records 844 actual calls with their owner/context values, and the maintained model matches every complete packet. Omitted-pass controls detect the missing update.

The shared simulation implements the optional pass; no duplicate firing or movement implementation was added. Whole frame orchestration, tracking, the earlier visibility branch, presentation, natural pacing and full Practice gameplay remain incomplete. Requested-cell markers and visibility numbers are inspection aids. The detailed equipment and continuing-salvo checks below still apply in either compared mode. `--render-continuing-salvo` now exports twenty-six previews, and its focused UI check covers seven form groups.

## Equipment damage and continuing salvo study

Open **Recovered maps -> Equipment damage and continuing salvo (study)...**, then **Place copied target**. This separate 422-frame profile follows equipment removal, hull loss, readiness and the next queued shot. The live summary now includes unit 26's HP and relevant grid cells. Earlier profiles keep their bounds, including the 371-frame Fourth queue study.

**Watch equality (381)** resolves seed 731's weapon 17 at its exact deadline 27545, producing a miss without damage. Projectile expiry at equality differs from the strict firing timer checked later. **Watch prepare (385)** sets members to state 1 with deadline 28955 while preserving carried queues and Fleet 17's waypoint, goal 2 and deadline 18905.

With **seed 0**, **Watch equipment (386)** produces `Damage` against unit 26 for 100 points while HP stays at 3. Its equipment row changes from `1,34,10,0` to `0,34,10,0`, and cell 6,3 changes from 2 to 6. Two equipment entries remain, so the hull segment is not lost. The score becomes 550, counted refresh total 4 and raw selector 3.

With **seed 731**, **Watch impact (411)** produces a different result: weapon 18 removes a complete segment from unit 26, reducing HP from 3 to 2, clearing the row and setting cell 3,2 to 8. It awards 200 points, bringing the score to 650, counted refresh total to 5 and raw selector to 3. No unit is destroyed. **Watch movement (412)** shows Fleet 17's seventh step to 230,229 or 457,211. The modern close-up spans +/-24 source units. **Watch before ready (416)** still shows state 1; **Watch ready (417)** changes it to 2 with deadline 28955 retained.

**Watch timer17 (421)** holds at equality 29145. **Watch next shot (422)** reaches clock 29185. Seed 0 first resolves its old weapon 18 as `ScatteredMiss` against unit 26: HP 3, score 550 and refresh total 4 remain, with raw selector 2. Primary firing then creates projectile 12 in the newly freed slot 0. Seed 731 also launches its next weapon 17 in slot 0, retaining the previous damage result. Both histories end with one active weapon 17, ammunition 26/142 and queues 9/8. New requests are 1,4 or 3,4, with deadlines 29485 or 29635; the current occupant is unit 27, type 7, HP 5. These facts predict no future hit, miss or damage. **Finish + release** retains 425 records and frees the copied heap; it is not mission completion.

The profile matches **850 complete original packets across two 422-frame histories**, including release, with independent fresh data-only replay and goldens derived directly from original bytes. The initial original-code run stopped at the existing four-refresh limit; its partial evidence is preserved separately. A later run admitted the fifth counted refresh only under the observed unit-26 HP-2 / score-650 / cell-8 state. Other guards stayed in place, and seed 0 needed no extra refresh allowance. This does not validate actual source UI or media. Type-7 damage, HP-1 damage/destruction, attached callbacks, later impacts, full startup/world orchestration, general AI, tracking and natural pacing remain outside; the optional post-combat pass has the separate scope described above. Supplied 40 ms samples, reset-derived buffers, isolated actors, restored sensors, raw difficulty 3, seeds 731/0 and disabled media remain fixtures; plots, history and the 60 ms viewing timer are modern aids. `--render-continuing-salvo` exports twenty-six previews; `--continuing-salvo-ui-check <report>` checks its seven packaged form groups.

## Volley completion and fourth queue cycle study

Open **Recovered maps -> Volley completion and fourth queue cycle (study)...**, then **Place copied target**. The shorter checkpoint controls focus on the remaining shots and the next request cycle. Earlier studies retain their bounds, including the 328-frame Carried orders profile.

**Watch seed-0 expiry (332)** resolves only seed 0's weapon 17: `ScatteredMiss` against unit 27, a type-7 unit. Its defense indicator bytes change from 5/0 to 50/50; HP, score and counted UI stay unchanged. **Watch all resolved (337)** also resolves seed 731's weapon 17 against unit 28 with HP 1. That shot also misses, with one scatter attempt and zero damage or points. Both histories now have no active projectile, score 450, refresh totals 4 or 3, and raw selector 2. No unit is destroyed.

**Watch before move (348)** then **Watch movement (349)** shows Fleet 17's fifth scheduled step, from 230,238 to 230,235 or 454,202 to 455,205. This boundary is verified from consecutive original packets; scheduled steps need not be uniformly 32 frames apart. The modern close-up spans +/-20 source units. **Watch producer (353)** fills carried queues 9/8 to 10/10, returns the members to state 0 and rejects unit 33's invalid request for the fourth time. It preserves firing timers, ammunition, RNG, score and counted UI.

**Watch timer18 (367)** holds at equality 26985; **Watch launch18 (368)** creates projectile 10 at clock 27025, leaving unit 30 at ammunition 26 and queue 9. **Watch timer17 (370)** holds at equality 27105; **Watch paired shots (371)** creates projectile 11 at clock 27145, leaving unit 31 at ammunition 143 and queue 9. Two projectiles remain active. Weapon-18 deadlines are 28739 or 29167; weapon-17 deadlines are 27545 or 27745. Current requests and occupants predict no later outcome. **Finish + release** retains 374 records and frees the copied heap; this is not mission completion.

The profile matches **748 complete original packets across two 371-frame histories**, including release, with independent fresh data-only replay and goldens derived directly from original bytes. The type-7 entry admits only the exact compared defense-only callback; the ordinary public impact API keeps its previous type-1-to-4 boundary. Type-7 damage, HP-1 damage/destruction and attached callbacks are not generalized. Supplied 40 ms samples, reset-derived buffers, isolated actors, restored sensors, raw difficulty 3, seeds 731/0, disabled media and counted UI remain fixtures. Plots, history and the 60 ms viewing timer are modern aids. Later impacts, actual source UI/media, full startup/world orchestration, general AI, tracking, post-visibility and natural pacing remain outside. `--render-fourth-queue` exports nineteen previews; `--fourth-queue-ui-check <report>` checks its four packaged form groups.

## Carried orders and next damage study

Open **Recovered maps -> Carried orders and next damage (study)...**, then **Place copied target**. This separate 328-frame profile combines the next preparation, continued queued firing, readiness and damage result. Earlier studies retain their limits, including the 288-frame profile.

**Watch prepare (289)** sets members 30/31/33 to state 1 with deadline 25115, keeping their carried firing queues and Fleet 17's waypoint, goal 2 and deadline 18905. **Watch before move (317)** then **Watch movement (318)** shows the fourth scheduled step: 230,241 to 230,238 for seed 731, or 453,199 to 454,202 for seed 0. The modern close-up spans +/-16 source units to keep these displacements visible.

**Watch timer (319)** reaches firing timer 25065 exactly and holds. **Watch queued shot (320)** creates the ninth projectile at clock 25105 while the members remain in preparation state 1. Unit 31's ammunition becomes 144 and queue 8; unit 30 remains at 27 and queue 9. This distinguishes request preparation from execution of already queued orders. **Watch ready (321)** changes the members to state 2 without changing deadline 25115.

**Watch damage (328)** reaches clock 25425: weapon 18 in slot 0 damages unit 28 from HP 2 to 1 and changes requested cell 8,1 to code 8. Seed 731 awards 75 points from a previously damaged segment; seed 0 awards 250 from different equipment and cell state. Both scores become 450. One counted source UI refresh is requested, bringing totals to 4 or 3, with raw selector 3. No unit is destroyed. The red ring identifies this observed requested cell. One weapon 17 remains, requesting 8,2 with deadline 25755 or 3,3 with deadline 25555. These current occupants establish no future hit or miss. **Finish + release** retains 331 records and frees the copied heap; it is not mission completion.

The profile matches **662 complete original packets across two 328-frame histories**, including release, with independent fresh data-only replay. Goldens come directly from original bytes. Supplied 40 ms samples, reset-derived buffers, isolated actors, restored sensors, raw difficulty 3, seeds 731/0, disabled media and counted source UI remain fixtures. Plots, requested-cell marks, history and the 60 ms viewing timer are modern aids. Later impacts, actual source UI/media, full startup/world orchestration, general AI, tracking, post-visibility and natural pacing remain outside. `--render-carried-damage` exports seventeen previews; `--carried-damage-ui-check <report>` checks its four packaged form groups.

## Volley expiry and third movement study

Open **Recovered maps -> Volley expiry and third movement (study)...**, then **Place copied target**. This separate profile follows the weapon 17 launched at frame 269 and the next Fleet 17 movement. Earlier studies, including the 270-frame Third queue cycle, retain their limits.

**Watch next expiry** reaches frame 283 / clock 23625 for seed 731, or frame 287 / clock 23785 for seed 0. Both shots produce `ScatteredMiss`, one scatter attempt, zero points and no HP, grid or source UI change. Last victim becomes unit 25 (type 4) or unit 28 (type 2). Scores remain 375 or 200, source refresh totals 3 or 2, and raw selector 2. Only weapon 18 in slot 0 remains, requesting 8,1 with deadline 25413. The cross marks the requested cell; the random scattered position is not drawn.

**Watch before move (285)** still shows Fleet 17 at 230,244 or 452,196. **Watch movement (286)** advances it to 230,241 or 453,199, retaining its carried waypoint, goal 2, navigation 0 and deadline 18905. Seed 731's expiry occurs before this movement; seed 0's occurs after it. The modern route close-up now spans +/-12 source units so the third step fits. **Watch bound (288)** stops at clock 23825 before owner visit 289 and the remaining weapon-18 impact. **Finish + release** frees the copied heap and retains 291 records; it is not mission completion. History inspects a prior record without rewinding the applied state.

The profile matches **582 complete original packets across two 288-frame histories**, including release, with independent fresh data-only replay. Reset-derived buffers, isolated actors, restored sensors, raw difficulty 3, seeds 731/0, media disabled and supplied 40 ms samples are explicit fixtures. Source UI refresh is counted; actual source UI/media, later impacts, full startup/world orchestration, tracking, post-visibility and natural pacing are outside this study. Plots, history and the 60 ms viewing timer are modern aids. `--render-next-volley` exports seventeen previews; `--next-volley-ui-check <report>` checks its four form groups with packaged resources.

## Third queue cycle study

Open **Recovered maps -> Third queue cycle (study)...**, then **Place copied target**. This separate study follows a third ready-member request producer and the next two queued launches. The earlier 65/81/96/128/192/224/256-frame studies retain their bounds.

**Watch producer (257)** reaches clock 22585. Members 30/31/33 execute and become state 0. Carried queues 9/8 fill to 10/10 without resetting their firing timers; unit 33's invalid request is rejected for the third time. No projectile is created at that visit, and stock, score, RNG and UI counters stay unchanged.

**Watch timer (266)** reaches unit 30's firing timer 22945 exactly, so it holds. **Watch launch (267)** creates weapon 18 in slot 0, requesting 8,1 with deadline 25413; stock becomes 27 and its queue 9. **Watch timer (268)** reaches unit 31's timer 23025 exactly and holds. **Watch launches (269)** includes weapon 17 in slot 1, taking its stock to 145 and queue to 9. Eight projectiles have been constructed and consumed from requests; two remain active. New projectiles first interpolate on the following source frame.

Seed 731's new weapon-17 request is 6,2 with deadline 23615; seed 0 requests 8,2 with deadline 23765. These requests establish no hit or miss outcome. **Watch bound (270)** stops at clock 23105 before both new impact callbacks. Fleet 17 remains at 230,244 or 452,196, with goal 2, navigation value 0 and its retained waypoint. The result marker and Last outcome still describe the earlier sixth expiry. **Finish + release** frees the copied heap and retains 273 inspection records; it is not mission completion. History, focus loss, Reset, held Enter, Pause and Close retain the earlier studies' behavior.

The composition matches **546 complete original state packets across two 270-frame histories**, including release, with independent fresh data-only replay. The wider private 320-frame experiment stopped at an unsupported expiry guard and supplied no completed 320-frame match. Reset-derived buffers, isolated actors, restored sensors, raw difficulty 3, seeds 731/0, disabled media and supplied 40 ms samples remain explicit inputs. The original UI refresh boundary is counted. Plots, result marks, history and the 60 ms viewing timer are modern inspection aids; actual scatter positions are not drawn. New impacts, owner visit 289, further movement/firing, actual source UI/media, tracking, post-visibility, full startup/world orchestration and natural pacing remain outside this study. `--render-third-queue` exports seventeen previews; `--third-queue-ui-check <report>` checks its four form groups with packaged resources.

## Readiness and volley expiry study

Open **Recovered maps -> Readiness and volley expiry (study)...**, then **Place copied target**. This separate study carries the firing history through the next readiness transition, all six projectile expiries and the second scheduled fleet step. The earlier 65/81/96/128/192/224-frame studies retain their bounds.

**Watch ready (225)** reaches clock 21305. Members 30/31/33 enter state 2 because deadline 21275 has passed; the stored deadline remains. Fleet 17 has a nonempty waypoint and navigation value 0, so the aligned owner changes goal 4 to goal 2 and rewrites its last occupied point from the cached destination. The one waypoint keeps its value, and deadline 18905 stays. The empty-route intent dispatcher does not run, so it schedules no new wait. No new shot or request is created here.

**Watch sixth expiry** reaches frame 228 / clock 21425 for seed 731, or frame 233 / clock 21625 for seed 0. Projectile expiry includes equality with its deadline, unlike the strict firing timers shown earlier. Both outcomes are scattered misses against unit 26; the recovered search takes one attempt for seed 731 and two attempts for seed 0. Neither changes points, hull HP or target cells. Scores remain 375/200 respectively, unit 26 keeps 3 HP, and all six constructed projectiles have now retired. The blue cross marks the requested cell, 3,2 or 6,2; the actual scatter position is not drawn.

**Watch before move (254)** and **Watch movement (255)** show the second source scheduler visit to fleet 17. Seed 731 moves to 230,244; seed 0 moves to 452,196. The close-up shows total displacement 0,-6 or 2,6 from the initial position. Goal 2, the first waypoint and navigation value 0 remain. The world route and movement close-up use original units with modern graphics and leave simulation timing unchanged.

**Watch bound (256)** stops at clock 22545, before aligned owner visit 257 and further firing. The three members remain ready in state 2; carried queues are 9/8/0 and stocks 28/146/60. **Finish + release** frees the copied heap and retains 259 inspection records. Zero active projectiles here is not mission completion. History changes only the view; focus loss, Reset, held Enter, Pause and Close retain the earlier studies' behavior.

This composition matches **518 complete original state packets across two 256-frame histories**, including release, with independent fresh data-only replay. Reset-derived buffers, isolated actors, restored sensors, raw difficulty 3, seeds 731/0, disabled media and supplied 40 ms samples are explicit inputs. Four phase-worker pairs are net no-ops only in this no-aircraft/no-yard fixture. The original UI refresh boundary is counted. Plots, result marks, history and the 60 ms viewing timer are modern inspection aids. Owner visit 257, further firing, actual source UI/media, tracking, post-visibility, full startup/world orchestration and natural pacing remain outside this study. `--render-moving-cycle` exports seventeen previews; `--moving-cycle-ui-check <report>` checks its four form groups using packaged resources.

## Waypoint and continuing fire study

Open **Recovered maps -> Waypoint and continuing fire (study)...**, then **Place copied target**. This separate study carries the recovered firing history into AI waypoint emission and the first scheduled fleet movement. The earlier 65/81/96/128/192-frame studies retain their bounds.

**Watch waypoint (193)** reaches clock 20025. The three firing members enter state 1 with deadline 21275. Fleet 17's task 2 advances from goal 3 to goal 4 and emits its first waypoint: 250,0 for seed 731 or 530,490 for seed 0. Its stored deadline remains 18905. Its world position stays fixed at this point.

**Watch timer (217)** reaches unit 31's timer 20985 exactly, so no new shot fires. **Watch next shot (218)** creates the sixth projectile, taking its stock to 146 and queue to 8. Seed 731 requests cell 3,2 with deadline 21425; seed 0 requests 6,2 with deadline 21625. **Watch expiry (220)** resolves the remaining weapon-18 projectile: primary-defense stop against unit 25 for seed 731, or one-attempt scattered miss against unit 26 for seed 0. Neither adds points or changes hull HP. One weapon-17 projectile remains in flight.

**Watch before move (222)** and **Watch movement (223)** expose the source scheduler's first visit to fleet 17 after waypoint emission. Seed 731 moves from 230,250 to 230,247; seed 0 moves from 450,190 to 451,193. Goal 4, the first waypoint and navigation value 0 remain. Below the flight plot, the route panel shows the world from 0 to 640 source units and a separate first-step close-up. Gold marks the current position, gray the initial position and cyan the requested waypoint. These are modern inspection aids; they do not move the fleet or change timing.

**Watch bound (224)** stops at clock 21265, before owner visit 225, readiness deadline 21275 and the next expiry. **Finish + release** frees the copied heap and retains 227 inspection records. History selects a view without rewinding the applied state. Focus loss pauses; Reset, held Enter and Close follow the earlier studies' rules. Pause and Close stay fixed while the route, details and history scroll.

The composition matches **454 complete original state packets across two 224-frame histories**, including release, and passed independent fresh data-only replay. Reset-derived buffers, isolated actors, restored sensors, raw difficulty 3, seeds 731/0, disabled media and supplied 40 ms samples are explicit inputs. The original UI refresh boundary is counted. The plots, result marks, history and 60 ms viewing timer are modern. The actual scattered impact position is not drawn. Owner visit 225, later expiry, actual source UI/media, tracking, post-visibility, full startup/world orchestration and natural pacing remain outside this study. `--render-moving-volley` exports seventeen previews; `--moving-volley-ui-check <report>` checks the four new form groups using packaged resources.

## Sustained firing cycle study

Open **Recovered maps -> Sustained firing cycle (study)...**, then **Place copied target**. No map setup is required. The earlier first-volley, first-impact and second-impact studies retain their original bounds. This separate study follows the carried firing queues through a second request-producer cycle, five constructed projectiles and four expiry outcomes.

Use **Watch ready (129)** and **Watch third outcome**. In seed 731 the third expiry is stopped by the primary-defense branch at frame 130; seed 0 scatters and misses at frame 133. These events add no points and do not change hull HP. **Watch producer (161)** fills the carried queues to 10/10 without resetting their firing timers. Unit 33's range-invalid request is rejected again.

**Watch timer (165)** reaches clock 18905 exactly: no new shot fires. Advance one frame to see weapon 18 launch at 166; **Watch next launches (167)** includes weapon 17. Their queues are now 9/9 and ammunition is 28/147. **Watch later outcome** shows seed 731's frame-184 cell result: cell 8,1 changes from 2 to 7, adding 175 points for a total of 375, while victim 28's hull HP stays 2. Seed 0 instead scatters and misses at frame 185; its total stays 200.

**Watch bound (192)** stops at clock 19985 with one projectile still in flight, before owner visit 193 and its deadline 21087. **Finish + release** frees the copied heap and retains 195 inspection records. History selection changes only the view; Reset, focus loss, held Enter and Close follow the earlier studies' rules. Pause and Close stay fixed while the rest scrolls. A red ring marks a compared damage result; a blue cross marks the requested cell for a stopped or missed shot. The actual scattered impact position is not drawn.

This composition matches **390 complete original state packets across two 192-frame histories**, including release, with independent fresh data-only replay. Reset-derived comparison buffers, isolated actors, restored sensors, raw difficulty 3, seeds 731/0, disabled media and supplied 40 ms samples are explicit inputs. The original UI refresh boundary is counted. The plot, result marks, history and 60 ms viewing timer are modern inspection aids. Actual source UI/media, owner visit 193, the remaining expiry, tracking, post-visibility, full startup/world orchestration and natural pacing remain outside this study. `--render-sustained-fire` exports sixteen previews; `--sustained-fire-ui-check <report>` checks its four form groups using packaged resources.

## Second impact and next launch study

Open **Recovered maps -> Second impact and next launch (study)...**, then **Place copied target**. No map setup is required. Watch the first launch and equipment hit, then use **Watch next AI (97)**, **Watch next launch (116)** and **Watch second hit (126)**. The second hit reduces victim 28 from 3 HP to 2, changes cell 8,0 from 6 to 8, and brings attacker 1's total to 200 points: it adds 100 points.

At frame 97 the three prepared members enter state 1 again, with deadline 17435; fleet 17 retains its earlier wait. The carried primary queue creates a third projectile at frame 116. Three have been constructed in total, two are active at that moment, and one remains after the second hit. The per-frame refresh becomes 1 on each damaging hit and then clears; its cumulative count reaches 2. The plot's hit caption distinguishes equipment damage from segment damage.

**Watch bound (128)** stops at clock 17425, before the next readiness deadline, AI visit and third expiry. **Finish + release** retains all 131 history records while freeing the copied heap. History and unit selection pause viewing without rewinding the applied copy. Focus loss pauses, Reset keeps the applied seed and pending edits separate, Enter loads once per press, and Escape closes. The earlier 96-frame first-hit and 81-frame flight studies retain their bounds.

This composition matches **262 complete original state packets across two 128-frame histories**, including release, with independent fresh data-only replay. Reset-derived empty buffers, isolated actors, restored sensors, raw difficulty 3, seeds 731/0, disabled media and supplied 40 ms samples are explicit inputs. The original UI refresh boundary is counted. The plot, hit ring, history and 60 ms playback timer are modern inspection aids. Actual source UI/media, owner visit 129, third expiry, lethal destruction, tracking, post-visibility, full startup/world orchestration and natural pacing remain outside this study. `--render-second-impact` exports twelve previews; `--second-impact-ui-check <report>` checks the four new form groups using packaged resources.

## First equipment impact study

Open **Recovered maps -> First equipment impact (study)...**, then **Place copied target -> Watch launch (65) -> Watch first impact**. With seed 731 the first hit occurs at frame 82 / clock 15585; seed 0 reaches it at frame 84 / clock 15665. The target's cell changes from 2 to 6 and attacker 1 gains 100 points while the victim's total HP stays at 3: this is equipment damage. One later projectile remains active. Scroll down for the orange-red hit ring and the view-only history.

The per-frame refresh count is 1 on the hit frame, then returns to 0; its cumulative count remains 1. **Watch bound (96)** stops at clock 16145, before the next aligned AI visit and the second projectile's deadline. **Finish + release** frees the copied study heap and retains the inspection data. Reset preserves pending seed edits; history, unit selection and focus loss pause playback. Enter loads once per press; Escape closes. Earlier studies retain their bounds.

This controlled composition matches **198 complete original state packets across two 96-frame histories**, with independent fresh data-only replay. Reset-derived orders, indexed empty projectile/effect pools, isolated actors, restored sensors, raw difficulty 3, seeds 731/0, disabled media and supplied 40 ms clock samples are explicit comparison inputs. The original selected-unit UI boundary is counted, not executed. The plot, hit ring, history and 60 ms playback timer are modern inspection aids. Actual source UI/media, the next AI visit, second impact, lethal destruction, early tracking, post-visibility, full startup, complete world orchestration and natural pacing remain outside this study. Export twelve previews with `--render-first-impact`; `--first-impact-ui-check <report>` runs its four form groups against packaged resources.

## First volley timeline study

Open **Recovered maps -> First volley timeline (study)...**, then **Place copied target**. Use **Watch first AI visit**, **Watch ready (33)**, **Watch launch (65)** and **Watch flight (81)** to follow one continuous, supplied-clock copy. At frame 65 the original rules consume two requests and create two projectiles, reject unit 33's out-of-range request, and leave nine queued cells each for units 30 and 31. Ammunition reads 29 / 149 / 60.

Motion runs before firing in the recovered source order, so the new projectiles first move on frame 66. At frame 81, clock 15545, both remain active and the study stops before first expiry. Scroll down for the close-up and history. Cyan is unit 30, orange unit 31, and the white ring marks the inspected unit. Destinations show requested cells, not confirmed hits. **Finish + release** releases the copied study heap while retaining history for inspection.

Seed 731 and seed 0 match **168 complete original packets across two 81-frame histories**, with independent fresh data-only replay. Reset-derived empty order/projectile/effect buffers, isolated target, restored sensors and supplied 40 ms samples are explicit comparison inputs. The phase worker pair is a verified net no-op only in this no-aircraft/no-yard fixture. The 60 ms viewing timer, close-up and history are modern inspection aids. History/unit selection and focus loss pause; Reset restores the applied seed while pending edits remain; Enter loads once per press; Escape closes. Earlier studies remain separate. This earlier study excludes impact and damage; early tracking, post-visibility, full startup, natural pacing and the complete Practice world frame remain unestablished. Export twelve previews with `--render-expanded-volley`; `--expanded-volley-ui-check <report>` checks the four new form groups with packaged resources.

## First consumer flight study

Open **Recovered maps -> First consumer flight (study)...**. The separate copy starts after the verified first consumer pass, using timer 12345 and an empty initial projectile pool. Click **1 supplied update**, **Up to 32 updates**, or **Watch to boundary** to inspect the two projectiles. The close-up shows source world X across and Y down; numeric rows show the recovered coordinates and deadlines. Integer rounding can leave a coordinate unchanged on a step.

The default supplied delta is 40 ms. **Advance to first deadline - 1** stops at clock 15554 for seed 731 or 15654 for seed 0, retaining both active projectile records. A final shorter clock jump retains the applied prior delta; no expiry or hit is executed. Compare the original-checked deltas 1, 16 and 333, then **Load selected copy**. These are explicit diagnostic clock inputs; the 60 ms playback cadence is a modern viewing aid.

Reset restores the applied seed/delta while retaining pending edits. History and **Inspect unit** change only the view and pause playback; focus loss also pauses without automatic resume. Scroll to see the complete history table, while Pause and Close stay fixed. Enter loads once per press; Escape closes. This composition matches **1,535 complete original future states across eight supplied histories**, with a separate fresh data-only replay. Ships, consumed requests, ammunition and RNG remain at their copied launch values. Flight stops strictly before the first expiry, including the other projectile's later deadline. Impact, effects, damage, further AI firing, the complete parent frame and natural battle pacing remain outside this study. Earlier guarded flight studies retain their contracts. Export eleven previews with `--render-first-flight`; `--first-flight-ui-check <report>` checks the four new form groups against packaged resources.

## First consumer pass study

Open **Recovered maps -> First consumer pass (study)…**. The prepared copy starts with the previous study's frame-65 requests. Click **Consume one pass** to inspect queue shifts, range admission, ammunition and constructed projectile records. The default supplied timer 12345 and empty pool create two records: units 30/31 each consume one request and one round; out-of-range unit 33 clears its ten requests without using ammunition. **Inspect unit** changes only the displayed queue/grid. Green circles mark constructed projectiles' requested cells, not hits.

Compare **One free slot (79)** and **Full (0 free)**, then **Load selected copy**. With one free slot, unit 30 receives it while unit 31 still consumes its request without stock loss. With a full pool both requests are consumed without creating objects or spending stock. A timer equal to the fixed consumer clock 14905 holds all rows; retained diagnostic timer values demonstrate separate clamping. Reset restores applied seed/timer/capacity while retaining pending edits. The before/after history is view-only; Enter loads once per press, Escape closes, and details scroll while Close stays visible.

This isolated one-pass composition matches **30 complete original consumer states** across two seeds, five timer fixtures and three capacity fixtures. Unrelated primary rows' X slots are explicitly cleared in the copied queue; original assets and producer state are preserved. The supplied timers, fixed clock, initial last-target value, positive stock and inactive capacity reservations are diagnostic inputs. This does not run projectile flight, impact, damage, depletion callbacks or the complete original parent frame, and does not establish natural Practice pacing. Earlier studies keep their original limits. Export eleven previews with `--render-first-consumer`; `--first-consumer-ui-check <report>` checks the four new form groups against packaged resources.
## First coupled cell requests study

Open **Recovered maps -> First cell requests (study)…**. **Place copied target**, then watch the first AI visit, second AI visit, and request producer. Frame 1 prepares members; frame 33 makes them ready; frame 65 stores 30 grid slots across units 30/31/33 using weapons 18/17/15. Their state returns to 0 while the raw deadline and target fields remain. Choose **Inspect unit** to view its queued cells; grid rows are X and columns are Y. Gold counts represent queue slots. **Finish + release** preserves the history and requests for inspection.

The separate 65-frame factory admits raw difficulty 3 and seeds 731/0, matching **136 complete original state snapshots**. Earlier 33-frame and no-target contracts remain unchanged. Stored timer DWORDs are retained diagnostic input patterns; the request producer preserves them. This study excludes the order consumer, ammunition use, launched shots and damage. It does not establish natural battle pacing or complete Practice gameplay. Actions wrap at minimum width; focus loss pauses playback. Export eleven previews with `--render-owner-requests`; `--owner-requests-ui-check <report>` checks the four new form groups against packaged resources.
## Visible target and preparation study

Open **Recovered maps -> Visible targets (study)…**. Click **Place copied target**, then **Watch first AI visit** and **Watch second AI visit**. Compare raw difficulties 0–3 and seeds 731/0. Fleet 16 tracks the nearby target; both AI fleets share owner visibility. The member table shows which weapons prepare and their recovered deadlines. At frame 33 only raw difficulty 3 reaches ready state 2. **Finish + release** releases the copied heap without firing.

This bounded 33-frame reconstruction matches **288 complete original state snapshots across eight controlled histories**. Target placement, sensor restoration, isolated actors and supplied 40 ms samples are explicit study inputs. The map is schematic; no shot launches here. This does not establish natural gameplay timing, general target selection, damage or a complete Practice battle. History selection is view-only; Load applies pending controls, Reset restores applied controls, and focus loss pauses playback. Export previews with `--render-visible-owner`; `--visible-owner-ui-check <report>` runs the four focused form checks against the packaged resources.
## Generated reinforcement study

Open **Recovered maps -> Generated reinforcements (study)…**. The original bank-five producer generates deadlines and payloads, then the recovered consumer chooses positions and constructs default fleets in independent copied pools. **At next deadline** demonstrates strict equality; **Just after deadline** creates all events due at that visit; **Repeat clock** verifies one-shot consumption. **Jump past remaining** keeps the original group/slot order, so its fleet order and RNG history can differ from **Finish by deadlines**.

The table distinguishes supplied producer and consumer counts. Events outside the consumer count remain scheduled. Choose the counts, seed, clock base, first-slot reservation and owner counter, then **Load selected copy**. **Reset applied copy** preserves pending control edits. Inspect each created fleet's units, local occupancy and type-15 stock below the map; content scrolls while Close remains visible. Enter loads once per press; Escape closes.

The separate optional readers retain the established 15-unit and 40-ammunition resource identities. Two additional tables supply actual unit records 15/16 and the four default fleet templates. Type 15's literal equipment 40 and 35-WORD stock override are preserved, using the existing stock table. Template-local formations stay fixed; the randomized startup placement is a different source operation.

Evidence covers **1,380 complete original state snapshots across 96 histories**, including tied deadlines, catch-up bursts, counter wrap and different producer/consumer counts. The numeric snapshot digests are original-only and run from public source. The copied initial pools, supplied clock visits, 128-visit/search guards and inspection UI are diagnostic choices. This does not initialize a live AI heap, run movement/combat, establish natural setup/pacing, support other producer banks or complete a Practice mission. Export eight form previews with `--render-generated-reinforcements` and a fresh directory.

The **World copy** selector also offers the recovered occupied BSSB202 start for startup seeds **0** and **731**. Its 29 existing fleets and 63 units appear separately from newly generated fleets. Bank five uses the carried startup RNG and counters; it skips inactive bay members, units immediately before kinds 22/23, and reserved primary slots. Three named diagnostic copy profiles isolate those allocation rules. They leave the supplied map unchanged. Unsupported seeds produce an inline error while retaining the applied world. This deliberately supplies bank five on a copied map; natural scenario selection and live AI remain outside the study. An additional **916 complete original states across 64 occupied-map histories** cover the composed allocator. Export seven occupied-map previews with `--render-mapped-reinforcements` and a fresh directory.

## Participant completion study

From **Recovered maps -> Generated reinforcements (study)…**, choose **Participant records…**. Prepare configured/current counts, then **Complete records**. The four copied records show preserved existing bytes, appended source type-2 records, and unused records whose kind alone is cleared. **Repeat completed copy** makes no new name or formation requests. Reset restores the applied fixture while keeping pending control edits.

The source routine uses the configured total at `4E384C` and a current count/working index at `55E820`. Initial values 2/1 can become 2/2 after completion; the latter global is not a permanent human-player or scenario-event count. An already larger current count is retained. **Use counts in reinforcement study** transfers a completed selection; **Load** in the parent applies it. A 3/3 choice is available alongside the retained comparison choices.

All **120 original record/count/name-request/formation-request states** match. `CPU` / `CPU n` are supplied inspection labels, and the opaque initial records are modern comparison inputs. Modes 0/20 skip formation natively. Mode 5 exposes requests to `403D30`; that AI formation routine and the original localized labels are outside this implementation. Export six previews with `--render-participants` and a fresh directory.
## Phase-gated wave study

Open **Recovered maps -> Generated reinforcements (study)… -> Phase-gated waves…**. Step one frame, up to 32 frames, or the finite 96-frame trace. The default copied world creates its first fleet at displayed frame 32 and the remaining seven by frame 64. With the negative pause on displayed frames 33–35, phase 32 is held and the remaining burst waits until frame 67. Initial phase 31 or MAX demonstrates an aligned exact-deadline hold and unsigned wrap. Click a trace row to inspect its past map and events while preserving the current simulation state.

Evidence covers **1,728 complete before/after frame comparisons across 18 timelines**, including phase, pause, caller and refresh-contact observations. The actual source phase/pause fragments and whole parent routine were compared. The inspection uses explicit idle runtime links, zero-cell columns/terrain, no active neutral owner or fleet policy, and supplied clock jumps. It does not run live AI, movement, the full clock header or pause-deadline compensation. The inactive fleet-249 contact byte is a diagnostic marker. The 96-frame limit and schematic map are modern aids. Export seven previews with `--render-phase-waves` and a fresh directory.
## Two initialized fleets study

Open **Recovered maps -> Generated reinforcements (study)… -> Initialized startup -> Initialized AI intent -> Waypoint movement (separate copy)… -> Two fleets (separate copy)…**. This separate copy retains original fleets 16 and 17, their rosters and speed words 3 and 5. The recovered owner visits them in ascending order, sharing one random stream and candidate buffer before the movement batches.

Click **Prepare both waypoints**, then **1 normal poll** three times. With seed 731, neither fleet moves on the first two polls; on poll 3, fleet 16 moves from `230,420` to `230,418` and fleet 17 moves from `230,250` to `227,252`. The two local zooms use the same scale. **32 normal polls** stops at the verified 128-poll limit. **Finish + release** includes cleanup; Reset restores the applied profile.

Compare first owner phases **31** and **32**. Phase 31 holds both tasks on its first visit; the next aligned visit pushes both tasks and reports two queue UI requests. Phase 32 pushes both immediately. Pending seed/phase edits apply only with Load; actor and historical selections affect inspection only. Source selection remains fleet 14 / unit 20. Close stays visible while the details scroll; Enter loads once per press and Escape closes.

Four controlled original histories support **544 complete state comparisons** and **1,024 nineteen-field actor observations across 512 world polls**. Both actors' destinations and the shared RNG are compared, so equal final RNG alone cannot hide reversed actor order. Geometry, visibility, policies, other fleets and the 40 ms clock remain supplied comparison inputs. This does not establish interactions, collision, arrival, combat, natural pacing or a complete Practice battle. Earlier single-fleet admission contracts remain unchanged. Export eight previews with `--render-paired-intent` and a fresh directory.

## Collision with two fleets

From **Two fleets (separate copy)…**, open **Collision with two fleets (separate copy)…**. This separate comparison preserves the two original actors and adds the recovered fleet-16 navigation grid. First owner phase is fixed at 32. Choose **One obstacle for F16**, then **Prepare waypoints + terrain**; the copied kind-1 obstacle is applied after the six original intent visits. Original map files remain intact.

With seed 731, advance three single polls. Fleet 16 stays at `230,420` with collision byte `FE`, while fleet 17 moves to `227,252`. Poll 4 starts navigation only for fleet 16; poll 5 emits the detour point `240,420`. **Finish + release** stops at 320 polls and frees the copied heap. Fleet 16 ends at `250,410`; fleet 17 ends at `197,272`. Loading **Clear baseline** gives fleet-16 endpoint `230,398` and the same fleet-17 endpoint. Seed 0 also has distinct clear/blocked fleet-16 endpoints and identical fleet-17 endpoints.

Evidence covers **1,316 complete original states** and **2,560 nineteen-field actor observations across 1,280 world polls**, in four controlled histories. Full pools, terrain, shared backing, heap, random state, selection and scheduler match an independent reconstruction and a fresh data-only replay. Only fleet 16's cost-grid rows change. The earlier 128-poll paired API and single-fleet APIs retain their limits. This supports the supplied obstacle profile with both actors active; other collisions, combat, arrival, natural pacing and complete Practice missions remain unfinished. Export eight previews with `--render-paired-navigation` and a fresh directory.

## Original AI difficulty study

Open **Recovered maps -> AI difficulty comparison (study)…**. The **Clock experiment** selector now includes all four recovered raw difficulty values. Choose a profile, **Load selected copy**, then **Apply copied terrain**. The raw-0 profile is **40 ms · 1,024 frames**; the other three identify their raw value. Original menu names remain unverified.

Each profile uses the same copied fleets, supplied 40 ms samples and bounded 1,024-frame history. The original initializer supplies these weights and observed boundaries:

| Raw value | Copied weights | Wait deadline | Clock equality | Waypoint emitted | First clear movement | Obstacle navigation / first detour |
| --- | --- | --- | --- | --- | --- | --- |
| 0 | 32000 / 10000 / 40000 | 46905 | frame 865, aligned and held | 897 | 916 | 917 / 948 |
| 1 | 16000 / 5000 / 20000 | 30905 | frame 465, unaligned | 481 | 507 | 508 / 538 |
| 2 | 8000 / 2500 / 10000 | 22905 | frame 265, unaligned | 289 | 318 | 319 / 349 |
| 3 | 4000 / 1250 / 5000 | 18905 | frame 165, unaligned | 193 | 223 | 224 / 255 |

The first wait starts at frame 65 in each profile. Reaching clock equality, emitting a waypoint and moving are distinct source events. The intermediate values match 8,216 complete original state packets across eight supplied histories; raw 0 and raw 3 each retain their separate 4,108-packet baselines. Only fleet 16 navigates in these controlled histories.

Use **Watch next movement**, **Watch next nav change**, the clock table and history to compare the boundaries. Editing choices stays pending until Load; Reset restores the applied copy. Focus loss, history selection, reset and close stop accelerated playback. The maps, colors, history and playback controls are modern inspection aids. These comparisons establish specific recovered wait and route timing, while general AI, visible-target behavior, natural application pacing and a complete Practice battle remain unfinished. The earlier repeated-sample and pause experiments retain their 256-frame limits.

## Clock and initialized fleets

Open **Recovered maps -> 40 ms initialized fleets (study)…** for the separate 1,024-frame profile. Apply terrain, then use the frame milestones to inspect **864 -> 865 -> 897**. At 865 the AI holds exactly at deadline **46,905 ms**. At 897 it emits the waypoint, while both positions stay unchanged. **Watch next movement** stops at the movement scheduler's later visit, frame **916**.

On clear terrain, both fleets first move at 916. With the copied obstacle, fleet 16 collides at 916, **Watch next nav change** stops at 917, and **Watch next movement** reaches its first detour movement at 948. Select seed 0, Load and apply terrain to compare the other original starting positions. Movement/navigation watches follow the inspected actor. Both watches pause at the next observed change, or finish at the bounded release if there is no further change.

This profile matches **4,108 complete original states across four controlled histories**, independently checked and replayed from a source-only archive. The earlier Create/SampleAt APIs still reject this profile; a separate factory and navigation admission preserve their 256-frame limits. The clock selector can explicitly load either family, and the displayed milestones and cap follow the applied copy. Reset retains pending edits. These are supplied 40 ms samples; original application pacing, busy wait, rendering, input/network orchestration and complete Practice gameplay remain unfinished. Export eleven software previews with `--render-paired-cadence` and a fresh directory.

Open **Recovered maps -> Clock + initialized fleets (study)…** directly. This separate 256-frame copy starts both fleets before their first AI task, with a continuous source phase counter. Apply the copied terrain, then use **Watch next AI visit** to follow task selection, shared random targets, waiting and waypoint emission. The earlier two-fleet windows remain available.

The default **Repeat sample at frame 65** shows why the clock table has three rows. **Watch to frame 65** stops with body game time **75,345 ms**, prior delta **1,000 ms** and AI deadline **107,345 ms**. The completed clock then resets current/game/delta to **1**. One more source frame shows that the body still sees delta **1**, before completion calculates **77,344**. Changing the clock after the AI update would produce a different deadline.

With **Repeat + pause frames 65–67**, the header continues while AI, movement and phase hold at 64 active updates / phase 95. **Watch to frame 68** resumes at phase 96 and sets deadline **111,345 ms**. The next AI visit at frame 100 holds at equality; the following visit at 132 emits the point before that frame's movement. With **1,000 ms sample steps**, equality holds at 97 and emission occurs at 129. Clock intervals, pause words and terrain are supplied experiments; playback speed is a modern inspection aid.

The table, map and read-only details follow the selected history row without rewinding the applied copy. Actor selection changes only inspection. Load applies pending selectors; Reset restores the applied inputs. Playback pauses on edits, history selection, focus loss and close, without automatic resumption. The latest 192 snapshots are retained, and Pause/Close remain fixed while content scrolls. **Watch to end + release** reaches 256 frames and releases the study heap.

Evidence covers **3,108 complete original world-and-clock records across twelve controlled histories**, independently replayed from a sealed source-only archive. Both initialized fleets, shared RNG/backing, scheduler, source selection, heap rows and before/body/after clocks are compared. Only fleet 16 replans in these histories; fleet 17 retains its opaque CD-initialized grid. This does not establish natural application pacing, busy wait/render/input/network behavior, general AI or a complete Practice battle. Earlier public and internal admission bounds remain separate. Export fifteen software previews with `--render-paired-clock` and a fresh directory.

## Two-fleet arrival and wait

Open **Recovered maps -> Two-fleet arrival + wait (study)…** directly. It is also available from **Collision with two fleets -> Arrival + wait with two fleets (separate copy)…**. This independent copy extends the compared run to 8,192 supplied polls, with separate original navigation grids for fleets 16 and 17. Earlier 128- and 320-poll studies retain their bounds.

Choose seed **0**, load it, then **Prepare waypoints + terrain** and select playback actor **17**. **Watch next nav change** stops at poll **2083**, after its collision at 2082. **Watch position arrival** stops at **2617**, with navigation still active. **Watch queue empty** stops at **2680**, after navigation clears at 2618. Successive **Watch next wait milestone** actions show the wait at **2688**, exact-deadline hold at **3488**, and later cached-point emission at **3520**.

With seed **731**, fleet 17 arrives without navigation at poll 1546, while fleet 16 takes the detour and reaches its destination at 6775. The world view fits both routes; the selected actor's local cost grid follows its current or historical position. Gold marks fleet 16 and coral marks fleet 17. The trail shows only retained history.

Playback supplies up to eight recovered polls per UI tick, starts off, and stops at the requested milestone or finite end. **Pause playback**, focus loss, selector edits, history selection, Load, Reset and Close stop it without automatic resume. Reset retains the applied seed while leaving edits pending. History is limited to 192 inspection snapshots and does not rewind the applied state. **Watch to end + release** frees all copied leases after poll 8192.

Evidence covers **1,263 sampled complete original states** and **32,768 nineteen-field actor observations across two 8,192-poll histories**. Original-only digests, complete heap/pool/backing comparisons, actor order, scheduler and lifecycle are checked. Position arrival, navigation clear and queue consumption remain distinct. Clock visits, geometry, other fleets, visibility and policy are supplied comparison inputs; this does not establish natural application pacing, general AI, combat or a complete Practice battle. Export twelve previews with `--render-paired-arrival` and a fresh directory.
## Scenario position study

Open **Recovered maps -> Scenario positions (study)…**. Choose a scenario, group, seed and copied blocker profile, then **Load selected copy**. Gold marks the accepted point; orange marks rejected candidates. The details list the rejecting primary or terrain record and show RNG progression. **Reset applied copy** reproduces the applied inputs while retaining pending control changes. Enter loads once per press; Escape closes. The footer stays visible while the map and details scroll.

This reconstructs the original position selector and RNG for defined branches of scenarios 5, 6, 7, 8, 11, 12, 13, 14 and 18. It uses source coordinates 0..630, literal masks/modulo, strict primary per-axis distance `<10`, exact kind-1 terrain collision and complete dispatch retries. Scenario 18 scans eligible owner-1 bases and retains the last candidate while consuming RNG for every eligible base. Group zero in scenario 11 selects Y=0; other groups select Y=630.

The numeric fixtures contain **2,448 original input/position/RNG vectors**, including index-249 primary and index-499 terrain records, inactive/wrong-kind blockers and multiple retries. An independent reconstruction and fresh source-only replay match all vectors. Original pools remain read-only. The **128-attempt study cap is a modern diagnostic guard**; the original retry loop is unbounded. Undefined dispatches and missing scenario-18 bases fail clearly. Copied blockers and the inspection UI are modern aids; no original constructor, natural spawn schedule or full mission runs here. Export eight form previews with `--render-scenario-positions` and a fresh directory.

## Clock and moving fleets study

Open **Recovered maps -> Clock + moving fleets (study)…**. This separate 96-frame comparison adds the recovered clock header, phase producer and pause gate to the moving slice. It shows raw clock values **before / during / after** the body. Both earlier comparison views remain available.

The first three presets hold phase 30 for three supplied pause words, then resume to phase 32. Other presets hold phase 32 after its neutral pass has already run; holding it does not repeat the simulation. Clocks continue through those held frames. No automatic timer advances the copy.

Load **Short route + zero sample · aircraft activation**, then click **To frame 67 (zero reset)**. The body sees delta 40 before the header resets current/game/delta to 1. Advance once: the body sees delta 1 and the header produces 15024. Advance again: the body sees 15024, activates aircraft 27 and clears selected waypoint 4 to −1. Using the new delta immediately would activate it a frame early.

Seven complete original-code histories support these supplied scenarios. The view preserves source order and per-fleet movement cadence. It does not run the original busy wait, rendering/input loop, pause-deadline compensation, natural caller values, active owner AI, combat or a complete Practice battle.

## Policy and moving fleets study

Open **Recovered maps -> Policy + moving fleets (study)…**. This separate comparison runs recovered aircraft policy, ship navigation and two movement batches per copied poll. It stops after 96 polls and preserves the active battle and settings. The earlier eight-visit **Navigation / aircraft policy** view remains available.

Load **Navigation first · blocked destination / activation**. After one poll, gold ship 16 moves from `100,100` to `107,100`. After the second, cyan aircraft 27 moves from `230,250` to `227,250` toward its queued point `210,250`. Each fleet moves when its scheduler slot is visited; movement on every click is not expected.

For the arrival boundary, load **Short route · selected-fleet arrival writeback**, click **To poll 63 (before arrival)**, then advance one poll. The ship is at `110,100`; the selected fleet 249 flag changes from the supplied diagnostic value `109` to `0` at poll 64. The selected-waypoint counter stays 4 because the arriving ship is a different fleet. Reset restores the applied copy and keeps other selector choices pending until Load.

Seven 96-poll original-code histories support complete state comparisons, including scheduler order and the shared task/movement writeback. Clocks, phase, caller values and diagnostic map columns are supplied inputs. This is a bounded reconstruction study; natural application pacing, active owner AI, combat and a complete Practice battle remain unfinished.

## Navigation and aircraft policy study

Open **Recovered maps -> Navigation / aircraft policy (study)…**. Choose a scenario, press **Load selected copy**, then **1 copied visit**. **Remaining 8-visit window** stops at the verified limit. **Reset applied copy** retains any pending selector choice; Escape or Close exits. This independent copy preserves the active battle and settings.

Compare **Navigation first · blocked destination / activation** with **Navigation first · route start / activation**. After one visit, the aircraft has patrol phase 2 in the blocked case and phase 3 in the route-start case. Navigation writes a collision fleet's kind into a stack value later read by aircraft policy; a subsequent aircraft callback makes the final value 6 in both cases. The details show the intermediate values so that final equality does not hide the difference.

Gold marks ship 16 and its first queued point; blue marks the carrier; cyan marks its aircraft and patrol point; red marks a supplied blocker. Positions stay fixed: this study runs recovered policy and navigation, with supplied clocks, caller values and collisions. Six eight-visit original-code histories support the complete state comparisons. It does not yet run movement, aircraft flight, natural application pacing or a complete Practice battle. The older restricted APIs retain their admission guards.

## Shared aircraft and AA study

Open **Recovered maps -> Shared flight / AA…**. This opens a separate copy of the first Practice map with fixed seed 143514006. It preserves the active battle, map preview and settings.

Presets deliberately supply attachments, equipment, ammunition, visibility, routes and resources. The updates use recovered rules; placements and schematic graphics are diagnostic inputs. The clock advances only through the controls. It does not establish original application pacing or complete AI behavior.

**Watch 32 polls (debug)** supplies one 40 ms step per Windows UI timer tick, then stops after 32. It uses the same updates as the manual controls. Under load, viewing can take longer; there is no catch-up. Click **Stop watching** to inspect the current state. Focus loss, selector changes, another action, reset or closing stop playback, with no automatic resume. This optional viewing aid starts off and does not change the recovered simulation rules.

### Manual flight and fire

The default helicopter preset is ready to use:

1. Click **Queue one AA order (raw)**.
2. Click **1 source poll (+40 ms)** to launch.
3. Click it again to reach the aircraft's first scheduler visit.
4. Use **32 source polls**, **128 source polls**, or **25 paused steps** to inspect progress.

Each normal poll runs two four-slot mixed-fleet batches before AA orders, projectiles and effects. Aircraft therefore move on scheduler visits rather than every poll. Paused steps hold flight, resources, requests and effects while compensating projectile deadlines. **Load / reset preset** restores a fresh copy. Selector changes take effect on Load.

### Recovered AA request phase

Enable **Generate AA on recovered phase 13**, set **Initial request counter** to **12**, and Load. One normal source poll advances the counter to 13, generates requests and launches admitted shots. The raw queue button is disabled while this option is applied. Paused steps hold the request counter. Starting at counter 0 delays the first producer pass until phase 13.

The producer shares the original random stream with impacts. Request generation can still produce orders that later fail firing admission. The preceding support helper is verified inactive for these presets; active kind-2 supply fleets remain unsupported. This option recovers a bounded source gate and producer, with other AI passes and mission orchestration still separate.

### AWACS return to a copied airfield

Choose **AWACS**, then **AWACS · supplied airfield**, and Load. With generated requests off, leave the raw queue empty:

- Two single polls move the AWACS from world **397,370** to **404,370**.
- One **32 source polls** click brings the total to 34 polls: it docks at **410,370**, becomes stored kind 8, and associates with home unit 100.
- Enable generated requests with initial counter 12 and Load to compare AA fire during that return.

The airfield's creation and placement are synthetic. Home selection, relinking, travel, docking and combat updates are checked against the original code. This preset requires AWACS; an incompatible Load reports the reason and preserves the current copy. Longer low-resource returns can exhaust resources before arrival, even without AA fire. Combat can also change an aircraft's fate.

## Original compound airfield constructor

The data-only constructor reproduces the original four-fleet, ten-unit installation from the pinned executable, including allocation, templates, ammunition and grid records. It is separate from the shared study's copied home and the prepared paired yard below. The ordinary SCN base scan is exposed separately below; mission integration remains unfinished.

After running Setup for the new installation-template resource, export a standalone diagnostic copy:

```powershell
$exe = Join-Path $PWD 'build\current\BattleshipLab.exe'
$output = Join-Path $PWD 'build\airfield-export'
$run = Start-Process -FilePath $exe -ArgumentList @('--export-airfield-study', ('"{0}"' -f $output)) -Wait -PassThru
$run.ExitCode
Invoke-Item $output
```

Choose a new output directory each time; existing exports are preserved. The folder contains unit/fleet CSVs, four occupancy grids, complete normalized data pools, a hash manifest and a scope note. This uses supplied fresh pools, fleet slots 30–33, origin 400,370, owner 0 and flag 1. It does not change the running battle or saved settings. Original constructor comparisons cover 708 admitted cases; incomplete capacity, malformed resources and invalid destinations reject without changing caller pools.

The constructor can also use the recovered radial-origin planner. Supply a new export directory, a 32-bit unsigned seed, player count 1–4 and owner −1 through players−1:

```powershell
$exe = Join-Path $PWD 'build\current\BattleshipLab.exe'
$output = Join-Path $PWD 'build\radial-airfield-export'
$run = Start-Process -FilePath $exe -ArgumentList @('--export-radial-airfield-study', ('"{0}"' -f $output), '0', '2', '0') -Wait -PassThru
$run.ExitCode
Invoke-Item $output
```

This example chooses origin **390,370**, using two random draws with resulting state **505908858**, then constructs the four fleets. The 11-file export adds **Origin-Inputs.txt**, and its manifest covers the other ten files. Existing directories are preserved. The seed and empty reservation pools are supplied inputs; this does not reproduce a mission's earlier random history or install the result into gameplay.

The planner retains the source's stored angle constant, sector margins, radius range, integer truncation, 10-unit snapping and inclusive reservation boxes. Its maintained API also accepts complete primary and secondary reservation pools. A bounded retry failure preserves caller data and publishes no partial result. Original comparisons cover 10,752 seeded/reservation cases, 217,600 angle/radius/precision combinations and 210 complete origin-plus-constructor cases. Numerical combinations are not counts of playable scenarios. Terrain lookup, natural map startup and active support remain separate.

## Map installation construction

Open **Recovered maps -> Map installations…**. The default **BSSB202.SCN** builds one compound installation: fleets 0–3, ten units, owner 1, origin **600,590**. Four tagged map cells produce one installation because the source checks existing fleet origins before creating another.

Select an installation and one of its four fleets, then open **Fleet grid** and choose a referenced unit slot. The gold outline follows that unit. World placement uses X across and Y down; fleet-grid rows use local X and columns use local Y. Both views are schematic modern presentation of recovered data.

Choose another SCN and press **Load map base pass**. A source selection stays pending until Load. **BSSB201.SCN** has no base tags and produces an empty result; **BSSB205.SCN** produces 14 installations, 56 fleets and 140 units. **BSSB418.SCN** is currently rejected with an invalid group count, preserving the applied copy. The unresolved file is retained without an assumption that it is corrupt.

This is the **ordinary base-construction stage only**. Scenario-specific constructors, other terrain entities, grouped fleets, postload stocks/aircraft, active support, AI and missions are excluded. Raw marker rosters remain unsuitable for the general support worker. The independent window preserves the active battle, parent map preview and settings.

Export the same data to a new directory:

```powershell
$exe = Join-Path $PWD 'build\current\BattleshipLab.exe'
$output = Join-Path $PWD 'build\map-installations-export'
$run = Start-Process -FilePath $exe -ArgumentList @('--export-map-installations', ('"{0}"' -f $output), 'BSSB202.SCN') -Wait -PassThru
$run.ExitCode
Invoke-Item $output
```

Use one SCN filename from `Assets\Graphics`. The default export contains 12 files: complete unit/fleet pools, installation/unit/fleet CSVs, four grids, source inputs, a scope note and a manifest covering the other 11 files. Existing files/directories are preserved. The maintained pass matches complete pools and owner counters from 120 original-code map scans: 494 compound installations across 1,976 tagged cells. These are data cases, not completed missions. No random draws occur in this stage.

### Copied spawn-zone study

In the same window, open **Spawn zones (study)**. It applies the recovered random-map zone rebuilding rule to supplied reservations: the constructed base fleets and up to 500 SCN kind-2 terrain cells. Other map objects and grouped fleets are not reserved. This copied profile does not run natural random-map or mission startup.

For the default **BSSB202.SCN**, the readout shows **4 base fleet reservations + 53 terrain cells**, **3,605 open cells**, and owners **0:1815 / 1:1790**. Blue/orange/green/violet show source owner sectors 0–3; dark cells are blocked, and gold follows the selected base. The player count comes from the SCN header. Fleet/unit selection changes only the highlight and details.

The rule excludes world edges 0 and 630 and reserves inclusive ±10 squares around every nonzero primary/secondary record, regardless of owner. It preserves the source's stored **57.2957725** angle constant and integer truncation. Replacing it with `180 / π` changes sector-boundary ownership. The routine uses no random draws. Its maintained implementation matches 48 complete original grids covering six reservation profiles, player counts 1–4 and two x87 precision settings; opaque blocked owner bytes and input data remain preserved. These are numerical/data cases, not missions. The mask is currently available through this study and its source API.

### Late configuration copy

In **Map installations…**, click **Late setup (copy)…**. This opens an independent copy of the applied map's base pass, even if another source is pending in the parent selector. It leaves the battle, parent map and spawn zones unchanged.

For **BSSB202.SCN**, choose fleet **2** to inspect the raw type-22 pairs. Click **Prepare late roster (once)**: unit slots **4, 6 and 8** become type `0` (empty), while odd markers, payloads, references and grids remain. The summary shows **3 markers cleared**, **0 carrier groups** and **next inactive fleet 4**. The button disables until **Reset this copy to base pass**. BSSB205 clears 42 markers; BSSB201 has none.

The separate owner input applies only when **Select owned fleet (copy)** is clicked. Owner **1** selects fleet 0/unit 0 in BSSB202; owner **0** falls back to inactive fleet 4/null unit. An absent owner preserves the prior selection. This retains the original preference for an owned kind-1 fleet, then the first owned record, including inactive records. Viewing a fleet and applying source selection are separate actions.

The maintained late pass also recovers carrier aircraft creation and per-owner kind-11 numbering. Original comparisons include complete carrier setup and repeated setup pools; a repeated raw call creates more stored aircraft groups. The once-per-copy UI guard is deliberate. This base-only viewer contains no grouped carriers, inventory startup, scenario callback, button layout, active yard work or missions. The general shared-world support guard remains. Its marker preparation matches complete pool outputs from 120 original-code map cases; these are data comparisons, not completed battles.

### BSSB202 startup stages

Apply **BSSB202.SCN** in Map installations, then click **BSSB202 startup (copy)…**. The button is available for that applied map; choosing a pending filename does not change its eligibility. This independent study builds primary unit/fleet data in maintained source, without executing the original game.

With supplied seed **731**, the stage selector shows:

| Stage | Nonempty fleets | Nonzero unit records | Random draws from seed |
| --- | ---: | ---: | ---: |
| Bases and map objects | 14 | 20 | 20 |
| Grouped fleets and stock | 23 | 42 | 432 |
| Practice fleet placement | 23 | 42 | 484 |
| Late roster and carrier data | 29 | 63 | 484 |

Choose **Map placement** or **Fleet grid**, then inspect a fleet and one of its six roster fields. Fleet 16 contains units 30 and 31. Stored aircraft groups share their parent's world origin; choose them through the fleet list. Gold identifies the selected fleet or nonempty unit. The snapshots retain the original coordinate conventions.

Changing the seed stays pending until **Load entered seed**. **Reset applied seed** rebuilds the applied seed, preserving any different pending value in the control. Reopening starts at 731. These snapshots do not advance a world clock or aircraft flight.

The Practice formation rule is separate from Classic placement: it retains the source's spacing, longest-first order, 100-attempt reset and random draw order. The maintained copy bounds retries and rejects invalid extents transactionally. Original comparisons cover 400 finite placement cases and five supplied BSSB202 seeds across four complete primary-pool stages. Numerical cases are not completed missions.

The startup also retains a separate **53-record terrain pool**, with the other 447 slots inactive. Its complete 246,000 bytes match 20 original stage observations across the five recorded seeds. Other secondary/auxiliary pools, SCN writeback, fleet-preset globals, scenario/display callbacks, AI and original application timing remain excluded. The source's scenario-2 preset load leaves the compared primary pools and random state unchanged; its other effects are not reconstructed here. Other maps remain outside this startup API. The earlier base and spawn-zone studies keep their separate scope.

### Copied map yard continuation

In **BSSB202 startup (copy)…**, keep applied seed **731** and select stage **4**, then click **Copied map yard…**. The button is beside the stage selector. This opens another independent copy; other applied seeds and earlier stages keep the button disabled.

The default test uses unit **30**, the existing length-5 ship in fleet 16. It supplies one grid cell in state 8, HP 4 and empty ammunition. The recovered installation, paired markers and depot come from the reconstructed startup data. Yard selection **3** is an explicit test command; yard discovery and travel do not run.

1. Click **Enter copied yard (once)**. The target moves into bay fleet 3; its escort, unit 31, becomes selected in source fleet 16.
2. Click **One recovered worker pass**. HP reaches 5 and one weapon type receives ammunition. The unit is still in the bay.
3. Click **Up to 20 passes / stop on return**. It returns after **5 total worker passes**, with **138 ammunition** transferred from depot unit 2. The gold outline returns to its original source-grid position.
4. Change target/profile and click **Load selected test copy** to try another case. Changes stay pending until Load. **Reset applied test copy** restores the applied case while preserving pending selectors.

With empty ammunition, unit **31** returns after **4** passes with **162** transferred; unit **34** returns after **3** with **70** transferred. Both use the first fitting bay in fleet 2. Intact profiles with original ammunition return on the first pass. The mixed-grid profile is a supplied diagnostic state, not damage produced by an attack.

The source worker repairs at most one cell and transfers at most one weapon type per pass. A pass without an ammunition transfer returns the target and sets HP to its length; it does not wait for every copied grid cell to reach state 2. The study preserves this observed behavior. Gold marks the target and orange the yard marker; grids use local X as rows and local Y as columns. Details show saved return fields and counted display requests.

Original comparisons cover **nine supplied histories / 198 complete primary-pool and selection observations**, including 20 worker calls per case and stable calls after return. These are data comparisons, not completed missions. Only the three listed targets at seed 731 are admitted. Parent startup snapshots, the active battle and settings stay independent; general world support, multi-bay work, discovery/proximity, original display callbacks, AI and natural timing remain separate.

### Nearby movement into yard admission

In the same startup window at **seed 731 / stage 4**, choose **Nearby yard approach…**. This is a deliberately composed test of recovered movement, collision and admission. It supplies world position **622,600**, waypoint **610,600**, the selected hull/ammo profile and empty movement auxiliary data. The other fleets stay fixed; all 53 reconstructed BSSB202 terrain records are included.

With default unit **30**:

1. The collision field starts at **−1** and admission is unavailable. No admitted yard is supplied to the published approach state.
2. **One recovered movement visit** moves fleet 16 to **620,600**. Its box touches the installation; the source's strict overlap test still leaves admission unavailable.
3. Another visit proposes an overlap with base fleet **3**. Movement stays at 620,600, the outcome is **BlockedByFleet**, the collision field becomes **3**, and yard admission becomes available.
4. **Open admitted yard copy…** opens the existing yard study with target/profile fixed to the approach. Click **Enter copied yard (once)**, then apply worker passes as above. Closing this child preserves the approach. Reset restores its received position and stocks.

**Up to 20 visits / stop when admitted** reaches the same contact as manual visits. Unit 31 also needs two visits; faster fleet 18 carrying unit 34 contacts on its first visit. These are source movement visits, with no established wall-clock duration. Load applies pending target/profile choices; Reset restores the applied approach.

The individual terrain, movement, admission and worker rules have original comparisons. The composed cases additionally retain the nine recorded yard outcomes outside the deliberately changed world pose, waypoint and heading fields. **The full combined original approach has not been replayed.** This does not recover travel from the original spawn, general discovery/command UI, AI, multiple moving fleets or world timing. The earlier explicit-yard test remains available separately.

### Yard support phase copy

In either copied map yard, first click **Enter copied yard (once)**, then **Clock-gated yard copy…**. Open it before the target returns. This child receives the entered state and advances it separately; closing it leaves its manual parent unchanged.

The supplied initial counter is **12**. **One source poll** increments it to **13** and calls the recovered worker once. Each **64 source polls** action reaches the next worker phase: counters **77**, **141**, **205**, then **269**. For default unit 30 with empty ammunition, that fifth worker call returns the ship after **257 unpaused polls**, with the same 138-ammunition transfer as five manual worker calls.

**Pause source polls** holds both the phase counter and yard data, including when the counter is already at phase 13. Total/paused poll counts still show the requested observations. **Load counter / reset received copy** applies an entered counter and restores the received yard; **Reset applied test copy** retains the applied counter and leaves a different pending value untouched. The counter wraps at 32 bits. After return, further source phases leave the returned pools and display-request counts unchanged.

The source increments the counter only when unpaused, then gates support at `counter & 63 == 13`. This view composes that recovered gate with the recovered worker. The nine prior yard endpoints remain matched after twenty gated worker calls each; these are not new whole-original world replays. Other world systems, AA requests, AI, the application clock and automatic playback remain absent. No wall-clock duration is established by these manual polls.

### Fleet service task

In the startup window at **seed 731 / stage 4**, open **Fleet service task…**. This separate copy runs the recovered task-11/12 handler, ship-selection command, queue push/pop and shared-depot worker. Contact and tagged task records are supplied; there is no movement or full AI/world clock.

The default **Unit 30 · one state 8 / empty ammo** case starts with task 11:

1. **Visit initial recovered task** changes the task to 12 and admits unit 30 into bay fleet 3. The command chooses the ship; changing the view selector does not change source selection.
2. **One worker + task update** applies one worker pass, followed by one task visit.
3. **Up to 20 updates / stop on task 0** reaches queue kind 0 after five worker updates in this case. The ship returns with 138 ammunition. Kind 0 ends this supplied task slice; it does not establish mission completion.

Choose another case/task and **Load selected service copy** to apply it. Changes stay pending until Load; **Reset applied service copy** preserves pending choices. Gold follows the viewed original unit, and the lower bay selector switches between fleets 2 and 3. Native selection and queue records are shown separately in the details.

Orange dashed outlines identify the bay markers. Their blue cells remain after a ship returns; the gold outline follows the **viewed ship's current parent**. Choosing a viewed unit that is in a bay also selects that lower bay. Inspection never changes the simulation's selected ship.

**Fleet 16 · worse damage first** demonstrates the recovered choice rule: unit 30 has HP 0 and more grid damage, but the first visit admits unit 31 because it is the **last roster member with a positive grid-damage sum**. The next worker/task update admits unit 30 as well, temporarily leaving source fleet 16 inactive while both ships occupy bays. Returns recreate the source fleet as needed.

**Fleet 16 · two empty-ammo ships** admits both in one command. In the supplied worker-only continuation, shared stock can return unit 30 with **130**, rather than 138, ammunition. This study then revisits the task with contact deliberately held at 3, so it can repeatedly readmit a ship that still lacks stock. That is an observation of this controlled driver, not a diagnosis of natural original gameplay. All service cases stop at twenty worker/task updates; reset to repeat them.

The maintained API admits 19 supplied cases with initial task 11 or 12. It matches **38 selective-handler histories / 836 complete pool, task and selection observations**, including tagged queue payloads, opaque tail preservation, rejected contact, multiple admissions, source recreation and stock contention. The earlier command-only probe covers 18 overlapping cases. These counts are not completed battles. Other task kinds, the full AI controller, movement/clock orchestration, AA and original display work remain excluded. The general shared-world support guard is unchanged.

### Initialized service tasks

From the same applied **seed 731 / stage 4**, open **Initialized service tasks…**. This starts an independent copy using the recovered context layout and the reached paths of the original task dispatcher. **Fleet service task…** retains the tagged v0.94 baseline.

The mode selector offers **Tagged selective**, **Initialized selective**, and **Initialized dispatcher**. A mode change stays pending until **Load selected service copy**; Reset restores the applied mode and case. The initialized modes reproduce the original empty queue layout, actor link and initial task push. Untouched fields and the normalized table identity remain diagnostic inputs; this representation does not allocate the original AI heap or reproduce its entire initialization lifecycle.

The dispatcher processes friendly contact before the selective service handler. With the default task 11, unit 30 still returns after five worker updates with 138 ammunition, but route-clearing requests total **7**, compared with **2** in initialized selective mode. Those counts include the explicit initial task push. The queue and details show these intermediate effects.

To see the boundary, load **initial task 12** in initialized dispatcher mode and visit it. Friendly contact pops that lone task before service: the queue reaches 0 without moving the damaged ship. Initialized selective mode admits the ship because it runs the selective handler directly. These are different supplied entry states, not complete natural AI lifecycles.

Both initialized modes match **38 captured histories / 836 complete observations each**, including pool bytes, context bytes, selection, waypoints and display-request counts. The dispatcher uses supplied active AI owner 1 and rejects unsupported target, attachment-order and route-planning paths. The outer AI driver, planning policy, movement, AA, world clock, original heap and source UI remain unfinished. Updates still use the explicit manual worker/task cadence.

### Service phase clock

From the same **seed 731 / stage 4** startup copy, open **Service phase clock…**. This independent study separates the dispatcher and depot worker using the recovered source phase gates. The existing manual service windows remain available.

Start with the default case, task 11 and counter **0**:

1. **13 source polls** reaches counter 13. The first worker call has no admitted target; unit 30 stays at the source.
2. **Advance to next scheduled phase** reaches counter 32. The dispatcher admits unit 30 into bay 3.
3. Continue through scheduled phases. At counter **333**, the sixth worker call returns unit 30 with 138 ammunition; task kind remains 12. One of those six calls occurred before admission.
4. The next scheduled phase reaches **352**, where the dispatcher closes the queue to kind 0. Further polls continue: at counter **384**, the readout shows 12 task visits, 6 worker calls and 12 route requests.

**Pause source polls** holds the phase counter and service data. Requested and paused poll counts still advance within the **384-poll observation window**. The next-phase shortcut disables while paused. Reset restores the applied initial state and preserves the pending selectors and current Pause choice. Load applies a pending case, task or initial counter. The three cases and four initial counters are the captured inputs, including the unsigned wrap case 4,294,967,294.

The clock increments its unpaused unsigned counter first, dispatches when `counter & 31 == 0`, and runs support when `counter & 63 == 13`. It does not call the older combined worker/task operation. Read-only clock snapshots prevent mixing manual service actions into an ongoing clock history. Gold and orange use the same grid renderer as the manual service studies.

The maintained clock matches **48 original-fragment histories / 18,480 complete observations**, including paused phase holds, counter wrap, complete ship/fleet/task records, selection and request counts. The source experiment copies the original pause, increment and gate instructions and invokes the admitted dispatcher and worker. This remains a bounded phase subset: the outer AI driver, recurring policy, member orders, movement, AA, original heap, source display and natural wall-clock pacing are excluded. These are observation counts, not completed battles.

### Fleet candidate scan

From the **seed 731 / stage 4** startup copy, open **Fleet candidate scan…**. This is a separate inspection of the raw list built by the recovered lookup. It does not fire, move fleets or run the full AI policy. Its role within that policy remains unresolved.

The default surface case finds dispatch equipment but returns an empty list because the original eligibility bytes are zero. Set **Supply eligibility byte 1 on live fleets**, then **Load and scan selected copy**. The returned ids are **26, 25, 24, 23, 15, 14**, in source order. Gold marks the actor; cyan marks returned fleets; a white ring follows the viewed id. Selecting a result only changes inspection. Test positions can coincide; use the list to distinguish them.

Choose **Clear admitted equipment slots** and Load. The surface case pushes task **11**, clears five waypoints, and makes one counted route UI request. The stored aircraft case (kind 6) leaves the task unchanged without equipment. Reset rebuilds the applied result from the same inputs; selector changes remain pending until Load.

The scratch array starts at **-1**, then records roster positions for metadata bytes `F2`/`F3`. The next loop tests raw `!= 0`, which admits unmapped `-1` and excludes mapped position zero. Its range branch accepts **raw range <= Chebyshev distance**. Entry zero remains unmapped with raw range zero, so the supplied cases do not act as an inside-range firing test. These details are preserved as observed; they are not replaced with a guessed weapon rule.

The maintained factory matches **880 controlled original cases**, including full ship/fleet pools, normalized selected context, scratch/list bytes and selection/request results. Cases vary actor kind, parent category, equipment, eligibility, coordinates, active owner and scenario-8 ownership. The new 82-byte range span records the complete source read, extending beyond the previously extracted 35-entry firing table into adjacent data; it is deliberately named a **raw** span. No additional weapon meanings are inferred.

Positive matches for the category-1/3 target-kind filters, maximum list capacity, the full member-order dispatcher and recurring policy remain outside these captured cases. The owner-visibility producer is now recovered in a separate study below; it has not been joined to this candidate scan. The general running-world guards remain in place. The original code is not executed by this study or its ordinary checks.

### Owner visibility and packed history

From **BSSB202 startup -> seed 731 / stage 4**, open **Owner visibility…**. The default prepares a separate copy for owner 1. Press **Apply one owner visibility pass**: fleet 14 stays at level 0 and fleet 15 receives level 1. Select a fleet to inspect its current level, observer far-contact byte and packed history before and after the pass. Reset restores the applied input; changed selectors remain pending until Load.

The copied-map presets retain the recovered positions and sensor radii. Controlled sensor and local-range presets instead supply positions, radii and history bytes explicitly. Marker colors show raw levels; coincident records share a marker and remain individually selectable in the list. This schematic view does not reproduce original fog graphics.

Normal passes clear current levels and far-contact flags. Near, middle and far radii are independent inclusive Chebyshev tests. Kinds 2, 10 and 25 also recover their owner's two history bits. The original upgrade comparison uses the shifted history byte before masking other owners' fields; this unusual behavior is preserved. In local mode 2, selecting no weapon returns before any clear, leaving prepared flags unchanged. With a selected weapon, original range and combat-table filters apply from the supplied selected-fleet origin. Observer kind 12 has a verified empty target-table row in this executable.

The pure producer matches **9,638 original before/after cases**; copied preset construction matches the **9,610 cases** represented by the window. These are numerical fixture cases, not completed battles. No firing, movement, whole owner loop or recurring AI runs. Existing candidate and member studies keep their supplied visibility inputs.

After completing either **Copied stage 4 · normal producer** or **Copied stage 4 · prefilled history** for owner 0 or 1, click **Scan produced-visibility candidates…**. This read-only child feeds the produced flags unchanged into the recovered raw candidate lookup, retaining the original equipment and map positions. On the natural copied map, owner 1 / actor 16 finds candidate 15; owner 0 / actor 14 finds candidate 9. Owner 0's explicit prefilled-history fixture returns 9, 3, 2, 0 in source scan order. Select an id to inspect its location, distance and produced flags; closing preserves the visibility parent.

The join matches **30 complete original observations** across two actors, three equipment profiles and five visibility/history fixtures. The public child admits only the four original-equipment copied-map combinations described above. Pending passes, other owners and controlled local/sensor fixtures keep the button disabled. Candidate membership does not establish numeric shot admission or an AI attack decision: the source raw range test and equipment-scratch sentinel behavior remain distinct from the firing rules. No orders or ammunition change in this child.

For owner 1, scroll the candidate child's right panel to **Prepare owner-1 members… (no firing)**. This opens an independent preparation copy using the produced flags, original equipment and ammunition. Equipment and eligibility selectors are locked for this path; task, difficulty, player-record override and the unresolved caller comparison word remain explicit supplied inputs. The earlier preparation entry below retains its existing supplied equipment and visibility presets.

With the joined defaults, press the next-visit button three times: at clock **12,345**, both members prepare against fleet 15 with due **14,845**; at **14,844**, they remain waiting; at **14,845**, both reach state 2 and updates stop before firing. Reset restores the applied copy, keeping pending selectors. The continuation matches **64 original histories / 224 complete observations**, including **160 post-visit candidate scratch/list states**. No firing requests, shot admission or ammunition consumption runs. This joins visibility to preparation under the displayed supplied context, without establishing the natural caller word, full owner loop or recurring AI policy. The owner-0 preparation entry stays disabled.

After completing that joined preparation with **difficulty 2, override 0 and caller word 0**, open **Copy to one request visit… (joined only)**. Task 0 or 8 and either admitted visibility preset are supported. This child holds the completed preparation and produced flags; its global weapon field and empty/nine/full tagged queue fixtures remain explicit inputs. The timer tags are comparison data, not recovered natural timer initialization.

Press **Queue one member visit**. Default task 0 / global 0 stores ten requests per source against fleet 15, using original selected weapons **18 and 17**. Both members then return to state 0. Global field 17 instead leaves states 0 / 1; field 18 gives 1 / 0; field 22 gives 1 / 1, with the same request cells. Task 8 prepares original weapon **22** for both and stores one request per source in empty rows. Select a list slot to follow its white ring; both sources use the single displayed target grid. Reset preserves pending global/queue selectors until Load.

The continuation matches **48 complete original cases**, including exact preparation endpoints, request pools and random state. A full request row can still consume random draws while retaining every queue byte. Requests do not establish actual shot admission, consume ammunition or allocate projectiles. The earlier supplied-equipment request window keeps its existing behavior; it has not been substituted for this joined path.

After the joined request visit with **global 0 and empty starting rows**, open **Inspect natural-distance consumer…**. This separate copy keeps the original map positions, equipment and observers. It supplies only the selected timer and projectile-capacity fixtures. The default retains diagnostic request timer tags: applying one pass clamps them to clock + 15,000 and holds the requests. These tags do not establish the original game's initial timers.

Select **Supply timer 0 (due) -> Load -> Apply one consumer pass**. With task 0, both F2 rows are rejected and cleared: distance 150 exceeds weapon 18's range 60 and weapon 17's range 20. Ammunition stays 30 / 150 and no record is allocated. With task 8, weapon 22 has range 375 and is admitted at the same positions: an empty pool allocates slots 0 / 1, clears the two requests and changes ammunition 8 / 8 to 7 / 7. One free slot allocates only slot 79 and uses ammunition from unit 30; a full pool still consumes the requests but uses no ammunition.

Timer equality holds requests; **one before clock** is due. Successful consumption writes the recovered next rate timer. Pending timer/capacity selections require Load; Reset restores the applied copy. The separate eligibility readout ignores the timer gate. This continuation matches **60 complete original cases**, including admission, all ship/fleet/request/projectile bytes, timers, ammunition and last-target identity. It runs no projectile motion, impact, damage, original media or full AI policy. Initial timer production and natural world pacing remain unresolved.

After the **task 8 / supplied timer 0 / empty pool** allocation, open **Pre-impact flight…**. This separate weapon-22 view keeps the actual map and launch records, ammunition, request rows and random state. **Up to 32 updates** reaches clock **23,625**, positions **240,423 / 241,423**. **Advance to first deadline − 1** stops at **35,210**, positions **385,304 / 385,301**. The second record has the earlier deadline, 35,211; all update controls then disable and Reset restores the launch.

Motion matches **eight original histories / 28,070 complete state observations**, including different supplied prior deltas. The UI's +40 composition matches all **646 observations** in its two captured histories. Its final shorter clock jump preserves prior delta 40 explicitly. These are numeric state comparisons, not thousands of gameplay scenarios. The view never enters impact, runs no further consumer or world updates, and does not establish natural frame pacing. Other timer/capacity fixtures keep this continuation disabled.

### Fleet member preparation

From the same **seed 731 / stage 4** startup, open **Member preparation…**. This separate copied prefix follows equipment choice, target assignment and waiting states for fleet 16. It stops before executing member state 2, which would enter the firing path. No shot or ammunition use occurs here.

Keep the defaults: F2 id 14 on both units, fleets 14 and 15 eligible, task 0, difficulty 2, player override 0 and comparison word 0. Press the numbered visit button three times:

1. At raw clock **12,345**, units 30 and 31 choose equipment 14 and targets **15** and **14**. Both enter waiting state 1, due at **14,845**.
2. At **14,844**, both remain waiting.
3. At **14,845**, both reach state 2. The button disables at this boundary. Reset repeats the applied prefix; pending selectors stay pending until Load.

The source initialization scales the two supplied preparation parameters by `2^difficulty`. These are raw clock values, with no wall-clock unit claimed:

| Difficulty | F2 delay | F3 delay | First visit with two eligible targets |
| --- | ---: | ---: | --- |
| 0 | 10,000 | 40,000 | Prepares the first member |
| 1 | 5,000 | 20,000 | Prepares the first member |
| 2 | 2,500 | 10,000 | Can prepare both members |
| 3 | 1,250 | 5,000 | Can prepare both members |

Equipment choice uses signed source combat scores and nonzero ammunition. The F3-only preset does not prepare under task 0; supplied task 8 admits it. Player-record override 1 replaces a waiting due field with 2, allowing the next visit to reach the guarded boundary earlier.

The waiting-state path also reads a caller stack comparison word before the state-0 path writes that local. Its natural caller value is unresolved. The study supplies **0 or 1** explicitly. To inspect the difference, choose difficulty 0 and only fleet 14 eligible: after two visits, word 0 allows the second member to prepare, while word 1 leaves it unprepared. This is a documented diagnostic dependency, not a chosen replacement AI policy.

The factory matches **768 controlled original histories / 2,928 complete observations** through this boundary, including complete pools, context, produced scratch/list data, selection and request fields. An independent maintained port also matches all-context hashes; a second controlled original capture is byte-identical. Initial scratch is unproduced and is not presented as recovered output. Unassigned target words remain opaque diagnostic data; weapon fields retain their previous value until a choice writes them.

Actual firing-state execution, attack queues, ammunition consumption, all other actors, natural caller stack values, recurring policy and complete world/AI timing remain unfinished. The general running-world guards remain in place.

### Fleet member request visit

Open **Member request visit…** from the same **seed 731 / stage 4** startup. This separate study builds the verified preparation prefix and permits **one** further whole member visit that stores firing requests. The preparation window above keeps its original stop-before-firing boundary.

With the defaults, the prefix has both members in state 2 at raw clock **14,845**, with empty request rows. Press **Queue one member visit**. Unit 30 queues ten cells against fleet 15; unit 31 queues ten against fleet 14. Cyan and orange crosses mark those requests on the copied target grids; a white ring follows the selected list slot. These crosses are **not launched shots or hits**. Ammunition, target data and the raw clock remain unchanged. Reset restores the applied prefix and queue fixture; selector changes remain pending until Load.

The three supplied raw visibility bytes select different recovered cell algorithms: byte 1 filters partial information, follows neighbors and searches random empty cells; byte 2 uses roster midpoint information; byte 3 scans occupied cells and then a fallback pass. Priority passes use source column order; the final full-grid fallback uses row order. Duplicate requests and retained queue fields are preserved. F2 can fill multiple slots; F3 stops after one enqueue attempt. F3-only equipment under task 0 is a negative control; task 8 admits it and the default visit then stores one request per unit.

The original member loop tests a **separate global weapon field** after storing requests. The study supplies 0, 14 or 19 explicitly. In the default F2 case, global 0 leaves both member states at 0 afterward; global 14 leaves them at 1, with identical request rows. This field is not silently replaced by each unit's chosen weapon. Caller comparison, raw visibility, fixed RNG seed 731 and prefilled queue rows are also explicit controlled inputs. The 9/10-slot fixtures preserve diagnostic Y tags outside the 0–9 grid; those entries remain in the list and are not plotted as cells.

The canonical continuation matches **648 whole original cases**, including complete ship/fleet/context/request pools, produced scratch/list bytes, RNG and selection/request context. Of these, 540 reach the request-producing state and 108 are F3/task-0 negative cases. The cell selector additionally matches **1,260 original helper cases**, including empty, nearly full, full, kind-change and target-change rows. These are controlled contexts, not completed battles.

This window joins only request storage. The separate local-launch study below continues two copied request presets through allocation. Impact, damage, compound targets, recurring AI policy and natural hidden-input production remain outside this member continuation. Existing projectile/impact studies have not been composed with it into a complete Practice battle.

### Generated requests to local launch

From the **seed 731 / stage 4** startup, open **Requests -> local launch…**. The default loads generated F2 requests with explicit copied fixtures: both target origins at exact source range **20**, observer fleet 249 with owner 1 and radii 255, zero order timers and an empty projectile pool. These overrides make the two sources admitted; they do not establish natural AI visibility or timer setup.

Press **Consume requests / one local launch pass**. Units 30 and 31 each lose one queued request and one round: requests become **9 / 9**, ammunition **6 / 6**, and two numeric projectile records appear in the list. Selecting a record shows its stored start, target offsets and deadline. The schematic's dashed lines show stored destinations; the records do not move in this window.

Choose **One free projectile slot** and Load, then run the pass: source 30 receives slot **79**, source 31 allocates nothing, and ammunition becomes **6 / 7**. Both requests are still consumed. With **Full projectile pool**, neither allocates or uses ammunition, but both requests are consumed. The occupied kind-99 records are capacity fixtures and are never stepped. The F3 preset preserves the copied map positions and starts with one request per unit; successful allocation leaves both request rows empty.

Reset restores the applied copy before consumption, keeping different pending selectors. Only one pass runs per copy. All six before/after contexts match complete original ship, fleet, request and timed-object snapshots plus last-target data. This establishes numeric allocation and ammunition behavior in those contexts, with UI/media callbacks excluded. Projectile motion, impacts, damage, actual movies/audio and complete AI/world pacing remain separate.

### Copied pre-impact flight

After completing an **empty-pool** local launch above, click **Open pre-impact flight…**. This opens an independent copy of those two projectiles. Nearly full and full capacity fixtures keep the button disabled because their occupied test records are unsuitable for motion.

**1 numeric update (+40)** supplies one clock step and prior delta 40. **Up to 32 updates** stops when another full step would reach impact. The original integer rounding can leave a coordinate unchanged on a visit. Cyan and orange points show current positions, faint dots mark launch positions, and a white ring follows the viewed record. Dashed lines show the remaining destination vectors. Fleets stay fixed.

**Advance to first deadline − 1** applies normal steps and then an explicit shorter clock jump, retaining prior delta 40. F2 stops at **16,344**, with positions **245,423** and **250,428**. F3 stops at **28,944**, with positions **307,382** and **325,381**. A quotient-zero record stops the entire original pass, leaving later records unchanged. The controls never enter the first impact; F3 weapon 19's impact branch remains unsupported.

Reset restores the copied launch without changing the parent, active battle or settings. Ammunition, requests, ships and RNG hold throughout this future-only study. Its complete 40-unit histories match **205 original observations**; the underlying motion API separately matches eight captured histories with 8,841 observations across four supplied prior deltas. These are controlled numerical histories, not complete battles or proof of natural wall-clock pacing, impacts, damage or media playback.

### F2 water misses and effect lifetime

After an **empty-pool F2** local launch, open **F2 miss / effect history… (from launch)**. This starts another independent copy at the launch clock. It advances the two generated projectiles through their water impacts and recovered effect counters, while holding the remaining nine firing requests per source. The F3 and capacity-fixture cases keep this entry disabled.

Keep **Uniform +40 updates** and press **Next transition**:

1. Clock **16,365**: one projectile remains and the first water effect appears.
2. Clock **17,245**: both projectiles have retired and two effects are active.
3. Clock **17,645**: the first effect retires.
4. Clock **18,525**: the copied projectile/effect history is complete.

The blue rings are modern schematic geometry; their underlying type, position and lifetime counters use recovered data. Select an effect to inspect those fields. Reset restores the applied timing copy; a different pending timing selection takes effect only on Load. The three diagnostic modes replace the first clock visit with an exact or late deadline, then use +40 updates. They preserve the source callback-before-return behavior and retired coordinate bytes.

All four histories match **241 complete original observations**, including ship, fleet, timed, request, effect and score pools, RNG, movie counter and fixed counter/timestamp context. The movie-choice RNG advances even though no movie plays. Both target cells are water, so this does not reach hit, defense, damage or destruction. Ammunition stays at 6 / 6 after launch. Further firing, F3 impacts, moving fleets, recurring AI and complete battles remain separate.

## Installation recovery study

Open **Recovered maps -> Installation study…** to inspect a fresh copy built by the original compound-constructor rules. The four grids keep the source convention: local X selects a row and local Y selects a column. Select a fleet and unit slot; the gold outline identifies its occupied cells.

The default unit is slot 0, source type 20, length 5:

1. **Supply mixed cells / HP 0 -> Up to 16 recovered cell steps** applies 11 calls, changing cells 10 times. All of that unit's cells reach state 2 while HP remains 1.
2. **Reset -> Supply one state 8 / HP length−1 -> One recovered cell step** changes 8->7 and HP 4->5. A second step returns without changing state 7 because the source leaf stops when HP equals length.
3. **Find type in aligned four-fleet block**, with type 19, finds unit slot 2. Type 0 finds no matching referenced unit in this copy. Lookup is read-only.

The same study can run the recovered **startup pass** once per copied layout. Choose **Early diagnostic block 0–3**, set **Startup player count** to **1**, and **Load layout / player count**. Press **Run recovered startup pass (once)**: it fills one type-19 inventory and creates stored AWACS data at fleet 4, linked to home unit 0. This is stored data; flight does not run in this window. Select fleet 1, unit 2 and scroll to the details to inspect stocks such as IDs 14:80, 17:150 and 34:10.

The default later block 32–35 gets inventory but no AWACS for counts 0–4. The source uses base position and the supplied startup count for that eligibility. Only one installation is supplied; the count does not create other player bases. Layout/count changes remain pending until Load; Reset restores the applied construction before startup. The button disables after one pass because calling the original routine again can allocate another AWACS. The separate source API preserves that repeated-call behavior.
One recovered step changes only the first eligible cell: 5->2, 6->5, 7->6 or 8->7; only the last transition increments the signed HP field. This does not reconstruct the complete repair system or restore equipment records. Damage, location and explicit calls are diagnostic inputs. The general support caller remains guarded; constructor output alone does not establish a valid running installation. The separate paired yard below supplies the required roster explicitly.

## Prepared paired yard study

Open **Recovered maps -> Installation study… -> Paired yard study…**. This independent copy supplies one valid target/marker pair, an inventory depot and the source fleet. It does not change the parent installation, battle or settings.

With the default type-2 profile:

1. **Admit prepared ship** moves the gold target from source fleet 7 to yard fleet 34. The source fleet becomes empty; the marker saves its return mapping and the yard's original cells.
2. **One recovered worker pass** raises HP from 2 to 3 and transfers one ammunition type. The ship stays in the bay.
3. **Up to 20 passes / stop on return** completes the remaining calls and stops after **five total worker passes**. The ship returns to fleet 7, with its original coordinates and an intact source grid. Worker controls then disable.
4. **Reset applied profile** restores the prepared copy before admission.

Scroll to select other source types, marker capacities, supplied hull/ammunition/depot states or an escort. **Load selected profile** applies them. Selections remain pending until Load; Reset uses the applied profile. Type 1 needs capacity 5: loading it with a type-22 capacity-4 marker reports the invalid fit and preserves the current state. An empty depot releases the default ship on its first worker pass. An escort keeps the source fleet live while the target is away.

The read-only source gate displays **0 (available)** before admission, **1 (unavailable)** inside the bay, and **0** after return. The study still requires Reset before another admission. The gate checks signed yard selection, selected-yard ownership/kind, and a fitting empty marker pair; it does not check target damage or distance. Its result alone does not establish the stronger preconditions required by entry and support. The maintained gate matches 6,221 original synthetic field cases and guards reached malformed references. These cases are not counts of battles.

These are explicit calls with no world-clock advancement. One worker pass can change one damaged cell and transfer one ammunition type. With no applicable ammunition transfer, the recovered release path forces full HP and restores the source cells, even if intermediate cell recovery was incomplete. This reproduces the admitted source behavior; it is not a physical repair model.

Original comparisons cover **264 supplied histories / 5,808 complete pool observations**, using six real unit templates, fitting type-22/23 markers, three hull states, ammunition/depot variants and an optional escort. The copied profile starts with source fleet 7 selected and no selected unit. The native probes retain the original selected-unit maintenance called by two display endpoints, while counting requests and omitting remaining UI/camera rendering. With no escort, admission selects target unit 0 in yard 34; with an escort, source fleet 7 stays selected and switches to unit 1, then back to unit 0 on return. The details show this context and request counts. Selected-fleet fallback outside this prepared profile remains guarded. Earlier v0.83/v0.84 probes counted those endpoints without that selection continuation; the current comparison supersedes their selection scope. General yard discovery, command admission in the running original application, multi-bay support, missions and the full AI remain unfinished. The shared-world kind-2 support guard remains in place.

## Other recovered studies

**Recovered maps** also provides:

- **Seeded deployment / Include map objects**: inspect original scenario records, grouped fleets and the first Practice terrain startup.
- **Waypoint study**: copied surface routes, terrain/collision outcomes and explicit scheduler polls.
- **Set up timed objects**: supplied creation, firing orders, projectile/impact/effect records, scores and optional fleet movement on a shared clock. Unsupported branches reject the entire update.
- **Aircraft study**: create, activate and dock one supplied attachment; inspect equipment, ammunition and available homes.
- **Waypoint flight study**, inside Aircraft study: copied routes and optional recovered resource-return visits, including an explicit test airfield. These visits have no established wall-clock duration.
- **Timed combat study**, inside Aircraft study: fixed-fleet AA launch/impact inspection, raw queues and explicit request-producer polls.

These studies have independent reset controls and preserve their parents. They do not execute complete original missions. The shared study's first five presets remain available, including moving batteries, resource expiry, carrier docking and clock wrap; AWACS has no airfield in those five presets.

## Reconstruction and modernization

| System | Current evidence and limits |
| --- | --- |
| Menus, setup and rendering | Runnable presentation using original assets and recovered rendering/text paths, with recorded source comparisons. Modern navigation, scaling, accessibility and input handling are deliberate choices. |
| Classic battle | Playable and repeatable. The reconstruction does not establish complete fidelity to every original mode, rule or orchestration path. |
| Resource and media formats | Maintained readers, pinned extraction manifests and reused original assets. Complete original media orchestration remains separate. |
| First Practice startup and movement | Bounded original comparisons for deployment, terrain, waypoint queues, collisions, fleet batches and carried scheduler state. Other maps and active secondary objects are not generally supported. |
| Aircraft and combat | Verified creation/modes, resources, available-home selection, return/docking, AA requests, launch, impacts, destruction and shared copied histories. A separate prepared yard recovers bounded admission/supply/return calls; general active supply, selected-aircraft UI transfer and complete attack tasks remain guarded or absent. |
| Full original application | Complete AI, missions/tutorial orchestration, network play and original input/application timing remain unfinished. A launched process or one passing study is not acceptance of a whole original battle. |

Source evidence uses the pinned executable identity above. Native probes execute admitted original routines or documented instruction fragments in an owned image with imports fenced; source addresses, copied inputs and adapted endpoints are recorded privately. Complete pool comparisons establish the recorded profiles, not every possible game state. Modern diagnostic presets and schematic UI remain labeled separately from recovered behavior.

AI cinematic upscaling remains stretch goal **SG01**; no upscaled assets are installed.

## Copied service waypoint study

Open **Recovered maps -> Service waypoints (study)…** directly. The fixed BSSB202 seed731 copy preserves your active battle and settings. Choose a preset, press **Load selected waypoint copy**, then **Apply one copied service callback**. Reset restores the applied preset; pending selector changes take effect on Load.

The default chooses yard 3 and replaces queue point 3 with **50,0**. **Equal distance** chooses the earlier yard 2. **No yard** keeps the supplied cached destination **550,290**. **Queue gap** replaces point 1 and preserves the later unused words. Three skip presets return without selecting a destination; the active-reference and signed-limit presets expose additional compared branches. Origins stay fixed, and one callback runs per reset.

The plot is a modern schematic of copied intent: gold origin, selected yard in green, previous queue in gray and updated queue in cyan. Lines are not computed travel routes. Starting goal 4, cache values, yard positions and gate inputs are diagnostic presets; numeric rules are reconstructed. No movement, clock, ship admission, repair, media playback or complete AI world runs. The field details and five before/after queue rows remain read-only.
## Recovered goal timing API

`PracticeGoalDelay.Schedule` and `EmitWhenDue` reproduce the compared goal-2/3 timing branches on copied state. Callers supply the raw signed source clock and current delay weight. Addition wraps at 32 bits; deadline equality holds; source fleet kinds 3/4 bypass the emission wait. Cached coordinates convert to signed 16-bit waypoint fields without clamping. Active route-grid work is rejected explicitly. These APIs do not advance a world clock or establish natural AI pacing. The original base delay weight at 0x448680 is 32,000 before difficulty initialization; the separate eight-byte preparation-delay resource starts at 0x448684.

## Copied route costs study

Open **Recovered maps -> Route costs (study)…** directly. Load a preset and press **Build one copied cost field**. Gold fleet and green destination markers stay fixed. Click a grid cell to read its exact byte: costs 1–127, FF blocked or FE unvisited. The display is a modern inspection diagram of recovered data; it does not show a moving fleet or a completed travel path.

For the **Encircled destination** preset, build once to reach a failed search. **Retry at deadline · same blockers** assigns the prior deadline to the source clock and demonstrates the original neighborhood-cache hold. Reset and build again, then choose **add nearby blocker** to change that cache comparison and run another failed search. No clock runs between clicks. One retry is admitted; Reset restores the applied preset while a pending selection takes effect only on Load.

The **Future cooldown** preset deliberately clears the whole grid before holding, so its blockers do not appear yet. Other presets show a gapped barrier, nearby fleet blockers, opposite corners and the original destination-yard loop order. Colors, selection and labels are modern aids; grid bytes and task transitions match 396 controlled original observations. `PracticeGoalRoute.Build` remains a separate copied-state API. The optional waypoint action below adds one callback. Recurring route following, fleet movement, natural application pacing and complete Practice AI remain separate work.

The separate **Queue one waypoint · fresh goal4 copy** action supplies the original waypoint callback with cached XY equal to the applied destination. Use it immediately after Load or Reset. It rebuilds costs when required and displays the emitted point as cyan intent; the gold fleet remains fixed. This runs a fresh callback input and is available before Build, rather than after a cost result. Reset restores the loaded goal2 cost-search fixture.

The default queues **110,110** from fixed **100,100** toward **130,120**. **Encircled destination** and **Future cooldown** hold without a point. The **At destination** preset pops one task before grid work; its supplied CD input fill remains visible. That completes one queue record, not a mission. The callback matches 396 complete original states; an additional 216 controlled original neighbor fixtures check all eight directions, ties, edge bounds, unsigned thresholds and blocked diagonal corners. Natural admission of the artificial kind2/11 selector fixtures is not claimed; the public whole callback still rejects those kinds.

## Active navigation study

Open **Recovered maps -> Active navigation (study)…** directly. This separate view reuses the cost-grid renderer and supplies one controlled original prephase input. Only fleet 16 has active navigation; other tasks and policy/idle callbacks are dormant. Gold positions stay fixed and no clock runs between actions.

The default **Replan** mode calls the grid function twice and the waypoint callback once, then clears the supplied collision byte. Open water emits **110,110** from fixed **100,100**. **Wait** holds without a grid call. **Arrive** supplies an intermediate point exactly at the fleet position and invokes one waypoint callback; no fleet movement is simulated to create that input.

For **Encircled destination**, Replan ends with a dark FE grid: its first search fails, and the second grid call clears before holding on the new future deadline. Arrive performs only one grid call and retains the blocked field. **At destination** clears the navigation flag before route work while leaving task goal 4 intact. This differs from the separate waypoint-only task-pop action.

One Apply is admitted per fresh copy. Reset restores the applied preset; pending mode changes affect the next Apply. The whole prephase matches 108 original full-state observations. Starting navigation, other collision-fleet references, network callbacks, policy/idle activity, recurring movement and the full owner controller remain outside this bounded API. Existing navigation and full-driver guards remain in place.

## Queued navigation source API

`PracticeQueuedNavigation.EvaluateOffline` reconstructs a queued navigation start and its compared follow-up on immutable copies, with explicit selected-fleet and waypoint context. It shifts the copied queue, stores the original first point as the navigation target, builds costs and inserts the fleet's rounded current point. A failed search can retain goal 2 into the next callback; a nonreached point waits without moving the fleet.

The bounded offline profile uses fleet 16, owner 1, kind 1 or 9, task 11 and dormant policy/idle callbacks. It matches 216 original two-visit histories: 432 complete observations, with public recorded-output digests and an additional optional private snapshot comparison. The controlled five-slot queue loses its last pair during insertion, and a selected raw counter can become 5; natural UI admission of those states is unverified.

The existing Active navigation window keeps its earlier inputs. The separate composition below connects the recovered start/follow-up profile to admitted movement. Natural timing, additional collision branches, network callbacks and complete owner dispatch remain separate. Existing fresh-waypoint and controller admission limits are retained.

## Navigation and movement study

Open **Recovered maps -> Navigation + movement (study)…** directly. This copied profile runs the original navigation prephase followed by two movement batches. Gold moves only when fleet 16's scheduler slot is visited; cyan shows the first queued point, green the cached navigation target, and the gold trail is a modern inspection aid. Other policy/idle work is dormant, with supplied test obstacles, inactive secondary data and a fixed selected-other context.

Try **Until pose changes · up to 64 polls**. The default reaches **102,102** after 32 supplied polls, including the initially locked arrival. **1 supplied poll** and **32 supplied polls** expose individual transitions. The five earlier presets retain their 256-poll windows. The speed-7 preset reaches **130,120**, completes navigation and consumes the copied queue; the blocked preset can hold at **100,100** with goal 2 still active. Navigation completion retains goal 4 and does not complete a mission.

Seven long presets use 1,024-poll windows. Gapped primary and terrain walls allow travel to **160,100**; a closed primary wall keeps the fleet at **100,100**. In the three dynamic presets, a supplied obstacle appears before zero-based poll 65. Choose **To next collision / replan · up to 256 polls**: it stops after 95 polls, showing the blocked fleet at **110,100** with an unreached **120,100** waypoint. The source collision is **FE** for terrain or **1E** (fleet slot 30). Use the action again to observe the next prephase replan after 96 polls, with a new **110,90** waypoint. The removal preset clears its terrain before poll 193. These obstacle changes are explicit study inputs; the displayed source cost field reflects its last build.

The first preset holds its clock; the other earlier presets supply +40 ms per poll. **Watch 32 polls (debug)** applies one poll per UI timer tick with no catch-up. Focus loss, pending selection changes, manual actions, reset and closing stop viewing, without automatic resume. Reset restores the applied preset; Load applies a pending selection. Every study action preserves the active battle and settings.

`PracticeNavigationMovementState.AdvanceOfflinePoll` matches 12 original histories: 16,896 recorded stage observations, including complete shared state, terrain and scheduler carryover. These are 12 controlled histories, not 16,896 gameplay scenarios. Initial collision FE, stale cached target, fixed clocks, nonmultiple coordinates and obstacle interventions are diagnostic inputs. This is not a full owner controller, mission, original renderer or calibrated application clock.

Two additional **Repeat callback** presets expose a single supplied poll. Load either one and apply the poll: gold stays at **100,100**, with **2 waypoint calls, 1 repeated call and 3 grid calls**. A future deadline holds the current point after both callbacks. The blocked copy retains deadline 14,345; the future-cooldown copy retains 12,346. These presets supply collision FE at the current point; they do not generate a new movement collision. Reset restores the copy, and stepping disables after the recorded poll.

The collision entry remains internal to this bounded composition and retains the earlier public caller guards. It admits terrain FE and the compared stationary kind-11 slot-30 collision with an unreached point, plus the separately compared goal-4 terrain-FE current/empty inputs. It executes at most one additional waypoint callback after clearing collision FF. Seven paired original contexts verify both navigation and following movement, with explicit callsite counts and tracing-neutral outputs. Some contexts produce identical final states despite different call counts. Unexamined signed fleet indices, yard bypasses, positive-fleet current/empty replan entries, goal-2 current/empty FE replan entries and network callbacks remain rejected. A separate arrival-timed insertion experiment produced no collision and is retained with that narrower scope.

Three **Clock + neutral driver** presets extend this same window with a 128-frame limit: a terrain gap, an inserted terrain obstacle with a repeated clock sample, and an inserted fleet obstacle. They run the recovered clock header, whole admitted neutral AI driver and two scheduler batches before the clock epilogue. The separate clock readout shows **Before / Body / After**, neutral-pass count, inactive fleet 249's visibility/contact fields and the task time. The earlier fourteen presets keep their behavior.

Load **Clock + neutral driver · terrain / zero reset**, then use **To next collision / replan** twice. After 95 frames, collision FE is visible. Frame 96 replans with sampled game time **16,105**; only afterward does the clock epilogue reset current/game/delta to **1**. The task time remains **16,105**. One more frame uses preceding delta **1**, then computes delta **16,184**. At supplied phase 32, the neutral pass clears the inactive fleet's visibility/contact flags. These are deliberate recorded samples and phases, not calibrated wall-clock pacing.

`PracticeNavigationMovementState.AdvanceNeutralDriverPoll` is a separate opt-in; `AdvanceOfflinePoll` retains its earlier prephase-only behavior. `PracticeNavigationClockState.AdvanceFrame` wraps the neutral driver and both movement batches inside the header. Four independent 128-frame original histories match complete carried fleet/shared/heap-row/terrain/clock/scheduler state, including actual collisions and replans. Two histories are identical within that shortened window; their later removal lies outside it. Moving the epilogue before the body is detected through the task timestamp in both zero-reset cases. Original-only compact chains cover the actor grid; the private comparison covers all 250 heap rows. Unaligned stack scratch is retained in private evidence and explicitly omitted from the compact digest.

This profile supplies scenario 1, empty events, neutral owner-pass control, selection, caller words and phases 1–128. Active owner task dispatch, aircraft-policy mixtures, natural clock/phase/pause production and a full Practice world remain unsupported. Export eight software form previews with `--render-navigation-clock` and a fresh directory.

Three additional **Phase + clock** presets derive the counter from the recovered phase producer and a copied pause-word sequence. The previous seventeen presets keep their behavior. The first phase preset holds phase 30 for three frames: the clock header continues, while the admitted driver and scheduler hold. The neutral pass then occurs at produced phase 32 after **35 frames**. The fleet preset instead holds an already reached phase 32 without repeating its driver or scheduler calls.

For **Phase + clock · terrain / pause**, use **To next collision / replan** twice. After **98 frames**, collision FE is visible at produced phase 95. Frame **99** replans at phase 96 with task time **16,225**, then the clock epilogue resets current/game/delta to 1. Frame **100** uses preceding delta 1 and computes delta **16,304**. The readout distinguishes frame count, produced phase, raw pause word, held frames and driver visits. The test obstacle is deliberately inserted at index 68, after delayed waypoint advancement. An earlier insertion at 65 was separately compared: the source routes around it before any collision.

`OriginalPracticePhase` preserves the source's complete signed 16-bit pause-word comparison and unchecked 32-bit counter wrap. `PracticeNavigationPhaseState.AdvanceFrame` joins that producer and the simulation gate to the admitted clock/navigation body. Four 128-frame histories match complete original state for each obstacle timing, including all heap rows. The compact source-only chains include phase, raw pause word and actual driver-call count. Three supplied nonzero words per history hold the counter and scheduler; all 128 clock headers still run. At the recorded window end there are 125 driver visits and produced phase 125.

This establishes the phase producer and the bounded simulation gate. Samples, pause words, caller words and initial counter remain supplied inputs. The complete original pause behavior also involves other world calls and deadline compensation, which this profile does not execute. Natural input, waiting/pacing, rendering, owner AI and a full Practice world remain separate. Export eight software form previews with `--render-navigation-phase` and a fresh directory.

## Clock and aircraft policy study

Open **Recovered maps -> Clock / aircraft policy (study)…** directly. No map or fleet selection is required first. This separate copy joins the recovered clock header to the whole bounded AI driver and aircraft policy; it preserves the active battle and settings. Nothing advances automatically.

Choose **Exact 5000 activation · selection carry**, then **Load selected copy**:

1. Apply **1 supplied frame**. The body sees preceding delta **0**, leaving child 23 stored at timer **4,984**. Only after that body does the header compute delta **16**.
2. Apply another frame. The body adds the preceding **16**, reaches exactly **5,000**, activates the aircraft group from kind 6 to 3, requests one source UI refresh and invalidates the selected waypoint counter to **−1**.
3. Apply the third frame. Selection remains **−1**, the timer remains 5,000 and no additional refresh is requested. Controls stop at the three-frame recorded limit. This does not fly the aircraft or complete a mission.

The other presets show variable samples, the original zero-interval reset and wrapping inputs. The table keeps **Before frame**, **Body sees** and **After frame** separate. Using the current sample interval in place of the preceding delta activates the threshold fixture a frame too early. Reset rebuilds the applied copy while keeping a different pending preset; Load applies that pending selection.

Four independently prepared histories match all 14 complete original frames, including ship/fleet/order/shared/candidate pools, clock fields, UI requests, selection and caller scratch. Samples, phases, caller words, empty scenario events and the neutral-only owner context are supplied diagnostic inputs. No natural wall-clock pacing, active navigation, movement, original renderer, movies/audio, network or full Practice world runs. The earlier public fixed-waypoint driver constructor keeps its behavior; its new explicit context can carry the observed invalidation value −1.

`PracticeFlag23ClockState.AdvanceFrame` publishes immutable before/body/after results and rejects stale selection, other caller words, visible targets, active navigation and unexamined policy contexts. `OriginalFrameClock` remains a comparison model; the modern game's ordinary scheduler does not use this diagnostic clock. Export eight actual-form previews with `--render-clock-policy` and a fresh directory.

## Validation

For v0.216, verification includes **1,019 model groups** (two new portable PCX decoder groups, and the PCX bounds check updated to the recovered contract) on a side-by-side candidate built from the committed source. All 42 fleet-selection previews match v0.215 byte-for-byte. In all 53 form previews (menus, setup, battle, movies, results), the only changed pixels are the version digit in the window title; every game-area pixel matches, so shipped PCX assets decode identically. The fresh public checkout, form suites and owned captures were not rerun for this decoder-only change.

For v0.215, verification includes **1,017 model groups** (two new portable cached-direction groups), targeted runs of **113 cycle-form and six startup-form groups**, and a fresh public checkout built with the documented Setup that passes **892 model groups** with **125 explicit skips** for optional private evidence. All 42 fleet-selection previews match the reviewed v0.214 previews byte-for-byte; this version adds no visible interface change. Counts describe grouped checks and overlapping controlled numeric corpora, rather than distinct battles.

Run checks from PowerShell after Setup. Use `Start-Process -Wait` because these are GUI-subsystem executables:

```powershell
$exe = Join-Path $PWD 'build\current\BattleshipLab.exe'
$report = Join-Path $PWD 'build\validation.txt'
Start-Process -FilePath $exe -ArgumentList @('--self-check', ('"{0}"' -f $report)) -Wait
Get-Content $report
```

Use `--queued-presentation-check` for five focused queued model groups and `--queued-presentation-ui-check` for its three form groups. Use `--source-input-check` for the ten focused input model groups and `--source-input-ui-check` for its five form groups. Use `--command-controls-check` for the 12 focused command model groups. Use `--scenario-cycle-ui-check` and `--scenario-startup-ui-check` for the targeted form runs, or `--ui-check` for the broader legacy form suite (including its optional private palette comparison), with different report paths. Those checks simulate events and use offscreen windows; they do not confirm physical input, audible playback or desktop focus behavior.

Recent private comparisons include 432 request-phase histories with 57,528 complete ten-pool observations, 126 broader airfield histories with 48,960 observations, and shorter manual/AA return fixtures. UI checks cover manual and generated requests, pause, reset, counter wrap, return, docking, resource expiry, pending settings and clean owner shutdown. Numeric sweeps and recorded observations are not counts of distinct gameplay scenarios.

A software comparison PNG can be exported with `--render-software-preview` and an output path. Other named comparison exports are listed in `src/Program.cs`. Use `--render-service-waypoints` with a fresh directory for eleven copied-study form captures, including default/minimum sizes, scrolling and the signed-coordinate preset.

Use `--render-navigation-movement` with a fresh directory for ten copied-study previews, including actual position changes, completion, blocked input and minimum-size scrolling.

Use `--render-map-yard-study` with a new output directory to export seven copied-yard form previews at default and minimum sizes. This uses the normal game executable, preserves existing output, and saves no settings. The previews establish layout and copied transitions, not physical display/input acceptance.

`--render-yard-approach-study` similarly exports the nearby approach, contact and received yard copy at default and minimum sizes.

`--render-yard-phase-study` exports the entered-yard phase, pause, return and scrolling controls through the same application.

`--render-fleet-service-study` exports the selective service task, queue completion and two-bay cases.

`--render-initialized-service-study` exports initialized dispatcher admission, return, lone-task-12 behavior, bay markers and scrolling layouts.

`--render-service-phase-study` exports phase-gated admission, separate return and queue-completion points, pause and wrap at default and minimum sizes.

`--render-fleet-candidates` exports original/supplied eligibility, the missing-equipment task effect and base alignment, including minimum-size controls and details.

`--render-member-preparation` exports equipment choice, deadline checks, the guarded firing boundary and supplied comparison-word cases at default and minimum sizes.

`--render-member-requests` exports prepared and queued request rows, alternate selectors and F3 behavior, including minimum-size controls and lists.

`--render-member-launch` exports copied request consumption and numeric allocation for empty, nearly full and full projectile pools, including minimum-size controls and details. It does not animate flight or impacts.

`--render-member-flight` exports F2/F3 launch positions, 32 supplied updates, the last pre-impact clock and minimum-size details. Impact remains guarded.

`--render-member-misses` exports the copied F2 water impacts, schematic effects, completion and diagnostic deadline timing, including minimum-size controls and details.

`--render-owner-visibility` exports copied-map visibility, local no-selection behavior, supplied sensor/range fixtures and minimum-size controls/details.

`--render-visible-candidates` exports the joined child entry, natural owner results, retained-history candidates and minimum-size controls/details.

`--render-visible-preparation` exports the candidate continuation entry, original-equipment preparation, before/at-deadline states and minimum-size controls/details. Firing remains guarded.

`--render-visible-requests` exports the joined request entry, original F2/F3 request cells, global-field/full-queue diagnostics and minimum-size controls/details. No shot is executed.

`--render-produced-launch` exports the natural-distance consumer entry, held timers, F2 range denial, F3 allocation/capacity cases and minimum-size controls/details.

`--render-produced-flight` exports the weapon-22 continuation entry, launch positions, 32 updates, pre-impact boundary, reset and minimum-size controls/details.

## Repository layout

- `src/`: canonical maintained C# source.
- `docs/`: shared contributor and LLM documentation: onboarding, methodology, progress and the current handoff.
- `scripts/`: asset manifests and preparation/extraction scripts.
- `Setup.ps1`, `Build.ps1`, `Launch.cmd`: reproducible setup, build and launch.
- `build/`: ignored generated runtime and local settings.
- `work/`: ignored analysis recipes, native evidence and intermediate files.
- `outputs/`: ignored local guides, reports and checked recovery archives.

Original media, binaries, user settings, historical builds and research artifacts are excluded from Git. If present, `outputs/Current-Status.txt` and the latest `work/checkpoint-*-handoff.txt` provide private continuity; a fresh checkout builds without them. Local maintenance keeps the current runtime and one previous comparison build, preserving user data and checked recovery paths when retiring temporary copies.

From the completed weapon-22 pre-impact boundary, **Water impacts and effects** continues the two verified water targets. Choose the first-clock visit, Load, then step, visit transitions or finish. Exact-deadline timing ends at clock36571; the boundary+40 diagnostic initially blocks both shots and ends at36610. Both histories retain ammunition7/7, empty requests and RNG4052711439. Blue rings are schematic. This bounded continuation does not run ship damage, movies, further firing or the full Practice world. Six original-code histories and216 complete observations support it.

`--render-produced-misses` exports the boundary entry, water effects, completion, blocking diagnostic and minimum-size controls/details.


The source API `PracticeAiSharedBacking` preserves the overlapping AI task and movement views: 78,000 task bytes and 78,336 movement bytes beginning 224 bytes later share a 78,560-byte region. Conflicting views are rejected and opaque tail bytes are retained. `PracticeNavigationGate` reproduces only the verified early returns, active-goal completion and active waiting branches of RIP routine 41F920. Sixty original-code cases support the restricted subset. Route construction, retargeting, waypoint-pop callbacks and the full pre-phase dispatcher remain unsupported. The shared backing and navigation gates are source APIs; the idle-return study below provides a separate observable example.


`PracticePrephaseNavigation` composes a complete 250-record pass only when all pre-phase policy and idle callbacks are inactive. It visits inactive fleet records too, shares task/movement backing and rejects unsupported later navigation without publishing earlier changes. Thirty-six original whole-41FCC0 contexts support the subset: two actual map visibility pools, six activity profiles and three supplied phase-counter values. This does not execute the outer owner/phase controller or recover active policy/pathfinding. For an observable numeric example, use Idle returns (study).


`PracticeIdleReturn` and `PracticePrephaseIdle` add the verified numeric idle-return rules to canonical source. Results preserve the fleet pool and shared task/movement backing and report requested route UI refreshes as data. The joined pass supports zero and multiple idle callbacks, visits all 250 records and preserves selected-waypoint state when there are no idle returns. Recorded original-code comparisons cover 48 leaf, 48 single-idle caller and 24 multiple-idle contexts; these are data cases, not complete battles. Active policy, pathfinding, networking and execution of the original renderer remain unsupported. The existing navigation-only API still rejects idle callbacks. The numeric APIs remain independent of the study window below.


## Copied idle-return study

Open **Recovered maps -> Idle returns (study)…** directly. The fixed BSSB202 seed731 copy starts with fleet16 supplied in return state5. **Apply one idle + navigation pass** updates its first queued destination, caches its origin and reports one requested UI refresh. Fleet origins stay fixed; the cyan line shows queue intent, not travel. **Reset** restores the applied fixture. Selectors stay pending until **Load**.

The no-return fixture preserves selected waypoint4. Mixed returns produce two requests; the all250 diagnostic produces250, including inactive records. These supplied states are numeric comparison fixtures, not naturally valid full-world gameplay. Record selection is view-only. Original rendering, policy, pathfinding, clock pacing, movies and audio do not run in this window. Closing preserves the active battle and settings. `--render-idle-returns` exports seven actual-form controls/queue/details previews.


`PracticeAttachmentPatrol.EvaluateNoTargets` adds the recovered flag-1 carrier attachment policy as an immutable numeric API. It handles stored-aircraft activation at the signed 5,000 timer threshold, descending attachment visits, mode-4 equipment, empty-target member-state resets, patrol waypoint selection, signed WORD clamping and the state-1 early return. `PracticeAttachmentPatrolStudyBasis` constructs supplied copied fixtures from the verified BSSB202 seed-731 baseline. Forty-eight original-code before/after full-state golden cases run in a public checkout; optional private evidence compares all 384 captured contexts. Route UI requests are returned as data. This API does not advance an AI world, move aircraft, execute the original renderer, or admit visible-target combat; it remains separate from the idle-return pass. Use the copied Carrier patrol (study) window described below.


### Copied carrier patrol study

Open **Recovered maps -> Carrier patrol (study)…** directly. The window uses its own fixed copied BSSB202 seed-731 state, with no map selection required. The default fleet 15 has four actual attached aircraft groups. **Apply one carrier policy visit** crosses the supplied timer from 4,999 to 5,000, activates four groups, reports four member visits and four UI refresh requests, and clears selected waypoint 4 to −1. Gold marks the carrier, purple marks the viewed aircraft origin, and cyan shows queued patrol intent. Aircraft origins stay fixed.

Choose a different pending fixture or fleet 17, then **Load selected patrol copy**. The timer-hold fixture performs no activation; active fixtures show preserved or replaced targets, the state-1 early return, and diagnostic integer overflow. **Reset** restores the applied copy without applying pending selectors. Apply disables after one visit. The group selector and scrollable queue/details expose each attached group; Escape closes the window. The current Classic battle and settings are preserved. These supplied no-target cases do not run a moving-aircraft world or visible-target combat.


The carrier window also offers **Whole pass** scope with zero, one or two supplied idle returns. Choose a scope and press **Load**, then **Apply**. Default fleet 15 with both idle returns yields 250 record visits, five policy callbacks, four activations, two idle returns and six counted UI refresh requests. The view selector includes idle fleet 16 (queued destination 610,590) and inactive record 249 (550,290). Their origins remain fixed. Idle returns clear task activity before navigation; the pass does not advance the outer owner/phase controller or the world clock.

`PracticePrephasePatrol.EvaluateNoTargets` preserves complete ship/fleet/order pools and shared task/movement/candidate backing through this restricted joined pass. It includes later visits to aircraft activated earlier in that pass and rejects unsupported later navigation without publishing earlier changes. Public checks compare 144 original-code before/after states; private evidence compares all 1,152 captured whole-pass contexts. These are supplied collision-255/no-target contexts, not full battle scenarios. The idle-only and navigation-only APIs retain their earlier policy guards.


`PracticeFlag23Patrol.EvaluateNoTargets` recovers the separate flag-2/3 numeric helper with a **mandatory supplied counter word**. The original routine reads an uninitialized stack local; this API does not assume a natural value. It returns complete owned pools, counted UI requests, selection, and residual counter/roster values. Original comparisons cover 168 public before/after golden states and 864 private explicit-local contexts, including signed overflow/remainder, the first-supported-group exit, kind-6/3 filtering, radius-20 waypoints and state-1 early return. This is a source API checkpoint; it adds no new study window. The normal whole-pass API continues rejecting flags 2/3; the separate explicit-caller variant below retains that dependency. Use the existing Carrier patrol whole-pass study for the current observable comparison.


`PracticePrephaseFlag23.EvaluateNoTargets` adds a separately bounded whole-dispatcher API with a mandatory initial caller word and a returned final word. It admits one flag-2/3 surface parent, flag-1 aircraft rosters containing only types 8–10 in states 0/1, empty visibility, collision 255 and the activity-zero navigation return (idle returns clear activity first). Original comparisons cover 216 public complete before/after golden states and all 2,592 private whole-call contexts. They verify how the shared stack slot acts as the flag-2/3 counter, ends at flag-1 roster index 6 after aircraft callbacks, and receives saved EBX −1 from idle returns. The maintained code represents this as explicit data, without emulating a CPU stack. Other policy mixtures, active navigation, natural outer-caller initialization and a full running Practice world remain unsupported. This adds no new window or automatic flag-2/3 behavior to the existing study.


`PracticeAiDriverGate.EvaluateOfflineFlag23` composes the real driver boundary around that explicit-caller prephase. Its immutable context requires Practice scenario 1, zero scenario events, raw owner-pass control 0, a phase counter, a caller word and an incoming frame word. It also rejects active unowned fleets, which would enter unsupported owner dispatchers. The prephase runs before the low-five-bit gate. Aligned phases execute the verified empty scheduler, direct-return neutral planner and owner −1 visibility; source active owner is restored, and this entry does not increment phase or world time. The result retains the immutable prephase and final fleet snapshot separately, including diagnostic caller scratch. Public checks compare 216 original before/after states and private evidence compares all 1,728 captured driver contexts. Captured phase values are 1, 31, 32 and 0xFFFFFFE0; the exact source bitmask defines the gate. Nonempty events, other owner passes, task dispatch, natural caller initialization and a complete running Practice world remain unsupported. There is no new window; the current visible comparison is the Carrier patrol whole-pass study.

`PracticeQueuedGoal.ApplyGoalFour` separately recovers the driver's queued-coordinate output after an admitted visit. The bounded API requires an owner-1 surface fleet, goal 4 and no first waypoint. An exact DWORD X of −1 resets the task to goal 1; every other X and Y truncates to a signed 16-bit first waypoint without clamping. Thus X 65535 writes waypoint −1 while keeping goal 4. Ten independently captured numeric cases and ten admitted branches within 40 original driver frames verify this distinction and preservation of the remaining shared backing. The API does not admit owners, run the task dispatcher, move fleets or invoke a pathfinder; it adds no window.

`PracticeServiceDestination.Evaluate` recovers the separate service-destination leaf for the compared active-owner-1 context and actor kinds. Surface kinds 1/9 choose the nearest eligible kind-2 yard with marker 22/23 using Chebyshev distance; ties retain the earlier fleet. The filter uses active owner, independently of the supplied actor owner. No yard preserves cached DWORD coordinates. Kind 2/11 leaves state unchanged; the other compared kinds set state 1. The result owns its snapshots, preserves the shared tail, and reports a diagnostic yard ID; the original leaf retains coordinates rather than that ID. Public numeric checks and 280 private complete-state captures verify the bounded behavior, including late-invalid-pointer rejection. It does not admit ships, change task goals, find routes, move fleets or run a world clock, and adds no window. Existing full-driver and dispatcher guards remain in place.

`PracticeServiceWaypoint.Evaluate` joins that leaf to the selected task-11 waypoint caller. In source order, no first waypoint, active navigation or fleet mode 2 returns before reading the task selector, target reference or yard markers. An enabled call clears a nonnegative target reference only when the referenced fleet is inactive, chooses destination data, sets goal 2, and replaces the point immediately before the first queue gap. It neither appends nor clamps coordinates. The immutable result retains the destination stage separately from the final queue write. Checks compare 131 original complete input/output goldens and all 792 private captured states, including guarded unread fields, target cleanup and gapped queues. Full owner dispatch, route construction, movement and world timing remain separate; the existing dispatcher guards are unchanged. This source API adds no window.

### Clock-header wave comparison

Recovered maps -> Generated reinforcements (study)... -> Clock-header waves... runs the recovered frame-clock header around the phase driver. The ordinary Phase-gated waves window remains available with its earlier supplied clock trace. This mode supplies 40 ms sample intervals, an overdue jump at frame 65 and a repeated timestamp at frame 67. Initial phase 31 starts overdue so a first-frame refresh can be inspected before visibility clears.

The body sees the newly sampled time and the previous delta. On a zero interval the epilogue resets current time, game time and delta to 1 after the body has run. With initial phase 0 and the negative pause profile, frame 67 creates eight due fleets before that reset. Select a trace row to compare body and completed clocks without rewinding the current simulation. All 1,152 original before/after states and clock observations are compared, with fourteen exercised wrong-rule controls. This retains the explicit idle runtime links and zero-cell geometry; full wait/render/input, pause-deadline compensation, live AI, movement and natural pacing remain absent. The 96-frame cap is a modern inspection guard.

### Pause-compensated wave comparison

Recovered maps -> Generated reinforcements (study)... -> Pause-compensated waves... adds the recovered pause tail after the wave driver and before the clock epilogue. It starts with a negative pause word on frames 33–35. Supplied intervals make the body see preceding deltas of 40, 160 and 40 ms, shifting active deadlines by 240 ms. Details show the per-frame shift, cumulative shift, pending deadline and selected opaque timer fields. The two earlier wave modes remain available.

At frame 67, seven due fleets spawn before the zero-interval clock reset. At the 96-frame inspection limit, seven fleets have spawned and one late wave remains pending. This is the expected finite checkpoint, not mission completion. The model preserves inactive minus-one timestamps, payloads, opaque bytes and unsigned wrapping across the complete 80 timed records, 1,500 primary records, four counters and global field. All 1,152 original expanded before/after states and clock observations match, with seventeen exercised wrong-rule controls. These timer fixtures do not execute full object or order simulation; idle links and zero-cell geometry remain supplied. Full wait/render/input, live AI, movement and natural pacing remain absent.

### Formation preset inspector

Recovered maps -> Generated reinforcements (study)... -> Formation presets... loads WORLDDOM.FLT and displays its raw tags, owner bytes and 100 little-endian cell values per record. Filter all 40 records, the 24 tag-9 records or the 16 tag-10 CPU candidates. Selecting a record updates its matrix and raw value counts. The grid orientation is a modern array-index display; it does not establish fleet placement coordinates or assign unit meanings to unresolved flags.

The recovered loader stops at byte 16,081 of the 20,137-byte file and leaves 4,056 trailing bytes uninterpreted. The reader preserves original bytes, that trailer and unwritten table slots. Four complete original loader comparisons cover successful and failed opens with two opaque table patterns; source-derived synthetic cases cover skipped tags and modern bounds. The separate selector study records request selection with an RNG-preserving constructor callback. Actual construction, placement and live AI remain absent. Setup now verifies and copies this one additional original asset; original data is still excluded from Git.

### CPU preset selection trace

From Formation presets..., open CPU selector study.... Source mode 4 enters the recovered request loop; modes 0, 5 and 20 load and refresh without making constructor requests. Choose a supplied roster, raw difficulty and seed, then Generate request trace. Reset retains the applied setup while leaving edits pending. The trace shows zero-based owner, constructor kind 9, selected preset slot and derived RNG draw count.

The source draws modulo all 40 loaded slots and rejects tags other than 10. It permits duplicate templates and visits kind-2 participants in ascending order within the configured count. Raw difficulty plus 2 determines the signed request budget. All 288 original contexts match request order, final RNG and complete preset/participant data, with ten exercised wrong-rule controls. The constructor callback only records requests and preserves RNG: actual placement can consume additional randomness and alter later choices. This does not create units, run live AI or complete original setup. Earlier participant completion's mode-5 formation-request records represent function-call admissions, not evidence of unit creation.

### Initialized startup sequence

Open **Recovered maps -> Generated reinforcements (study)… -> Initialized startup…**. The copied sequence combines participant completion and formation-file loading with the original late-setup, fleet-selection and AI-initialization order. Source UI refresh is represented by a request counter. The schematic map shows the source-selected fleet in gold and newly generated fleets in orange.

**One supplied visit** first holds at an exact deadline, then consumes due events, then repeats that clock without duplicate creation. **Finish trace + release study heap** completes the bounded visits and supplied mode-20 cleanup. Runtime records, normalized table links and row payloads remain inspectable after release; the recorded live-lease count becomes zero. Select a trace row to inspect its historical state without changing the current sequence. Reset restores the applied setup while leaving control edits pending. Enter loads once per press; Escape closes.

The two map seeds, three local-owner profiles, two raw difficulties, two diagnostic fills and two visit orders match **744 complete original post-startup snapshots across 48 histories**. Owner 0 selects fleet 14/unit 20; owner 1 selects fleet 16/unit 30. The supplied no-match owner -2 retains prior fleet 0/unit 0. Local-owner startup UI request counts are 17, 9 and 1 respectively. Difficulty scales source weights; it does not start an AI opponent in this study.

Heap references use a supplied normalized comparison layout, not host pointers or a recovered CRT heap. The valid prior selection, opaque retained bytes, heap fills, labels and clock visits are diagnostic inputs. The source startup fragment and initialized reinforcement constructors were compared together; original UI rendering, natural preceding startup, network startup, live AI controllers, movement/combat and complete Practice missions remain absent. Earlier studies retain their separate scope. Export eight previews with `--render-initialized-startup` and a fresh directory.
### Initialized phase driver

From **Initialized startup…**, open **Initialized phase driver…**. This separate copy applies the compared idle-driver profile after recovered initialization: zero-cell terrain/columns, collision 255, policy 0, empty task queues and raw owner admission control 0. Active AI controllers remain excluded. Raw difficulty 0 and diagnostic fill CD are fixed for this composition.

Step one source frame or up to 32. With initial phase 0, the first aligned due poll is visit 32. Choosing the negative pause holds phase 32 on visits 33–35, and the remaining wave waits until visit 67. Initial phase 31 demonstrates an aligned exact-deadline hold on the first visit. **Finish 96 frames + release** completes the supplied trace and mode-20 cleanup. Historical rows and runtime inspection do not change the applied state; Reset retains pending control edits. Enter loads once per press; Escape closes.

All **2,352 complete original prepared/driver/cleanup snapshots across 24 timelines** match, including initialized runtime, normalized heap tables/rows, phase/pause/caller behavior, UI requests, refresh contacts and release. The game-clock values are supplied; this does not run the complete original clock loop, compensate paused deadlines, admit active AI, move fleets or complete a Practice battle. The preceding startup and the idle profile are explicitly separate stages. Export eight previews with `--render-initialized-phase` and a fresh directory.
### Map teardown protocol

From **Initialized startup…**, open **Map teardown study…**. Load a copied mode, diagnostic AI row fill and compared x87 control-word profile, then **Run source cleanup**. The inspector shows the 65 map columns and the exact source free order: modes 5 and -1 free columns 0–63, then the table, request compaction once and clear the map pointer. Column 64 remains leased in the supplied diagnostic arena. Modes 0 and 20 skip map cleanup. All 16,250 AI leases are released in every compared mode.

All **32 complete original before/after packets across 16 contexts** match, including normalized AI/map payloads, retained pointer bytes and allocation/free order. The allocator and compaction counter are explicit adapters; this does not establish a natural CRT memory leak, complete map startup or whole-game exit. Freed blocks remain available for inspection in this study. Reset restores the applied copy while keeping edits pending; Enter loads once per press; Escape closes. Export four previews with `--render-teardown` and a fresh directory.

### Initialized AI intent

From **Initialized startup…**, open **Initialized AI intent…**. This separate copied profile joins recovered startup to owner admission, source task 2, a chosen destination, a delay and first-waypoint output. Gold marks the fixed fleet position, cyan its destination and green the emitted first waypoint. The dashed line shows intent; no fleet moves in this study.

With seed 731, admitted owner and first phase 32, step to task 2/goal 1, destination (250,0), then deadline 44345. Equality at clock 44345 holds; clock 44346 emits the waypoint. Choose first phase 31 for an initially unaligned visit. The other three owner profiles demonstrate the raw-control, player-type and suppression filters. The paired initial intent-byte copy changes 0 to 2 when selection occurs; the original baseline already starts at 2.

All **256 complete original packets across 32 controlled histories** match, including participant and preset data, full runtime and normalized heap, RNG, candidate scratch, shared tail, source selection, UI requests and cleanup. Six explicit driver visits use supplied phase/clock jumps. Difficulty 0, heap fill CD, zero objects and a single active fleet are fixed comparison inputs. The original task meaning remains provisional; this does not run natural pacing, movement, combat or a full Practice battle.

Historical rows and the runtime selector inspect copies without changing source selection. Reset preserves pending edits; Enter loads once per press; Escape closes. Finish completes six visits plus supplied mode-20 cleanup, retaining the diagnostic bytes for inspection. Export eight previews with `--render-initialized-intent` and a fresh directory. The existing startup, idle phase and service-study input limits remain unchanged.

## Initialized waypoint movement study

Open **Recovered maps -> Generated reinforcements (study)… -> Initialized startup -> Initialized AI intent… -> Waypoint movement (separate copy)…**. This starts a separate admitted-owner copy with startup seed 731 or 0 and first AI phase 31 or 32. **Prepare first waypoint** performs the six compared intent visits. **1 normal poll** then advances the recovered scheduler by two batches; fleet 16 first moves on poll 3. **32 normal polls** batches these supplied visits. **Finish + release** stops at 128 movement polls and releases the study heap.

The world map shows the destination and fleet position; a fixed local zoom makes the small integer steps visible. The source selection remains fleet 14 / unit 20 while fleet 16 moves. By poll 128, seed 731 moves from 230,420 to 230,412; seed 0 moves from 240,200 to 248,208. Select historical trace rows to inspect past positions, cursor and completed cycles. Reset restores the applied copy while retaining pending edits; Enter loads once per press. Close stays visible when the content scrolls.

All **544 complete original states across four controlled histories** match, including the initialized intent prefix, 128 movement polls and cleanup. Each movement poll runs the verified inactive mode-5 interlude and two recovered fleet batches. The AI stops after creating its first waypoint; clock increments of 40 ms, zero geometry and the single active fleet are supplied comparison inputs. This does not establish destination arrival, collision/replanning, interleaved AI, natural pacing, combat or a complete Practice mission. Export nine software previews with `--render-initialized-motion` and a fresh directory.

The **Moving AI** selector retains **Frozen after first waypoint** as the default and adds **Recovered interleaved owner**. Load applies the selection; Reset retains the applied mode. In interleaved mode, the recovered phase/owner driver runs before each supplied movement poll. At poll 31, source phase 223 still has goal 4; poll 32 reaches phase 224 and the existing-route handler sets goal 2. The reference stays -2, so the cached destination and RNG remain unchanged. By poll 128, phase is 320 with four aligned owner visits. Fleet positions match the frozen baseline.

An additional **544 complete original states** match for this closed interleaved profile. Exact paired original captures differ only in phase/driver/caller diagnostics and the goal field; the source fleet pools and other recorded state remain identical. The AI and movement views carry their overlapping runtime bytes between visits. Other policies, targets, navigation, extra waypoints and arrival remain outside this contract. This establishes a bounded interleaved owner/movement sequence; natural clock pacing and a full Practice game remain incomplete. Export eight interleaved form previews with `--render-interleaved-intent` and a fresh directory.

## Arrival and wait study

From **Waypoint movement**, open **Arrival / wait study (separate copy)…**. This separate long profile fixes the first phase at 32 and supports startup seeds 731 and 0. **Play to first arrival** advances the copied intent and movement sequence. **Play to next boundary** then stops at the post-arrival wait, exact deadline hold, and later cached-point emission. **Play to cap + release** stops after 8,192 motion polls and releases the recorded heap. Manual stepping, 32-poll batches and bounded change searches remain available.

Playback is an accelerated inspection aid; it uses the supplied 40 ms source clock. **Pause playback** and **Close** remain visible while content scrolls. Focus loss pauses playback without automatic resumption. Reset stops playback and restores the applied seed while retaining pending edits. The history retains the latest 192 inspection states to bound memory; earlier rows are dropped. The world trail joins recorded integer positions, and the local zoom follows the fleet.

For seed 731, first arrival is poll 6,586 at 250,0; the following wait has deadline 340,026 ms. Equality at poll 7,392 holds goal 3, and poll 7,424 emits the cached point. Seed 0 arrives at poll 4,539 at 530,490, holds its deadline at poll 5,344 and emits at 5,376. Arrival clears the selected fleet 14's runtime fields while fleet 16 is the arriving actor; inspect runtime fleet 14 to see the retained-state difference.

Evidence covers **16,384 scalar visits and 1,219 sampled complete original states across two long histories**. Full samples include the first 128 polls, each 32-poll boundary, position/route/goal/deadline changes, the intent prefix and cleanup. Sampling record ordinals are diagnostics, not natural game frames. The cached destination remains fixed after arrival in this controlled profile. This does not establish a full patrol system, natural pacing, new-target selection, collision/replanning, combat or complete Practice missions. Export nine previews with `--render-long-intent` and a fresh directory.

## Initialized collision and route study

From **Waypoint movement (separate copy)…**, open **Collision / route study (separate copy)…**. The default uses startup seed **731** and **One synthetic kind-1 obstacle**. **Prepare waypoint + terrain** runs the unchanged intent prefix and inserts that single obstacle into copied runtime terrain. Source files remain intact.

Use **Next change** to stop at the blocked first move: poll **3**, fleet **230,420**, collision **FE**, navigation **0**. One normal poll then builds the route grid and queues the rounded current position; the next poll emits **240,420** as the first detour point. The actor retains source task **2**, owner **1** and the actual selected fleet **14** / unit **20**. It is not converted into the older task-11 study fixture.

**Finish + release** reaches the 320-poll diagnostic cap. Seed 731 ends at **250,410**, with first waypoint **250,400** and navigation **1**. Its clear baseline ends at **230,398**, goal **2**, navigation **0**. Seed 0's obstacle copy ends at **260,210**, waypoint **270,220**; its clear baseline ends at **262,222**. These bounded runs do not reach the final destination.

The chart displays the original actor's 64 × 64 X-major cost bytes and a local view. Gold identifies the fleet cell and recorded trail, cyan the first waypoint cell, and a red cross the copied obstacle. **FF** is blocked, **FE** unvisited, and **CD** is the untouched initialized byte before route construction. Colors and outlines are modern inspection aids. The last 192 history states remain available; choosing a historical row does not change the applied world. Seed and terrain edits apply with **Load selected copy**; **Reset applied copy** retains the applied choices. Close remains visible when the contents scroll. Stepping is manual; no background playback runs.

Evidence covers **1,316 complete original state packets and 1,280 sixteen-field scalar visits across four histories**, independently replayed from a source-only archive. The composition preserves every initialized heap row except actor 16's changed grid, all normalized table identities, the shared task/movement backing and cleanup lifecycle. Existing task-11 entry points retain their admission checks. The clock, geometry and allocator are supplied comparison inputs; other obstacles, active fleets, natural pacing, new target planning, combat and complete Practice missions remain unproved. Export ten form previews with `--render-initialized-navigation` and a fresh directory.

## Detour arrival and wait study

From **Waypoint movement (separate copy)…**, open **Detour arrival / wait (separate copy)…**. This separate long profile fixes the copied single obstacle and first phase 32, supporting seeds 731 and 0 for up to 8,192 movement polls. The existing **Collision / route study** retains its 320-poll bound and clear-baseline option.

**Play to destination position** stops when the fleet's coordinates first match the cached destination. **Play to empty queue** continues through navigation retirement and consumption of the remaining queued points. **Play to next wait boundary** then stops at the post-arrival delay, exact deadline hold, and later cached-point emission. These are distinct source events:

| Startup seed | Position reaches destination | Navigation clears | First empty queue at destination | Wait starts | Equality holds | Later emission |
| --- | --- | --- | --- | --- | --- | --- |
| 731 | 6,775 at 250,0 | 6,776 | 6,838 | 6,848; deadline 350,266 ms | 7,648 | 7,680 |
| 0 | 4,728 at 530,490 | 4,729 | 4,791 | 4,800; deadline 268,346 ms | 5,600 | 5,632 |

The three derived arrival witnesses remain in the summary after earlier history rows are dropped. **Play to cap + release** ends the bounded comparison and releases all recorded leases. Playback is accelerated; the source clock still advances by a supplied 40 ms per poll. Pause, focus loss, Load, Reset and Close stop playback, and focus return does not resume it. The latest 192 history states, the cost grid, local costs and the recorded integer trail remain inspectable. Pause and Close stay visible when the content scrolls.

Evidence covers **16,384 nineteen-field scalar visits and 1,094 sampled complete original states across two long obstacle histories**, with an independent data-only comparison and fresh source-only archive replay. Samples include the first 128 polls, each 64-poll boundary, position/waypoint/goal/deadline/navigation/collision/task changes, the intent prefix, copied terrain and cleanup. Capture ordinals count samples, not natural game frames. The recovered route handler scans up to five occupied waypoint X words and rewrites the last occupied point after selecting the cached destination; it does not generally overwrite the first point. Existing short profiles and public task-11 entry points retain their bounds. The allocator, clock and obstacle remain supplied comparison inputs; natural map navigation, new target planning, combat and complete Practice missions remain incomplete. Export ten previews with `--render-navigation-arrival` and a fresh directory.
