# OXIDE_ESP_SIMULATOR

A standalone Unity sandbox for learning 3D scene setup and visual overlays with **synthetic local targets only**.

## Included
- Locally generated capsule targets.
- On-screen labels, distances, guide lines, and target frames.
- Visibility checks against a simulated obstacle in this scene.
- One-click Unity scene builder.

## Build the demo scene
1. Open this repository as a Unity project (Universal 3D / URP is suitable).
2. Wait for Unity to finish importing and compiling scripts.
3. In the Unity top menu, choose **OXIDE Simulator → Build Demo Scene**.
4. Open or keep the generated scene at `Assets/Scenes/OXIDE_Simulator.unity`.
5. Press **Play**.

The builder creates the ground, camera, directional light, start marker, and simulator object automatically. The runtime script generates the synthetic targets and test obstacle.

## Project structure
- `Assets/Scripts/OxideSimulator.cs` — local simulation and visual overlay.
- `Assets/Editor/OxideSceneBuilder.cs` — one-click scene creation tool.
- `Assets/Scenes/OXIDE_Simulator.unity` — generated scene (created by the menu command).

This project does not connect to Remake Survival or another game, read another process, inspect player network traffic, inject code, or bypass anti-cheat systems. All targets and visibility tests are generated locally for this isolated learning sandbox.
