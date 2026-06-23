using System.Collections.Generic;
using UnityEngine;
using DriftKing.Core;
using DriftKing.Data;
using DriftKing.Economy;
using DriftKing.Save;
using DriftKing.Utilities;
using DriftKing.Garage;

namespace DriftKing.Achievements
{
    /// <summary>
    /// Evaluates lifetime stats against achievement targets after every run and
    /// whenever progress-bearing events occur. Unlocks are persisted and (when
    /// linked) forwarded to the leaderboard/Play Games layer.
    /// </summary>
    public class AchievementManager : MonoSingleton<AchievementManager>
    {
        [SerializeField] private GameDatabase _database;

        protected override void OnSingletonAwake()
        {
            EnsureRecords();
            EventBus.Subscribe<RunCompleted>(OnRunCompleted);
        }

        protected override void OnDestroy()
        {
            EventBus.Unsubscribe<RunCompleted>(OnRunCompleted);
            base.OnDestroy();
        }

        private void OnRunCompleted(RunCompleted _) => Evaluate();

        public void Initialize(GameDatabase database)
        {
            _database = database;
            EnsureRecords();
            Evaluate();
        }

        private void EnsureRecords()
        {
            if (_database == null)
                return;
            var data = SaveManager.Instance.Data;
            foreach (var ach in _database.Achievements)
            {
                if (!data.achievements.Exists(a => a.achievementId == ach.Id))
                    data.achievements.Add(new AchievementRecord { achievementId = ach.Id });
            }
        }

        public IReadOnlyList<AchievementData> AllAchievements => _database.Achievements;

        public AchievementRecord GetRecord(string id) =>
            SaveManager.Instance.Data.achievements.Find(a => a.achievementId == id);

        public float GetProgress01(AchievementData ach)
        {
            float current = CurrentValue(ach.Metric);
            return Mathf.Clamp01(current / Mathf.Max(1f, ach.TargetValue));
        }

        /// <summary>Checks every achievement and unlocks any newly satisfied ones.</summary>
        public void Evaluate()
        {
            if (_database == null)
                return;

            bool changed = false;
            foreach (var ach in _database.Achievements)
            {
                var rec = GetRecord(ach.Id);
                if (rec == null || rec.unlocked)
                    continue;

                if (CurrentValue(ach.Metric) >= ach.TargetValue)
                {
                    rec.unlocked = true;
                    changed = true;
                    EventBus.Publish(new AchievementUnlocked(ach.Id));
                    Leaderboard.LeaderboardManager.Instance?.ReportAchievement(ach.GooglePlayId);
                }
            }

            if (changed)
                SaveManager.Instance.Save();
        }

        public bool TryClaimReward(string achievementId)
        {
            var ach = _database.GetAchievement(achievementId);
            var rec = GetRecord(achievementId);
            if (ach == null || rec == null || !rec.unlocked || rec.rewardClaimed)
                return false;

            rec.rewardClaimed = true;
            CurrencyManager.Instance.Add(ach.RewardCoins);
            SaveManager.Instance.Save();
            return true;
        }

        private float CurrentValue(AchievementMetric metric)
        {
            var s = SaveManager.Instance.Data.stats;
            return metric switch
            {
                AchievementMetric.TotalDriftDistanceMeters => s.totalDriftDistanceMeters,
                AchievementMetric.TotalScore => (float)s.totalScore,
                AchievementMetric.TotalCoinsEarned => (float)s.totalCoinsEarned,
                AchievementMetric.TotalDistanceDrivenMeters => s.totalDistanceDrivenMeters,
                AchievementMetric.CarsOwned => SaveManager.Instance.Data.ownedCarIds.Count,
                AchievementMetric.MaxComboReached => s.maxComboReached,
                AchievementMetric.MaxSingleDriftScore => s.maxSingleDriftScore,
                AchievementMetric.MissionsCompleted => s.missionsCompleted,
                AchievementMetric.RunsCompleted => s.runsCompleted,
                AchievementMetric.DailyRewardsClaimed => s.dailyRewardsClaimed,
                AchievementMetric.UpgradesPurchased => s.upgradesPurchased,
                AchievementMetric.NearMissTotal => s.nearMissTotal,
                _ => 0f
            };
        }
    }
}
