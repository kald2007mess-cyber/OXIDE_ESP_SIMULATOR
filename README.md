# OXIDE_ESP_SIMULATOR

A standalone Unity sandbox for learning 3D scene setup and visual overlays with **synthetic local targets only**.

## Features planned
- Sample capsule targets created inside the simulator.
- Labels and distances from the simulator camera.
- Screen-space guide lines and simple target frames.
- Visibility checks against obstacles placed inside this scene.

This project does not connect to Remake Survival or another game, read another process, inspect player network traffic, inject code, or bypass anti-cheat systems.

## Unity setup
1. Open the project in Unity (Universal 3D / URP is suitable).
2. Create an empty GameObject named `OXIDE_SIMULATOR`.
3. Create `Assets/Scripts` and add `OxideSimulator.cs`.
4. Attach the script to `OXIDE_SIMULATOR`, then press Play.
