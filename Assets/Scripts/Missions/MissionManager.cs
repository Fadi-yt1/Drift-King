using System.Collections.Generic;
using UnityEngine;
using DriftKing.Core;
using DriftKing.Data;
using DriftKing.Economy;
using DriftKing.Save;
using DriftKing.Utilities;

namespace DriftKing.Missions
{
    /// <summary>
    /// Tracks progress on mission objectives. Subscribes to gameplay events and
    /// run-completion to update per-run or cumulative metrics, marks missions
    /// complete and pays out their coin rewards on claim.
    /// </summary>
    public class MissionManager : MonoSingleton<MissionManager>
    {
        [SerializeField] private GameDatabase _database;

        // Per-run peak combo, reset each run for "reach combo xN" missions.
        private int _runPeakCombo = 1;
        // Per-run near-miss tally for "N near misses" objectives.
        private int _runNearMiss;

        protected override void OnSingletonAwake()
        {
            EnsureRecords();
            EventBus.Subscribe<RunCompleted>(OnRunCompleted);
            EventBus.Subscribe<ComboChanged>(OnComboChanged);
            EventBus.Subscribe<NearMiss>(OnNearMiss);
        }

        protected override void OnDestroy()
        {
            EventBus.Unsubscribe<RunCompleted>(OnRunCompleted);
            EventBus.Unsubscribe<ComboChanged>(OnComboChanged);
            EventBus.Unsubscribe<NearMiss>(OnNearMiss);
            base.OnDestroy();
        }

        private void OnNearMiss(NearMiss _)
        {
            _runNearMiss++;
            SaveManager.Instance.Data.stats.nearMissTotal++;
        }

        public void Initialize(GameDatabase database)
        {
            _database = database;
            EnsureRecords();
        }

        private void EnsureRecords()
        {
            if (_database == null)
                return;
            var data = SaveManager.Instance.Data;
            foreach (var mission in _database.Missions)
            {
                if (!data.missions.Exists(m => m.missionId == mission.Id))
                    data.missions.Add(new MissionRecord { missionId = mission.Id });
            }
        }

        public IReadOnlyList<MissionData> AllMissions => _database.Missions;

        public MissionRecord GetRecord(string missionId) =>
            SaveManager.Instance.Data.missions.Find(m => m.missionId == missionId);

        public void BeginRun()
        {
            _runPeakCombo = 1;
            _runNearMiss = 0;
        }

        private void OnComboChanged(ComboChanged e)
        {
            if (e.Multiplier > _runPeakCombo)
                _runPeakCombo = e.Multiplier;
        }

        private void OnRunCompleted(RunCompleted e)
        {
            foreach (var mission in _database.Missions)
            {
                var rec = GetRecord(mission.Id);
                if (rec == null || rec.completed)
                    continue;

                float contribution = mission.Metric switch
                {
                    MissionMetric.DriftDistanceMeters => e.DriftDistanceMeters,
                    MissionMetric.ScoreEarned => e.TotalScore,
                    MissionMetric.DistanceDrivenMeters => e.DistanceDrivenMeters,
                    MissionMetric.CoinsEarned => e.CoinsEarned,
                    MissionMetric.ReachComboMultiplier => _runPeakCombo,
                    MissionMetric.NearMissCount => _runNearMiss,
                    _ => 0f
                };

                if (mission.Metric == MissionMetric.ReachComboMultiplier)
                    rec.progress = Mathf.Max(rec.progress, contribution);
                else if (mission.AccumulateAcrossRuns)
                    rec.progress += contribution;
                else
                    rec.progress = Mathf.Max(rec.progress, contribution);

                if (rec.progress >= mission.TargetValue)
                {
                    rec.completed = true;
                    SaveManager.Instance.Data.stats.missionsCompleted++;
                }

                EventBus.Publish(new MissionProgressUpdated(
                    mission.Id, Mathf.Clamp01(rec.progress / mission.TargetValue)));
            }

            SaveManager.Instance.Save();
        }

        /// <summary>Pays a completed mission's reward once.</summary>
        public bool TryClaimReward(string missionId)
        {
            var mission = _database.GetMission(missionId);
            var rec = GetRecord(missionId);
            if (mission == null || rec == null || !rec.completed || rec.rewardClaimed)
                return false;

            rec.rewardClaimed = true;
            CurrencyManager.Instance.Add(mission.RewardCoins);
            SaveManager.Instance.Save();
            return true;
        }
    }
}
