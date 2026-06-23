using UnityEngine;

namespace DriftKing.Data
{
    public enum TimeOfDay { Day, Sunset, Night }

    /// <summary>Design-time definition of a drift track / map.</summary>
    [CreateAssetMenu(fileName = "Map_", menuName = "Drift King/Map Data", order = 2)]
    public class MapData : ScriptableObject
    {
        [SerializeField] private string _id = "map_city";
        [SerializeField] private string _displayName = "City Drift Track";
        [TextArea] [SerializeField] private string _description;
        [SerializeField] private Sprite _preview;

        [Header("Scene")]
        [Tooltip("Build-settings scene name to load for this map.")]
        [SerializeField] private string _sceneName = "CityDrift";

        [Header("Atmosphere")]
        [SerializeField] private TimeOfDay _timeOfDay = TimeOfDay.Day;

        [Header("Unlock")]
        [SerializeField] private long _unlockCostCoins = 0;
        [SerializeField] private bool _unlockedByDefault = true;

        public string Id => _id;
        public string DisplayName => _displayName;
        public string Description => _description;
        public Sprite Preview => _preview;
        public string SceneName => _sceneName;
        public TimeOfDay TimeOfDay => _timeOfDay;
        public long UnlockCostCoins => _unlockCostCoins;
        public bool UnlockedByDefault => _unlockedByDefault;
    }
}
