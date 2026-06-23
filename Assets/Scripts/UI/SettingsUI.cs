using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DriftKing.Settings;
using DriftKing.Save;

namespace DriftKing.UI
{
    /// <summary>
    /// Settings screen. Two-way binds the SettingsManager values to sliders,
    /// dropdowns and toggles: music/SFX volume, graphics quality, FPS limit,
    /// vibration and motion blur. Also exposes a Reset Progress action.
    /// </summary>
    public class SettingsUI : UIScreen
    {
        [Header("Audio")]
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _sfxSlider;

        [Header("Graphics")]
        [SerializeField] private TMP_Dropdown _qualityDropdown;
        [SerializeField] private TMP_Dropdown _fpsDropdown;
        [SerializeField] private Toggle _motionBlurToggle;

        [Header("Gameplay")]
        [SerializeField] private Toggle _vibrationToggle;

        [Header("Data")]
        [SerializeField] private Button _resetButton;
        [SerializeField] private GameObject _resetConfirm;

        private static readonly int[] FpsOptions = { 30, 60, 120 };
        private bool _suppress;

        protected override void Awake()
        {
            base.Awake();
            if (_musicSlider != null) _musicSlider.onValueChanged.AddListener(v => Apply(() => SettingsManager.Instance.ApplyMusicVolume(v)));
            if (_sfxSlider != null) _sfxSlider.onValueChanged.AddListener(v => Apply(() => SettingsManager.Instance.ApplySfxVolume(v)));
            if (_qualityDropdown != null) _qualityDropdown.onValueChanged.AddListener(i => Apply(() => SettingsManager.Instance.ApplyGraphicsQuality(i)));
            if (_fpsDropdown != null) _fpsDropdown.onValueChanged.AddListener(i => Apply(() => SettingsManager.Instance.ApplyFpsLimit(FpsOptions[Mathf.Clamp(i, 0, FpsOptions.Length - 1)])));
            if (_motionBlurToggle != null) _motionBlurToggle.onValueChanged.AddListener(v => Apply(() => SettingsManager.Instance.SetMotionBlur(v)));
            if (_vibrationToggle != null) _vibrationToggle.onValueChanged.AddListener(v => Apply(() => SettingsManager.Instance.SetVibration(v)));
            if (_resetButton != null) _resetButton.onClick.AddListener(() => { if (_resetConfirm != null) _resetConfirm.SetActive(true); });
        }

        protected override void OnShown() => Pull();

        private void Pull()
        {
            _suppress = true;
            var s = SettingsManager.Instance.Current;
            if (_musicSlider != null) _musicSlider.value = s.musicVolume;
            if (_sfxSlider != null) _sfxSlider.value = s.sfxVolume;
            if (_qualityDropdown != null) _qualityDropdown.value = s.graphicsQuality;
            if (_fpsDropdown != null) _fpsDropdown.value = System.Array.IndexOf(FpsOptions, s.fpsLimit) is var i && i >= 0 ? i : 1;
            if (_motionBlurToggle != null) _motionBlurToggle.isOn = s.motionBlur;
            if (_vibrationToggle != null) _vibrationToggle.isOn = s.vibration;
            _suppress = false;
        }

        private void Apply(System.Action action)
        {
            if (_suppress) return;
            action();
        }

        /// <summary>Wired to the confirm dialog's "Yes" button.</summary>
        public void ConfirmReset()
        {
            SaveManager.Instance.ResetProgress();
            if (_resetConfirm != null) _resetConfirm.SetActive(false);
            SettingsManager.Instance.ApplyAll();
            Pull();
        }
    }
}
