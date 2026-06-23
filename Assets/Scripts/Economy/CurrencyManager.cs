using UnityEngine;
using DriftKing.Core;
using DriftKing.Save;
using DriftKing.Utilities;

namespace DriftKing.Economy
{
    /// <summary>
    /// Single authority over the player's coin balance. All spend/earn flows
    /// go through here so we have one place to validate funds, update lifetime
    /// stats and broadcast <see cref="CoinsChanged"/> for the UI.
    /// </summary>
    public class CurrencyManager : MonoSingleton<CurrencyManager>
    {
        protected override bool Persistent => true;

        public long Coins => SaveManager.Instance.Data.coins;

        public bool CanAfford(long amount) => Coins >= amount;

        /// <summary>Adds coins and records lifetime earnings. Negative ignored.</summary>
        public void Add(long amount)
        {
            if (amount <= 0)
                return;

            var data = SaveManager.Instance.Data;
            data.coins += amount;
            data.stats.totalCoinsEarned += amount;
            SaveManager.Instance.Save();
            EventBus.Publish(new CoinsChanged(data.coins, amount));
        }

        /// <summary>
        /// Attempts to spend coins. Returns false (and changes nothing) if the
        /// player cannot afford it.
        /// </summary>
        public bool TrySpend(long amount)
        {
            if (amount <= 0)
                return true;

            var data = SaveManager.Instance.Data;
            if (data.coins < amount)
                return false;

            data.coins -= amount;
            SaveManager.Instance.Save();
            EventBus.Publish(new CoinsChanged(data.coins, -amount));
            return true;
        }
    }
}
