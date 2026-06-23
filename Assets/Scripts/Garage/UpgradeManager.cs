using UnityEngine;
using DriftKing.Core;
using DriftKing.Data;
using DriftKing.Economy;
using DriftKing.Save;

namespace DriftKing.Garage
{
    /// <summary>
    /// Handles purchasing the 10-level upgrades (Engine, Tires, Brakes, Turbo,
    /// Suspension) for the currently selected car. Reads cost from the
    /// <see cref="UpgradeData"/> cost curve and spends through the
    /// <see cref="CurrencyManager"/>.
    /// </summary>
    public class UpgradeManager : MonoSingleton<UpgradeManager>
    {
        private GameDatabase Database => GarageManager.Instance.Database;

        public int GetLevel(string carId, UpgradeType type)
        {
            var rec = SaveManager.Instance.Data.GetOrCreateUpgradeRecord(carId);
            return (int)type < rec.levels.Length ? rec.levels[(int)type] : 0;
        }

        public bool IsMaxed(string carId, UpgradeType type) =>
            GetLevel(carId, type) >= UpgradeData.MaxLevel;

        public long GetNextCost(string carId, UpgradeType type)
        {
            var upgrade = Database.GetUpgrade(type);
            if (upgrade == null)
                return long.MaxValue;
            return upgrade.GetUpgradeCost(GetLevel(carId, type));
        }

        /// <summary>
        /// Attempts to buy the next level. Returns false if maxed or unaffordable.
        /// </summary>
        public bool TryUpgrade(string carId, UpgradeType type)
        {
            if (IsMaxed(carId, type))
                return false;

            long cost = GetNextCost(carId, type);
            if (!CurrencyManager.Instance.TrySpend(cost))
                return false;

            var data = SaveManager.Instance.Data;
            var rec = data.GetOrCreateUpgradeRecord(carId);
            rec.levels[(int)type]++;
            data.stats.upgradesPurchased++;
            SaveManager.Instance.Save();
            return true;
        }
    }
}
