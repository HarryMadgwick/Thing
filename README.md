# Everling

## Run directly in Unity

Open the project in Unity 6000.7.1f1 and choose **Everling > Play Island**. If the older backend is already running, choose **Everling > Restart Backend** once first. The island menu prompts to save modified scenes and opens Wildwood. With that scene open the normal Play button works too.

The Editor checks localhost and launches Python in the background when needed. It uses .venv/Scripts/python.exe or python.exe on PATH. Python 3.14 with the packages in Backend/requirements.txt is installed in this workspace. No terminal is needed for everyday use. Ending Play Mode leaves the simulation alive. Choose **Everling > Stop Backend** to stop it. A restart preserves the save. For startup failures check the Console and Data/editor-server.log.

## Conversation and memory

Open **Talk & journal** in the Game view. Try “My name is Fern”, “I like rain”, “How do you feel?” or “What are your plans?”. Use “What do I like?” for explicit recall. The offline responder recognises a small set of English phrases. It is not a language model. Your single local visitor profile stores a name, preference, familiarity and recent exchanges in the same SQLite save as your creature. Keep backups private.

### Local conversation on this PC

Ollama and qwen3:8b are installed on this PC. The active save stores the model tag. Open **Everling > Play Island**, then **Talk & journal** and ask a question. Check the footer after a reply. **Ollama** means a model answered. **Offline** indicates a rule-based reply.

If Ollama is closed, launch it from the Windows Start menu. The first response after loading may take longer. Everling waits up to two minutes for inference and continues simulating while waiting. The model can unload after ten idle minutes to release memory.

For another save enter **qwen3:8b** under **Talk & journal > Model** and select **Save model**. Clear the tag and save for offline replies. Other PCs need Ollama and a local model separately. No weights are included in the repository.

Requests go to 127.0.0.1 port 11434. The local model receives selected memories, visitor profile, up to four recent exchanges and the current message. Avoid cloud-backed tags if changing models. Dialogue cannot execute actions. A model may still invent details.

## Suggestions in chat

In **Talk & journal**, try "Please move your bed back inside the house so it doesn't get wet", "Please visit the pond" or "Water the carrots". The **Decision** footer indicates the simulation evaluated a suggestion. Common direct English requests work offline. The selected local model also interprets less direct phrasing. It may misunderstand a suggestion, so check the reply.

Everling can take on one suggestion at a time. It finishes the current activity, puts down anything already being carried and handles urgent needs before starting. It can decline or ask for a clearer request. Type "task status" to check progress or "cancel that" before work starts. After a successful protective move it remembers to leave the item sheltered. Suggestions work with the simulation's existing actions, furniture and landmarks. They cannot create missing game features.

![Returning the bed to the bedroom in a test save](Documentation/Advice.png)

## Music and shop

**Settings > Background music** adjusts the looping New_Project.wav track independently. Its default volume is 32%. The track keeps its place at zero volume while a gallery creation or porch chime plays, then returns to the selected level. Set it to zero to hear shore wind instead. The second slider controls creations, effects and wind.

Click the purse or open **Talk & journal > Shop** to see the current goal, balance and recent transactions. Everling makes the buying decisions. Each game day grants 10 gold and deducts 1 for rent and 1 for electricity. The first payment is for the current day, including when upgrading a save. Already displayed pairs of pictures are kept without charge.

A second picture frame costs 6, an umbrella 12, wind chimes 16 and a handcart 24. Everling saves for one available wish at a time, keeps a cushion of 2 to 8 coins and walks to the striped stall to buy. The wish clears after the item is used. Other wishes wait until their features are available.

![Purse and shop](Documentation/Shop.png)

## Building, landscaping and wishes

The bottom-left request board shows up to 16 recent feature wishes. Use Newer and Older to browse or minus to collapse. Close Talk & journal to show the board. With a local model selected the server can ask it for a short wish from recent island records every 30 simulation minutes. No chat transcript is included in that task. Both sources use the list of missing activities in Backend/everling/wishes.py. Offline wishes follow island events. Old questions with recognized topics become activity wishes. Unmatched questions disappear from the board. When a successful island action fulfills a wish, the creature celebrates and removes it from the board. It remembers the achievement across restarts. For example, hanging two different archived paintings together fulfills the picture-frame wish. Chat promises and plans cannot complete wishes.

After making a bench the creature can choose positions and orientation on clear ground, carry the bed, bench, piano, desk, lantern and plant, and return to relocated furniture. It assembles timber posts, panels, rails and roofs in stages. It can reclaim materials by rebuilding older creations when room runs out. It raises hills and digs hollows, revisiting existing landforms after ten. Doorways, walking routes and fixed fixtures limit available space. Changes are autonomous and persist across restarts.

![Workshop and request board](Documentation/Workshop.png)

## Island, studio and observation

In Chat, press Enter or number-pad Enter to send a message, or click Send. The input scrolls horizontally up to 400 characters.

Open **Talk & journal** to switch between the chat, island, gallery, monitor and settings tabs. The Island tab shows the current project, personal landmarks and recent changes. The creature can carry its plant and lantern, replace its wall picture with a painting from the gallery, harvest timber, replant, sow flowers and build at fixed sites. The garden starts empty. Harvesting adds food and seeds, and the creature can collect branches for a bench. A game day lasts 20 simulation minutes and a season lasts four game days. The first project can take a few minutes. New works appear after completion. Refresh the Gallery or reopen it. Click a painting to view it, a written work to read it or a composition to listen or save MIDI. The Monitor tab reports a snapshot. Use Refresh readings for new values.

**Settings** adjusts the frame cap, shadows and volume. Use **Back up now** to save locally or **Export creature archive** and **Open exports folder** to move a copy. For a browser view on the same PC, visit [Island observer](http://127.0.0.1:8765/observe). This refreshes automatically without showing conversation text.

![Gallery in Play Mode](Documentation/Gallery.png)

## Run the standalone build

In this workspace double-click Builds/Everling.exe. The player starts the backend if needed. For another PC extract the entire Windows ZIP to a new writable folder before opening Everling.exe. The portable build includes Python and has its own Data directory. To restore an exported creature, stop the original server and drag a trusted archive ZIP onto Server/Server.exe in an unused installation before its first launch. See [portable instructions](Documentation/Portable.md). Run only one server per PC. A running Editor service on the same port will be reused.

For scripted startup from the workspace you can also use PowerShell.

    .\Scripts\Start-Everling.ps1

The first eight simulation seconds are the egg stage. On a new save the desktop launcher waits up to 45 seconds for the first WebSocket connection before starting the hatch clock. Headless mode starts immediately, so you can miss the hatch if you start headless first. The activity and elapsed seconds appear at top left. Scroll to zoom, hold right mouse and drag to orbit. Tab cycles Island, Follow, Free, Cinema, Cottage and Eyes. Press V to see through the creature's eyes, hold right mouse to glance around and release to follow its gaze. V restores the last camera. Close the journal for camera shortcuts. Press C to look inside the cottage or return to Island. The roof lifts automatically when the creature goes indoors. Use WASD in Free mode and H to hide the overlay. Closing the window leaves Python running. To stop the clock explicitly run

    .\Scripts\Stop-Everling.ps1

## Fresh checkout

Use Python 3.14 and Unity 6000.7.1f1 with Windows build support in the standard Unity Hub location. Close this project before batch building. Run from the repository root.

    .\Scripts\Install.ps1
    .\Scripts\Test.ps1
    .\Scripts\Unity.ps1 -Build
    .\Scripts\Start-Everling.ps1

Installation needs package access. Runtime is local. Add -Headless to Start-Everling to run Python alone. The launcher prefers .venv and otherwise uses python on PATH. The Unity project is this directory. Open Assets/Everling/Generated/Wildwood.unity to preview. Everling > Project Setup generates the scene if absent and keeps an existing scene intact. Save untitled scenes before interactive generation. The dedicated build command includes only Wildwood. Meadow is retained as the earlier prototype.

## Data and recovery

Data/saves/life.sqlite contains identity, needs, memories, island state, studio works, clock, position and activity history. The first restart of each calendar day checkpoints the existing save in Data/backups. Use .\Scripts\Backup.ps1 even while running. To restore, stop Python, confirm shutdown in Data/server.log, rename the entire saves folder to an unused name, create a fresh saves folder and copy one verified backup there as life.sqlite. Keep the old folder including WAL sidecars. Never mix sidecars between saves. Offline catch-up defaults to disabled. To process at most one hour of elapsed downtime on the next launch set the following before starting Python.

    $env:EVERLING_OFFLINE_SECONDS = '3600'

The upper limit is 604800. Catch-up discards excess elapsed time. Allow extra startup time for large limits. No inference runs.

## Diagnostics

Check http://127.0.0.1:8765/health and /v1/state. If disconnected check Data/server.log, port 8765 and Python dependencies. Batch output is everling-unity.log. Run .\Scripts\Smoke.ps1 for a separate test save on port 8766, or .\Scripts\Test.ps1 -Soak for accelerated behaviour checks. Data/Verify is an ignored isolated build workspace used while the main editor was open.

See [architecture](Documentation/Architecture.md), [progress](DEVELOPMENT.md) and the [full brief](Documentation/Brief.md).


## Updating a running copy

The launcher reuses a healthy server. After updating Python code choose **Everling > Restart Backend** once. This preserves the current identity. An existing activity can finish before the first new route begins.

![Wildwood](Documentation/Wildwood.png)

![Cottage interior](Documentation/Cottage.png)


## Packaging

Install PyInstaller 6.21.0 with the build interpreter alongside Backend/requirements.txt. Run Scripts/Package.ps1 with Unity closed or pass -SkipUnity after building. Each release goes under Data/Release-* and omits personal data and model weights. Check licensing and signing requirements before distributing externally.

See [portable play and pairing](Documentation/Portable.md) for automatic backend launch, remote IP and API key setup, and 100-gold island expansions.
