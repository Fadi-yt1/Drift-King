# Required Permissions — Drift King

The game is intentionally low-permission. Everything below is justified for the
Play Console *Data safety* and *App content* sections.

| Permission | Required by | Justification | Play declaration |
|------------|-------------|---------------|------------------|
| `android.permission.INTERNET` | AdMob | Fetch and serve ads, measure impressions | Ads |
| `android.permission.ACCESS_NETWORK_STATE` | AdMob | Detect connectivity before requesting ads | Ads |
| `com.google.android.gms.permission.AD_ID` | AdMob | Access the Advertising ID (Android 13+) for ad serving/measurement | Declare advertising ID usage |
| `android.permission.VIBRATE` | `SettingsManager.Vibrate()` | Haptic feedback on crash / UI (user-toggleable) | None (normal permission) |

## Not requested (by design)

- ❌ Precise/coarse **location**
- ❌ **Camera / microphone**
- ❌ **Contacts / SMS / phone**
- ❌ **External storage** (saves use the app's private `persistentDataPath`)

## Notes

- All permissions above are normal/auto-granted; none require a runtime prompt.
- If you add Google Play Games Services, no extra dangerous permissions are
  needed, but you must configure OAuth and declare the integration.
- If you remove ads entirely, you can drop INTERNET, ACCESS_NETWORK_STATE and
  AD_ID — the rest of the game works fully offline.
