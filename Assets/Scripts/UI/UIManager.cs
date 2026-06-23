using System.Collections.Generic;
using UnityEngine;
using DriftKing.Audio;

namespace DriftKing.UI
{
    /// <summary>
    /// Lightweight screen router for the menu scene. Registers the known
    /// screens and shows one at a time. Gameplay HUD/pause are handled by their
    /// own components in the track scene, so this stays menu-focused.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private MainMenuUI _mainMenu;
        [SerializeField] private GarageUI _garage;
        [SerializeField] private ShopUI _shop;
        [SerializeField] private SettingsUI _settings;
        [SerializeField] private MissionUI _missions;
        [SerializeField] private AchievementUI _achievements;
        [SerializeField] private DailyRewardUI _dailyReward;

        private readonly List<UIScreen> _screens = new List<UIScreen>();
        private UIScreen _active;

        private void Awake()
        {
            Register(_mainMenu, _garage, _shop, _settings, _missions, _achievements, _dailyReward);
        }

        private void Start() => ShowMainMenu();

        private void Register(params UIScreen[] screens)
        {
            foreach (var s in screens)
                if (s != null) _screens.Add(s);
        }

        public void Show(UIScreen screen)
        {
            if (screen == null)
                return;
            if (AudioManager.Exists) AudioManager.Instance.PlayClick();

            foreach (var s in _screens)
                if (s != screen && s.IsVisible) s.Hide();

            screen.Show();
            _active = screen;
        }

        // Button hooks (wired in the inspector).
        public void ShowMainMenu() => Show(_mainMenu);
        public void ShowGarage() => Show(_garage);
        public void ShowShop() => Show(_shop);
        public void ShowSettings() => Show(_settings);
        public void ShowMissions() => Show(_missions);
        public void ShowAchievements() => Show(_achievements);
        public void ShowDailyReward() => Show(_dailyReward);
    }
}
