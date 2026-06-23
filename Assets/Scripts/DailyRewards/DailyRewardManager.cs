using System;
using UnityEngine;
using DriftKing.Core;
using DriftKing.Data;
using DriftKing.Economy;
using DriftKing.Garage;
using DriftKing.Save;

namespace DriftKing.DailyRewards
{
    public enum DailyClaimState { Available, AlreadyClaimedToday, NotReady }

    /// <summary>
    /// Implements the rolling 7-day login reward cycle. A reward can be claimed
    /// once per calendar day; missing a day resets the streak back to day 1.
    /// Uses the local date (yyyy-MM-dd) so it works fully offline.
    /// </summary>
    public class DailyRewardManager : MonoSingleton<DailyRewardManager>
    {
        [SerializeField] private GameDatabase _database;

        public void Initialize(GameDatabase database) => _database = database;

        private DailyRewardData Table => _database != null ? _database.DailyRewards : null;

        public DailyClaimState GetState()
        {
            var data = SaveManager.Instance.Data;
            string today = Today();

            if (data.lastDailyClaimIsoDate == today)
                return DailyClaimState.AlreadyClaimedToday;

            return DailyClaimState.Available;
        }

        /// <summary>The day index (0..6) that will be granted on the next claim.</summary>
        public int GetCurrentDayIndex()
        {
            var data = SaveManager.Instance.Data;
            if (string.IsNullOrEmpty(data.lastDailyClaimIsoDate))
                return 0;

            // Continue the streak only if the last claim was yesterday.
            if (TryParse(data.lastDailyClaimIsoDate, out var last))
            {
                int daysGap = (Date(Today()) - last).Days;
                if (daysGap == 0)
                    return data.dailyRewardStreak;        // already claimed today
                if (daysGap == 1)
                    return (data.dailyRewardStreak + 1) % CycleLength;
            }
            return 0; // streak broken -> restart
        }

        public int CycleLength => Table != null ? Table.CycleLength : 7;

        public DailyRewardEntry PreviewReward(int dayIndex) =>
            Table != null ? Table.GetReward(dayIndex) : default;

        /// <summary>Grants today's reward if available. Returns false otherwise.</summary>
        public bool TryClaim(out DailyRewardEntry granted)
        {
            granted = default;
            if (GetState() != DailyClaimState.Available || Table == null)
                return false;

            int dayIndex = GetCurrentDayIndex();
            granted = Table.GetReward(dayIndex);

            if (granted.coins > 0)
                CurrencyManager.Instance.Add(granted.coins);

            if (!string.IsNullOrEmpty(granted.carIdReward))
                GarageManager.Instance.GrantCar(granted.carIdReward);

            var data = SaveManager.Instance.Data;
            data.dailyRewardStreak = dayIndex;
            data.lastDailyClaimIsoDate = Today();
            data.stats.dailyRewardsClaimed++;
            SaveManager.Instance.Save();
            return true;
        }

        private static string Today() => DateTime.UtcNow.ToString("yyyy-MM-dd");
        private static bool TryParse(string iso, out DateTime dt) =>
            DateTime.TryParse(iso, out dt);
        private static DateTime Date(string iso) => DateTime.Parse(iso);
    }
}
