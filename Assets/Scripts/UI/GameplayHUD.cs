using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DriftKing.Core;
using DriftKing.Vehicle;
using DriftKing.Utilities;

namespace DriftKing.UI
{
    /// <summary>
    /// In-game heads-up display: live drift score + multiplier, current
    /// pending-drift readout, speedometer, run timer and the touch driving
    /// controls. Reads live values from the EventBus and the RunController.
    /// </summary>
    public class GameplayHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RunController _run;
        [SerializeField] private CarInputHandler _input;

        [Header("Score")]
        [SerializeField] private TextMeshProUGUI _scoreLabel;
        [SerializeField] private TextMeshProUGUI _multiplierLabel;
        [SerializeField] private TextMeshProUGUI _pendingLabel;
        [SerializeField] private GameObject _driftBanner;

        [Header("Telemetry")]
        [SerializeField] private TextMeshProUGUI _speedLabel;
        [SerializeField] private TextMeshProUGUI _timerLabel;

        [Header("Pause")]
        [SerializeField] private Button _pauseButton;
        [SerializeField] private PauseMenuUI _pauseMenu;

        private CarController _car;

        private void Awake()
        {
            if (_pauseButton != null) _pauseButton.onClick.AddListener(OnPause);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<DriftScoreChanged>(OnDriftScore);
            EventBus.Subscribe<ComboChanged>(OnCombo);
            EventBus.Subscribe<DriftEnded>(OnDriftEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<DriftScoreChanged>(OnDriftScore);
            EventBus.Unsubscribe<ComboChanged>(OnCombo);
            EventBus.Unsubscribe<DriftEnded>(OnDriftEnded);
        }

        private void Update()
        {
            if (_run == null) return;

            if (_scoreLabel != null)
                _scoreLabel.text = _run.CurrentScore.ToString("N0");

            if (_timerLabel != null)
            {
                int seconds = Mathf.CeilToInt(_run.TimeRemaining);
                _timerLabel.text = $"{seconds / 60:0}:{seconds % 60:00}";
            }

            if (_speedLabel != null)
            {
                if (_car == null) _car = FindFirstObjectByType<CarController>();
                if (_car != null) _speedLabel.text = $"{Mathf.RoundToInt(_car.SpeedKmh)} km/h";
            }
        }

        private void OnDriftScore(DriftScoreChanged e)
        {
            if (_pendingLabel != null) _pendingLabel.text = $"+{e.PendingScore:N0}";
            if (_driftBanner != null && !_driftBanner.activeSelf) _driftBanner.SetActive(true);
        }

        private void OnCombo(ComboChanged e)
        {
            if (_multiplierLabel != null) _multiplierLabel.text = $"x{e.Multiplier}";
        }

        private void OnDriftEnded(DriftEnded e)
        {
            if (_pendingLabel != null) _pendingLabel.text = string.Empty;
            if (_driftBanner != null) _driftBanner.SetActive(false);
        }

        private void OnPause()
        {
            _run.Pause();
            if (_pauseMenu != null) _pauseMenu.Show();
        }
    }
}
