using System;

namespace DriftKing.Ads
{
    public enum RewardedPlacement { DoubleCoins, ContinueAfterCrash, BonusReward }

    /// <summary>
    /// Abstraction over an ad network so the rest of the game depends on an
    /// interface, not on the Google Mobile Ads SDK directly (Dependency
    /// Inversion). This lets us swap in a no-op provider for the Editor / CI
    /// and a real <c>AdMobProvider</c> on device without touching call sites.
    /// </summary>
    public interface IAdProvider
    {
        bool IsInitialized { get; }

        void Initialize(Action onComplete = null);

        // Banner (main menu only).
        void ShowBanner();
        void HideBanner();

        // Interstitial.
        bool IsInterstitialReady { get; }
        void LoadInterstitial();
        void ShowInterstitial(Action onClosed = null);

        // Rewarded.
        bool IsRewardedReady { get; }
        void LoadRewarded();
        /// <summary>onReward fires only if the user watched to completion.</summary>
        void ShowRewarded(RewardedPlacement placement, Action onReward, Action onClosed = null);
    }
}
