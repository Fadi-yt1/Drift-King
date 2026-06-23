using UnityEngine;

namespace DriftKing.Data
{
    /// <summary>The metric an achievement tracks. Lifetime / cumulative values.</summary>
    public enum AchievementMetric
    {
        TotalDriftDistanceMeters,
        TotalScore,
        TotalCoinsEarned,
        TotalDistanceDrivenMeters,
        CarsOwned,
        MaxComboReached,
        MaxSingleDriftScore,
        MissionsCompleted,
        RunsCompleted,
        DailyRewardsClaimed,
        UpgradesPurchased,
        NearMissTotal
    }

    /// <summary>Design-time definition of an achievement.</summary>
    [CreateAssetMenu(fileName = "Achievement_", menuName = "Drift King/Achievement Data", order = 4)]
    public class AchievementData : ScriptableObject
    {
        [SerializeField] private string _id = "ach_000";
        [SerializeField] private string _title = "First Drift";
        [TextArea] [SerializeField] private string _description;
        [SerializeField] private Sprite _icon;

        [Header("Condition")]
        [SerializeField] private AchievementMetric _metric;
        [SerializeField] private float _targetValue = 1f;

        [Header("Reward")]
        [SerializeField] private long _rewardCoins = 500;

        [Header("Leaderboard")]
        [Tooltip("Optional Google Play Games achievement id for later linking.")]
        [SerializeField] private string _googlePlayId;

        public string Id => _id;
        public string Title => _title;
        public string Description => _description;
        public Sprite Icon => _icon;
        public AchievementMetric Metric => _metric;
        public float TargetValue => _targetValue;
        public long RewardCoins => _rewardCoins;
        public string GooglePlayId => _googlePlayId;
    }
}
