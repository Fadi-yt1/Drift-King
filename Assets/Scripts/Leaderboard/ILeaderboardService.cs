using System;

namespace DriftKing.Leaderboard
{
    /// <summary>
    /// Platform-agnostic leaderboard / achievements contract. A local
    /// implementation ships first; a Google Play Games Services implementation
    /// can be dropped in later behind this same interface with zero changes to
    /// game code.
    /// </summary>
    public interface ILeaderboardService
    {
        bool IsAuthenticated { get; }

        /// <summary>Sign the player in (silent on Play Games, no-op locally).</summary>
        void Authenticate(Action<bool> onComplete = null);

        /// <summary>Submit a high score to the named leaderboard.</summary>
        void SubmitScore(string leaderboardId, long score);

        /// <summary>Unlock a platform achievement by its platform id.</summary>
        void UnlockAchievement(string achievementId);

        /// <summary>Open the native leaderboard UI (if available).</summary>
        void ShowLeaderboardUI(string leaderboardId = null);

        /// <summary>Open the native achievements UI (if available).</summary>
        void ShowAchievementsUI();
    }
}
