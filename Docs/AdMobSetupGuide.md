# AdMob Setup Guide — Drift King

How to wire Google AdMob into the project. The code already abstracts ads behind
`IAdProvider`, so this is mostly configuration.

---

## 1. Create AdMob account & app

1. Sign in at https://admob.google.com and create an **App** for Android.
2. Note your **App ID** (`ca-app-pub-XXXX~YYYY`).
3. Create three **ad units** and note each id:
   - **Banner** (main menu)
   - **Interstitial** (between runs)
   - **Rewarded** (double coins / continue / bonus)

## 2. Import the SDK

1. Download the **Google Mobile Ads Unity plugin** (`.unitypackage`) from the
   googleads GitHub releases.
2. `Assets ▸ Import Package ▸ Custom Package…` and import it.
3. Run **Assets ▸ Google Mobile Ads ▸ Settings** and paste your **Android App
   ID**. (This writes it into the Android manifest — required, or the app
   crashes on launch.)

## 3. Enable the real provider

1. Player Settings ▸ Scripting Define Symbols: add **`DRIFTKING_ADMOB`**.
   This compiles the real code path inside `AdMobProvider`.
2. On the **`AdManager`** component in the Boot scene, fill in your real ad unit
   ids (`_bannerId`, `_interstitialId`, `_rewardedId`). Leave blank to keep using
   Google's official **test** ids during development.
3. Keep `_useAdMobOnDevice = true`. In the Editor the game automatically falls
   back to `NullAdProvider`, which grants rewarded ads instantly for testing.

## 4. How the game uses ads

| Placement | Trigger | Code |
|-----------|---------|------|
| **Banner** | While the main menu is visible only | `MainMenuUI` → `AdManager.ShowMenuBanner/HideMenuBanner` |
| **Interstitial** | After every 3 completed runs, with a 60s cooldown | `RunController.FinishRun` → `AdManager.NotifyRunCompleted` |
| **Rewarded – Double Coins** | End-of-run result screen | `RunResultUI` → `AdManager.ShowDoubleCoins` |
| **Rewarded – Continue** | After a crash (once per run) | `CrashContinueUI` → `AdManager.ShowContinueAfterCrash` |
| **Rewarded – Bonus** | Optional (e.g. menu "free coins") | `AdManager.ShowBonusReward` |

Cooldowns and the "every 3 runs" cadence are enforced in `AdManager`.

## 5. Consent (GDPR/UMP)

For EEA/UK users you must collect consent before personalized ads. Add Google's
**User Messaging Platform (UMP)**:

1. Configure a consent message in the AdMob **Privacy & messaging** tab.
2. Call `ConsentInformation.Update` + load/show the consent form **before**
   `MobileAds.Initialize`. Add this in a small bootstrap step before
   `AdManager` initializes, or inside `AdMobProvider.Initialize`.

## 6. Test devices

While testing live ad units, register your device as a test device (logcat
prints the device hash) to avoid policy violations from clicking your own live
ads. Prefer the test ad unit ids until release.

## 7. Pre-launch checklist

- [ ] App ID set in Google Mobile Ads settings.
- [ ] Real ad unit ids on `AdManager`.
- [ ] `DRIFTKING_ADMOB` define added for device builds.
- [ ] Consent flow implemented for EEA/UK.
- [ ] `android.permission.INTERNET` & `AD_ID` present (see ProjectConfig).
- [ ] Verified rewarded callbacks grant rewards only on completion.
- [ ] Banner shows on menu only and is hidden during gameplay.
