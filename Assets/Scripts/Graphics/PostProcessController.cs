using UnityEngine;
#if DRIFTKING_URP
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#endif
using DriftKing.Settings;

namespace DriftKing.Graphics
{
    /// <summary>
    /// Bridges the user's "Motion Blur" setting to the URP post-process volume
    /// on the gameplay camera. Kept behind the DRIFTKING_URP define so the
    /// project compiles even before the URP package overrides are referenced.
    ///
    /// Attach to the GameObject holding the global post-process Volume.
    /// Realistic lighting, reflections (screen-space / reflection probes) and
    /// bloom are authored on the Volume asset in the editor; this script only
    /// toggles the player-facing options.
    /// </summary>
    public class PostProcessController : MonoBehaviour
    {
#if DRIFTKING_URP
        [SerializeField] private Volume _volume;
        private MotionBlur _motionBlur;

        private void Start()
        {
            if (_volume == null)
                _volume = GetComponent<Volume>();

            if (_volume != null && _volume.profile.TryGet(out _motionBlur))
                ApplyFromSettings();
        }

        private void OnEnable()
        {
            if (_motionBlur != null)
                ApplyFromSettings();
        }

        public void ApplyFromSettings()
        {
            if (_motionBlur == null || !SettingsManager.Exists)
                return;
            _motionBlur.active = SettingsManager.Instance.Current.motionBlur;
        }
#else
        // No-op stub until the URP post-processing types are available.
        public void ApplyFromSettings() { }
#endif
    }
}
