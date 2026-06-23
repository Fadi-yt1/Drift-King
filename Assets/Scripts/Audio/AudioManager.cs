using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using DriftKing.Core;

namespace DriftKing.Audio
{
    public enum SfxId { UiClick, Purchase, Reward, DriftBank, NearMiss, Crash, Unlock, Error }

    /// <summary>
    /// Central audio service: background music with crossfade plus a small
    /// pooled set of one-shot SFX sources. Volumes are routed through an
    /// AudioMixer so the Settings screen can set Music/SFX levels in decibels
    /// (which sounds linear to the player).
    /// </summary>
    public class AudioManager : MonoSingleton<AudioManager>
    {
        [Header("Mixer")]
        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private string _musicVolumeParam = "MusicVolume";
        [SerializeField] private string _sfxVolumeParam = "SfxVolume";

        [Header("Music")]
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioClip _menuMusic;
        [SerializeField] private AudioClip _gameplayMusic;

        [Header("SFX")]
        [SerializeField] private AudioSource _sfxSourcePrefab;
        [SerializeField] private int _sfxPoolSize = 8;
        [SerializeField] private List<SfxEntry> _sfxClips = new List<SfxEntry>();

        private readonly List<AudioSource> _sfxPool = new List<AudioSource>();
        private readonly Dictionary<SfxId, AudioClip> _sfxLookup = new Dictionary<SfxId, AudioClip>();
        private int _sfxCursor;

        [System.Serializable]
        public struct SfxEntry { public SfxId id; public AudioClip clip; }

        protected override void OnSingletonAwake()
        {
            foreach (var entry in _sfxClips)
                _sfxLookup[entry.id] = entry.clip;

            if (_sfxSourcePrefab != null)
            {
                for (int i = 0; i < _sfxPoolSize; i++)
                {
                    var src = Instantiate(_sfxSourcePrefab, transform);
                    src.playOnAwake = false;
                    _sfxPool.Add(src);
                }
            }
        }

        // ---- Music ----
        public void PlayMenuMusic() => PlayMusic(_menuMusic);
        public void PlayGameplayMusic() => PlayMusic(_gameplayMusic);

        public void PlayMusic(AudioClip clip)
        {
            if (_musicSource == null || clip == null || _musicSource.clip == clip)
                return;
            _musicSource.clip = clip;
            _musicSource.loop = true;
            _musicSource.Play();
        }

        // ---- SFX ----
        public void PlaySfx(SfxId id, float volume = 1f)
        {
            if (!_sfxLookup.TryGetValue(id, out var clip) || clip == null || _sfxPool.Count == 0)
                return;
            var src = _sfxPool[_sfxCursor];
            _sfxCursor = (_sfxCursor + 1) % _sfxPool.Count;
            src.PlayOneShot(clip, volume);
        }

        public void PlayClick() => PlaySfx(SfxId.UiClick);

        // ---- Volume (called by SettingsManager) ----
        public void SetMusicVolume(float linear01) => SetMixerVolume(_musicVolumeParam, linear01);
        public void SetSfxVolume(float linear01) => SetMixerVolume(_sfxVolumeParam, linear01);

        private void SetMixerVolume(string param, float linear01)
        {
            if (_mixer == null)
                return;
            // Convert linear 0..1 to decibels; clamp floor to avoid -inf.
            float db = linear01 <= 0.0001f ? -80f : Mathf.Log10(linear01) * 20f;
            _mixer.SetFloat(param, db);
        }
    }
}
