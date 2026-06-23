using System;
using System.Collections.Generic;

namespace DriftKing.Save
{
    /// <summary>
    /// Plain serializable container persisted to disk as JSON. Contains ONLY
    /// player-mutable state; all design data lives in ScriptableObjects. Keep
    /// this backwards compatible: add fields, never rename/remove released ones.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        /// <summary>Bumped when the schema changes so migrations can run.</summary>
        public int schemaVersion = 1;

        // ---- Economy ----
        public long coins = 0;

        // ---- Garage ----
        public string selectedCarId = "car_000";
        public List<string> ownedCarIds = new List<string>();
        public List<CarUpgradeRecord> upgrades = new List<CarUpgradeRecord>();

        // ---- Maps ----
        public List<string> unlockedMapIds = new List<string>();
        public string selectedMapId = "map_city";

        // ---- Missions ----
        public List<MissionRecord> missions = new List<MissionRecord>();

        // ---- Achievements ----
        public List<AchievementRecord> achievements = new List<AchievementRecord>();
        public LifetimeStats stats = new LifetimeStats();

        // ---- Daily rewards ----
        public int dailyRewardStreak = 0;       // last claimed day index (0..6)
        public string lastDailyClaimIsoDate = ""; // yyyy-MM-dd of last claim

        // ---- Settings ----
        public SettingsRecord settings = new SettingsRecord();

        // ---- Ads / meta ----
        public int runsSinceInterstitial = 0;

        public CarUpgradeRecord GetOrCreateUpgradeRecord(string carId)
        {
            foreach (var rec in upgrades)
                if (rec.carId == carId)
                    return rec;
            var created = new CarUpgradeRecord { carId = carId };
            upgrades.Add(created);
            return created;
        }
    }

    [Serializable]
    public class CarUpgradeRecord
    {
        public string carId;
        // Index matches DriftKing.Data.UpgradeType ordinal (Engine..Suspension).
        public int[] levels = new int[5];
    }

    [Serializable]
    public class MissionRecord
    {
        public string missionId;
        public float progress;
        public bool completed;
        public bool rewardClaimed;
    }

    [Serializable]
    public class AchievementRecord
    {
        public string achievementId;
        public bool unlocked;
        public bool rewardClaimed;
    }

    /// <summary>Cumulative lifetime metrics that drive achievements/leaderboards.</summary>
    [Serializable]
    public class LifetimeStats
    {
        public float totalDriftDistanceMeters;
        public double totalScore;
        public double totalCoinsEarned;
        public float totalDistanceDrivenMeters;
        public int maxComboReached;
        public int maxSingleDriftScore;
        public int missionsCompleted;
        public int runsCompleted;
        public int dailyRewardsClaimed;
        public int upgradesPurchased;
        public int nearMissTotal;
    }

    [Serializable]
    public class SettingsRecord
    {
        public float musicVolume = 0.7f;
        public float sfxVolume = 1.0f;
        public int graphicsQuality = 2;  // 0 Low, 1 Medium, 2 High
        public int fpsLimit = 60;        // 30 / 60 / 120
        public bool vibration = true;
        public bool motionBlur = true;
    }
}
