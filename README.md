# 🏁 Drift King

A realistic 3D mobile drift-racing game for Android, built with **Unity 6 (URP)**.
Earn coins by drifting, chaining combos, hitting near misses and completing
missions; spend them in the garage to unlock and upgrade 20+ cars across five
tracks.

> This repository contains the **complete code architecture, all C# gameplay
> systems, ScriptableObject data layer, an editor content generator, and full
> publishing documentation**. Art, audio clips and prefab/scene wiring are
> created inside the Unity Editor following `Docs/SetupInstructions.md`.

---

## ✨ Features

| Area | Highlights |
|------|-----------|
| **Driving** | WheelCollider-based realistic controller, upgrade-driven handling, drift physics, skid marks, tire smoke, chase camera |
| **Scoring** | Angle × duration × speed scoring, x1/x2/x3/x5/x10 combo ladder, near-miss bonus, floating score popups |
| **Economy** | Coins from drifts, missions, daily rewards and rewarded ads; atomic JSON save |
| **Garage** | 20 cars (Common→Legendary), 5 upgrades × 10 levels with cost scaling |
| **Progression** | 8 missions, 34 achievements, 7-day daily reward cycle |
| **Live services** | AdMob (banner/interstitial/rewarded) behind an interface, Google-Play-Games-ready leaderboard interface |
| **Polish** | URP post-processing, motion-blur toggle, full settings, 5 audio systems |

## 🗂️ Project Structure

```
Drift-King/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/         GameBootstrap, RunController, CameraFollow, MonoSingleton
│   │   ├── Vehicle/      CarController, input, skid marks, tire smoke, audio, crash
│   │   ├── Scoring/      DriftScoreManager, ComboSystem, NearMissDetector
│   │   ├── Economy/      CurrencyManager
│   │   ├── Garage/       GarageManager, UpgradeManager
│   │   ├── Shop/         ShopManager
│   │   ├── Missions/     MissionManager
│   │   ├── Achievements/ AchievementManager
│   │   ├── DailyRewards/ DailyRewardManager
│   │   ├── Ads/          IAdProvider, AdMobProvider, NullAdProvider, AdManager
│   │   ├── Leaderboard/  ILeaderboardService, Local + Manager
│   │   ├── Audio/        AudioManager
│   │   ├── Settings/     SettingsManager
│   │   ├── Save/         SaveManager, SaveData (local JSON)
│   │   ├── Graphics/     PostProcessController
│   │   ├── Data/         ScriptableObjects (Car/Upgrade/Map/Mission/Achievement/Daily) + GameDatabase
│   │   ├── UI/           Menu, Garage, Shop, HUD, Missions, Achievements, Daily, Settings, Pause, Result
│   │   ├── Utilities/    EventBus, ObjectPool
│   │   └── Editor/       ContentGenerator (one-click 20 cars / 34 achievements / etc.)
│   └── GameContent/      Generated ScriptableObject assets (after running the generator)
├── Docs/                 Setup, script explanations, privacy policy, AdMob & Play guides
└── ProjectConfig/        Android manifest template & permissions list
```

## 🚀 Quick Start

1. Open the folder in **Unity 6 (6000.x)** with the **Android** build module.
2. Install **URP**, **TextMeshPro**, and (for ads) the **Google Mobile Ads** plugin.
3. Run menu **`Drift King ▸ Generate Default Content`** to create all cars,
   upgrades, maps, missions, achievements and the `GameDatabase` asset.
4. Follow **`Docs/SetupInstructions.md`** to build the Boot/Menu/Track scenes and
   wire the managers and prefabs.
5. Press Play (Editor uses the no-op ad provider so everything is testable
   offline).

Full architecture notes are in **`Docs/ScriptExplanations.md`**.
Publishing steps are in **`Docs/GooglePlayChecklist.md`**.

## 🧱 Architecture Principles

- **SOLID / clean code** — single-responsibility managers, small classes.
- **Dependency inversion** — ads & leaderboards sit behind interfaces; gameplay
  talks to a decoupled `EventBus`, not to the UI.
- **ScriptableObjects for data** — designers balance cars/economy without code.
- **Singletons only where justified** — persistent services (save, audio, ads);
  gameplay objects use composition and events.
- **Mobile-first** — object pooling, single-mesh skid marks, allocation-free
  event structs to hold 60 FPS on low-end devices.

## 📄 License & Assets

Code in this repo is yours to ship. You must provide your own 3D car models,
track art and audio, and your own AdMob/Play Games credentials before release.
