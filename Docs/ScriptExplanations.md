# Drift King — Script Explanations

A guided tour of every system, grouped by folder. Use this as the architecture
reference when extending the game.

---

## Core

- **MonoSingleton<T>** — Thread-safe base for persistent managers. Only used for
  true cross-scene services; gameplay objects avoid it.
- **GameBootstrap** — The single composition root. Lives in the `Boot` scene,
  initializes managers in a deterministic order, injects the `GameDatabase`, then
  loads the main menu. Eliminates hidden init-order coupling between singletons.
- **RunController** — Owns one gameplay session: spawns the selected & upgraded
  car, runs the timer, handles pause/crash/continue, converts final drift score
  to coins, updates lifetime stats, and publishes `RunCompleted`.
- **CameraFollow** — Damped chase camera that leans with the slide and zooms with
  speed.

## Vehicle

- **CarController** — Realistic `WheelCollider` car. Rear-wheel drive, speed-
  sensitive steering, brake bias, downforce, and drift friction that lowers rear
  sideways grip on handbrake/hard steering. Exposes `DriftAngle`, `IsDrifting`,
  `SpeedKmh`. Consumes `CarRuntimeStats` so upgrades change real handling.
- **CarInputHandler** — Normalizes touch (HUD buttons) and keyboard input into
  `Steer/Throttle/Handbrake`, keeping raw Input APIs out of the controller.
- **SkidMarkController** — Builds a single dynamic mesh ribbon per rear wheel
  while drifting (low draw-call alternative to decals).
- **TireSmokeController** — Scales smoke particle emission by drift intensity.
- **CarAudioController** — Engine pitch tracks speed; tire screech fades in with
  slip.
- **CarCollisionReporter** — Reports hard impacts (above a velocity threshold) to
  the `RunController` for the crash flow.

## Scoring

- **ComboSystem** — Discrete x1/x2/x3/x5/x10 ladder driven by continuous drift
  time; resets on break. Publishes `ComboChanged`.
- **DriftScoreManager** — Per-frame pending score from `angle × speed × combo`.
  Banks pending points after a short grace delay (lets players link drifts);
  forfeits them on crash. Tracks run drift distance and distance driven.
- **NearMissDetector** — Overlap check awards a multiplier-scaled bonus when
  passing close to obstacles at speed, with per-object cooldown.

## Economy / Garage / Shop

- **CurrencyManager** — The only place coins change. Validates funds, records
  lifetime earnings, publishes `CoinsChanged`.
- **GarageManager** — Ownership/selection + resolves base `CarData` × purchased
  upgrade levels into physics-ready `CarRuntimeStats`.
- **UpgradeManager** — Buys the next of 10 levels per upgrade type using the
  `UpgradeData` cost curve.
- **ShopManager** — Coin-based car purchases behind one `TryBuyCar` entry point
  (IAP could be added later). Provides rarity colors.

## Progression

- **MissionManager** — Tracks objective metrics from `RunCompleted`/`ComboChanged`,
  marks completion, pays rewards on claim. Supports per-run vs cumulative metrics.
- **AchievementManager** — Evaluates 34 achievements against lifetime stats after
  every run; unlocks, pays rewards, forwards to the leaderboard layer.
- **DailyRewardManager** — Offline 7-day cycle keyed on local date; missing a day
  resets the streak.

## Services

- **AudioManager** — Music crossfade + pooled one-shot SFX, routed through an
  AudioMixer so settings can set Music/SFX in decibels.
- **SettingsManager** — Applies & persists volume, quality, FPS cap, vibration,
  motion blur; drives Unity Quality/Audio/Application APIs.
- **Ads** — `IAdProvider` abstracts the network. `AdMobProvider` (behind
  `DRIFTKING_ADMOB`) implements banner/interstitial/rewarded; `NullAdProvider`
  is the Editor/CI fallback. `AdManager` enforces "interstitial every 3 runs",
  cooldowns and exposes `ShowDoubleCoins/ContinueAfterCrash/BonusReward`.
- **Leaderboard** — `ILeaderboardService` contract with a `Local` PlayerPrefs
  implementation now and a drop-in Google Play Games service later;
  `LeaderboardManager` is the façade game code calls.

## Save

- **SaveData** — Serializable container of *player* state only (coins, cars,
  upgrades, missions, achievements, settings, stats). Versioned for migrations.
- **SaveManager** — Atomic JSON persistence (temp-write + backup) in
  `Application.persistentDataPath`; saves on pause/quit.

## Data (ScriptableObjects)

`CarData`, `UpgradeData`, `MapData`, `MissionData`, `AchievementData`,
`DailyRewardData` define design content; **`GameDatabase`** is the single
registry with id→asset lookups. `ContentGenerator` (Editor) authors a full,
balanced default set in one click.

## UI

`UIScreen`/`UIManager` route the menu screens. `GameplayHUD`, `PauseMenuUI`,
`CrashContinueUI`, `RunResultUI`, `FloatingScoreSpawner`/`ScorePopup` cover the
in-run experience. Garage/Shop/Mission/Achievement/Daily screens reuse small
list-item components and never reach into managers' internals — they call public
methods and react to `EventBus` events.

## Utilities

- **EventBus** — Allocation-free, type-safe pub/sub used to decouple gameplay
  from UI (e.g. scoring publishes `DriftScoreChanged`; the HUD subscribes).
- **ObjectPool** — Reuses popups/effects to avoid GC hitches on low-end devices.

---

### Data flow at a glance

```
Input → CarController → (DriftAngle/IsDrifting)
      → DriftScoreManager → EventBus(DriftScoreChanged/DriftEnded)
                          → RunController.FinishRun()
                              → CurrencyManager.Add(coins)
                              → EventBus(RunCompleted)
                                  → MissionManager / AchievementManager
                              → LeaderboardManager.SubmitHighScore
                              → AdManager.NotifyRunCompleted (interstitial cadence)
UI subscribes to EventBus for HUD, popups and currency — no direct coupling.
```
