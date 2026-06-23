using System;
using UnityEngine;

namespace DriftKing.Leaderboard
{
    /// <summary>
    /// Offline stand-in for a real platform leaderboard. Stores the best score
    /// per board in PlayerPrefs so the feature works before Google Play Games
    /// Services is wired up. Swap for <c>PlayGamesLeaderboardService</c> later.
    /// </summary>
    public class LocalLeaderboardService : ILeaderboardService
    {
        private const string KeyPrefix = "lb_best_";

        public bool IsAuthenticated => true;

        public void Authenticate(Action<bool> onComplete = null) => onComplete?.Invoke(true);

        public void SubmitScore(string leaderboardId, long score)
        {
            string key = KeyPrefix + leaderboardId;
            long best = (long)PlayerPrefs.GetFloat(key, 0f);
            if (score > best)
            {
                PlayerPrefs.SetFloat(key, score);
                PlayerPrefs.Save();
            }
        }

        public long GetBest(string leaderboardId) =>
            (long)PlayerPrefs.GetFloat(KeyPrefix + leaderboardId, 0f);

        public void UnlockAchievement(string achievementId) =>
            Debug.Log($"[Leaderboard:Local] Achievement unlocked: {achievementId}");

        public void ShowLeaderboardUI(string leaderboardId = null) =>
            Debug.Log("[Leaderboard:Local] Native leaderboard UI not available offline.");

        public void ShowAchievementsUI() =>
            Debug.Log("[Leaderboard:Local] Native achievements UI not available offline.");
    }
}
