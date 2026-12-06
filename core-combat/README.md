# VR Stands Game - Core Combat (Quest 3S)

Starter combat scripts for a JoJo-style VR fighting game, built in Unity for Meta Quest 3S.

## What's included

| Script | What it does |
|---|---|
| `PunchDetector.cs` | On each hand. Measures real hand speed, detects light and heavy punches, vibrates the controller |
| `Hittable.cs` | On enemies. Health, knockback, and freezing during time stop (hits pile up and land when time resumes) |
| `StarPlatinum.cs` | The Stand. Follows you, ORA barrage after fast punches, finishing punch, time stop when you hold both grips |
| `TimeStopManager.cs` | Freezes every enemy while you move freely. Has events for your blue filter and sounds |
| `TrainingDummy.cs` | Flashes red when hit, resets itself after being defeated |
| `IHittable.cs` | Interface so anything (enemies, crates, bosses) can be punched |

## Setup (about 20 minutes)

1. Install **Unity Hub**, then Unity **6 (6000.x)** or 2022.3 LTS. In the installer, add **Android Build Support** (with OpenJDK and Android SDK).
2. Create a new project from the **3D (URP)** template.
3. Open **Window > Package Manager** and install **XR Interaction Toolkit** and **XR Plugin Management**. When asked, import the **Starter Assets** sample.
4. Open **Edit > Project Settings > XR Plug-in Management**, go to the Android tab, and tick **OpenXR**. Under OpenXR, add the **Meta Quest Touch Pro Controller Profile** and **Touch Controller Profile**, and enable **Meta Quest Support**.
5. Copy the `Assets/Scripts` folder from this repo into your project's `Assets` folder.
6. Add the **XR Origin (XR Rig)** prefab from the Starter Assets to your scene.

## Hooking up the combat

1. Put a **PunchDetector** on the Left Controller and Right Controller objects inside the XR Origin. Set `hand` to LeftHand on the left one and RightHand on the right one.
2. Create an empty object called `TimeStopManager` and add the **TimeStopManager** script.
3. Create an empty object called `StarPlatinum` and add **StarPlatinum**. Drag in:
   - Main Camera (from the XR Origin) as `head`
   - both PunchDetectors
   - any model (even a capsule to start) as `standModel`
4. Make a **Cube**, add a **Rigidbody** (turn off "Use Gravity" if you want it to float), add **Hittable** and **TrainingDummy**.
5. Build it: **File > Build Settings > Android > Switch Platform**, plug in your Quest 3S with a cable, turn on **Developer Mode** in the Meta Horizon phone app, and click **Build and Run**.

## Controls

- **Punch:** swing your fist quickly into an enemy. Faster swing means heavier punch.
- **ORA barrage:** land 3 punches in about a second while looking at an enemy. Keep swinging to keep it going. Stop and Star Platinum throws a finisher.
- **Time stop:** hold both grip buttons for under a second. Enemies freeze for 5 seconds, then every hit you landed hits at once.

## Tuning tips

If punches feel too hard or too easy to trigger, change `punchSpeed` and `heavySpeed` on PunchDetector. If the barrage triggers too easily, raise `punchesToTrigger` on StarPlatinum.

## Roadmap

1. Core combat (this repo)
2. The World with its own time stop and knife throw
3. Blocking and dodging
4. More Stands, one at a time
5. Enemy AI, then boss fights
6. Maps, progression, then multiplayer

## Note on IP

JoJo's Bizarre Adventure characters and Stands belong to Hirohiko Araki and Shueisha. This is fine for learning and private projects, but publishing or selling a game using them could get it taken down. For a public release, make original Stands with the same style of abilities.
