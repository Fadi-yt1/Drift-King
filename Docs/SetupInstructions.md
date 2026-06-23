# Drift King — Setup Instructions

This guide takes the included scripts and turns them into a runnable game inside
the Unity Editor. Estimated time: 1–2 hours for a first pass.

---

## 1. Create the project

1. Install **Unity 6 (6000.x LTS)** via Unity Hub with the **Android Build
   Support** module (includes OpenJDK, SDK & NDK).
2. Create a new project using the **3D (URP)** template, or create an empty 3D
   project and install URP via Package Manager.
3. Copy the `Assets/` folder from this repo into your project (merge with the
   generated `Assets/`).

## 2. Install packages (Window ▸ Package Manager)

| Package | Why |
|---------|-----|
| Universal RP | Rendering pipeline |
| TextMeshPro | All UI text (Import TMP Essentials when prompted) |
| Input System *(optional)* | If you prefer it over the legacy Input used here |
| Google Mobile Ads *(import .unitypackage)* | AdMob — see `AdMobSetupGuide.md` |
| Google Play Games *(optional)* | Leaderboards/achievements later |

### Scripting define symbols
Player Settings ▸ Other Settings ▸ Scripting Define Symbols, add as needed:
- `DRIFTKING_URP` — enables `PostProcessController` motion-blur control.
- `DRIFTKING_ADMOB` — enables the real AdMob code path in `AdMobProvider`.
- `DRIFTKING_PLAYGAMES` — reserved for a Play Games leaderboard service.

## 3. Generate content

Run the menu **`Drift King ▸ Generate Default Content`**.
This creates `Assets/GameContent/` with:
- 20 `CarData` assets, 5 `UpgradeData`, 5 `MapData`
- 8 `MissionData`, 34 `AchievementData`, the `DailyRewards` table
- a `GameDatabase` asset that references them all.

Open the generated `CarData` assets and assign each car a **prefab** and
**thumbnail** sprite (see step 5).

## 4. Audio mixer

1. Create an **AudioMixer** (`Assets ▸ Create ▸ Audio Mixer`).
2. Add two exposed float parameters named **`MusicVolume`** and **`SfxVolume`**
   (right-click the volume of each group ▸ *Expose to script*).
3. Create **Music** and **SFX** groups routed to Master.
4. Assign the mixer + parameter names on the `AudioManager` prefab.

## 5. Build a car prefab

Each car prefab needs:
- Root with `Rigidbody` + `CarController` + `CarInputHandler` +
  `CarCollisionReporter` + `NearMissDetector`.
- 4 **WheelColliders** (FL, FR, RL, RR) and 4 wheel mesh transforms; assign them
  on `CarController`.
- A child with `CarAudioController` and 3 `AudioSource`s (engine/screech/drift)
  routed to the SFX mixer group.
- Rear-wheel children with `SkidMarkController` (MeshRenderer using an
  unlit transparent skid material) and `TireSmokeController` + smoke
  ParticleSystems.
- Set the chassis collider on a `Car` layer; set walls/obstacles on an
  `Obstacle` layer and configure the layer masks on `NearMissDetector` /
  `CarCollisionReporter`.

## 6. Scenes

Create three scene types and add them to **Build Settings** in this order:

### a) `Boot` (index 0)
- Empty scene with one GameObject holding **`GameBootstrap`**.
- Assign the `GameDatabase` and the `AudioManager` prefab.
- Add the persistent manager prefabs (or let them auto-create): `SaveManager`,
  `SettingsManager`, `GarageManager`, `UpgradeManager`, `ShopManager`,
  `MissionManager`, `AchievementManager`, `DailyRewardManager`, `AdManager`,
  `LeaderboardManager`, `CurrencyManager`. Each `GameDatabase`-dependent manager
  has an `Initialize(database)` call already made by the bootstrap.

### b) `MainMenu`
- A `Canvas` (Screen Space – Overlay, **Canvas Scaler = Scale With Screen Size**,
  reference 1920×1080, match 0.5) with `UIManager`.
- Build the panels: Main Menu, Garage, Shop, Settings, Missions, Achievements,
  Daily Rewards — each a `UIScreen` subclass + a `CanvasGroup`.
- Wire buttons to `UIManager.ShowX()` methods and assign list-item prefabs
  (`CarListItem`, `MissionListItem`, `AchievementListItem`, `DailyRewardDayItem`).

### c) Track scenes (`CityDrift`, `MountainPass`, `DesertHighway`,
`IndustrialZone`, `NightCity`)
- The drivable environment (your art) with colliders on the road & obstacles.
- A `RunController` object with a spawn point, the `DriftScoreManager`, and the
  gameplay `Camera` (+ `CameraFollow`).
- A HUD `Canvas` with `GameplayHUD`, `PauseMenuUI`, `CrashContinueUI`,
  `RunResultUI`, and a `FloatingScoreSpawner` (+ `ObjectPool` of `ScorePopup`).
- Touch control buttons wired to `CarInputHandler` (use EventTrigger
  PointerDown/PointerUp → `SteerLeftDown/Up`, `PressAccelerate/ReleasePedals`,
  `HandbrakeDown/Up`).
- A global **Volume** with a URP profile (bloom, color adjustments, motion blur)
  and a `PostProcessController`.

> The map scene names must match the `_sceneName` field on each `MapData`.

## 7. Quality & player settings

- **Quality**: create 3 levels (Low/Medium/High). The `SettingsManager` maps the
  dropdown index 0/1/2 to these. Lower shadow resolution & disable HDR on Low.
- **Player ▸ Resolution**: Default Orientation = **Auto Rotation**, enable
  Landscape Left/Right (and portrait if desired).
- **Player ▸ Other**: Color Space = Linear, Graphics API = OpenGLES3 + Vulkan,
  Scripting Backend = **IL2CPP**, Target Architectures = **ARM64** (required by
  Play), Minimum API = 24+.

## 8. Test

Press Play from the `Boot` scene. In the Editor the `NullAdProvider` grants
rewarded ads instantly so you can verify double-coins / continue flows offline.

See `Docs/GooglePlayChecklist.md` to build the signed `.aab` for release.
