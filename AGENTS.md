# Everling development
Read Documentation/Brief.md and DEVELOPMENT.md before changing behaviour. This root is the Unity project. Keep the template and authored scenes intact. Generate only into dedicated Everling paths.
Python owns time, actions and saves. Unity consumes versioned messages. Keep all listeners loopback-only. Validate model and visitor input through the registry. Never replace saves on failure. Keep data, caches, weights and secrets out of source control.
Run python -m unittest discover -s Backend/tests from root. Use temporary databases for tests. Update schemas and tests with protocol changes. Run Scripts/Unity.ps1 with the editor closed after C# changes. Record measured outcomes and limitations in DEVELOPMENT.md.
