using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DriftKing.Core;
using DriftKing.Ads;

namespace DriftKing.UI
{
    /// <summary>
    /// End-of-run summary. Shows final score and coins earned and offers a
    /// rewarded-ad "Double Coins" button plus Retry / Menu. Subscribes to the
    /// run's finished event so it appears automatically.
    /// </summary>
    public class RunResultUI : UIScreen
    {
        [SerializeField] private RunController _run;
        [SerializeField] private TextMeshProUGUI _scoreLabel;
        [SerializeField] private TextMeshProUGUI _coinsLabel;
        [SerializeField] private TextMeshProUGUI _driftDistanceLabel;
        [SerializeField] private Button _doubleCoinsButton;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _menuButton;
        [SerializeField] private string _mainMenuScene = "MainMenu";

        private RunSummary _summary;
        private bool _doubledClaimed;

        protected override void Awake()
        {
            base.Awake();
            if (_doubleCoinsButton != null) _doubleCoinsButton.onClick.AddListener(OnDoubleCoins);
            if (_retryButton != null) _retryButton.onClick.AddListener(OnRetry);
            if (_menuButton != null) _menuButton.onClick.AddListener(OnMenu);
        }

        private void OnEnable()
        {
            if (_run != null) _run.OnRunFinished += HandleRunFinished;
        }

        private void OnDisable()
        {
            if (_run != null) _run.OnRunFinished -= HandleRunFinished;
        }

        private void HandleRunFinished(RunSummary summary)
        {
            _summary = summary;
            _doubledClaimed = false;
            if (_scoreLabel != null) _scoreLabel.text = summary.score.ToString("N0");
            if (_coinsLabel != null) _coinsLabel.text = summary.coins.ToString("N0");
            if (_driftDistanceLabel != null)
                _driftDistanceLabel.text = $"{summary.driftDistance:N0} m";
            if (_doubleCoinsButton != null) _doubleCoinsButton.interactable = true;
            Show();
        }

        private void OnDoubleCoins()
        {
            if (_doubledClaimed || !AdManager.Exists) return;
            AdManager.Instance.ShowDoubleCoins(
                onReward: () =>
                {
                    _doubledClaimed = true;
                    _run.GrantDoubleCoins(_summary.coins);
                    if (_coinsLabel != null) _coinsLabel.text = (_summary.coins * 2).ToString("N0");
                    if (_doubleCoinsButton != null) _doubleCoinsButton.interactable = false;
                });
        }

        private void OnRetry() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        private void OnMenu() => SceneManager.LoadScene(_mainMenuScene);
    }
}
