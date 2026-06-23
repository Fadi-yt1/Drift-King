using UnityEngine;
using DriftKing.Vehicle;
using DriftKing.Utilities;

namespace DriftKing.Scoring
{
    /// <summary>
    /// Converts live drift state into score. Each frame the car is drifting we
    /// accumulate "pending" points based on drift angle, speed and the combo
    /// multiplier. When the drift ends, pending points are banked into the run
    /// total. Breaking the drift by crashing or straightening out forfeits any
    /// un-banked points (classic risk/reward drift scoring).
    /// </summary>
    public class DriftScoreManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CarController _car;

        [Header("Scoring Tuning")]
        [Tooltip("Base points per second at 90 degrees and reference speed.")]
        [SerializeField] private float _basePointsPerSecond = 100f;
        [Tooltip("Speed (km/h) that scores at the 1.0 speed factor.")]
        [SerializeField] private float _referenceSpeedKmh = 120f;
        [Tooltip("Grace period after a drift before pending points are banked.")]
        [SerializeField] private float _bankDelay = 1.0f;

        private readonly ComboSystem _combo = new ComboSystem();

        private float _pendingScore;
        private float _bankTimer;
        private bool _wasDrifting;
        private float _driftDistanceThisChain;

        public int RunScore { get; private set; }
        public float RunDriftDistance { get; private set; }
        public float RunDistanceDriven { get; private set; }
        public int Multiplier => _combo.Multiplier;

        /// <summary>Highest combo multiplier reached during the current run.</summary>
        public int RunPeakMultiplier { get; private set; } = 1;

        public void Bind(CarController car) => _car = car;

        public void ResetRun()
        {
            _pendingScore = 0f;
            _bankTimer = 0f;
            _wasDrifting = false;
            _driftDistanceThisChain = 0f;
            RunScore = 0;
            RunDriftDistance = 0f;
            RunDistanceDriven = 0f;
            RunPeakMultiplier = 1;
            _combo.Reset();
        }

        private void Update()
        {
            if (_car == null)
                return;

            float dt = Time.deltaTime;
            float speedKmh = _car.SpeedKmh;
            RunDistanceDriven += (speedKmh / 3.6f) * dt;

            if (_car.IsDrifting)
            {
                AccumulateDrift(dt, speedKmh);
            }
            else
            {
                HandleDriftEnd(dt);
            }

            _wasDrifting = _car.IsDrifting;
        }

        private void AccumulateDrift(float dt, float speedKmh)
        {
            _combo.Tick(dt);
            if (_combo.Multiplier > RunPeakMultiplier)
                RunPeakMultiplier = _combo.Multiplier;

            float angleFactor = Mathf.Clamp01(_car.DriftAngle / 90f);
            float speedFactor = Mathf.Clamp(speedKmh / _referenceSpeedKmh, 0.3f, 2f);

            float framePoints = _basePointsPerSecond * angleFactor * speedFactor * _combo.Multiplier * dt;
            _pendingScore += framePoints;

            float frameDistance = (speedKmh / 3.6f) * dt;
            _driftDistanceThisChain += frameDistance;
            RunDriftDistance += frameDistance;

            _bankTimer = _bankDelay;

            EventBus.Publish(new DriftScoreChanged(
                Mathf.RoundToInt(_pendingScore), _combo.Multiplier, _car.DriftAngle, speedKmh));
        }

        private void HandleDriftEnd(float dt)
        {
            if (_pendingScore <= 0f)
                return;

            // Short grace period lets players link drifts through brief straights.
            _bankTimer -= dt;
            if (_bankTimer > 0f)
                return;

            BankPending();
        }

        /// <summary>Commits pending points into the run total and resets combo.</summary>
        public void BankPending()
        {
            if (_pendingScore <= 0f)
                return;

            int banked = Mathf.RoundToInt(_pendingScore);
            RunScore += banked;

            EventBus.Publish(new DriftEnded(banked, _driftDistanceThisChain));

            _pendingScore = 0f;
            _driftDistanceThisChain = 0f;
            _combo.Reset();
        }

        /// <summary>Player crashed mid-drift: forfeit un-banked points.</summary>
        public void ForfeitPending()
        {
            _pendingScore = 0f;
            _driftDistanceThisChain = 0f;
            _combo.Reset();
        }

        /// <summary>Adds a flat bonus (e.g. near miss) directly to the run total.</summary>
        public void AddBonus(int amount)
        {
            if (amount <= 0)
                return;
            RunScore += amount;
        }
    }
}
