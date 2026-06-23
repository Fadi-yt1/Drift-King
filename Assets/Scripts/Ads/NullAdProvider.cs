using System;
using UnityEngine;

namespace DriftKing.Ads
{
    /// <summary>
    /// No-op ad provider used in the Editor, in CI, and as a safe fallback when
    /// the AdMob SDK is not present. Rewarded ads "succeed" instantly so reward
    /// flows can be tested without a live network.
    /// </summary>
    public class NullAdProvider : IAdProvider
    {
        public bool IsInitialized { get; private set; }
        public bool IsInterstitialReady => true;
        public bool IsRewardedReady => true;

        public void Initialize(Action onComplete = null)
        {
            IsInitialized = true;
            onComplete?.Invoke();
        }

        public void ShowBanner() => Debug.Log("[Ads:Null] ShowBanner");
        public void HideBanner() => Debug.Log("[Ads:Null] HideBanner");

        public void LoadInterstitial() { }
        public void ShowInterstitial(Action onClosed = null)
        {
            Debug.Log("[Ads:Null] Interstitial shown");
            onClosed?.Invoke();
        }

        public void LoadRewarded() { }
        public void ShowRewarded(RewardedPlacement placement, Action onReward, Action onClosed = null)
        {
            Debug.Log($"[Ads:Null] Rewarded ({placement}) -> granting reward");
            onReward?.Invoke();
            onClosed?.Invoke();
        }
    }
}
