using System;
using UnityEngine;
using DriftKing.Core;
using DriftKing.Save;

namespace DriftKing.Ads
{
    /// <summary>
    /// High-level ad orchestration: chooses the concrete provider, enforces the
    /// "interstitial every 3 runs" rule, applies cooldowns and exposes simple
    /// game-facing calls (e.g. <see cref="ShowDoubleCoins"/>). Game code never
    /// talks to AdMob directly - only to this manager.
    /// </summary>
    public class AdManager : MonoSingleton<AdManager>
    {
        [Header("Config")]
        [Tooltip("Use real AdMob provider on device builds; null provider in editor.")]
        [SerializeField] private bool _useAdMobOnDevice = true;
        [Tooltip("Show an interstitial after this many completed runs.")]
        [SerializeField] private int _interstitialEveryRuns = 3;
        [Tooltip("Minimum seconds between any two interstitials.")]
        [SerializeField] private float _interstitialCooldown = 60f;

        [Header("Ad Unit Ids (leave blank to use test ids)")]
        [SerializeField] private string _bannerId;
        [SerializeField] private string _interstitialId;
        [SerializeField] private string _rewardedId;

        private IAdProvider _provider;
        private float _lastInterstitialTime = -999f;

        public bool RewardedReady => _provider != null && _provider.IsRewardedReady;

        protected override void OnSingletonAwake()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            _provider = _useAdMobOnDevice
                ? new AdMobProvider(_bannerId, _interstitialId, _rewardedId)
                : (IAdProvider)new NullAdProvider();
#else
            _provider = new NullAdProvider();
#endif
            _provider.Initialize();
        }

        // ---- Banner: main menu only ----
        public void ShowMenuBanner() => _provider?.ShowBanner();
        public void HideMenuBanner() => _provider?.HideBanner();

        // ---- Interstitial: every N runs, with cooldown ----
        public void NotifyRunCompleted(Action onClosed = null)
        {
            var data = SaveManager.Instance.Data;
            data.runsSinceInterstitial++;

            bool dueByCount = data.runsSinceInterstitial >= _interstitialEveryRuns;
            bool offCooldown = Time.unscaledTime - _lastInterstitialTime >= _interstitialCooldown;

            if (dueByCount && offCooldown && _provider != null && _provider.IsInterstitialReady)
            {
                data.runsSinceInterstitial = 0;
                _lastInterstitialTime = Time.unscaledTime;
                SaveManager.Instance.Save();
                _provider.ShowInterstitial(onClosed);
            }
            else
            {
                SaveManager.Instance.Save();
                onClosed?.Invoke();
            }
        }

        // ---- Rewarded placements ----
        public void ShowDoubleCoins(Action onReward, Action onClosed = null) =>
            Show(RewardedPlacement.DoubleCoins, onReward, onClosed);

        public void ShowContinueAfterCrash(Action onReward, Action onClosed = null) =>
            Show(RewardedPlacement.ContinueAfterCrash, onReward, onClosed);

        public void ShowBonusReward(Action onReward, Action onClosed = null) =>
            Show(RewardedPlacement.BonusReward, onReward, onClosed);

        private void Show(RewardedPlacement placement, Action onReward, Action onClosed)
        {
            if (_provider == null)
            {
                onClosed?.Invoke();
                return;
            }
            _provider.ShowRewarded(placement, onReward, onClosed);
        }
    }
}
