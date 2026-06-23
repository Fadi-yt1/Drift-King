using UnityEngine;
using UnityEngine.Rendering;
using DriftKing.Core;
using DriftKing.Audio;
using DriftKing.Save;

namespace DriftKing.Settings
{
    /// <summary>
    /// Applies and persists player settings: music/SFX volume, graphics quality,
    /// FPS cap, vibration and motion blur. Reads from the save file on boot and
    /// pushes values into Unity's quality/audio systems.
    /// </summary>
    public class SettingsManager : MonoSingleton<SettingsManager>
    {
        public SettingsRecord Current => SaveManager.Instance.Data.settings;

        protected override void OnSingletonAwake()
        {
            ApplyAll();
        }

        public void ApplyAll()
        {
            var s = Current;
            ApplyMusicVolume(s.musicVolume);
            ApplySfxVolume(s.sfxVolume);
            ApplyGraphicsQuality(s.graphicsQuality);
            ApplyFpsLimit(s.fpsLimit);
        }

        public void ApplyMusicVolume(float value)
        {
            Current.musicVolume = Mathf.Clamp01(value);
            if (AudioManager.Exists) AudioManager.Instance.SetMusicVolume(Current.musicVolume);
            SaveManager.Instance.Save();
        }

        public void ApplySfxVolume(float value)
        {
            Current.sfxVolume = Mathf.Clamp01(value);
            if (AudioManager.Exists) AudioManager.Instance.SetSfxVolume(Current.sfxVolume);
            SaveManager.Instance.Save();
        }

        public void ApplyGraphicsQuality(int level)
        {
            level = Mathf.Clamp(level, 0, QualitySettings.names.Length - 1);
            Current.graphicsQuality = level;
            QualitySettings.SetQualityLevel(level, applyExpensiveChanges: true);
            SaveManager.Instance.Save();
        }

        public void ApplyFpsLimit(int fps)
        {
            // Valid options surfaced in UI: 30, 60, 120.
            Current.fpsLimit = Mathf.Clamp(fps, 30, 120);
            QualitySettings.vSyncCount = 0; // vsync would override targetFrameRate
            Application.targetFrameRate = Current.fpsLimit;
            SaveManager.Instance.Save();
        }

        public void SetVibration(bool enabled)
        {
            Current.vibration = enabled;
            SaveManager.Instance.Save();
        }

        public void SetMotionBlur(bool enabled)
        {
            Current.motionBlur = enabled;
            SaveManager.Instance.Save();
            // The active URP camera reads this flag to toggle its motion-blur
            // post-process override (see PostProcessController).
        }

        /// <summary>Triggers device vibration honouring the user's preference.</summary>
        public void Vibrate()
        {
            if (!Current.vibration)
                return;
#if UNITY_ANDROID && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }
    }
}
