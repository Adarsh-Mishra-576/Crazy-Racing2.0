# Crazy Racing 2.0 (Unity 6 URP + WebGL Portal)

Complete starter package for building and publishing **Crazy Racing 2.0** on CrazyGames.

## Folder Structure
- `Unity_Scripts/`
  - `H4XCarController.cs` — WheelCollider physics, nitro boost, downforce, brake lights & skid marks.
  - `H4XNumberPlate.cs` — Dynamic `H4X` license plate text via TextMeshPro.
  - `CinematicFollowCamera.cs` — Multi-view smooth chase/hood camera with speed-based FOV.
  - `TrafficAI.cs` — Endless highway traffic lane recycling.
  - `CrazyRacingGameManager.cs` — Live HUD (Speed, Nitro, Score) and restart control.
- `WebGL_Portal/`
  - `index.html`, `style.css`, `script.js`, `config.json` — Clean responsive WebGL wrapper ready for Unity `Build/` output.

## Recommended Unity 6 URP Graphics Setup
1. Create a **3D (URP)** project in Unity 6.
2. Car Paint material: **Metallic `0.90`**, **Smoothness `0.90`**.
3. Add a **Reflection Probe** (Realtime/Baked) for glossy road & sky reflections.
4. Add a **Global Volume** with **Bloom** (Threshold `0.9`, Intensity `0.45`) and **Tonemapping: ACES**.
5. For CrazyGames WebGL: Build Settings -> **Web** -> Publishing Settings -> **Brotli** + **Decompression Fallback**.
