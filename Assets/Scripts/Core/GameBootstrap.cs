using UnityEngine;
using UnityEngine.SceneManagement;
using DriftKing.Data;
using DriftKing.Save;
using DriftKing.Settings;
using DriftKing.Garage;
using DriftKing.Missions;
using DriftKing.Achievements;
using DriftKing.DailyRewards;
using DriftKing.Audio;
using DriftKing.Ads;
using DriftKing.Leaderboard;

namespace DriftKing.Core
{
    /// <summary>
    /// Single composition root. Lives in a tiny "Boot" scene that loads first.
    /// It instantiates/initializes every persistent manager in the correct
    /// order and injects the shared <see cref="GameDatabase"/>, then loads the
    /// main menu. Centralising startup here keeps the managers free of hidden
    /// initialization-order coupling.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Content")]
        [SerializeField] private GameDatabase _database;

        [Header("Scenes")]
        [SerializeField] private string _mainMenuScene = "MainMenu";

        [Header("Manager Prefabs (optional - auto-created if null)")]
        [SerializeField] private AudioManager _audioManagerPrefab;

        private static bool _booted;

        private void Awake()
        {
            if (_booted)
            {
                Destroy(gameObject);
                return;
            }
            _booted = true;
            DontDestroyOnLoad(gameObject);

            Application.targetFrameRate = 60;
            Input.multiTouchEnabled = true;

            _database.BuildLookups();

            // Order matters: save first (everything reads it), then services.
            _ = SaveManager.Instance;
            _ = SettingsManager.Instance;
            if (_audioManagerPrefab != null && !AudioManager.Exists)
                Instantiate(_audioManagerPrefab);

            GarageManager.Instance.Initialize(_database);
            MissionManager.Instance.Initialize(_database);
            AchievementManager.Instance.Initialize(_database);
            DailyRewardManager.Instance.Initialize(_database);
            _ = AdManager.Instance;
            _ = LeaderboardManager.Instance;

            SettingsManager.Instance.ApplyAll();
        }

        private void Start()
        {
            if (AudioManager.Exists)
                AudioManager.Instance.PlayMenuMusic();
            SceneManager.LoadScene(_mainMenuScene);
        }
    }
}
