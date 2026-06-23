using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DriftKing.Core;
using DriftKing.Economy;
using DriftKing.Garage;
using DriftKing.Ads;
using DriftKing.Utilities;

namespace DriftKing.UI
{
    /// <summary>
    /// Main menu screen: Play, Garage, Shop, Settings, Daily Rewards, plus the
    /// coin display, Rate Us and Privacy Policy links. Shows the banner ad
    /// (main-menu only per the design) while visible.
    /// </summary>
    public class MainMenuUI : UIScreen
    {
        [Header("Currency")]
        [SerializeField] private TextMeshProUGUI _coinLabel;

        [Header("Buttons")]
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _rateUsButton;
        [SerializeField] private Button _privacyButton;

        [Header("Links")]
        [SerializeField] private string _privacyPolicyUrl = "https://yourdomain.com/drift-king/privacy";
        [SerializeField] private string _storePageUrl = "market://details?id=com.yourstudio.driftking";

        protected override void Awake()
        {
            base.Awake();
            if (_playButton != null) _playButton.onClick.AddListener(OnPlay);
            if (_rateUsButton != null) _rateUsButton.onClick.AddListener(OnRateUs);
            if (_privacyButton != null) _privacyButton.onClick.AddListener(OnPrivacy);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<CoinsChanged>(OnCoinsChanged);
            RefreshCoins();
        }

        private void OnDisable() => EventBus.Unsubscribe<CoinsChanged>(OnCoinsChanged);

        protected override void OnShown()
        {
            RefreshCoins();
            if (AdManager.Exists) AdManager.Instance.ShowMenuBanner();
        }

        protected override void OnHidden()
        {
            if (AdManager.Exists) AdManager.Instance.HideMenuBanner();
        }

        private void OnCoinsChanged(CoinsChanged e) => SetCoinText(e.Total);

        private void RefreshCoins() => SetCoinText(CurrencyManager.Instance.Coins);

        private void SetCoinText(long coins)
        {
            if (_coinLabel != null)
                _coinLabel.text = coins.ToString("N0");
        }

        private void OnPlay()
        {
            var map = GarageManager.Instance.Database.GetMap(
                Save.SaveManager.Instance.Data.selectedMapId);
            string scene = map != null ? map.SceneName : "CityDrift";
            if (AdManager.Exists) AdManager.Instance.HideMenuBanner();
            SceneManager.LoadScene(scene);
        }

        private void OnRateUs() => Application.OpenURL(_storePageUrl);
        private void OnPrivacy() => Application.OpenURL(_privacyPolicyUrl);
    }
}
