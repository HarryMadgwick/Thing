# Architecture
Unity observer <— v1 REST and WebSocket —> FastAPI <— simulation clock —> SQLite WAL
Future local intelligence proposes actions to the same validated registry. Only the Python simulation advances the authoritative state.

## Runtime

    Windows observer <-- snapshots -- FastAPI <-- committed state -- simulation
    Local tools ------ suggestion --> registry                       |
                                     SQLite WAL <-------------------+

Every tick advances one second, then commits the updated snapshot, wall timestamp and optional transition atomically. A sequence comparison rejects stale writers. Run one process. SQLite schema v2 adds clock(id,saved) to life(id,seq,body) and history(seq,action). History grows with transitions. No retention policy yet.

Seeded boldness adjusts exploration and social priorities. Action scores combine needs, discomfort and repetition penalties. Critical hunger, thirst or fatigue override a queued suggestion. Navigation uses shortest paths between 23 landmarks in Assets/Everling/Resources/MeadowMap.json. Python applies Dijkstra search and persists the remaining waypoint IDs, final destination and current target. Each travel tick moves up to 0.68 units. Drives decay during travel and activity recovery starts on arrival. The client interpolates snapshots, snapping to the authoritative location on initial connection or large gaps. The editor validates landmark coordinates against the shared map. Singing and imagining are internal activities only. The original creature and meadow use Unity primitives and URP materials. No third-party characters, recordings or models were added.

## Local API

GET /health for service and sequence, /v1/config for tick duration and allowed actions, /v1/state for the full snapshot, /v1/history?limit=20 for recent activity starts. The state shape is in Shared/schemas/state.json. POST /v1/actions with JSON {"action":"play"} returns 202 for a queued suggestion, 429 while occupied or 422 for invalid input. Suggestions expire on restart and do not guarantee execution.

Connect a native client to ws://127.0.0.1:8765/v1/live. Each tick is a heartbeat. Messages contain version, seq, type, event and state. The optional ?delta=true mode sends changed top-level fields after an initial snapshot. Replace changed fields including the complete needs dictionary. Reconnect for a full snapshot after gaps. A nonempty event names a changed activity. Query history for missed transitions. Unity uses full snapshots and reconnects after timeout.

No LAN mode or authentication. Treat local processes as trusted. Browser WebSocket origins are refused and no cross-origin permissions are granted. Ollama can supply dialogue text only. It cannot dispatch simulation actions.


## Cognitive state and dialogue

Database schema v3 adds visitor(id,body) without rewriting the old life record on open. Old snapshots acquire a default Mind through Pydantic. Life owns personality seed, mood, twelve recent episodes, discoveries, practice counts, goal progress, action preferences, reflections and the consumed interaction count. The visitor row stores the local profile, eight recent message pairs and optional model tag. The next tick acknowledges new exchanges once and adjusts social needs. Conversation writes use their own transaction. The inference request runs asynchronously outside the clock loop. Overlapping requests receive HTTP 429.

At activity arrival the simulation measures a baseline. On completion it evaluates the change in aggregate need satisfaction, clips the result and updates an exponentially weighted preference. The next decision combines drives, stable seed-derived traits, that preference and a three-session focus. Sleep selects a recent episode to reflect on. These are rule-based mechanisms. They do not retrain a model.

- GET /v1/mind returns traits, visitor, mind and sequence.
- POST /v1/chat accepts a single message string up to 400 characters and returns reply, source and sequence.
- POST /v1/model accepts a model tag or an empty string. The only configured provider is the local Ollama chat endpoint. The Qwen3 profile disables thinking and uses 4096 context tokens, a 160-token output budget and a 10-minute keep-alive. The client allows 130 seconds for a backend request with a 120-second inference timeout. Four episodes are ranked by word overlap, location, recency and magnitude of the activity benefit. Recent conversation uses ordered user and assistant turns. Output is validated against a single reply field with 500 character maximum. Errors and timeouts use the offline responder.

The Editor subscribes to Play Mode changes. When an EverlingView is active it probes health, reuses a compatible service or starts the workspace Python module without a shell. The stop and restart menu commands use the local stop file. A separate -everlingSmoke switch routes Editor tests to port 8766 and Data/Smoke.

## Island and creative archive

The v4 migration adds works(seq,body) and a default island object for old creature states. The server commits a completed project alongside the creature, clock and action change. The same rules run during bounded offline catch-up. A saved work carries its version, original generated text or note sequence, scene inspiration, mood, title and rendering parameters. Paintings use reproducible integer seeds. PNG, MIDI and synthesised WAV are rendered on demand. No language model or network is required for creative activities. The short literary pieces are assembled from authored fragments.

GET /v1/gallery returns pages of 20 newest works. Pass before equal to the last returned sequence for the next page. GET /v1/gallery/{seq}/png renders art and /mid or /wav renders music. GET /v1/dashboard reports current needs, personality, utilities, learned weights and relationship values. These are current estimates, not a log of the exact scores at the previous decision.

POST /v1/backup with an empty JSON object creates a verified SQLite copy at a server-selected location. GET /v1/export returns a zipped database. The portable importer validates an archive in a temporary directory before publishing it into a previously absent saves folder. Only restore trusted copies. Visual/audio preferences live on the client. Checkpoints, creative archives and action history have no automatic pruning.

The optional local /observe page is rendered on the server every five seconds without client scripts or remote assets. Host checks and origin filtering limit browser access. This local prototype trusts other processes on the computer. It has no LAN access control and is not intended to be forwarded to a network.

### Wildwood

The optional-on-load home state records visits and an exponentially weighted benefit per location. Exploration considers novelty and remembered benefit. Project priority increases with delay. Construction consumes wood in a seed-dependent order. A move saves its item and destination until placement, so a restart during a trip cannot duplicate the prop. Tree slots use MeadowMap tree order, which must stay stable across saves. Negative values mean stumps, zero denotes original growth and positive ticks start a ten-minute growth cycle. The last two mature trees are protected. Murals reference the original archived painting by tick. The client reconstructs changes from snapshots and never writes gameplay state. The original named projects coexist with coordinate-based edits.

### Workshop

State.home.workshop holds positioned furniture, terrain brushes, placed and pending parts, project lengths, a carry target, revision counter and up to 16 wishes. The creature samples candidate positions against estimated footprints and graph segments. The saved landmark remains the route anchor. A repeated final route node uses an off-path target for the last leg. Return travel goes through the previous anchor. A construction plan persists while the creature finds materials and meets other needs. One piece costs one wood. When sites are exhausted an older project can be dismantled and reworked.

Unity deforms a runtime ground mesh and uses the same height function for movement and stones. The original scene stays intact. Path clearance is approximate and the simulation does not use Unity collision physics. Furniture grouping depends on the Wildwood scene dimensions.

Context rules produce offline wishes. The optional async Ollama task uses mood, island changes and previous wishes, without chat history. The result must describe a missing activity in the first person. Both local and offline wishes use the capability list in wishes.py. Keep stable wish IDs. When a mechanic succeeds, call record(s, description, fulfills=topic) from its completion handler. This saves the first success tick in workshop.fulfilled, retires the topic from the board and excludes it from model and offline suggestions. The art trigger requires two distinct painting IDs. No credit is given for promises or failed attempts. Legacy questions are mapped by topic when loading the save. It has no authority over actions, files or requests to external services.

### Purse and audio

Backend/everling/economy.py owns the catalog, day watermark, gold balance, purchases, adaptive reserve and 12 most recent receipts. Settlement runs immediately after the island clock advances. The first migrated tick pays only the current day. Committing the purse with the clock keeps retries and offline catch-up consistent. Goods are one-time purchases. Only register a topic in GOODS once its activity, successful use signal and Unity presentation are wired up. The purchase does not fulfill the wish. An item already purchased can be used even if the corresponding wish rotates off the board.

The player loads the supplied WAV from Resources. Foreground sounds use PlayForeground for immediate muting. MixIsland restores the current slider value after the last active source stops. The wind bed is the fallback when music is disabled. Volumes are local PlayerPrefs. The simulation and server have no audio dependency.

### Chat suggestions

advice.py interprets common English suggestions locally and can ask Ollama for a structured proposal. The simulation checks named actions, destination, needs, resource availability and learned shelter preferences. Chat output is never executed. The API serializes the acceptance snapshot and conversation record in one SQLite transaction with the simulation writer lock after inference. A pending Advice and its steps survive save restoration. Activity boundaries dispatch work through existing planning, movement and completion handlers. Furniture pickup and delivery remain paired. Only a confirmed final placement records the dry storage preference. The original action endpoint still supplies one-shot suggestions.
