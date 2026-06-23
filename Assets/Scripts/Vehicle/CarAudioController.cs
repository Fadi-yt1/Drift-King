using UnityEngine;

namespace DriftKing.Vehicle
{
    /// <summary>
    /// Layers engine, tire-screech and drift whoosh audio for one car. Engine
    /// pitch tracks speed for a believable rev; tire screech fades in with
    /// drift slip. SFX volume is owned by the global AudioManager mixer group,
    /// so this only sets relative levels.
    /// </summary>
    public class CarAudioController : MonoBehaviour
    {
        [SerializeField] private CarController _car;

        [Header("Sources")]
        [SerializeField] private AudioSource _engineSource;
        [SerializeField] private AudioSource _screechSource;
        [SerializeField] private AudioSource _driftSource;

        [Header("Engine")]
        [SerializeField] private float _minPitch = 0.7f;
        [SerializeField] private float _maxPitch = 2.4f;
        [SerializeField] private float _topSpeedRefKmh = 220f;

        [Header("Tire Screech")]
        [SerializeField] private float _screechFade = 6f;

        private float _screechLevel;

        private void Awake()
        {
            if (_car == null)
                _car = GetComponentInParent<CarController>();
            if (_engineSource != null)
            {
                _engineSource.loop = true;
                if (!_engineSource.isPlaying) _engineSource.Play();
            }
        }

        private void Update()
        {
            if (_car == null)
                return;

            if (_engineSource != null)
            {
                float t = Mathf.Clamp01(_car.SpeedKmh / _topSpeedRefKmh);
                _engineSource.pitch = Mathf.Lerp(_minPitch, _maxPitch, t);
            }

            float targetScreech = _car.IsDrifting ? Mathf.Clamp01(_car.DriftAngle / 45f) : 0f;
            _screechLevel = Mathf.MoveTowards(_screechLevel, targetScreech, _screechFade * Time.deltaTime);

            if (_screechSource != null)
            {
                _screechSource.volume = _screechLevel;
                if (_screechLevel > 0.05f && !_screechSource.isPlaying) _screechSource.Play();
                else if (_screechLevel <= 0.05f && _screechSource.isPlaying) _screechSource.Stop();
            }

            if (_driftSource != null)
                _driftSource.volume = _screechLevel * 0.6f;
        }
    }
}
