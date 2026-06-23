using System;
using UnityEngine;
using DriftKing.Vehicle;
using DriftKing.Scoring;
using DriftKing.Garage;
using DriftKing.Economy;
using DriftKing.Save;
using DriftKing.Audio;
using DriftKing.Settings;
using DriftKing.Ads;
using DriftKing.Missions;
using DriftKing.Achievements;
using DriftKing.Leaderboard;
using DriftKing.Utilities;

namespace DriftKing.Core
{
    public enum RunState { Loading, Playing, Paused, Crashed, Finished }

    /// <summary>
    /// Drives a single gameplay session inside a track scene: spawns the
    /// selected (upgraded) car, runs the optional time limit, converts the
    /// final drift score into coins, handles pause and the crash/continue flow,
    /// then reports results to missions, achievements and the leaderboard.
    /// </summary>
    public class RunController : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private DriftScoreManager _scoreManager;
        [SerializeField] private Camera _gameplayCamera;

        [Header("Run Rules")]
        [Tooltip("Run time in seconds. 0 = endless free-roam.")]
        [SerializeField] private float _runDuration = 120f;
        [Tooltip("Coins awarded per point of final drift score.")]
        [SerializeField] private float _coinsPerScore = 0.01f;

        public RunState State { get; private set; } = RunState.Loading;
        public float TimeRemaining { get; private set; }
        public int CurrentScore => _scoreManager != null ? _scoreManager.RunScore : 0;

        public event Action<RunState> OnStateChanged;
        public event Action<RunSummary> OnRunFinished;

        private CarController _car;
        private bool _continueUsed;

        private void Start()
        {
            SpawnSelectedCar();
            BeginRun();
            if (AudioManager.Exists)
                AudioManager.Instance.PlayGameplayMusic();
        }

        private void SpawnSelectedCar()
        {
            var garage = GarageManager.Instance;
            var carData = garage.SelectedCar;
            if (carData == null || carData.Prefab == null)
            {
                Debug.LogError("[RunController] No selected car / prefab to spawn.");
                return;
            }

            var pose = _spawnPoint != null ? _spawnPoint : transform;
            var go = Instantiate(carData.Prefab, pose.position, pose.rotation);
            _car = go.GetComponent<CarController>();

            if (_car != null)
                _car.ApplyStats(garage.GetEffectiveStats(carData.Id));

            _scoreManager.Bind(_car);

            // Let the gameplay camera follow the spawned car.
            var follow = _gameplayCamera != null ? _gameplayCamera.GetComponent<CameraFollow>() : null;
            if (follow != null && _car != null)
                follow.SetTarget(_car.transform);
        }

        private void BeginRun()
        {
            _scoreManager.ResetRun();
            MissionManager.Instance.BeginRun();
            TimeRemaining = _runDuration;
            SetState(RunState.Playing);
        }

        private void Update()
        {
            if (State != RunState.Playing || _runDuration <= 0f)
                return;

            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                FinishRun();
            }
        }

        // ---- Pause ----
        public void Pause()
        {
            if (State != RunState.Playing) return;
            Time.timeScale = 0f;
            SetState(RunState.Paused);
        }

        public void Resume()
        {
            if (State != RunState.Paused) return;
            Time.timeScale = 1f;
            SetState(RunState.Playing);
        }

        // ---- Crash / continue ----
        public void ReportCrash()
        {
            if (State != RunState.Playing) return;
            _scoreManager.ForfeitPending();
            EventBus.Publish(new CarCrashed(_car != null ? _car.transform.position : Vector3.zero));
            if (SettingsManager.Exists) SettingsManager.Instance.Vibrate();
            if (AudioManager.Exists) AudioManager.Instance.PlaySfx(SfxId.Crash);
            Time.timeScale = 0f;
            SetState(RunState.Crashed);
        }

        /// <summary>True only the first time per run, gating the rewarded-ad continue.</summary>
        public bool CanContinue => !_continueUsed;

        public void ContinueAfterCrash()
        {
            if (State != RunState.Crashed) return;
            _continueUsed = true;
            if (_car != null)
            {
                _car.ResetVelocity();
                if (_spawnPoint != null)
                    _car.transform.SetPositionAndRotation(_spawnPoint.position, _spawnPoint.rotation);
            }
            Time.timeScale = 1f;
            SetState(RunState.Playing);
        }

        // ---- Finish ----
        public void FinishRun()
        {
            if (State == RunState.Finished) return;

            _scoreManager.BankPending();
            Time.timeScale = 1f;

            int finalScore = _scoreManager.RunScore;
            long coins = (long)Mathf.Max(0, Mathf.RoundToInt(finalScore * _coinsPerScore));

            // Update lifetime stats before awarding so achievements see them.
            var stats = SaveManager.Instance.Data.stats;
            stats.totalScore += finalScore;
            stats.totalDriftDistanceMeters += _scoreManager.RunDriftDistance;
            stats.totalDistanceDrivenMeters += _scoreManager.RunDistanceDriven;
            stats.runsCompleted++;
            stats.maxComboReached = Mathf.Max(stats.maxComboReached, _scoreManager.RunPeakMultiplier);
            stats.maxSingleDriftScore = Mathf.Max(stats.maxSingleDriftScore, finalScore);

            CurrencyManager.Instance.Add(coins);
            LeaderboardManager.Instance.SubmitHighScore(finalScore);
            SaveManager.Instance.Save();

            var summary = new RunSummary
            {
                score = finalScore,
                coins = coins,
                driftDistance = _scoreManager.RunDriftDistance,
                distanceDriven = _scoreManager.RunDistanceDriven
            };

            // Publish for missions/achievements, then surface result to UI.
            EventBus.Publish(new RunCompleted(finalScore, coins,
                _scoreManager.RunDriftDistance, _scoreManager.RunDistanceDriven));
            AchievementManager.Instance.Evaluate();

            SetState(RunState.Finished);
            OnRunFinished?.Invoke(summary);

            // Interstitial cadence (every 3 runs, with cooldown) handled here.
            AdManager.Instance.NotifyRunCompleted();
        }

        /// <summary>Doubles the coins from this run via a rewarded ad payout.</summary>
        public void GrantDoubleCoins(long baseCoins) => CurrencyManager.Instance.Add(baseCoins);

        private void SetState(RunState state)
        {
            State = state;
            OnStateChanged?.Invoke(state);
        }

        private void OnDisable() => Time.timeScale = 1f;
    }

    public struct RunSummary
    {
        public int score;
        public long coins;
        public float driftDistance;
        public float distanceDriven;
    }
}
