using System.Collections.Generic;
using UnityEngine;

namespace DriftKing.Data
{
    /// <summary>
    /// Central read-only registry of all design content. A single asset is
    /// referenced by the bootstrap so every manager can resolve content by id
    /// without scattering Resources.Load calls. This is the one place that
    /// knows about every CarData / MapData / MissionData / etc. asset.
    /// </summary>
    [CreateAssetMenu(fileName = "GameDatabase", menuName = "Drift King/Game Database", order = -10)]
    public class GameDatabase : ScriptableObject
    {
        [SerializeField] private List<CarData> _cars = new List<CarData>();
        [SerializeField] private List<UpgradeData> _upgrades = new List<UpgradeData>();
        [SerializeField] private List<MapData> _maps = new List<MapData>();
        [SerializeField] private List<MissionData> _missions = new List<MissionData>();
        [SerializeField] private List<AchievementData> _achievements = new List<AchievementData>();
        [SerializeField] private DailyRewardData _dailyRewards;

        private Dictionary<string, CarData> _carLookup;
        private Dictionary<UpgradeType, UpgradeData> _upgradeLookup;
        private Dictionary<string, MapData> _mapLookup;
        private Dictionary<string, MissionData> _missionLookup;
        private Dictionary<string, AchievementData> _achievementLookup;

        public IReadOnlyList<CarData> Cars => _cars;
        public IReadOnlyList<UpgradeData> Upgrades => _upgrades;
        public IReadOnlyList<MapData> Maps => _maps;
        public IReadOnlyList<MissionData> Missions => _missions;
        public IReadOnlyList<AchievementData> Achievements => _achievements;
        public DailyRewardData DailyRewards => _dailyRewards;

        public void BuildLookups()
        {
            _carLookup = new Dictionary<string, CarData>();
            foreach (var c in _cars)
                if (c != null) _carLookup[c.Id] = c;

            _upgradeLookup = new Dictionary<UpgradeType, UpgradeData>();
            foreach (var u in _upgrades)
                if (u != null) _upgradeLookup[u.Type] = u;

            _mapLookup = new Dictionary<string, MapData>();
            foreach (var m in _maps)
                if (m != null) _mapLookup[m.Id] = m;

            _missionLookup = new Dictionary<string, MissionData>();
            foreach (var m in _missions)
                if (m != null) _missionLookup[m.Id] = m;

            _achievementLookup = new Dictionary<string, AchievementData>();
            foreach (var a in _achievements)
                if (a != null) _achievementLookup[a.Id] = a;
        }

        public CarData GetCar(string id)
        {
            EnsureLookups();
            return _carLookup.TryGetValue(id, out var c) ? c : null;
        }

        public UpgradeData GetUpgrade(UpgradeType type)
        {
            EnsureLookups();
            return _upgradeLookup.TryGetValue(type, out var u) ? u : null;
        }

        public MapData GetMap(string id)
        {
            EnsureLookups();
            return _mapLookup.TryGetValue(id, out var m) ? m : null;
        }

        public MissionData GetMission(string id)
        {
            EnsureLookups();
            return _missionLookup.TryGetValue(id, out var m) ? m : null;
        }

        public AchievementData GetAchievement(string id)
        {
            EnsureLookups();
            return _achievementLookup.TryGetValue(id, out var a) ? a : null;
        }

        private void EnsureLookups()
        {
            if (_carLookup == null)
                BuildLookups();
        }
    }
}
