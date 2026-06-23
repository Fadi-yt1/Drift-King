#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using DriftKing.Data;

namespace DriftKing.EditorTools
{
    /// <summary>
    /// One-click generator that authors a full, balanced content set as
    /// ScriptableObject assets: 20 cars across four rarities, the five 10-level
    /// upgrades, five maps, a mission set, 30+ achievements, the 7-day reward
    /// table, and a GameDatabase wiring them together.
    ///
    /// Run via the menu: Drift King ▸ Generate Default Content.
    /// Re-running is safe - it overwrites the generated assets in place.
    /// </summary>
    public static class ContentGenerator
    {
        private const string Root = "Assets/GameContent";

        [MenuItem("Drift King/Generate Default Content")]
        public static void Generate()
        {
            EnsureFolder(Root);
            EnsureFolder($"{Root}/Cars");
            EnsureFolder($"{Root}/Upgrades");
            EnsureFolder($"{Root}/Maps");
            EnsureFolder($"{Root}/Missions");
            EnsureFolder($"{Root}/Achievements");

            var cars = GenerateCars();
            var upgrades = GenerateUpgrades();
            var maps = GenerateMaps();
            var missions = GenerateMissions();
            var achievements = GenerateAchievements();
            var daily = GenerateDailyRewards();
            var database = CreateOrLoad<GameDatabase>($"{Root}/GameDatabase.asset");

            var so = new SerializedObject(database);
            SetList(so, "_cars", cars);
            SetList(so, "_upgrades", upgrades);
            SetList(so, "_maps", maps);
            SetList(so, "_missions", missions);
            SetList(so, "_achievements", achievements);
            so.FindProperty("_dailyRewards").objectReferenceValue = daily;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[ContentGenerator] Generated {cars.Count} cars, {achievements.Count} achievements and wired GameDatabase.");
            Selection.activeObject = database;
        }

        // ---------------- Cars ----------------
        private static List<CarData> GenerateCars()
        {
            // name, rarity, price, topSpeed, accel, handling, drift, kmh, torque, mass
            var defs = new (string name, CarRarity rarity, long price, int spd, int acc, int han, int dft, float kmh, float torque, float mass)[]
            {
                ("Street Runner",   CarRarity.Common, 0,      45, 50, 55, 50, 200, 1200, 1250),
                ("Alley Cat",       CarRarity.Common, 3000,   48, 55, 58, 54, 205, 1250, 1230),
                ("Night Hatch",     CarRarity.Common, 5000,   50, 58, 60, 56, 210, 1300, 1220),
                ("City Sprinter",   CarRarity.Common, 7500,   52, 60, 60, 58, 215, 1350, 1200),
                ("Drift Pup",       CarRarity.Common, 9000,   54, 60, 62, 62, 215, 1380, 1180),
                ("Coupe Vortex",    CarRarity.Rare,   14000,  60, 64, 66, 66, 230, 1500, 1180),
                ("Apex Hunter",     CarRarity.Rare,   18000,  63, 66, 68, 70, 235, 1550, 1160),
                ("Slide Master",    CarRarity.Rare,   22000,  64, 67, 70, 74, 235, 1580, 1150),
                ("Turbo Wolf",      CarRarity.Rare,   27000,  66, 72, 68, 72, 240, 1650, 1150),
                ("Neon Blade",      CarRarity.Rare,   32000,  68, 72, 72, 75, 245, 1700, 1130),
                ("Phantom GT",      CarRarity.Epic,   45000,  76, 78, 76, 80, 260, 1850, 1120),
                ("Storm Chaser",    CarRarity.Epic,   55000,  78, 80, 78, 82, 262, 1900, 1110),
                ("Inferno RS",      CarRarity.Epic,   65000,  80, 82, 80, 84, 265, 1950, 1100),
                ("Eclipse X",       CarRarity.Epic,   78000,  82, 84, 82, 85, 268, 2000, 1090),
                ("Tempest Spec",    CarRarity.Epic,   92000,  84, 85, 84, 87, 270, 2050, 1080),
                ("Dragon Drift",    CarRarity.Legendary, 130000, 90, 88, 86, 92, 285, 2200, 1060),
                ("Aurora One",      CarRarity.Legendary, 160000, 92, 90, 88, 93, 290, 2300, 1050),
                ("Vortex Reaper",   CarRarity.Legendary, 200000, 94, 92, 90, 95, 295, 2400, 1040),
                ("Celestial GTR",   CarRarity.Legendary, 260000, 96, 95, 92, 96, 300, 2500, 1030),
                ("King's Crown",    CarRarity.Legendary, 350000, 100, 98, 95, 100, 310, 2650, 1020),
            };

            var list = new List<CarData>();
            for (int i = 0; i < defs.Length; i++)
            {
                var d = defs[i];
                string id = $"car_{i:000}";
                var asset = CreateOrLoad<CarData>($"{Root}/Cars/{id}.asset");
                var so = new SerializedObject(asset);
                so.FindProperty("_id").stringValue = id;
                so.FindProperty("_displayName").stringValue = d.name;
                so.FindProperty("_description").stringValue = $"{d.rarity} class drift machine.";
                so.FindProperty("_rarity").enumValueIndex = (int)d.rarity;
                so.FindProperty("_priceCoins").longValue = d.price;
                so.FindProperty("_ownedByDefault").boolValue = i == 0;
                so.FindProperty("_topSpeed").floatValue = d.spd;
                so.FindProperty("_acceleration").floatValue = d.acc;
                so.FindProperty("_handling").floatValue = d.han;
                so.FindProperty("_driftControl").floatValue = d.dft;
                so.FindProperty("_maxTopSpeedKmh").floatValue = d.kmh;
                so.FindProperty("_baseMotorTorque").floatValue = d.torque;
                so.FindProperty("_mass").floatValue = d.mass;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(asset);
                list.Add(asset);
            }
            return list;
        }

        // ---------------- Upgrades ----------------
        private static List<UpgradeData> GenerateUpgrades()
        {
            var types = new[]
            {
                (UpgradeType.Engine, "Engine", 500L, 1.6f, 0.05f),
                (UpgradeType.Tires, "Tires", 450L, 1.55f, 0.04f),
                (UpgradeType.Brakes, "Brakes", 400L, 1.5f, 0.05f),
                (UpgradeType.Turbo, "Turbo", 600L, 1.65f, 0.05f),
                (UpgradeType.Suspension, "Suspension", 420L, 1.5f, 0.04f),
            };

            var list = new List<UpgradeData>();
            foreach (var t in types)
            {
                var asset = CreateOrLoad<UpgradeData>($"{Root}/Upgrades/Upgrade_{t.Item2}.asset");
                var so = new SerializedObject(asset);
                so.FindProperty("_type").enumValueIndex = (int)t.Item1;
                so.FindProperty("_displayName").stringValue = t.Item2;
                so.FindProperty("_baseCost").longValue = t.Item3;
                so.FindProperty("_costGrowth").floatValue = t.Item4;
                so.FindProperty("_bonusPerLevel").floatValue = t.Item5;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(asset);
                list.Add(asset);
            }
            return list;
        }

        // ---------------- Maps ----------------
        private static List<MapData> GenerateMaps()
        {
            var defs = new (string id, string name, string scene, TimeOfDay tod, long cost, bool unlocked)[]
            {
                ("map_city",       "City Drift Track", "CityDrift",     TimeOfDay.Day,    0,      true),
                ("map_mountain",   "Mountain Pass",    "MountainPass",  TimeOfDay.Sunset, 10000,  false),
                ("map_desert",     "Desert Highway",   "DesertHighway", TimeOfDay.Day,    25000,  false),
                ("map_industrial", "Industrial Zone",  "IndustrialZone",TimeOfDay.Day,    50000,  false),
                ("map_night",      "Night City",       "NightCity",     TimeOfDay.Night,  90000,  false),
            };

            var list = new List<MapData>();
            foreach (var d in defs)
            {
                var asset = CreateOrLoad<MapData>($"{Root}/Maps/{d.id}.asset");
                var so = new SerializedObject(asset);
                so.FindProperty("_id").stringValue = d.id;
                so.FindProperty("_displayName").stringValue = d.name;
                so.FindProperty("_sceneName").stringValue = d.scene;
                so.FindProperty("_timeOfDay").enumValueIndex = (int)d.tod;
                so.FindProperty("_unlockCostCoins").longValue = d.cost;
                so.FindProperty("_unlockedByDefault").boolValue = d.unlocked;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(asset);
                list.Add(asset);
            }
            return list;
        }

        // ---------------- Missions ----------------
        private static List<MissionData> GenerateMissions()
        {
            var defs = new (string title, MissionMetric metric, float target, bool accumulate, long reward)[]
            {
                ("Drift 500 meters", MissionMetric.DriftDistanceMeters, 500, false, 1000),
                ("Earn 10,000 points", MissionMetric.ScoreEarned, 10000, false, 1500),
                ("Reach combo x5", MissionMetric.ReachComboMultiplier, 5, false, 2000),
                ("Drive 5 km", MissionMetric.DistanceDrivenMeters, 5000, true, 1200),
                ("Pull off 10 near misses", MissionMetric.NearMissCount, 10, true, 1800),
                ("Earn 5,000 coins", MissionMetric.CoinsEarned, 5000, true, 1000),
                ("Drift 2,000 meters total", MissionMetric.DriftDistanceMeters, 2000, true, 2500),
                ("Reach combo x10", MissionMetric.ReachComboMultiplier, 10, false, 5000),
            };

            var list = new List<MissionData>();
            for (int i = 0; i < defs.Length; i++)
            {
                var d = defs[i];
                string id = $"mission_{i:000}";
                var asset = CreateOrLoad<MissionData>($"{Root}/Missions/{id}.asset");
                var so = new SerializedObject(asset);
                so.FindProperty("_id").stringValue = id;
                so.FindProperty("_title").stringValue = d.title;
                so.FindProperty("_description").stringValue = d.title;
                so.FindProperty("_metric").enumValueIndex = (int)d.metric;
                so.FindProperty("_targetValue").floatValue = d.target;
                so.FindProperty("_accumulateAcrossRuns").boolValue = d.accumulate;
                so.FindProperty("_rewardCoins").longValue = d.reward;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(asset);
                list.Add(asset);
            }
            return list;
        }

        // ---------------- Achievements (30+) ----------------
        private static List<AchievementData> GenerateAchievements()
        {
            var defs = new List<(string title, AchievementMetric metric, float target, long reward)>
            {
                ("First Drift", AchievementMetric.TotalDriftDistanceMeters, 100, 250),
                ("Drift Apprentice", AchievementMetric.TotalDriftDistanceMeters, 1000, 500),
                ("Drift Pro", AchievementMetric.TotalDriftDistanceMeters, 10000, 1500),
                ("Drift Legend", AchievementMetric.TotalDriftDistanceMeters, 50000, 5000),
                ("Drift King", AchievementMetric.TotalDriftDistanceMeters, 100000, 10000),
                ("Point Starter", AchievementMetric.TotalScore, 10000, 250),
                ("Point Collector", AchievementMetric.TotalScore, 100000, 750),
                ("Point Hoarder", AchievementMetric.TotalScore, 1000000, 3000),
                ("Score Millionaire", AchievementMetric.TotalScore, 5000000, 8000),
                ("First Coins", AchievementMetric.TotalCoinsEarned, 1000, 250),
                ("Coin Saver", AchievementMetric.TotalCoinsEarned, 50000, 1000),
                ("Coin Tycoon", AchievementMetric.TotalCoinsEarned, 500000, 4000),
                ("Road Tripper", AchievementMetric.TotalDistanceDrivenMeters, 10000, 500),
                ("Long Hauler", AchievementMetric.TotalDistanceDrivenMeters, 100000, 2000),
                ("Globe Trotter", AchievementMetric.TotalDistanceDrivenMeters, 500000, 6000),
                ("Second Ride", AchievementMetric.CarsOwned, 2, 500),
                ("Garage Started", AchievementMetric.CarsOwned, 5, 1500),
                ("Collector", AchievementMetric.CarsOwned, 10, 4000),
                ("Full Garage", AchievementMetric.CarsOwned, 20, 12000),
                ("Combo x3", AchievementMetric.MaxComboReached, 3, 500),
                ("Combo x5", AchievementMetric.MaxComboReached, 5, 1000),
                ("Combo x10", AchievementMetric.MaxComboReached, 10, 3000),
                ("Big Score", AchievementMetric.MaxSingleDriftScore, 5000, 750),
                ("Huge Score", AchievementMetric.MaxSingleDriftScore, 25000, 2500),
                ("Mission Rookie", AchievementMetric.MissionsCompleted, 1, 250),
                ("Mission Veteran", AchievementMetric.MissionsCompleted, 10, 2000),
                ("First Run", AchievementMetric.RunsCompleted, 1, 200),
                ("Regular Driver", AchievementMetric.RunsCompleted, 25, 1500),
                ("Dedicated Driver", AchievementMetric.RunsCompleted, 100, 5000),
                ("Loyal Player", AchievementMetric.DailyRewardsClaimed, 7, 1500),
                ("Tuner", AchievementMetric.UpgradesPurchased, 10, 1000),
                ("Master Tuner", AchievementMetric.UpgradesPurchased, 50, 5000),
                ("Close Call", AchievementMetric.NearMissTotal, 50, 1000),
                ("Daredevil", AchievementMetric.NearMissTotal, 250, 4000),
            };

            var list = new List<AchievementData>();
            for (int i = 0; i < defs.Count; i++)
            {
                var d = defs[i];
                string id = $"ach_{i:000}";
                var asset = CreateOrLoad<AchievementData>($"{Root}/Achievements/{id}.asset");
                var so = new SerializedObject(asset);
                so.FindProperty("_id").stringValue = id;
                so.FindProperty("_title").stringValue = d.title;
                so.FindProperty("_description").stringValue = d.title;
                so.FindProperty("_metric").enumValueIndex = (int)d.metric;
                so.FindProperty("_targetValue").floatValue = d.target;
                so.FindProperty("_rewardCoins").longValue = d.reward;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(asset);
                list.Add(asset);
            }
            return list;
        }

        // ---------------- Daily rewards ----------------
        private static DailyRewardData GenerateDailyRewards()
        {
            var asset = CreateOrLoad<DailyRewardData>($"{Root}/DailyRewards.asset");
            var so = new SerializedObject(asset);
            var days = so.FindProperty("_days");
            long[] coins = { 500, 1000, 1500, 2500, 4000, 6000, 12000 };
            days.arraySize = 7;
            for (int i = 0; i < 7; i++)
            {
                var element = days.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("day").intValue = i + 1;
                element.FindPropertyRelative("coins").longValue = coins[i];
                element.FindPropertyRelative("isSpecial").boolValue = i == 6;
                element.FindPropertyRelative("carIdReward").stringValue = i == 6 ? "car_005" : "";
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            return asset;
        }

        // ---------------- Helpers ----------------
        private static void SetList<T>(SerializedObject so, string field, List<T> items) where T : Object
        {
            var prop = so.FindProperty(field);
            prop.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }

        private static T CreateOrLoad<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
                return existing;
            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string leaf = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
#endif
