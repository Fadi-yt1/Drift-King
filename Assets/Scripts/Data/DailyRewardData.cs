using System;
using UnityEngine;

namespace DriftKing.Data
{
    /// <summary>One day in the 7-day daily-reward cycle.</summary>
    [Serializable]
    public struct DailyRewardEntry
    {
        [Tooltip("Day 1..7")] public int day;
        public long coins;
        [Tooltip("Optional car id granted on this day (e.g. day 7).")]
        public string carIdReward;
        public Sprite icon;
        [Tooltip("Marks a premium / big day for special UI treatment.")]
        public bool isSpecial;
    }

    /// <summary>
    /// Configures the rotating 7-day login reward cycle. Authored once as a
    /// ScriptableObject so live-ops can tune rewards without a code change.
    /// </summary>
    [CreateAssetMenu(fileName = "DailyRewards", menuName = "Drift King/Daily Reward Table", order = 5)]
    public class DailyRewardData : ScriptableObject
    {
        [SerializeField] private DailyRewardEntry[] _days = new DailyRewardEntry[7];

        public int CycleLength => _days.Length;

        public DailyRewardEntry GetReward(int dayIndexZeroBased)
        {
            if (_days.Length == 0)
                return default;
            int index = ((dayIndexZeroBased % _days.Length) + _days.Length) % _days.Length;
            return _days[index];
        }
    }
}
