# Milestones
1. Implemented — durable headless life, actions, REST, WebSockets and tests.
2. In progress — generated visual world, creature, camera and movement.
3. In progress — local cognition, dialogue, learning and memory.
4. Core implemented — persistent gardening, furniture, inventory and offline continuity.
5. Core implemented — autonomous projects and gallery.
6. In progress — portable Windows release, dashboard, settings and backups.
7. Read-only local observer implemented. Other extensions deferred.

## Verification and backlog

- [x] Phase 1 acceptance demonstrated. SQLite identity, one-time hatch, 15 drives, eight activities, clock, validated suggestions, history and WebSocket snapshots/deltas work independently of Unity.
- [x] Five unittest cases passed on Python 3.14.6. Includes restart, conflicting writes, urgent needs, invalid suggestions, backup validation and capped catch-up. FastAPI TestClient emits a deprecation warning for httpx.
- [x] Seed 73 exercised every action at 1, 7 and 30 simulated days. At 2,592,000 ticks exploration began 50,579 times and play 4,132 times. Review that imbalance. This measures in-memory logic only. Memory and database growth, multi-seed balance and real-time soak remain unverified.
- [x] Unity 6000.7.1f1 generated Meadow and built Windows in Data/Verify. The headless Windows player opened /v1/live and the test backend advanced from second 2 to 14. The production save was never started. This initial build was tested without graphics. See the later visual check below.
- [ ] Phase 2 in progress. Basic cottage, trees, sprout creature, breathing, blink, movement and zoom are present. Remaining work includes occlusion handling, interiors, terrain, prefabs, Cinemachine, UI Toolkit, Unity animation tests and evaluating NavMesh for obstructed terrain.
- [ ] Phase 3 in progress. See cognitive iteration below.
- [x] Phase 4 core persistence demonstrated. See island iteration below.
- [ ] Phase 6 release hardening remains. See portable release notes below.
- [x] Phase 7 browser observation evaluated and implemented as a local read-only page.


## Haven Garden iteration

- [x] A separate generated scene preserves Meadow. The build now includes the new island, pond, vegetable garden, dock, fence, flowering plants and shore. See Documentation/Haven.png for a Unity camera render with the creature visible. The render used Direct3D 11 and synchronous shader compilation after a first single-frame preview produced incorrect colours.
- [x] Unity preview-scene validation checks a single observer, its camera, body, eyes, egg and six landmark positions. The original project's open Editor was left untouched.
- [x] Python shortest paths now govern travel and activity arrival. Seven unittest cases passed including mid-route serialisation, delayed recovery and first connection grace. Smoke mode uses a separate database and port 8766.
- [x] Seed 73 completed another 2,592,000 steps with travel. All eight actions ran, including 23,602 explorations and 4,906 play sessions. Confidence at sampled transitions ranged from 65.49 to 75 after tuning. Motivation still reached 2 and needs more balancing.
- [x] Added four camera modes, orbit, free movement, visibility toggle, initial reconciliation, stride animation and a hatch transition. Interactive controls, camera occlusion and animation quality still need hands-on review.
- [x] Rebuilt Windows player and connected it headlessly to the test server. Observed traversal via the clearing to the grove at (2.35, 2.4) by tick 89, then a stationary singing activity through tick 101. Clean shutdown with no logged player exceptions. Verified copied executable, scene and game assembly hashes.


## Phase 3 and Editor launch

- [x] Everling > Play Island and Play from HavenGarden start or reuse the local Python service. Stop Backend and Restart Backend are available in the Editor. Closing Play Mode leaves the simulation alive.
- [x] Persistent bounded memory, goal progress, seeded traits, mood, need-based reinforcement, sleep reflection, single visitor relationship and chat. Ollama replies use structured validation and offline fallback.
- [x] 12 backend tests passed. Covered memory across restart, bounded history, model validation with a mocked transport, learning, social effects, and earlier regression cases. Seed 73 ran 30 simulated days with cognition enabled and reached all eight activities. At that stage all provider checks used a mock.
- [x] Verified menu launch, automatic Python startup, WebSocket, profile, conversation, repeated sessions and explicit shutdown on port 8766 using a separate project and database. The first test logged a Unity Search index exception. Two subsequent runs completed without it. A normal graphics Editor run captured Documentation/Journal.png. Conversation requests were exercised via the controller. Manual typing and every UI control have not been tested.
- [ ] Remaining cognition work includes semantic embeddings, hierarchical long-term planning, richer visitor memory, proactive dialogue, model scheduling and deeper dialogue evaluation. The current offline responder has limited phrase matching and one local visitor identity. 


## Phase 3 local inference

- [x] Installed Ollama 0.40.26 via WinGet and qwen3:8b on this PC. Confirmed loopback binding, 4096-token context, 5.6 GB reported by Ollama and full GPU placement on RTX 4070 SUPER. The first successful test turn took 38.62 seconds, the next 0.56 seconds. These are individual observations.
- [x] 13 tests passed. Two isolated Unity Play Mode conversations logged Ollama as the provider for all four turns. The first test recalled blue but invented a planting event. Revised context with concrete activity descriptions and world constraints. In the repeat, the creature recalled purple and described the shore at tick 28, matching the exploration record that ended at tick 31. Creative embellishment can still occur.
- [x] Saved the model through the live API, verified the selection and identity after restart, and confirmed clock progression. Test chats were isolated from the live save. Windows build updated for long cold starts.


## Persistent island and studio

- [x] SQLite v4 adds the creative archive and preserves earlier creatures. Confirmed the live identity, active model and clock after migration. The first live painting, Amber Branches, completed at tick 4074. Tests used a separate save.
- [x] A 20-minute day, four seasons, sun and ambient light, weather, fog, rain, animated water, wind audio, growing carrots, seeds, harvested food, gathered wood and a persistent bench. Rain supplies moisture. A mature crop produces food and seeds. The bench improves rest.
- [x] The creature chooses projects independently. Three procedural painting styles, original generated MIDI scores and local WAV synthesis, short authored-fragment writing forms, gallery, MIDI export and model awareness of recent changes. Stored works and actions are produced during offline catch-up too.
- [x] 17 Python tests passed. The 30-day in-memory run with seed 73 exercised all 16 activities. It recorded 3869 harvest starts and 1801 starts per medium. Safety at activity changes stayed at or above 58.77 after tuning. Motivation still dipped to 2. The long run does not measure database throughput or memory use over a real month.
- [x] Isolated Editor Play Mode checked 24 crop geometry bindings, created furniture, dashboard, collection, decoded 720-pixel painting and decoded audio clip. Screenshots in Documentation/Island.png and Documentation/Gallery.png. Audio decoding was tested but speaker playback has not been reviewed.
- [x] Freshly extracted Windows package started a bundled backend without a Python command on the smoke port. The clock advanced from 8 to 10 after closing the test player. Observing and exporting returned 200. The bundled importer restored tick 8 with matching identity in an unused folder. The live save is excluded from the ZIP.
- [x] Local browser map via /observe. No authentication, scripts or visitor transcript on that page. Remote access is not supported.
- [ ] Remaining world depth includes cottage interiors, more furniture and interactions, richer wildlife, completed animation set, better navigation around obstacles and occlusion handling. Literary variation and long-form projects need work.
- [ ] Release work includes a signed installer, broader machine testing, interactive restoration options, backup retention, gallery filtering, a proper timeline, user permissions, accessibility, long-run profiling, licensing review and richer resource controls. Current profiles change frame limits and shadows only.
- [ ] Multiple creatures, further worlds, online visitors, modding, local image models, voice and speech are deferred pending desktop stability and owner priorities.

## Wildwood
- [x] Expanded to 23 navigation nodes and six managed tree sites. Added the cottage cutaway, working door, bed, kitchen, hearth, studio, mural, carrying and work poses, expressive leaves and thought bubbles. C locks the cottage view. Use Everling > Play Island to switch from the earlier scene.
- [x] The simulation records location benefits, visits, projects, wood spending, regrowth, blooms, movable items and the archived painting on the wall. Existing saves default to a new homestead. Verified the real server preserved identity and qwen3:8b across restart from tick 10532 to 10536. It subsequently chose to cut timber at pinewood for a lookout.
- [x] 19 unit tests passed including backup restoration and restarting both carry actions. A 2592000 tick soak produced 1389 pickups and 1389 placements, six cuts, eight plantings including two initial stumps, six flowering sites, five structures plus the bench, and 1053 wall updates.
- [x] Isolated Unity setup, Play Mode and Windows build passed. Verified six forestry plots, restored mural, saved lookout and roof cutaway. Inspected Documentation/Cottage.png and Documentation/Wildwood.png from the separate simulation. Fixed a sleep offset being reused as travel input. Checked that all non-built-in scene references resolve in the main project.
- [ ] Construction is limited to predefined projects and sites. Harvesting timber stops once building needs are met. Only the lantern and flowerpot relocate. Murals display archived works. Navigation uses static routes and trees can obscure the view. Further work includes reactive collision avoidance and broader long-term goals.
- [x] Fresh Windows ZIP smoke test on 8766 loaded the six tree slots, connected via WebSocket, served the observer and exported an archive. Clock advanced from 8 to 10 after test player exit. Test backend shut down cleanly.

## Workshop and request board
- [x] Added coordinate placement, movable furniture and use after relocation, free site selection and wood-by-wood construction, terrain deformation and request history. Updated the state schema, dialogue and guide. The Unity scene stays unchanged.
- [x] All 22 Python tests passed including save recovery during furniture transport, building plans, terrain and validation of untrusted local text. Final 2,592,000-tick seed 73 run exercised all 28 actions, 440 furniture moves, 1,331 small prop moves, 440 landscaping actions and 3,538 pieces assembled. The model was disabled in the soak. Minimum motivation reached 2 and happiness dipped to 2.54, so longer-term need balancing still deserves attention.
- [x] In isolated Unity, a missing Renderer on a marker was caught and corrected with TryGetComponent. Final Play Mode checks passed for the mesh, grouped furniture, construction, request board, restored picture and cottage shell. Inspected the full island in Documentation/Workshop.png. Windows build succeeded. Existing live save backed up and restarted at 11310 to 11314 with matching identity and model. Verified live requests from both local Qwen and event rules.
- [ ] Placement uses approximate footprints and protected corridors. Some incidental overlap or occlusion is possible. Six portable objects, a limited timber vocabulary and ten reusable terrain brushes are supported. Carrying uses stylized scale changes. The board stores the latest 16 suggestions without a task tracker. No automatic code execution.
- [x] Freshly extracted Workshop Windows ZIP loaded workshop state on isolated port 8766, exported an archive, served the observer and advanced from 8 to 10 after player closure. Test backend shut down cleanly.

## Creature vision and amber interface
- Added V to toggle perspective at the eye transform and return to the previous camera. The subject mesh is hidden while holding the tool in view. The cottage stays enclosed in Eyes mode. Right drag looks around, release returns to the gaze direction. Head tilt is reduced and camera roll omitted for comfort. Nearby carried objects and the door can briefly obscure the view.
- The journal uses a fixed-width composer with reserved button space and a scrollable transcript. Chat input accepts up to 400 characters. Enter and number-pad Enter use the same busy and empty guards as Send. Other journal tabs and model settings do not submit chat.
- Reused runtime IMGUI with a locally generated amber skin and wood-grain panels. Screenshots in Documentation/Eyes.png and Documentation/LongChat.png.
- The feature gap list is shared between offline records and Ollama. Model wording must match a known missing activity. Earlier wishes map by keyword or drop from the visible list. A backup was created before live activation. Verified the creature kept its identity and qwen3:8b from tick 11728 to 11732. Its live wishes now describe displaying two paintings and hanging wind chimes.
- All 23 Python tests passed, including legacy permission request removal. Three local Qwen tests produced wishes about swinging, sewing and sailing.
- The first keyboard probe checked replies before inference completed. A repeat also found an intermittent missed numpad event in the repaint handler. The final version handles the Input System in Update and retains the IMGUI key event path. In two consecutive isolated Play sessions each sequence of Return, number-pad Enter, Return, number-pad Enter generated four Ollama replies with one increment per key. The first draft was 400 characters. Inspected the composer, V camera and segmented monitor bars. V restored Cottage. Guarded an Editor-only GUIStyleState property and verified the Windows build.
- Unity UI references consulted were IMGUI Controls, Layout Modes and Customization. The 6000.7 Markdown URLs were unavailable so the Unity 6 manual and tests on 6000.7.1f1 were used.

## Wish fulfillment
- 25 tests passed. Verified an incomplete outcome leaves the request open, a completed pair removes only the corresponding wish, and reloading or receiving stale model output cannot reintroduce it. Repeated success cannot pay the reward twice.
- In an isolated save the creature hung paintings 49573 and 47889 at tick 50905. The board fell from nine to eight. Unity Play mode loaded both pictures and displayed the celebration in Documentation/WishFulfilled.png. Windows build passed.
- Backed up the live save and verified the same identity and Qwen model after restart at 12225 to 12229. The two-picture feature is the first connected outcome. Future activities need their own successful completion signal.

## Gold purse, wish shop and background audio
- Imported the supplied New_Project.wav into Resources with SHA-256 matching the original. The Unity probe verified the clip duration, active playback, wrapping at the clip end, zero volume while an archived creation played, changing level while muted, restoration on stop and on natural completion, and muting and restoration around a porch bell. Tests checked AudioSource state, not speaker output. Screenshots in Documentation/Shop.png, Purse.png and Soundtrack.png.
- 29 Python tests passed. Tested midnight and SQLite reload, existing-save migration, daily catch-up, targeted saving, no duplicate purchase and delayed fulfillment. Seed 73 saved and spent 58 gold on all four goods and used them within 24000 ticks. The 2592000 tick soak exercised all 30 actions. Gold accumulates after the one-time catalog sells out. Budgeting uses a rule-based adaptive cushion, not a trained model.
- Isolated Editor Play and Windows build passed. Active save backed up, creature identity and Qwen model preserved across restart 12696 to 12700. The first allowance on day 11 left 8 gold after bills and the creature chose wind chimes as a goal.

## Suggestions and decisions
- 33 tests passed and seed 73 completed 2592000 steps. Covered immediate restart after acceptance and mid-carry, urgent thirst, obstacle removal, protected placement over another 10000 steps, rejection, status, cancellation and model output validation.
- Tested local Qwen on indirect suggestions including moving a piano indoors, ordinary questions and an unsupported spaceship. The interpreter maps cottage to indoor storage for furniture. Models can still misclassify language. One accepted suggestion at a time. Work uses the existing registry and plans, and waits for urgent needs and any current activity.
- Tested Unity on the isolated save with a shortened simulation interval. Sent the wet-bed request via Enter in the existing chat. Verified the bench and bed were both carried and the bed was rendered at its bedroom coordinates. Documentation/Advice.png shows the result. No suggestion was sent to the live save. Activated the backend after backup and verified identity and model at ticks 13246 to 13250. No change to Unity runtime scripts or the player binary was needed.

## Expansion and paired play
- Ran python -m unittest discover -s Backend/tests. All 35 passed. The seed 73 soak completed 2,592,000 ticks. Tests cover buying at exactly 100, repeat purchases, save validation between ferry steps, round trips and gateway authorization.
- The original editor remained open. Ran Scripts/Unity.ps1 in the isolated Data/Verify project with its editor closed, then an Editor Play test and Windows build. Previewed two sections, paired through the smoke gateway, received updates and switched back to local. Documentation/Expansion.png captures the second island.
- Verified the extracted Windows ZIP launched its bundled server on smoke ports 8766 and 8768. Tested 401 without a key, the 100-gold catalog, a paired wet-bed chat suggestion, archive contents and continued simulation after player exit. Backed up the live database before activating the update. Identity and qwen3:8b preserved from tick 14318 to 14323. Read-only paired state matched.
- Home and one deterministic destination are loaded at once. No gameplay purchase cap. Each destination has the same 26.2 grass and 27.8 sand diameters. Ferry transitions are instant. New sections support exploration and seed collecting. Permanent construction and earthworks remain on home terrain.
- The packaged backend runs in a separate process. Paired clients poll once per second. Both host listeners stay loopback-only. Remote access requires an SSH tunnel or HTTPS proxy to 8767. No second PC or external TLS proxy was tested. See Documentation/Portable.md for connection and key rotation steps.

## Second frame wish
- Reproduced the stale art wish when the latest painting was already on the wall. Ownership now fulfills the ability at purchase and on old save load. The frame uses a different archived painting when available, or waits for another painting without duplicating the original.
- All 37 tests passed, including temporary database reloads, skipping music and a single painting. Rebuilt the portable ZIP. No Unity code changed.
- Backed up and restarted the local backend. Same identity at ticks 14867 and 14872. The board cleared art at 14869 with 2 coins unchanged. Paintings 12800 and 10700 both returned HTTP 200 as PNGs. Verified backend state and images, not the rendered wall in Play Mode.

## Ponds, glazing, needlework, produce and sailing
- Ran python -m unittest discover -s Backend/tests. 41 passed. Seed 73 ran 2592000 steps with 1046 carrot harvests, 2101 strawberry picks, 1313 sailing trips selected, 1126 rain watches and 693 sewing actions. Raised carrot planting priority after initial runs showed strawberries crowding it out.
- Ran Scripts/Unity.ps1 and Windows build on the closed Data/Verify copy. Isolated Play Mode checked pooled water, ripe berries, parked handcart, glass, boat travel, quilt and bag display. Checked needle and droplet visibility with synthetic view state. Screenshots in Documentation/Sailing.png and Documentation/Needlework.png. Tested extracted portable game on smoke ports including an accepted blue travel bag request.
- Backed up the live save and verified identity and model from ticks 15351 to 15357, with 10 coins unchanged. Glass fulfilled at 15355. Cart remains 24 gold. Fruit costs 12 and boat 32. Ponds persist until sculpted away. Sailing is a timed loop from the pier with Unity animating the voyage. Sewing accepts short English item names and keeps the last 32 projects. A quilt follows the bed, the latest other project uses a patterned textile with variants for bags, scarves and cushions. Arbitrary names do not generate functional 3D equipment.

## Gold gifts
- Local POST /v1/gift validates save identity, whole gold from 1 to 999999, and a persistent gift counter under the simulation write lock. Paired callers are denied. The purse rejects gifts taking it above 2 billion. Gift history uses the existing 12-entry ledger.
- Ran python -m unittest discover -s Backend/tests. 43 passed. Ran Scripts/Unity.ps1 on the closed isolated copy, Play Mode and Windows build. The chat panel credited 50 once, retained the draft and returned to chat. Documentation/Gift.png shows the control. The extracted ZIP credited 37 once and rejected replay with 409.
- Live service backed up and restarted. Same creature from tick 16241 to 16246, 10 gold unchanged and zero gifts. The older Downloads player was left running. Launch Builds/Everling.exe to use the new UI.

## Friend egg and north shore
- Python owns the household, routes, costs, building work, hatch clock and companion needs. The 50-gold one-time purchase requires a dedicated bed and the usual reserve. The wish retires on hatching. Existing companion wish text migrates to the egg wording. The companion is an autonomous household member with meals, sleep, walks and shared games, without a separate chat model or allowance.
- Two planned home-island extensions use adjoining reclaimed north-shore plots. The first bedroom costs four branches and the bed two. A four-branch playroom follows two shared games or an explicit second extension request. Separate ferry islands cannot host these extensions. New projects avoid the foundations. Existing objects on older saves are retained and may overlap if already in the construction area.
- Ran python -m unittest discover -s Backend/tests. 47 passed including restart in incubation, room-only advice, spending gates and companion routines. Seed 73 completed 2592000 steps, two reclamations, two rooms and one incubation. A read-only in-memory simulation of the current save reached hatch after 1788 steps and both rooms after 2750. Timing depends on current needs and choices.
- Closed isolated project ran Scripts/Unity.ps1, Editor Play Mode and Windows build. Verified the egg, separate bed, bedroom, playroom and hatchling. Fixed rear wall occlusion and checked the revised cutaway. Documentation/Egg.png and Documentation/Friend.png show the test household with both rooms prebuilt and a shortened remaining incubation.
- Backed up and restarted live service. Verified identity and model at ticks 17297 to 17302 with 38 gold unchanged. The live creature selected the friend goal, reclaimed one plot and started gathering wood by day 15. No test commands sent to the live creature.
- Extracted and launched the Windows ZIP on isolated ports. The packaged server returned the 50-gold catalog entry, accepted the egg suggestion, required a separate bedroom and bed, and recorded no premature purchase.

## Oven, swim, swing and telescope
- Added `build_oven` (3 wood, `kitchen`), `bake` (+2 food, fulfills `baking`), `swim` (`pond`, skipped during snow, fulfills `swim`), `swing` (`shore`, fulfills `swing`), and `stargaze` (`bluff`, night Clear/Mist, requires `stars` `"Telescope"` at 22 gold in `GOODS`, fulfills `stars`). Updated `Shared/schemas/state.json`, `advice.py`, `dialogue.py`, and `homestead.py`.
- Updated `IslandView.cs`, `LivingWorld.cs`, and `Explorer.cs` with the kitchen brick oven & rising loaf, pond swimming glide & ripple ring, shore tree branch swing, and bluff tripod telescope.
- Ran `python -m unittest discover -s Backend/tests`: all 51 tests passed (including `test_oven_swim_swing_and_telescope` and `test_autonomous_spending`).
- `Scripts/Unity.ps1` and Unity Play Mode were not run because the Unity Editor (`6000.7.1f1`) is currently open on the workspace.

## Single-island expansion
- Changed island expansions (`purse.expansions`) to enlarge the existing home island (`radius = 13.1 + 3.0 * expansions`) instead of creating separate ferry-connected islands.
- Updated `workshop.find_space` to place furniture, earthworks, and structures within the enlarged radius, `island.py`/`navigation.py` to keep travel on the home island and route `bridge` as a pond footbridge, and `observer.py`/`dialogue.py` to reflect the enlarged island.
- Updated `WorkshopView.cs`, `IslandView.cs`, `Archipelago.cs`, `Explorer.cs`, `MeadowCamera.cs`, `Market.cs`, and `LivingWorld.cs` to scale the sculpted grass mesh and sand beach disc, render outer-ring trees/rocks/flowers, expand Human mode walkable bounds, and replace multi-island pagination with a single-island overview.
- Updated `Shared/schemas/state.json`, `test_expansion.py`, and `test_outdoors.py`; all 51 Python unit tests passed.
- `Scripts/Unity.ps1` was not run because the Unity Editor (`6000.7.1f1`) is open on the workspace.

## Unity WebGL web client support
- Added `Assets/Everling/Scripts/WebTransport.cs` (`UNITY_WEBGL` `UnityWebRequest` transport, same-origin `/v1/` endpoint, and in-game `remote.key` prompt) and updated `EverlingView.cs`, `Connections.cs`, `Conversation.cs`, `Explorer.cs`, `FieldJournal.cs`, `IslandView.cs`, and `LivingWorld.cs`.
- Added `Everling/Build WebGL` menu item in `Assets/Editor/Everling/EverlingSetup.cs` outputting to `Builds/WebGL`.
- Updated `Backend/everling/remote.py` (`serve_webgl`) to serve `Builds/WebGL/` static files (with `.wasm`/`.gz`/`.br` MIME/encoding headers and path-traversal protection) at `/` when present, falling back to `/web`.
- Updated `Backend/tests/test_expansion.py` and `Documentation/OVH-Cloud.md`; all 51 Python tests passed.
- WebGL player build was not executed because Unity `6000.7.1f1` on this PC currently has only `windowsstandalonesupport` installed (no WebGL module).

## Desktop/mobile WebGL controls and 24h YouTube livestream
- Updated `MeadowCamera.cs` and `Explorer.cs` with single-finger touch orbit, two-finger pinch zoom, on-screen touch movement pad (Human/Free modes), clickable view/camera buttons (`View`, `Human`, `Island map`, `Eyes`, `Home`), and clickable `Talk (E)` / `Wave (F)` / `Hug (G)` buttons alongside full desktop keyboard+mouse support.
- Added `?stream=1` / `-everlingStream` UI-free Cinema mode in `WebTransport.cs` and `EverlingView.cs`.
- Added `Backend/everling/livestream.py` (`StreamManager` supervising `Xvfb` + `chromium` WebGL + `ffmpeg` RTMP to YouTube, storing the key in `Data/youtube.key`), wired `/v1/livestream` in `api.py` and `remote.py`, and added the **YouTube 24h Livestream** section in `FieldJournal.cs` Settings.
- Ran `python -m unittest discover -s Backend/tests`: all 55 tests passed (including `test_expansion.py` livestream key validation and status tests).
- `Scripts/Unity.ps1` and Unity WebGL build were not run because the Unity Editor (`6000.7.1f1`) is open on the workspace.



## Web Companion and OVH Cloud deployment
- Added `Backend/everling/web.py` serving a self-contained mobile-friendly HTML5 Canvas & tab UI at `GET /web` (and `GET /` on the authenticated `Gateway`).
- Updated `Backend/everling/remote.py` to serve the Web Companion shell on `/` and `/web`, enforce `Bearer` token auth on all `/v1/*` routes, and strip `origin` on authenticated gateway calls so browser `fetch()` works without weakening `127.0.0.1:8765` local protection.
- Updated `Visit` bounds (`-60..60`) in `Backend/everling/api.py` and `Shared/schemas/visit.json` to support enlarged islands.
- Added `Documentation/OVH-Cloud.md` with `systemd` + Caddy HTTPS reverse-proxy setup instructions.
- Ran `python -m unittest discover -s Backend/tests`: all 51 tests passed (including Web Companion and Gateway Origin checks).

## A* pathfinding and dynamic dock/boat placement
- Replaced preset node-to-node graph hopping in `Backend/everling/navigation.py` with A* grid pathfinding (`find_path`) and line-of-sight smoothing (`_line_clear`) avoiding cottage walls, pond, static obstacles, and island boundaries, stored in `State.waypoints`.
- Updated `position("pier", s)` in `navigation.py` to move the pier south by `3.0 * expansions` (`z = -14.65 - 3.0 * expansions`).
- Updated `IslandView.cs`, `Archipelago.cs`, `Pastimes.cs`, and `Explorer.cs` so the dock planks/posts, moored/sailing boat (`skiff`), and Human walkable pier corridor move south with island expansions.
- Updated `Shared/schemas/state.json` and `test_expansion.py`; all 51 Python unit tests passed.
- `Scripts/Unity.ps1` was not run because the Unity Editor (`6000.7.1f1`) is open on the workspace.

## Unity WebGL web client support
- Added `Assets/Everling/Scripts/WebTransport.cs` (`UNITY_WEBGL` `UnityWebRequest` transport, same-origin `/v1/` endpoint, and in-game `remote.key` prompt) and updated `EverlingView.cs`, `Connections.cs`, `Conversation.cs`, `Explorer.cs`, `FieldJournal.cs`, `IslandView.cs`, and `LivingWorld.cs`.
- Added `Everling/Build WebGL` menu item in `Assets/Editor/Everling/EverlingSetup.cs` outputting to `Builds/WebGL`.
- Updated `Backend/everling/remote.py` (`serve_webgl`) to serve `Builds/WebGL/` static files (with `.wasm`/`.gz`/`.br` MIME/encoding headers and path-traversal protection) at `/` when present, falling back to `/web`.
- Updated `Backend/tests/test_expansion.py` and `Documentation/OVH-Cloud.md`; all 51 Python tests passed.
- WebGL player build was not executed because Unity `6000.7.1f1` on this PC currently has only `windowsstandalonesupport` installed (no WebGL module).

## Desktop/mobile WebGL controls and 24h YouTube livestream
- Updated `MeadowCamera.cs` and `Explorer.cs` with single-finger touch orbit, two-finger pinch zoom, on-screen touch movement pad (Human/Free modes), clickable view/camera buttons (`View`, `Human`, `Island map`, `Eyes`, `Home`), and clickable `Talk (E)` / `Wave (F)` / `Hug (G)` buttons alongside full desktop keyboard+mouse support.
- Added `?stream=1` / `-everlingStream` UI-free Cinema mode in `WebTransport.cs` and `EverlingView.cs`.
- Added `Backend/everling/livestream.py` (`StreamManager` supervising `Xvfb` + `chromium` WebGL + `ffmpeg` RTMP to YouTube, storing the key in `Data/youtube.key`), wired `/v1/livestream` in `api.py` and `remote.py`, and added the **YouTube 24h Livestream** section in `FieldJournal.cs` Settings.
- Ran `python -m unittest discover -s Backend/tests`: all 55 tests passed (including `test_expansion.py` livestream key validation and status tests).
- `Scripts/Unity.ps1` and Unity WebGL build were not run because the Unity Editor (`6000.7.1f1`) is open on the workspace.






