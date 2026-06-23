# Google Play Publishing Checklist — Drift King

A practical, ordered checklist to take Drift King from project to a published
Android app.

---

## A. Build configuration (Unity)

- [ ] **Bundle identifier**: `com.[yourstudio].driftking` (Player ▸ Other).
- [ ] **Version**: set `Version` (e.g. 1.0.0) and increment `Bundle Version Code`
      every upload.
- [ ] **Scripting Backend**: IL2CPP. **Target Architectures**: ARM64 (and
      optionally ARMv7). 64-bit is mandatory.
- [ ] **Minimum API Level**: 24+ (Play's current minimum target — verify the
      latest **Target API** requirement and set it).
- [ ] **Graphics APIs**: Vulkan + OpenGLES3. **Color Space**: Linear.
- [ ] **Orientation**: Auto-rotation with Landscape (and Portrait if supported).
- [ ] **Stripping**: Managed Stripping Level = Medium; test thoroughly.
- [ ] **Compression**: ASTC textures for Android.

## B. Quality / performance

- [ ] Three quality levels wired to the Settings dropdown (Low/Medium/High).
- [ ] Verify a stable 60 FPS on a low-end test device; 30 FPS option available.
- [ ] Object pooling active for popups/effects; no per-frame GC allocations in
      the profiler during a drift.
- [ ] Baked lighting where possible; limit realtime shadows on Low.

## C. Signing

- [ ] Create an **upload keystore** (`keytool`), store it securely, never commit.
- [ ] Configure it in Player ▸ Publishing Settings.
- [ ] Enroll in **Play App Signing** (recommended) when creating the app.

## D. Build artifact

- [ ] Build **Android App Bundle (.aab)** (required by Play), not APK.
- [ ] Test the release build via **internal testing** track first.

## E. Play Console — store listing

- [ ] App name, short & full description.
- [ ] **Graphics**: icon (512×512), feature graphic (1024×500), phone & tablet
      screenshots, optional promo video.
- [ ] Category: Game ▸ Racing. Tags & contact details.
- [ ] **Privacy Policy URL** (host `Docs/PrivacyPolicy.md` content publicly).

## F. Play Console — policy & compliance

- [ ] **Data safety** form filled (declare AdMob advertising ID & any analytics).
- [ ] **Ads** declaration: "Contains ads" = Yes.
- [ ] **Content rating** questionnaire (IARC) completed.
- [ ] **Target audience & content**: set age groups; if not child-directed, say so.
- [ ] **AD_ID permission** declared and justified (advertising).
- [ ] **Government apps / COVID** etc.: N/A.
- [ ] News/financial declarations: N/A.

## G. Monetization setup

- [ ] AdMob app & ad units created and linked (see `AdMobSetupGuide.md`).
- [ ] App ID added in Google Mobile Ads settings (manifest).
- [ ] Consent (UMP) flow for EEA/UK.

## H. Optional services

- [ ] Google Play Games Services configured (leaderboard + achievement ids) and
      a `PlayGamesLeaderboardService : ILeaderboardService` added behind
      `DRIFTKING_PLAYGAMES`.

## I. Pre-launch

- [ ] Use Play Console **Pre-launch report** to catch crashes on real devices.
- [ ] Test save/restore, daily reward rollover (change device date), purchases,
      rewarded-ad rewards, interstitial cadence, settings persistence.
- [ ] Verify back-button & app-pause save behavior.

## J. Release

- [ ] Promote build: Internal → Closed → Open/Production.
- [ ] Staged rollout (e.g. 10% → 100%).
- [ ] Monitor ANRs/crashes & ratings; iterate.
