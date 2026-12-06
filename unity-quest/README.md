# Vesper - VR Stand Brawler (Quest 3S)

An original VR game: summon your Stand "Vesper", unleash rapid-fire punch barrages, freeze enemies with Time Warp, and beat a boss that can only be hurt from behind. Everything (arena, Stand, enemies, boss) is generated from Unity primitives, so there are no models to import.

## Controls

| Action | How |
|---|---|
| Summon / dismiss Vesper | Hold **both grips** and raise **both fists above your head** |
| Punch | Swing a controller (Vesper's fists reach 45 cm past your hands) |
| Heavy punch | Throw the first punch of a sequence fast (3.5 m/s+): double damage and real knockback |
| Barrage | Swing fast and keep swinging, hits land every 0.06 s and nudge the enemy back |
| Finisher | End a long barrage (8+ hits) and Vesper throws one big finishing punch |
| Time Warp | **X** button (left controller): enemies slow to 5% for 4 s, 12 s cooldown |
| Time Stop | **B** button (right controller): enemies freeze completely for 3 s, 20 s cooldown. Every hit you land is stored and all of it lands the moment time resumes. Costs 50 energy |

Vesper drains energy while active and when you land hits. Energy regenerates while Vesper is dismissed.

## Game flow

1. Wave 1: 3 Hollow Thugs
2. Wave 2: 6 Hollow Thugs
3. Boss: The Mirror Warden. Its mirror shield blocks the front, so get behind it (Time Warp helps).

## Unity setup (about 10 minutes)

1. Install **Unity 6** (or 2022.3 LTS or newer; the scripts use `FindFirstObjectByType`, which needs 2022.2+) with **Android Build Support** (including OpenJDK and Android SDK & NDK Tools).
2. Create a new project from the **VR** template (Unity 6) or the **3D (URP)** template.
3. Open **Window > Package Manager** and install:
   - **XR Interaction Toolkit**, and import its **Starter Assets** sample (gives you the controller input actions)
   - **XR Plugin Management**
4. **Edit > Project Settings > XR Plug-in Management**: on the **Android** tab tick **OpenXR**. Under OpenXR add the **Oculus Touch Controller Profile** and enable **Meta Quest Support**.
5. Open a new scene, delete the default Main Camera, and add **GameObject > XR > XR Origin (VR)** (called "XR Origin (Action-based)" in older versions). Make sure its camera is tagged **MainCamera**.
6. Copy all `.cs` files from this folder into `Assets/Scripts/`. That is all the wiring needed: `GameBootstrap` starts itself when the scene loads, builds the arena, finds your controllers by name and creates the Stand and HUD.
7. **File > Build Profiles (Build Settings)**: switch platform to **Android**, add your scene, set **Texture Compression** to ASTC, and in Player Settings set **Minimum API Level** to Android 10 (API 29) or higher, **Scripting Backend** to IL2CPP, and **Target Architectures** to ARM64.
8. On the Quest 3S, enable **Developer Mode** in the Meta Horizon phone app, connect via USB, and use **Build And Run**.

## Troubleshooting

- **Stand fists do nothing or sit at the origin:** the console will say "Could not find controller transforms". Select the `GameBootstrap` object while playing, and assign `Left Hand` / `Right Hand` on the `StandController` to your rig's controller objects.
- **Pink materials:** you are on the Built-in pipeline with URP shaders (or the reverse). Use the URP template, or convert via *Window > Rendering > Render Pipeline Converter*.
- **Hits feel too easy or too hard:** tune `punchSpeedThreshold`, `hitInterval`, and `baseDamage` on `StandController`, and `health` values in `Enemy.cs`.
- **Heavy punches or knockback feel off:** tune `heavyPunchSpeed`, `heavyKnockback`, `tickKnockback`, `finisherMinHits` and `finisherKnockback` on `StandController`. Set an enemy's `knockbackScale` to 0 to make it immovable.
- **Time Stop button does nothing:** it needs 50 energy and the Stand does not have to be summoned, but energy drains while Vesper is out. Dismiss Vesper to recharge.

## Roadmap (suggested next steps)

- Replace primitives with stylized models (Blender, or free packs from the Unity Asset Store) and swap in cel-shaded materials
- Add sound: impact hits, a summon sting, and a rhythmic barrage loop
- More Stands/abilities with different mechanics (e.g. a ranged Stand, a defensive Stand)
- More enemy types, each with a puzzle-style ability like the Mirror Warden's shield
- Save progress, a menu, and difficulty options
- Hand-tracking summon poses (Quest 3S supports it) for a more dramatic gesture
