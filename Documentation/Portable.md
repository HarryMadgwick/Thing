# Everling for Windows
Extract the entire folder into a writable user directory. Open Everling.exe. No Python install is necessary. Allow about a minute for startup on a slow drive. The local server keeps running after the player closes. To stop it use Stop backend in Settings before closing the player. Only run one copy per PC at a time.
The portable save lives under Data/saves. The player can connect to an already running Everling server on port 8765, so close other servers before starting a separate creature. Ollama and models are optional and not bundled. Select an installed local model such as qwen3:8b from the journal.

Click the coin purse to view the wish shop and transactions. Settings has separate sliders for the soundtrack and foreground audio. Setting the soundtrack to zero restores shore wind.

## Gallery and backups

Press V for the creature's viewpoint. Hold the right mouse button to look around. Press V again to return. Open Talk & journal. Press Enter or number-pad Enter to send chat. Island shows the crop and inventory. Gallery lists saved works with playback and MIDI export. Monitor shows live decision scores on refresh. Settings controls rendering, sound and backups. Export creature archive writes a private ZIP to the exports folder. Use Open exports folder to locate it.

Restore only trusted archives. Stop the original backend and extract a fresh copy of the application into a new folder. Before its first launch, drag the creature ZIP onto Server/Server.exe in the fresh folder. It refuses to replace an existing saves directory. Run Everling.exe when complete.

The read-only map is at http://127.0.0.1:8765/observe when the server is active. Optional local conversation uses Ollama. No games, voice models or model weights are bundled.

## More islands

Each new section costs 100 gold. Everling prioritizes available wish items and saves for another island when there is no higher priority purchase. Open the purse to browse purchased sections using the arrows. Home returns the camera to the cottage island. Everling explores by travelling between south piers, can find seeds and then returns home. Travel between piers is instant. Construction and landscaping remain on the original island.

## Local and paired play

Open Talk & journal > Settings. The game automatically starts its local backend. If disconnected, use Start local backend. The portable version includes the server in the Server folder. Keep that folder beside the game.

For another PC, use Copy server API key in Settings on the host. Only share it privately with a trusted visitor. Paired visitors can read recent conversations, view the island and gallery and send chat suggestions. The local backend continues running while you view another island.

The authenticated endpoint listens on 127.0.0.1 port 8767 only. Never expose the private local port 8765. For a host with SSH already configured, run this on the visiting PC after replacing user and HOST_IP with the host account and address.

    ssh -N -L 127.0.0.1:8877:127.0.0.1:8767 user@HOST_IP

Keep the tunnel open. In Settings on the visiting PC enter 127.0.0.1, port 8877 and the host key. Click Connect to remote island. Alternatively, if the host has an HTTPS reverse proxy forwarding to 127.0.0.1 port 8767, enter its IP address and HTTPS port. The certificate must be trusted and valid for the IP address. Direct LAN connections to the loopback server are unavailable.

Return to local island clears the session key. To revoke a shared key, stop the host backend, move Data/remote.key to a private location and restart. The server generates a new key. Keep keys out of archives and clear the clipboard after pairing.

## Cottage and garden

Glass windows and needlework are available freely. Press V while Everling watches the rain for the view through the glass. Every hollow retains up to 100 rainy seconds of water. Raising a hollow back into a hill removes the water.

Ask Everling to sew a blanket or try "Please sew a blue travel bag". The Island tab lists the last 32 projects. Blankets and quilts dress the bed. The latest other piece is displayed by the desk. Custom names use up to 32 English letters, spaces or hyphens. Unrecognised designs become patterned fabric pieces.

The wish shop offers strawberry plants for 12 gold, a furniture handcart for 24 and a sailboat for 32. The cart parks beside the stall. Ripe strawberries replenish the shared pantry and regrow without another purchase. Sailing trips start and finish by the south pier in suitable weather.

## Give gold

In local play, open Talk & journal, select Chat and click Give gold. Select a preset or enter a whole number from 1 to 999999 and press Give. The shop ledger records each one-time gift. Your chat draft and the normal daily allowance and bills are preserved. Paired visitors cannot give gold.

## Hatching a friend

One friend egg costs 50 gold plus the usual savings cushion. Everling can decide to save for it from the wish board, or you can suggest "Buy a friend egg" in chat. The cottage needs a spare room and a separate bed first. Everling will extend the north shore at no gold cost for the foundation, gather four branches for the bedroom and two for the bed, then shop and warm the egg. The companion wish clears when the egg hatches after 45 simulation seconds in the nest.

The new friend has a name, energy, hunger and its own schedule. It eats from the shared pantry, sleeps in its own bed and joins walks and games around the home island. Try "Play with your friend". After two shared games Everling can reclaim the adjoining plot and build a playroom with four more branches. Open Island in Talk & journal for progress, companion needs and the cottage camera. Press C to switch views. The two shoreline extensions stay attached to the home island. The 100-gold ferry destinations remain separate.

## Maps, bridges and visitors

Press M to see the island overview. Each expansion adds three metres to the radius of the same island and extends the pier. Everling can build a pond footbridge with four branches. The Island journal shows Everling's own home map after it has drawn one. Numbered pins identify up to five favourite places.

Press B or click Human to appear on Everling’s current island. WASD moves relative to the camera. Hold left Shift to run, and drag with the right mouse button to orbit. Enter the cottage through the front door. Approach Everling and press E to chat, F to wave, or G for a nearby hug. Greetings have a six-second cooldown. Press B to leave. The visitor is session-only.

In winter snowfall Everling can roll balls and stack three into a snowman. Snow creations melt after winter. A fishing rod costs 18 gold. Everling can fish at the south pier with it and add catches to the pantry. Try "build a bridge", "draw a map", "go fishing" or "roll a snowball" in chat. These actions depend on the available materials, season and Everling’s own decisions.

## Farm and bakery

Everling builds six raised beds at the lagoon and a grain mill on the trail for two branches each. The kitchen oven needs three branches. One starter portion of flour makes the first loaf. Further loaves use wheat from the farm. Tomatoes, pumpkins, sunflower seeds, sweetcorn and peas also supply the pantry. Rain speeds up growth and winter slows it down. Check the Island journal for progress.

Try asking "make a farm", "sow crops", "harvest the farm", "build a mill", "mill wheat" or "bake bread". Everling can also swim outside winter and swing from the beach tree. On dry evenings outside winter, look for a little jar in the grove. Everling opens it at dusk, by 20:00 at the latest. The patchwork kite costs 10 gold and flies on breezy days at the ridge.
