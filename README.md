# Story Cycling

Zwift-style indoor cycling app for iPad, built in Unity. Rides are generated from
real GPX routes (OSM, elevation and land-cover data) and driven by a smart trainer
over Bluetooth FTMS. Active test route: **Nordhoek / Chapman's Peak, Cape Town (~65 km)**.

## Current state (branch `unity-world`)

- **Route world from GPX:** terrain from DEM, OSM road network with junctions,
  buildings, ecotope-based vegetation, traffic lights, background traffic and
  lighting presets. Configured per route in `Assets/StoryCycling/WorldGenData/Nordhoek.route.asset`
  (not committed; created with defaults on the first build).
- **On-device world build (optional):** with **Build World On Device** enabled in the
  route config, the iPad builds the world at app start (with a loading screen)
  instead of shipping it pre-built from the editor. No caching yet: it rebuilds on every start.
- **Trainer control (FTMS):** three modes — *Simulation* (route grade to trainer),
  *Virtual Gears* (grade plus virtual gear offset) and *ERG* (fixed watts, 50–1000 W).
  Zwift Click supported for shifting / ERG adjustment. In-game speed comes from ride physics.
- **Bike-computer HUD:** power, speed, heart rate, elevation profile; device menu
  for trainer and HR strap; ride music.

**Not yet hardware-verified:** iPad BLE with KICKR, trainer resistance in all three
modes, Zwift Click, on-device world build (time / memory), device FPS.

## Requirements

Unity **6000.6.2f1** with **iOS Build Support**, Xcode, an Apple developer team and
the iPad connected to the Mac (Developer Mode enabled on the iPad).

## Run in the editor

The Nordhoek scene is generated and **not committed** (`.gitignore`). After cloning or pulling:

1. Open the repository root in Unity.
2. Run **Story Cycling → WorldGen → Build Nordhoek GPX Ride**. On a fresh clone this first creates
   `WorldGenData/Nordhoek.route.asset` with defaults, then builds `Assets/StoryCycling/Scenes/NordhoekGpxTest.unity`
   and sets it as the only build scene. For other routes or changed settings, select the route asset and use
   **Build Selected Route World**.
3. Press Play.

Source data is committed (`StreamingAssets/Routes/Nordhoek.gpx`, `StreamingAssets/Osm/Nordhoek.osm.xml`,
`WorldGenData/Nordhoek.dem.bytes`). To refresh it: **Story Cycling → WorldGen → Fetch OSM / DEM / Land Cover for Selected Route**.

## Deploy to iPad

Unity only exports an Xcode project; Xcode signs and installs the app.

1. Build the route scene (see above).
2. **Story Cycling → iPad → Prepare Trainer Ride** (iPad-only, landscape, Metal, IL2CPP, ARM64).
   It sets the build scenes to the routes in the in-game menu (`CapeCrownRoutes.All`, currently Nordhoek)
   and fails if a route scene has not been built yet.
3. **Story Cycling → iPad → Export Xcode Project** → `Builds/iPad/CapeCrown-<timestamp>/`.
   Check `Logs/ipad-export.txt` for `Gate: PASS`.
4. Open `Unity-iPhone.xcodeproj` in Xcode, choose your team under *Signing & Capabilities*,
   select the iPad and press **Run**.

Bundle ID: `com.vikdiel.capecrown.unitybeta`. Exports never overwrite earlier ones;
`Builds/` is ignored by Git. With on-device world build, the build summary
("Weltbau auf dem Gerät") appears in the Xcode console.

## Backlog

Open requirements live as a checklist in [docs/backlog.md](docs/backlog.md). Agents tick items
off there (with commit hash) when done and append new requirements at the end.

## Checks

- `bash scripts/ci/unity-world-preflight.sh` — paths, assets and source metadata
- `bash scripts/ci/test-trainer.sh` — offline trainer target / ERG / simulation checks (needs `mcs` + `mono`, uses Unity's Mono if installed)
- **Story Cycling → QA → Review Trainer Experience** / **Review All Routes** — editor-only Play Mode reviews

These are not a device test. iPad installation, FPS/thermal profiling and KICKR
testing remain separate acceptance gates. `Library`, logs, Xcode exports and caches stay out of Git.

## Other content

- **Older Cape Town scenes** (`Assets/StoryCycling/Scenes/`: Camps Bay, Cape Crown Loop,
  Bo-Kaap etc.) are handcrafted prototypes; see `docs/` (some docs describe earlier states).
- **`StoryCycling.xcodeproj`** at the repo root is the separate native Swift BLE prototype,
  **not** the Unity app.

Data attribution and asset licences: see [CREDITS.md](CREDITS.md).
