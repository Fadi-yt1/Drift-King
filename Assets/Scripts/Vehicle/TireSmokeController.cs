using UnityEngine;

namespace DriftKing.Vehicle
{
    /// <summary>
    /// Drives tire-smoke ParticleSystems based on drift intensity. Emission
    /// scales with drift angle and speed so gentle slides puff lightly while
    /// big angle drifts billow. One system per rear wheel.
    /// </summary>
    public class TireSmokeController : MonoBehaviour
    {
        [SerializeField] private CarController _car;
        [SerializeField] private ParticleSystem[] _smokeSystems;
        [SerializeField] private float _maxEmission = 60f;

        private ParticleSystem.EmissionModule[] _emission;

        private void Awake()
        {
            if (_car == null)
                _car = GetComponentInParent<CarController>();

            _emission = new ParticleSystem.EmissionModule[_smokeSystems.Length];
            for (int i = 0; i < _smokeSystems.Length; i++)
                _emission[i] = _smokeSystems[i].emission;
        }

        private void Update()
        {
            float intensity = 0f;
            if (_car != null && _car.IsDrifting)
            {
                float angle01 = Mathf.Clamp01(_car.DriftAngle / 60f);
                float speed01 = Mathf.Clamp01(_car.SpeedKmh / 120f);
                intensity = Mathf.Clamp01(angle01 * 0.7f + speed01 * 0.3f);
            }

            float rate = intensity * _maxEmission;
            for (int i = 0; i < _emission.Length; i++)
                _emission[i].rateOverTime = rate;
        }
    }
}
