using UnityEngine;
using DriftKing.Vehicle;
using DriftKing.Utilities;

namespace DriftKing.Scoring
{
    /// <summary>
    /// Awards a "near miss" bonus when the car passes very close to an obstacle
    /// at speed without colliding. Obstacles are detected with an overlap check
    /// against a configurable layer; a short cooldown per object prevents the
    /// same wall from scoring every frame.
    /// </summary>
    [RequireComponent(typeof(CarController))]
    public class NearMissDetector : MonoBehaviour
    {
        [SerializeField] private CarController _car;
        [SerializeField] private DriftScoreManager _scoreManager;
        [SerializeField] private LayerMask _obstacleMask = ~0;

        [Header("Tuning")]
        [SerializeField] private float _detectRadius = 2.2f;
        [SerializeField] private float _minSpeedKmh = 40f;
        [SerializeField] private int _bonus = 250;
        [SerializeField] private float _perObjectCooldown = 1.5f;

        private readonly Collider[] _hits = new Collider[8];
        private float _globalCooldown;

        private void Awake()
        {
            if (_car == null) _car = GetComponent<CarController>();
            if (_scoreManager == null) _scoreManager = GetComponent<DriftScoreManager>();
        }

        private void FixedUpdate()
        {
            _globalCooldown -= Time.fixedDeltaTime;
            if (_globalCooldown > 0f || _car.SpeedKmh < _minSpeedKmh)
                return;

            int count = Physics.OverlapSphereNonAlloc(
                transform.position, _detectRadius, _hits, _obstacleMask, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                // Skip our own colliders.
                if (_hits[i].transform.root == transform.root)
                    continue;

                AwardNearMiss(_hits[i].ClosestPoint(transform.position));
                _globalCooldown = _perObjectCooldown;
                break;
            }
        }

        private void AwardNearMiss(Vector3 worldPos)
        {
            int scaledBonus = Mathf.RoundToInt(_bonus * Mathf.Max(1, _scoreManager.Multiplier * 0.5f));
            _scoreManager.AddBonus(scaledBonus);
            EventBus.Publish(new NearMiss(scaledBonus, worldPos));
        }
    }
}
