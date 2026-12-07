# ExampleDrones

**English** | [Русский](README.ru.md)

Open-source Unturned drone modding template featuring a payload-dropping quadcopter and a kamikaze strike drone built entirely with vanilla **Unturned ModHooks**, Unity physics, and an accompanying **RocketMod** server plugin.

[![Unity](https://img.shields.io/badge/Unity-2022.3.62f3-black.svg)](https://unity.com/)
[![Unturned](https://img.shields.io/badge/Unturned-MasterBundle%20v6-2563eb.svg)](https://docs.smartlydressedgames.com/)
[![RocketMod](https://img.shields.io/badge/RocketMod-.NET%204.8-512bd4.svg)](https://github.com/SmartlyDressedGames/Legally-Distinct-Missile)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

---

## About

Building functional remote-controlled drones in Unturned without client-side mods requires coordinating vehicle physics, detached operator seats, live RenderTexture HUDs, signal degradation zones, and custom turret triggers. **ExampleDrones** provides a clean reference Unity project, ready-to-test exported MasterBundle, and server-side RocketMod plugin so modders can study the setup or swap in their own 3D models.

> **Placeholder Models:** All `.fbx` meshes in this template intentionally have their UV layers stripped and use solid blue placeholder albedo textures so the repository serves strictly as a technical reference. Replace the meshes and textures with your own assets before shipping a production mod.

---

## Features

- **DropDrone (`55005`)** — Quadcopter carrier with a 60-rocket `ProjectilePool` drop mechanism (`DropPayloadExplosion`), attachable `DropPayloadBarricade` mounts, 10-step camera pitch gimbal, zoom slider, and thermal vision.
- **KamikazeDrone (`55000`)** — High-speed single-use strike drone with a dedicated high-damage warhead turret (`KamikazeController`) and multi-ring `ExplosionSpawner`.
- **Breakable Propellers** — Per-arm collision triggers (`Propeller0`–`Propeller3`) snap individual blades off with debris particles, break audio, motor damage sound, and asymmetric pitch torque.
- **14-Level Signal Interference** — Nested range triggers progressively apply static noise shaders (`level-0`–`level-13`), low-signal audio, and signal-loss cutoffs.
- **Zero Client Code** — 100% vanilla Unturned ModHooks and Unity components; no client-side Harmony patches or Workshop dependencies.
- **RocketMod Server Plugin (`ExampleDronesFix`)** — Included as both precompiled DLL and clean C# source to unlock long-range player visibility and stream nearby barricade regions to the drone camera in multiplayer.

---

## Quick Start

### 1. Install the Mod (Singleplayer / Server)

1. Copy the [`Mod/ExampleDrones`](Mod/ExampleDrones) folder into:
   - **Singleplayer:** `<Unturned>/Sandbox/ExampleDrones`
   - **Dedicated Server:** `<Unturned>/Servers/<ServerName>/Bundles/ExampleDrones` (or publish to Steam Workshop)
2. Launch Unturned (with cheats enabled in singleplayer) and spawn the assets via chat commands:

| Asset | Chat Command | Notes |
|---|---|---|
| Drop Drone (placeable item) | `/give 55005` | Place on the ground to spawn `DropDrone` (`55005`) |
| Drop Payload (door barricade) | `/give 55300` | Mountable payload (`DropPayloadBarricade`) |
| Kamikaze Drone (placeable item) | `/give 55000` | Place on the ground to spawn `KamikazeDrone` (`55000`) |
| Drone Controller (turret gun) | `/give 55100` | Auto-mounted on `DropDrone` (`Turret_0_Item_ID 55100`) |
| Kamikaze Controller (turret gun) | `/give 55101` | Auto-mounted on `KamikazeDrone` (`Turret_0_Item_ID 55101`) |
| Controller Battery (magazine) | `/give 55200` | Ammo for both drone controllers |

You can also spawn vehicles directly with `/vehicle 55005` or `/vehicle 55000`.

### 2. Install the RocketMod Plugin (Multiplayer Recommended)

In multiplayer, Unturned normally only replicates players and barricades around the operator's physical character seat. To let drone pilots see remote players and bases at long range:

1. Copy [`Plugin/ExampleDronesFix.dll`](Plugin/ExampleDronesFix.dll) into `<Server>/Rocket/Plugins/`.
2. Start the server once to generate `ExampleDronesFix.configuration.xml`:
   ```xml
   <Config>
     <AllPlayerRenderUnlimiter>false</AllPlayerRenderUnlimiter>
     <BarricadeRefreshIntervalSeconds>2</BarricadeRefreshIntervalSeconds>
     <BarricadeRegionRadius>3</BarricadeRegionRadius>
     <VehicleIds>
       <unsignedShort>55000</unsignedShort>
       <unsignedShort>55005</unsignedShort>
     </VehicleIds>
   </Config>
   ```
3. Add any custom drone vehicle IDs to `<VehicleIds>` if you change the default IDs.

---

## How It Works

All client-side behavior is wired through vanilla Unturned ModHooks (`VehicleEventHook`, `VehicleTurretEventHook`, `ActivationEventHook`, `CollisionEventHook`, `TimerEventHook`, `DestroyEventHook`, `BarricadeDestroyerComponent`, `EffectSpawner`, `ExplosionSpawner`, `Rocket`) and standard Unity components (`ConfigurableJoint`, `ConstantForce`, `Animator`, `RenderTexture`).

1. **Barricade-to-Vehicle Spawning:** `DropDroneBarricade` (`55005`) and `KamikazeDroneBarricade` (`55000`) use `Build Vehicle` + `Explosion <VehicleID>`, spawning the drone vehicle when placed.
2. **Detached Operator Seat & Flight:** Both drones run as `Engine Plane` (`LockMouse`, `Reclined`). `Seat_0` and `LaptopLods` stay anchored at the launch site (`SeatAnchor` / `PlayerRemoteSeat`) while the drone body flies independently. `EngineHoverMode` toggles `ConfigurableJoint` + `ConstantForce` to hover in place.
3. **Engine Audio & Propeller Torque:** `engine-torque.controller` uses bool parameters (`IsOff`, `IsIdling`, `IsRunning`) to drive rotor spin animations and modulate `DroneEngineAudio` volume/pitch simultaneously.
4. **Camera Gimbal, Zoom & Thermal Vision:** `camera-rotation.controller` exposes 10 pitch states (`CameraRotation0`–`CameraRotation9`) bound to the `Rotation` transform. Live cameras output to `standard-camera.renderTexture` and `thermal-camera.renderTexture` using `thermal-projector.shader` + `thermal-monitor.shader`.
5. **Signal Degradation:** 14 range triggers (`Level0`–`Level13`) swap in `MonitorNoise/level-0.mat` through `level-13.mat`, trigger `LowSignalAudioSource` / `NoSignalAudioSource`, and cut out video beyond max range.
6. **Payload & Strike Systems:**
   - **DropDrone** drops `Rocket` projectiles (`explosion: 55002` -> `DropPayloadExplosion`) when triggered via `DroneController` (`55100`).
   - **KamikazeDrone** detonates via `KamikazeController` (`55101`, `Invulnerable`, `Vehicle_Damage 1750`, `Player_Damage 500`) and three nested `ExplosionSpawner` blast rings.
7. **Server-Side Rendering (`ExampleDronesFix`):** On the Unity main thread (`Update()`), the plugin enables `Player.ServerAllowKnowledgeOfAllClientPositions` while piloting a listed drone ID and streams nearby `BarricadeManager.regions` around the drone's live world position.

---

## Asset IDs

| Asset Folder | Type | ID | Cross-References |
|---|---|---|---|
| `Vehicles/DropDrone` | Vehicle | `55005` | `Turret_0_Item_ID 55100` |
| `Items/Barricades/DropDroneBarricade` | Barricade (`Build Vehicle`) | `55005` | `Explosion 55005` |
| `Items/Barricades/DropPayloadBarricade` | Barricade (`Build Door`) | `55300` | — |
| `Vehicles/KamikazeDrone` | Vehicle | `55000` | `Turret_0_Item_ID 55101` |
| `Items/Barricades/KamikazeDroneBarricade` | Barricade (`Build Vehicle`) | `55000` | `Explosion 55000` |
| `Items/Guns/DroneController` | Gun (`Turret`) | `55100` | `Magazine 55200`, `Caliber 55100` |
| `Items/Guns/KamikazeController` | Gun (`Turret`) | `55101` | `Magazine 55200`, `Caliber 55100` |
| `Items/Magazines/ControllerBattery` | Magazine | `55200` | `Caliber_0 55100` |
| `Effects/KamikazeExplosion` | Effect | `55000` | — |
| `Effects/DropPayloadExplosion` | Effect | `55002` | `explosion: 55002` in `DropDrone/Vehicle.prefab` |

---

## Repository Structure

```text
ExampleDrones/
├── Assets/
│   ├── ExampleDrones/
│   │   ├── Bundles/                 # MasterBundle root (example-drones.masterbundle)
│   │   │   ├── Effects/
│   │   │   ├── Items/
│   │   │   └── Vehicles/
│   │   ├── Content/                 # Models, materials, textures, audio, animations, shaders, UI
│   │   │   ├── DropDrone/
│   │   │   ├── DropPayload/
│   │   │   ├── KamikazeDrone/
│   │   │   └── Shared/
│   │   └── Editor/
│   │       └── ExportExampleDrones.cs
│   └── ThirdParty/                  # Unturned SDK
├── Mod/
│   └── ExampleDrones/               # Exported MasterBundle + .dat configs (ready to copy to Unturned)
├── Plugin/
│   ├── ExampleDronesFix.dll         # Precompiled RocketMod plugin (.NET Framework 4.8)
│   └── Source/                      # C# source project (ExampleDronesFix.sln)
├── Packages/
├── ProjectSettings/
├── LICENSE
├── README.md
└── README.ru.md
```

### Naming Conventions

- **Folders:** `PascalCase` (`DropDrone`, `KamikazeDrone`, `MonitorNoise`, `Shared`).
- **Resource files & MasterBundle:** concise, tautology-free `kebab-case` (`DropDrone/Models/body.fbx`, `Materials/base-color.mat`, `Audio/Drone/engine-0.wav`, `example-drones.masterbundle`).
- **GameObjects:** `PascalCase` (`DroneHud`, `Propeller0Lods`, `AngleSlider`, `ThermalVisionEnable`).
- **Engine-Reserved Exceptions (do not rename):**
  - Unturned prefab names: `Vehicle.prefab`, `Barricade.prefab`, `Item.prefab`, `Animations.prefab`, `Magazine.prefab`, `Projectile.prefab`, `Effect.prefab`.
  - Unturned config files: `MasterBundle.dat`, `English.dat`, `<FolderName>.dat`.
  - Unturned & animation GameObject hooks: `Seat_0`, `Turret_0`, `Clip_0`–`Clip_8`, `Model_0`, `Model_1`, `Aim`, `Bumper`, `Sirens`, `Taillights`, `Nav`, `Center`, `Tire`, `Steer`, `Hinge`, `Door`, `Fire`, `Smoke_0`, `Smoke_1`, `Rotation`, `DroneEngineAudio`, `Skeleton`.

---

## Building & Customizing

### Requirements

- **Unity `2022.3.62f3`** with Linux & macOS Build Support modules (for multi-platform MasterBundles).
- **Visual Studio 2022+ / MSBuild (.NET Framework 4.8)** to recompile the RocketMod plugin.

### Exporting the MasterBundle from Unity

1. Open the repository root in **Unity 2022.3.62f3**.
2. Replace meshes/textures under `Assets/ExampleDrones/Content/` and assign fresh GUIDs/IDs in `Mod/ExampleDrones/` `.dat` files.
   - If you change `DropPayloadExplosion`'s ID (`55002`), update `explosion` on the `Rocket` components inside `Assets/ExampleDrones/Bundles/Vehicles/DropDrone/Vehicle.prefab`.
3. Click **`Window -> Unturned -> Export ExampleDrones`** to export `example-drones.masterbundle` (Windows, Linux, macOS + `.hash` + `.manifest`) directly into `Mod/ExampleDrones/`.
   - Alternatively, run headless CLI export:
     ```bash
     Unity -batchmode -nographics -quit -projectPath . -executeMethod ExportExampleDrones.Build -exportPath "./Mod/ExampleDrones"
     ```

### Building the RocketMod Plugin from Source

```bash
msbuild Plugin/Source/ExampleDronesFix.csproj /p:Configuration=Release /t:Rebuild
```

The compiled DLL is written to `Plugin/Source/bin/Release/ExampleDronesFix.dll`.

---

## License

This project is licensed under the MIT License. See [`LICENSE`](LICENSE) for details.
