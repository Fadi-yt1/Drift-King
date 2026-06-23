using System;
using UnityEngine;
#if DRIFTKING_ADMOB
using GoogleMobileAds.Api;
#endif

namespace DriftKing.Ads
{
    /// <summary>
    /// Google AdMob implementation of <see cref="IAdProvider"/>.
    ///
    /// The whole Google Mobile Ads dependency is gated behind the
    /// <c>DRIFTKING_ADMOB</c> scripting define so the project compiles cleanly
    /// before the SDK is imported. To enable:
    ///   1. Import the Google Mobile Ads Unity plugin.
    ///   2. Add DRIFTKING_ADMOB to Player Settings &gt; Scripting Define Symbols.
    ///   3. Fill in the real ad unit ids below (test ids are provided).
    /// See Docs/AdMobSetupGuide.md for the full walkthrough.
    /// </summary>
    public class AdMobProvider : IAdProvider
    {
        // ---- Ad unit ids (replace with your own before release) ----
        // These are Google's official Android TEST ids.
        private const string TestBannerId = "ca-app-pub-3940256099942544/6300978111";
        private const string TestInterstitialId = "ca-app-pub-3940256099942544/1033173712";
        private const string TestRewardedId = "ca-app-pub-3940256099942544/5224354917";

        private readonly string _bannerId;
        private readonly string _interstitialId;
        private readonly string _rewardedId;

        public bool IsInitialized { get; private set; }

        public AdMobProvider(string bannerId = null, string interstitialId = null, string rewardedId = null)
        {
            _bannerId = string.IsNullOrEmpty(bannerId) ? TestBannerId : bannerId;
            _interstitialId = string.IsNullOrEmpty(interstitialId) ? TestInterstitialId : interstitialId;
            _rewardedId = string.IsNullOrEmpty(rewardedId) ? TestRewardedId : rewardedId;
        }

#if DRIFTKING_ADMOB
        private BannerView _banner;
        private InterstitialAd _interstitial;
        private RewardedAd _rewarded;

        public bool IsInterstitialReady => _interstitial != null;
        public bool IsRewardedReady => _rewarded != null && _rewarded.CanShowAd();

        public void Initialize(Action onComplete = null)
        {
            MobileAds.Initialize(_ =>
            {
                IsInitialized = true;
                LoadInterstitial();
                LoadRewarded();
                onComplete?.Invoke();
            });
        }

        public void ShowBanner()
        {
            _banner?.Destroy();
            _banner = new BannerView(_bannerId, AdSize.Banner, AdPosition.Bottom);
            _banner.LoadAd(new AdRequest());
        }

        public void HideBanner()
        {
            _banner?.Destroy();
            _banner = null;
        }

        public void LoadInterstitial()
        {
            InterstitialAd.Load(_interstitialId, new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null) return;
                _interstitial = ad;
                _interstitial.OnAdFullScreenContentClosed += () => { _interstitial = null; LoadInterstitial(); };
            });
        }

        public void ShowInterstitial(Action onClosed = null)
        {
            if (IsInterstitialReady)
            {
                _interstitial.OnAdFullScreenContentClosed += () => onClosed?.Invoke();
                _interstitial.Show();
            }
            else
            {
                onClosed?.Invoke();
                LoadInterstitial();
            }
        }

        public void LoadRewarded()
        {
            RewardedAd.Load(_rewardedId, new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null) return;
                _rewarded = ad;
                _rewarded.OnAdFullScreenContentClosed += () => { _rewarded = null; LoadRewarded(); };
            });
        }

        public void ShowRewarded(RewardedPlacement placement, Action onReward, Action onClosed = null)
        {
            if (IsRewardedReady)
            {
                _rewarded.Show(_ => onReward?.Invoke());
                _rewarded.OnAdFullScreenContentClosed += () => onClosed?.Invoke();
            }
            else
            {
                onClosed?.Invoke();
                LoadRewarded();
            }
        }
#else
        // Compiled when the AdMob SDK / define is absent. Behaves like a no-op
        // so calling code is identical on every platform.
        public bool IsInterstitialReady => false;
        public bool IsRewardedReady => false;

        public void Initialize(Action onComplete = null) { IsInitialized = true; onComplete?.Invoke(); }
        public void ShowBanner() { }
        public void HideBanner() { }
        public void LoadInterstitial() { }
        public void ShowInterstitial(Action onClosed = null) => onClosed?.Invoke();
        public void LoadRewarded() { }
        public void ShowRewarded(RewardedPlacement placement, Action onReward, Action onClosed = null)
        {
            // Without the SDK we do NOT auto-grant on device builds.
            onClosed?.Invoke();
        }
#endif
    }
}
