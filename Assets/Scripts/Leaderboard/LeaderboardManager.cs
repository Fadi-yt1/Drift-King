using UnityEngine;
using DriftKing.Core;

namespace DriftKing.Leaderboard
{
    /// <summary>
    /// Facade over whichever <see cref="ILeaderboardService"/> is active. Game
    /// code calls <c>LeaderboardManager.Instance.SubmitHighScore(...)</c> and
    /// never needs to know whether it is talking to PlayerPrefs or Google Play
    /// Games Services.
    ///
    /// To go live with Play Games:
    ///   1. Import the Google Play Games plugin for Unity.
    ///   2. Add a PlayGamesLeaderboardService : ILeaderboardService.
    ///   3. Set _service to it inside OnSingletonAwake (guarded by a define).
    /// </summary>
    public class LeaderboardManager : MonoSingleton<LeaderboardManager>
    {
        [Header("Leaderboard Ids")]
        [SerializeField] private string _highScoreBoardId = "CgkI_drift_highscore";

        private ILeaderboardService _service;

        public bool IsAuthenticated => _service != null && _service.IsAuthenticated;

        protected override void OnSingletonAwake()
        {
            // Default to the local service. A Play Games service can be assigned
            // here behind a DRIFTKING_PLAYGAMES scripting define.
            _service = new LocalLeaderboardService();
            _service.Authenticate();
        }

        public void SubmitHighScore(long score) => _service?.SubmitScore(_highScoreBoardId, score);

        public void ReportAchievement(string platformAchievementId)
        {
            if (!string.IsNullOrEmpty(platformAchievementId))
                _service?.UnlockAchievement(platformAchievementId);
        }

        public void ShowLeaderboard() => _service?.ShowLeaderboardUI(_highScoreBoardId);
        public void ShowAchievements() => _service?.ShowAchievementsUI();
    }
}
