using UnityEngine;

namespace DriftKing.Data
{
    /// <summary>
    /// Defines the cost curve and per-level stat bonus for one upgrade type.
    /// A single asset can be shared by all cars, or you can author rarity-tuned
    /// variants. Upgrades have 10 levels (0 = stock, 1..10 purchasable).
    /// </summary>
    [CreateAssetMenu(fileName = "Upgrade_", menuName = "Drift King/Upgrade Data", order = 1)]
    public class UpgradeData : ScriptableObject
    {
        public const int MaxLevel = 10;

        [SerializeField] private UpgradeType _type;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;

        [Header("Cost Scaling")]
        [Tooltip("Coin cost of level 1.")]
        [SerializeField] private long _baseCost = 500;
        [Tooltip("Each level multiplies the previous cost by this factor.")]
        [SerializeField] private float _costGrowth = 1.6f;

        [Header("Stat Effect")]
        [Tooltip("Fraction of stat added per level (0.04 = +4% of base per level).")]
        [SerializeField] private float _bonusPerLevel = 0.04f;

        public UpgradeType Type => _type;
        public string DisplayName => string.IsNullOrEmpty(_displayName) ? _type.ToString() : _displayName;
        public Sprite Icon => _icon;
        public float BonusPerLevel => _bonusPerLevel;

        /// <summary>Coin cost to go from <paramref name="currentLevel"/> to currentLevel+1.</summary>
        public long GetUpgradeCost(int currentLevel)
        {
            if (currentLevel >= MaxLevel)
                return long.MaxValue;
            double cost = _baseCost * System.Math.Pow(_costGrowth, currentLevel);
            return (long)System.Math.Round(cost);
        }

        /// <summary>Total multiplicative bonus applied at the given level.</summary>
        public float GetMultiplierAtLevel(int level)
        {
            level = Mathf.Clamp(level, 0, MaxLevel);
            return 1f + _bonusPerLevel * level;
        }
    }
}
