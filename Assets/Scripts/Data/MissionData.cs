using UnityEngine;

namespace DriftKing.Data
{
    /// <summary>The trackable metric a mission watches.</summary>
    public enum MissionMetric
    {
        DriftDistanceMeters,   // "Drift 500 meters"
        ScoreEarned,           // "Earn 10,000 points"
        ReachComboMultiplier,  // "Reach combo x5"
        DistanceDrivenMeters,  // "Drive 5 km"
        NearMissCount,         // "Pull off 10 near misses"
        CoinsEarned            // "Earn 5,000 coins"
    }

    /// <summary>Design-time definition of a single mission objective.</summary>
    [CreateAssetMenu(fileName = "Mission_", menuName = "Drift King/Mission Data", order = 3)]
    public class MissionData : ScriptableObject
    {
        [SerializeField] private string _id = "mission_000";
        [SerializeField] private string _title = "Drift 500 meters";
        [TextArea] [SerializeField] private string _description;

        [Header("Objective")]
        [SerializeField] private MissionMetric _metric = MissionMetric.DriftDistanceMeters;
        [Tooltip("Target value the metric must reach to complete the mission.")]
        [SerializeField] private float _targetValue = 500f;
        [Tooltip("Whether progress accumulates across runs or resets each run.")]
        [SerializeField] private bool _accumulateAcrossRuns;

        [Header("Reward")]
        [SerializeField] private long _rewardCoins = 1000;

        public string Id => _id;
        public string Title => _title;
        public string Description => _description;
        public MissionMetric Metric => _metric;
        public float TargetValue => _targetValue;
        public bool AccumulateAcrossRuns => _accumulateAcrossRuns;
        public long RewardCoins => _rewardCoins;
    }
}
