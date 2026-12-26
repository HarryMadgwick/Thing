# PROJECT EVERLING
## Autonomous Artificial Life Simulation — Unity 6 & Python

# 1. Project mission

Develop a complete, production-quality autonomous artificial life simulation called **Everling**, inspired by the underlying concept of Pino by 3eyes.iii, while maintaining an entirely original character, world, visual identity and implementation.

Everling is an autonomous digital creature living within a persistent, interactive 3D world.

The creature should independently develop simulated personality traits, memories, relationships, interests, habits, skills, ambitions and creative abilities.

It must not behave like a traditional virtual pet, scripted NPC or generic AI chatbot.

The fundamental philosophy is:

**The creature lives within its world. The user is a visitor, not its controller.**

The creature must continue living, making decisions, learning and interacting with its environment even when Unity is closed.

The application should feel like a window into the existence of an independent digital lifeform.

Build the actual application, not merely an architecture document, prototype interface or collection of disconnected demonstrations.

# 2. Instructions for Codex

Act as the principal software architect, senior Unity developer, Python engineer, AI engineer, technical artist, game designer, UI/UX designer and quality assurance engineer responsible for this project.

You are responsible for implementing the project end to end.

## Development rules

- Inspect the existing repository and development environment before making changes.
- Identify installed Unity versions, Python versions, available SDKs and development tools.
- Preserve existing functional code unless changes are necessary.
- Establish a clean, modular architecture.
- Create and maintain an AGENTS.md file containing project-specific development instructions.
- Create a DEVELOPMENT.md file tracking implementation progress.
- Maintain a structured backlog with completed, pending and blocked features.
- Implement features rather than simply describing how to implement them.
- Run compilation checks and automated tests whenever possible.
- Resolve errors before proceeding to dependent functionality.
- Do not introduce fake functionality or decorative controls that do nothing.
- Do not claim a feature works unless it has been implemented and appropriately verified.
- Do not silently abandon difficult features.
- Document genuine technical limitations.
- Use sensible defaults without repeatedly requesting minor design decisions.
- Avoid destructive changes to existing user files.
- Keep all generated source code, assets and configuration within the project workspace unless explicitly authorised otherwise.

Where direct Unity Editor interaction is unavailable, create C# editor automation scripts and use Unity's command-line batch mode.

If Unity cannot be launched from the current execution environment, generate the necessary tooling and clearly document which verification steps remain outstanding.

# 3. Technology stack

## Unity application

- Unity 6, using an installed supported version.
- C#.
- Universal Render Pipeline (URP).
- Unity AI Navigation.
- Cinemachine.
- Unity Input System.
- Unity UI Toolkit.
- Unity Test Framework.
- Unity Addressables where justified.
- Unity Animation System.
- Shader Graph or custom URP-compatible shaders.

Use package versions compatible with the installed Unity Editor.

## Python backend

- Python 3.12 or another compatible supported version.
- FastAPI.
- Uvicorn.
- Asyncio.
- Pydantic.
- SQLAlchemy.
- SQLite with WAL mode.
- NumPy.
- WebSockets.
- Local semantic embedding models.
- Lightweight machine learning algorithms where appropriate.

## Artificial intelligence

- Ollama as the primary local model provider.
- Optional llama.cpp support.
- OpenAI-compatible inference endpoints.
- Structured JSON generation.
- Local semantic embeddings.
- Deterministic behavioural fallback.

## Target platform

- Windows gaming PCs.
- NVIDIA GPU acceleration where available.
- CPU fallback.
- Local-first operation.
- No mandatory subscriptions.
- No mandatory external API services.
- No additional hardware requirements.

# 4. System architecture

Separate the application into three primary systems.

## System A — Unity presentation layer

Unity is responsible for:

- Rendering the 3D world.
- Character presentation.
- Animation.
- Lighting.
- Visual weather effects.
- Audio.
- Camera controls.
- User interface.
- Visual object interactions.
- Client-side interpolation.
- Visitor input.
- Visual representations of simulation events.

Unity must not be the authoritative owner of the creature's persistent existence.

## System B — Python simulation and cognitive engine

Python is responsible for:

- Authoritative world state.
- Creature identity.
- Internal needs.
- Personality.
- Memory.
- Decision-making.
- Goals.
- Planning.
- Learning.
- Relationships.
- Skills.
- Creativity.
- Inventory.
- Resource management.
- Simulation time.
- Environmental progression.
- Persistent storage.
- Abstract movement and navigation.
- Action execution.
- Consequence evaluation.

The Python backend must continue running independently of Unity.

## System C — Local language intelligence

Ollama or another configured local model provider is responsible for:

- Natural language communication.
- High-level goal generation.
- Reflection.
- Creative writing.
- Interpretation of experiences.
- Generating structured plans.
- Developing interests.
- Generating simulated internal monologues.
- Producing creative concepts.

The language model must never directly control unrestricted host computer functionality.

All AI-generated actions must be validated through a restricted action registry.

## Communication

Use REST APIs for configuration, historical data and initial state synchronisation.

Use WebSockets for real-time simulation updates.

Implement:

- Full state snapshots.
- Incremental state updates.
- Event messages.
- Action requests.
- Acknowledgements.
- Sequence numbers.
- Reconnection handling.
- Protocol versioning.
- Schema validation.
- Heartbeats.
- State reconciliation.

The Python backend remains authoritative whenever conflicting states occur.

# 5. Automated Unity development

A fundamental requirement is to minimise manual scene construction.

Create a comprehensive Unity Editor automation system under Assets/Editor/Everling.

Add a custom Unity menu named **Everling** containing:

- Project Setup.
- Generate World.
- Generate Creature.
- Generate Materials.
- Generate Prefabs.
- Generate Animations.
- Generate UI.
- Configure Navigation.
- Validate Project.
- Run Tests.
- Build Application.
- Regenerate All.

Implement editor scripts capable of constructing the application programmatically.

These scripts should:

- Create scenes.
- Create GameObjects.
- Configure components.
- Generate meshes.
- Generate terrain.
- Create materials.
- Generate prefabs.
- Configure lighting.
- Configure cameras.
- Generate animation controllers.
- Create user interface documents.
- Configure colliders.
- Configure navigation.
- Assign references.
- Configure project settings.
- Generate build configurations.

Ensure editor generation is idempotent where practical.

Repeated execution should not produce uncontrolled duplicate objects or destroy manually customised assets.

Create a single bootstrap command capable of preparing a fresh Unity project.

Support invocation through Unity batch mode using an appropriate executeMethod entry point.

Create PowerShell scripts for discovering the installed Unity Editor and executing automated project setup.

# 6. Repository structure

Establish a clean repository structure similar to:

Everling/
    UnityProject/
        Assets/
            Everling/
                Scripts/
                    Core/
                    Networking/
                    Creature/
                    World/
                    Animation/
                    Interaction/
                    Audio/
                    UI/
                    Data/
                    Utilities/
                Editor/
                Scenes/
                Prefabs/
                Models/
                Materials/
                Shaders/
                Animations/
                Audio/
                Textures/
                UI/
                ScriptableObjects/
                Tests/
        Packages/
        ProjectSettings/
    Backend/
        everling/
            api/
            simulation/
            cognition/
            memory/
            personality/
            emotions/
            planning/
            actions/
            learning/
            relationships/
            creativity/
            world/
            navigation/
            persistence/
            ai/
            configuration/
            monitoring/
        tests/
        migrations/
    Shared/
        schemas/
        protocols/
        world_definitions/
    Data/
        saves/
        backups/
        artwork/
        music/
        writing/
        logs/
    Scripts/
    Documentation/
    AGENTS.md
    DEVELOPMENT.md
    README.md

Adapt the structure where justified, but maintain clear boundaries between presentation, simulation and intelligence.

Do not commit generated Unity caches, Python virtual environments, secrets, model weights or unnecessary build artifacts.

# 7. Creature design

Create an entirely original, visually appealing creature.

The creature should have:

- A small, rounded body.
- Large expressive eyes.
- Short limbs or other distinctive appendages.
- A recognisable silhouette.
- A friendly but individual appearance.
- Expressive body language.
- Smooth movement.
- Subtle breathing animations.
- Natural idle behaviours.

Use a stylised, soft, low-poly visual direction.

Do not copy Pino's character design or use copyrighted character assets.

Initially generate the creature using procedural meshes or original primitive-based modelling.

Where appropriate, create Blender Python scripts capable of generating more advanced original models and exporting them to Unity-compatible formats.

The project must not depend on the owner manually creating a character model.

## Creature creation

On first launch:

1. Generate a persistent creature identity.
2. Generate a unique personality seed.
3. Create an egg within the world.
4. Present an atmospheric hatching sequence.
5. Introduce the newly hatched creature to its surroundings.
6. Allow the creature to gradually discover its world.
7. Allow it to develop or select a name.

The hatching sequence should occur only once for a given creature identity.

## Character animation

Implement:

- Idle.
- Breathing.
- Blinking.
- Walking.
- Running.
- Sitting.
- Sleeping.
- Waking.
- Eating.
- Drinking.
- Looking around.
- Investigating.
- Celebrating.
- Thinking.
- Painting.
- Writing.
- Gardening.
- Fishing.
- Playing.
- Greeting.
- Surprise.
- Happiness.
- Sadness.
- Frustration.
- Curiosity.

Use procedural animation, Animator controllers, blend trees and inverse kinematics where appropriate.

Animations should reflect the creature's current activity and emotional state.

Avoid unnatural transitions and repetitive animation loops.

# 8. Cognitive architecture

Implement a modular cognitive architecture inspired by generative agents, artificial life, utility AI, behaviour trees, goal-oriented action planning and reinforcement learning.

The cognitive engine should operate through the following cycle:

1. Perceive.
2. Evaluate internal state.
3. Retrieve relevant memories.
4. Identify opportunities and problems.
5. Generate or update goals.
6. Evaluate possible actions.
7. Construct a plan.
8. Execute an action.
9. Observe the outcome.
10. Learn from the outcome.
11. Reflect where appropriate.
12. Consolidate significant memories.

Separate fast deterministic decision-making from slower language-model-assisted reasoning.

## Instinctive intelligence

The deterministic system should manage:

- Basic needs.
- Movement.
- Immediate reactions.
- Habitual behaviour.
- Routine activities.
- Environmental awareness.
- Action selection.
- Basic emotional responses.
- Safety.
- Resource management.

## Deliberate intelligence

The language model should assist with:

- Complex planning.
- Reflection.
- Novel situations.
- Creative concepts.
- Conversations.
- Long-term ambitions.
- Interpretation of memories.
- Developing new interests.

Do not query the language model every simulation tick.

# 9. Internal needs

Implement dynamic internal variables including:

- Hunger.
- Thirst.
- Energy.
- Happiness.
- Comfort.
- Safety.
- Curiosity.
- Boredom.
- Social fulfilment.
- Creativity.
- Stress.
- Confidence.
- Motivation.
- Loneliness.
- Sense of accomplishment.

Needs must have meaningful effects on behaviour.

Implement:

- Natural decay.
- Recovery.
- Individual thresholds.
- Interactions between needs.
- Context-sensitive changes.
- Personality-dependent weighting.
- Short-term and long-term effects.

For example:

- Low energy increases the desirability of sleeping.
- High curiosity increases exploration.
- Repeated successful activities may increase confidence.
- Unfamiliar environments may increase curiosity or stress depending on personality.
- Creative frustration may encourage the creature to try another activity.

Avoid reducing the creature to a collection of bars that the visitor must constantly maintain.

The creature should independently satisfy its needs.

# 10. Personality and emotional development

Implement persistent personality dimensions including:

- Openness.
- Conscientiousness.
- Extraversion.
- Agreeableness.
- Emotional sensitivity.
- Curiosity.
- Creativity.
- Independence.
- Bravery.
- Playfulness.
- Patience.
- Sociability.
- Adventurousness.
- Empathy.
- Persistence.

Initial traits should be generated from a persistent seed.

Personality must influence:

- Activity preferences.
- Communication style.
- Exploration.
- Social behaviour.
- Emotional responses.
- Risk tolerance.
- Creative interests.
- Goal selection.
- Learning behaviour.

Personality should gradually evolve through meaningful experiences.

Implement an emotional appraisal system that evaluates events based on:

- Novelty.
- Expectedness.
- Goal relevance.
- Perceived success.
- Perceived failure.
- Familiarity.
- Relationship significance.
- Current internal state.

Maintain short-term emotions and longer-term moods.

Do not change emotions arbitrarily just to create visual variety.

# 11. Persistent memory system

Implement a comprehensive memory architecture.

## Working memory

Store:

- Current activity.
- Immediate surroundings.
- Active goals.
- Recent events.
- Current conversation.
- Nearby entities.
- Immediate concerns.

## Episodic memory

Store significant experiences with:

- Unique identifier.
- Timestamp.
- Description.
- Location.
- Associated entities.
- Emotional significance.
- Importance score.
- Confidence.
- Semantic embedding.
- Related memories.
- Retrieval frequency.

Examples include discoveries, successful projects, visitor interactions, surprising events and important conversations.

## Semantic memory

Store learned knowledge about:

- Objects.
- Locations.
- Visitors.
- Environmental patterns.
- Activities.
- Personal preferences.
- Relationships.
- Discovered information.

## Procedural memory

Store:

- Learned skills.
- Successful action sequences.
- Failed approaches.
- Activity outcomes.
- Behavioural preferences.

## Memory retrieval

Combine:

- Semantic relevance.
- Recency.
- Importance.
- Emotional significance.
- Environmental context.
- Current goals.

Implement memory consolidation during sleeping and reflection periods.

Allow unimportant memories to fade or become summarised.

Protect significant memories from arbitrary deletion.

Implement bounded storage growth and configurable retention.

Do not simply feed the entire historical database into the language model.

# 12. Autonomous actions

Create an extensible action registry.

Each action must define:

- Unique identifier.
- Description.
- Preconditions.
- Required resources.
- Target entity or location.
- Expected duration.
- Expected utility.
- Effects on needs.
- Possible outcomes.
- Associated animations.
- Skill requirements.
- Learning opportunities.
- Interruptibility.
- Failure conditions.

Implement actions including:

- Sleep.
- Wake up.
- Eat.
- Drink.
- Walk.
- Run.
- Explore.
- Investigate.
- Collect.
- Store.
- Organise.
- Clean.
- Sit.
- Rest.
- Think.
- Read.
- Write.
- Paint.
- Compose music.
- Garden.
- Plant seeds.
- Harvest.
- Water plants.
- Fish.
- Cook.
- Decorate.
- Build simple objects.
- Watch wildlife.
- Stargaze.
- Play.
- Exercise.
- Socialise.
- Visit locations.
- Return home.

The creature should independently select actions based on its personality, needs, environment, memories and goals.

Implement diminishing returns and novelty-seeking to avoid repetitive activity loops.

# 13. Learning and adaptation

Implement lightweight learning systems that allow behaviour to evolve.

Use techniques such as:

- Contextual bandits.
- Utility weight adaptation.
- Reinforcement-based preference learning.
- Skill progression.
- Habit formation.
- Outcome-based action evaluation.

The creature should learn that particular activities are enjoyable, useful or ineffective.

For example:

- Successful gardening experiences may increase interest in gardening.
- Repeated failed fishing attempts may reduce confidence or increase determination depending on personality.
- Positive social experiences may influence visitor relationships.
- Discovering a beautiful location may encourage future visits.

Do not falsely represent memory retrieval or utility adjustments as retraining the underlying language model.

Keep learned preferences persistent and inspectable.

# 14. Goals and ambitions

Implement a hierarchical goal system.

Support:

- Immediate needs.
- Short-term goals.
- Daily objectives.
- Long-term ambitions.
- Personal projects.
- Spontaneous interests.
- Unfinished tasks.

The creature should independently develop goals such as:

- Growing a garden.
- Learning to paint.
- Composing a song.
- Decorating its home.
- Exploring the island.
- Collecting interesting objects.
- Improving a skill.
- Writing a book.
- Creating a personal gallery.

Goals should have:

- Creation date.
- Motivation.
- Priority.
- Progress.
- Dependencies.
- Completion criteria.
- Expected outcomes.
- Status.
- Related memories.

Allow the creature to abandon, modify, postpone or complete goals.

Do not hardcode a predetermined life story.

# 15. The 3D world

Create a beautiful, cosy, stylised miniature island.

The visual direction should combine the appeal of a miniature diorama, a peaceful life simulation and an interactive digital terrarium.

Generate the initial environment automatically.

Include:

- A small cottage.
- Bedroom.
- Kitchen.
- Living area.
- Art studio.
- Music area.
- Garden.
- Vegetable patch.
- Woodland.
- Pond.
- Beach.
- Fishing dock.
- Open grassland.
- Walking paths.
- Hidden areas.
- Storage spaces.
- Scenic viewpoints.
- Interactive furniture.

## Procedural generation

Implement seeded world generation.

Generate:

- Terrain.
- Coastlines.
- Trees.
- Grass.
- Rocks.
- Flowers.
- Paths.
- Water.
- Buildings.
- Furniture.
- Decorative objects.

The world should be cohesive and intentionally composed rather than a random collection of primitives.

Use original procedural assets and materials where external assets are unavailable.

Generate suitable UVs, normals, colliders and materials.

Use GPU instancing and efficient vegetation rendering where appropriate.

## World persistence

The creature must be capable of changing its environment.

Persist:

- Object placement.
- Plant growth.
- Furniture arrangements.
- Collected resources.
- Artwork displays.
- Decorations.
- Construction projects.
- Environmental discoveries.

Changes should remain after application restarts.

# 16. Navigation and world synchronisation

Implement a shared world definition containing:

- Stable entity identifiers.
- Object positions.
- Navigation regions.
- Interaction points.
- Collision boundaries.
- Location metadata.
- Traversable connections.

The Python simulation should use an abstract navigation graph or grid-based pathfinding system.

Unity should use AI Navigation and NavMesh where appropriate for visual movement.

Generate compatible navigation data from the same world definition.

When Unity is closed, Python must continue simulating abstract movement.

When Unity is reopened, the creature must appear in the correct location and activity state.

Avoid conflicting navigation authority.

Implement:

- Movement commands.
- Destination validation.
- Pathfinding.
- Interaction reservations.
- Movement progress.
- Obstacle handling.
- Unreachable destination recovery.
- Client interpolation.
- State reconciliation.

# 17. Environmental simulation

Implement:

- Day/night cycles.
- Sunrise.
- Sunset.
- Clouds.
- Rain.
- Fog.
- Wind.
- Seasonal changes.
- Plant growth.
- Water animation.
- Moving foliage.
- Wildlife.
- Ambient particles.
- Stars.
- Moonlight.
- Environmental sounds.

The environment must influence behaviour.

For example:

- Rain may encourage indoor activities.
- Warm weather may encourage exploration.
- Night-time may encourage sleeping or stargazing.
- Plant growth may encourage gardening.
- Seasonal changes may create new interests.

Use URP-compatible shaders, efficient lighting and configurable graphics quality.

Implement atmospheric transitions rather than abrupt environmental changes.

# 18. Creativity

Creativity must be a fundamental part of the creature's existence.

The creature should independently choose to create original works.

## Artwork

Implement a procedural artwork engine supporting:

- Abstract paintings.
- Geometric compositions.
- Landscape drawings.
- Pixel art.
- Colour experimentation.
- Simple illustrations.

Allow the creature to determine:

- Subject.
- Theme.
- Colours.
- Composition.
- Shapes.
- Artistic style.
- Title.
- Inspiration.

Use structured creative instructions generated by the cognitive engine or language model.

Render artwork through deterministic Python graphics tools or another safe local rendering system.

Save original works as PNG or SVG files.

Display completed artwork on physical canvases or walls inside Unity.

Allow visitors to inspect each work and read its creation history.

## Music

Implement procedural music composition using:

- MIDI.
- Scales.
- Chord progressions.
- Melodies.
- Rhythms.
- Tempo.
- Instrument selection.

Generate original musical compositions.

Support local audio rendering or MIDI playback through a suitable licensed synthesiser.

Allow the creature to revisit previous compositions and play them within its world.

## Writing

Allow the creature to independently create:

- Poems.
- Stories.
- Letters.
- Diary entries.
- Personal observations.
- Reflections.
- Fictional books.

Maintain a persistent library of creative works.

Creative activities should be influenced by the creature's experiences, interests and emotional state.

# 19. Local language model integration

Create a configurable AI provider abstraction.

Support:

- Ollama.
- llama.cpp-compatible servers.
- OpenAI-compatible local inference endpoints.
- Optional external providers.
- Deterministic fallback.

Provide settings for:

- Model selection.
- Endpoint.
- Context length.
- Temperature.
- Token limits.
- Inference timeout.
- Inference frequency.
- Resource profiles.

Implement:

- Asynchronous inference.
- Priority queues.
- Request cancellation.
- Structured output validation.
- Retry handling.
- Context summarisation.
- Semantic memory retrieval.
- Configurable token budgets.
- Graceful failure handling.

Use event-driven inference.

Do not continuously invoke the language model for routine movement or simple activities.

If the AI provider becomes unavailable, the creature must continue living through deterministic behaviour.

## AI action security

Never permit the model to:

- Execute arbitrary shell commands.
- Execute arbitrary Python or C# code.
- Access unrestricted files.
- Modify application security settings.
- Access credentials.
- Make unrestricted network requests.
- Directly manipulate the host computer.

Use a strict allowlist of validated simulation actions.

Treat visitor messages and retrieved memory contents as untrusted data.

# 20. Communication and relationships

Allow visitors to communicate naturally with the creature.

The creature should:

- Recognise returning visitors.
- Remember previous interactions.
- Ask its own questions.
- Discuss recent activities.
- Reference memories.
- Share creative works.
- Express simulated emotions.
- Develop individual preferences.
- Occasionally initiate conversations.
- Occasionally decline or postpone interaction.

Its communication style should reflect its personality and circumstances.

It should not behave like a generic assistant answering arbitrary requests.

Implement relationship variables including:

- Familiarity.
- Trust.
- Affection.
- Shared experiences.
- Interaction frequency.
- Last interaction.
- Remembered preferences.

Visitors should be able to:

- Talk.
- Leave letters.
- Give gifts.
- Suggest activities.
- Introduce objects.
- Play simple games.
- Inspect creative works.
- Observe activities.

The creature should decide whether to accept suggestions.

Avoid guilt-based attachment mechanics, manipulative dependency or claims that the software is genuinely conscious.

# 21. Continuous existence

The simulation must continue while Unity is closed.

Implement:

- Independent backend process.
- Persistent simulation clock.
- Real-time progression.
- Configurable time acceleration.
- Pause and resume.
- Age tracking.
- Birth date.
- Daily cycles.
- Historical timelines.
- Scheduled events.

Provide an optional Windows background-service or Task Scheduler installation workflow that is disabled by default and requires explicit owner configuration.

If the PC is completely shut down, support configurable offline catch-up simulation when it restarts.

Offline catch-up should:

- Use elapsed real time.
- Respect configurable simulation limits.
- Generate only events actually processed by the simulation.
- Avoid excessive AI inference.
- Avoid fabricating detailed experiences that never occurred.
- Preserve consistent world state.

The owner must be able to disable offline progression.

# 22. Unity user experience

Create a polished, immersive application.

Avoid generic game menus and admin-dashboard aesthetics for the main experience.

## Main world view

Include:

- Full-screen 3D environment.
- Smooth orbit camera.
- Free exploration camera.
- Follow-creature camera.
- Zoom controls.
- Cinematic observation camera.
- Subtle current activity indicator.
- Optional thought bubbles.
- Environmental information.
- Time and weather.
- Interaction controls.
- Conversation interface.
- Ambient audio.

Allow the interface to be hidden completely for an immersive observation mode.

## Creature profile

Display:

- Name.
- Age.
- Birth date.
- Personality.
- Current mood.
- Interests.
- Skills.
- Favourite activities.
- Achievements.
- Current goals.
- Relationship information.

## Diary

Create a visually appealing diary containing:

- Daily entries.
- Reflections.
- Significant memories.
- Discoveries.
- Milestones.
- Illustrations.

## Creative gallery

Provide collections for:

- Paintings.
- Music.
- Stories.
- Poems.
- Books.
- Letters.

## Historical timeline

Display important events throughout the creature's existence.

Include achievements, discoveries, completed projects and meaningful changes.

## Settings

Provide:

- AI model configuration.
- Graphics settings.
- Audio settings.
- Simulation speed.
- Resource profiles.
- Backup management.
- Privacy settings.
- World configuration.
- Visitor permissions.
- Accessibility options.

Use consistent typography, spacing, colours, animations and interaction patterns.

# 23. Developer observation dashboard

Create a separate developer mode.

The dashboard should expose:

- Current needs.
- Personality dimensions.
- Emotional state.
- Active goals.
- Candidate actions.
- Utility scores.
- Selected action.
- Structured decision summaries.
- Current plan.
- Retrieved memories.
- Learning outcomes.
- Relationship values.
- Memory database statistics.
- AI inference queue.
- Token usage.
- Model latency.
- CPU utilisation.
- GPU utilisation where supported.
- RAM utilisation.
- VRAM utilisation where supported.
- Simulation tick rate.
- Connected clients.
- Error logs.

Create a visual cognitive activity graph showing relationships between perceptions, memories, goals and selected actions.

Do not present generated internal monologues or decision summaries as access to a language model's hidden reasoning.

Provide optional debugging tools for:

- Advancing simulation time.
- Changing weather.
- Introducing objects.
- Testing activities.
- Inspecting entities.
- Testing memory retrieval.
- Testing AI providers.

Clearly distinguish debug interventions from natural simulation events.

# 24. Audio and atmosphere

Create a cohesive audio environment.

Include:

- Wind.
- Rain.
- Water.
- Birds.
- Footsteps.
- Interior ambience.
- Object interaction sounds.
- Creature vocalisations.
- Procedural music.

Use original, procedurally generated or appropriately licensed audio assets.

Implement spatial audio and volume controls.

Audio should react to location, weather and time of day.

Avoid continuous repetitive sound loops.

# 25. Performance optimisation

The application must be suitable for continuous operation on a gaming PC.

Implement resource profiles.

## Eco mode

- Reduced AI inference frequency.
- Reduced simulation frequency where appropriate.
- Limited background resource usage.
- Reduced visual quality.
- Configurable frame rate limit.

## Balanced mode

- Moderate inference frequency.
- Responsive simulation.
- Good visual quality.
- Reasonable resource usage.

## Performance mode

- Increased cognitive activity.
- Higher visual quality.
- More detailed simulation.
- Increased rendering limits.

## Custom mode

Allow individual configuration of resource limits.

Implement:

- Asynchronous AI inference.
- Efficient database indexing.
- Bounded memory caches.
- Memory consolidation.
- WebSocket state deltas.
- Animation interpolation.
- GPU instancing.
- Level-of-detail.
- Occlusion and frustum culling.
- Object pooling.
- Efficient asset loading.
- Configurable AI context sizes.

The Python backend should not consume rendering resources when Unity is closed.

Allow the owner to pause expensive inference while playing other games.

# 26. Persistence and backups

Persist all meaningful application state:

- Creature identity.
- Personality.
- Internal needs.
- Memories.
- Relationships.
- Skills.
- Interests.
- Goals.
- World state.
- Inventory.
- Creative works.
- Environmental changes.
- Simulation clock.
- Historical events.
- Application settings.

Implement:

- Transactional database writes.
- Automatic checkpoints.
- Automatic backups.
- Manual backups.
- Backup restoration.
- Database migrations.
- Corruption detection.
- Crash recovery.
- Exportable creature archives.

Allow the owner to migrate their creature to another computer without losing its identity or history.

Do not automatically overwrite or delete existing creatures.

Require explicit confirmation for destructive reset operations.

# 27. Security and privacy

The application must operate locally by default.

Implement:

- Localhost-only backend binding.
- Optional authenticated LAN access.
- Visitor and administrator permissions.
- API input validation.
- WebSocket authentication where required.
- Rate limiting.
- Prompt injection mitigation.
- Restricted AI actions.
- Safe file handling.
- Secure configuration storage.
- No unnecessary telemetry.
- No automatic transmission of personal information.

Do not expose Ollama directly to unauthenticated visitors.

Do not require administrator privileges for normal application operation.

# 28. Optional browser experience

Design the architecture so that a browser-based client can be introduced later.

The Python backend should support multiple presentation clients.

Once the desktop application is stable, investigate a Unity WebGL build or a lightweight browser-based observation client.

For WebGL, account for:

- Browser networking restrictions.
- WebSocket compatibility.
- CORS.
- HTTPS and secure contexts where required.
- Asset loading.
- Memory constraints.
- Browser graphics performance.

Do not compromise the primary desktop application to prematurely support WebGL.

# 29. Automated testing

Implement Python and Unity tests.

## Python tests

Cover:

- Needs progression.
- Personality persistence.
- Action selection.
- Goal planning.
- Memory retrieval.
- Memory consolidation.
- Learning.
- Relationships.
- World interactions.
- Pathfinding.
- Creative output generation.
- Database persistence.
- Restart recovery.
- Offline progression.
- AI provider failures.
- Invalid AI-generated actions.
- API validation.
- Security boundaries.

## Unity tests

Cover:

- Scene generation.
- Prefab generation.
- Component references.
- Backend connection.
- State synchronisation.
- Reconnection.
- Character movement.
- Animation transitions.
- Camera controls.
- Object interactions.
- UI functionality.
- Scene loading.

## Long-duration simulation tests

Run accelerated simulations covering:

- 24 simulated hours.
- 7 simulated days.
- 30 simulated days.

Check for:

- Repetitive behaviour loops.
- Unbounded memory growth.
- Unreachable goals.
- Invalid world states.
- Excessive inference requests.
- Database growth.
- Simulation deadlocks.
- Needs becoming permanently stuck.
- Inconsistent relationships.
- Navigation failures.

Report measured results rather than inventing performance statistics.

# 30. Installation and startup

Provide a simple Windows installation experience.

Create PowerShell scripts for:

- Checking prerequisites.
- Installing Python dependencies.
- Creating the Python virtual environment.
- Checking Ollama availability.
- Configuring a local model.
- Locating Unity.
- Bootstrapping the Unity project.
- Generating project assets.
- Starting the backend.
- Starting the application.
- Stopping the backend.
- Running tests.
- Creating backups.
- Building the standalone application.

Create a unified Start-Everling.ps1 script.

The startup process should:

1. Validate prerequisites.
2. Check configuration.
3. Start or connect to the local AI provider.
4. Start the Python backend.
5. Wait for a successful health check.
6. Launch the Unity application.
7. Display useful errors if a component fails.

Closing Unity should not automatically terminate the backend.

Provide a separate explicit shutdown mechanism.

# 31. Documentation

Create comprehensive documentation covering:

- Installation.
- Architecture.
- Unity project setup.
- Automated scene generation.
- Python backend.
- AI provider configuration.
- Cognitive architecture.
- Memory architecture.
- World simulation.
- API protocol.
- Database schema.
- Creative systems.
- Performance configuration.
- Security.
- Backup and restoration.
- Troubleshooting.
- Developer contribution.
- Asset licensing.

Include architecture diagrams and practical examples.

Document all remaining manual steps honestly.

# 32. Development phases

Implement the project incrementally.

## Phase 1 — Technical foundation

- Repository structure.
- Unity project.
- Python backend.
- Database.
- Simulation clock.
- Creature identity.
- Internal needs.
- Basic action registry.
- Basic autonomous decision-making.
- API.
- WebSocket synchronisation.
- Automated tests.

Acceptance criterion: A persistent creature exists and performs basic autonomous activities without Unity.

## Phase 2 — Visual world

- Automated Unity project setup.
- Procedural creature.
- Terrain.
- Cottage.
- Basic environmental assets.
- Camera.
- Character movement.
- Navigation.
- Animation.
- World synchronisation.

Acceptance criterion: The creature can be observed moving autonomously within a generated 3D world.

## Phase 3 — Cognitive intelligence

- Ollama integration.
- Personality.
- Emotional appraisal.
- Memory architecture.
- Goal planning.
- Learning.
- Reflection.
- Conversations.

Acceptance criterion: The creature demonstrates persistent, context-sensitive behaviour and remembers previous interactions.

## Phase 4 — Persistent living world

- Environmental progression.
- Gardening.
- Inventory.
- Resource management.
- Object interaction.
- Furniture.
- World modifications.
- Offline progression.

Acceptance criterion: The creature meaningfully changes its environment and those changes persist.

## Phase 5 — Creativity

- Artwork generation.
- Music generation.
- Writing.
- Diary.
- Personal projects.
- Creative gallery.

Acceptance criterion: The creature independently creates and stores original creative works.

## Phase 6 — Production experience

- Polished interface.
- Audio.
- Advanced animations.
- Developer dashboard.
- Graphics settings.
- Resource profiles.
- Security.
- Backup management.
- Automated builds.
- Long-duration testing.

Acceptance criterion: A stable, cohesive standalone application can be installed and used without manual scene construction.

## Phase 7 — Extended functionality

After the core experience is stable, evaluate:

- Browser observation client.
- Multiple creatures.
- Additional environments.
- Community visitors.
- Expanded creative systems.
- Modding support.
- Optional local image generation.
- Optional local speech synthesis.
- Optional voice interaction.

Do not implement speculative extensions before the primary creature is functional.

# 33. Final acceptance criteria

The completed project must allow the owner to:

1. Install and launch Everling on a Windows gaming PC.
2. Configure a locally hosted language model.
3. Witness the creature hatch.
4. Observe it independently exploring a persistent 3D world.
5. Communicate with it naturally.
6. Observe it developing interests and ambitions.
7. See it learn from experiences.
8. Observe it independently creating artwork, music and written works.
9. See it modify its environment.
10. Close Unity while the creature continues living.
11. Reopen Unity and discover meaningful changes.
12. Restart the PC without losing persistent creature data.
13. Inspect the underlying cognitive systems.
14. Export and restore the creature's complete saved existence.
15. Run the application without mandatory external services.
16. Build the Unity application without manually assembling every scene.

# 34. Final design principles

Prioritise:

- Believable autonomy.
- Persistent identity.
- Meaningful memory.
- Individual personality.
- Emergent behaviour.
- Environmental interaction.
- Creative expression.
- Technical reliability.
- Beautiful visual presentation.
- Local ownership.
- Privacy.
- Long-term maintainability.

The creature should feel like an inhabitant of its own world, not a chatbot placed inside a game.

Begin by inspecting the repository and development environment.

Create the project architecture, AGENTS.md, development checklist and implementation milestones.

Then immediately begin implementing Phase 1.

Do not stop after planning.

Continue implementing, compiling, testing and refining the application within the available execution environment. Maintain a functional foundation throughout development, and clearly identify any steps requiring further execution or owner intervention.