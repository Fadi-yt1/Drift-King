using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DriftKing.Core;

namespace DriftKing.UI
{
    /// <summary>
    /// Pause overlay shown during a run. Resume continues the run; Restart
    /// reloads the track; Quit returns to the main menu. Uses unscaled-time
    /// safe operations because the run sets Time.timeScale to 0 while paused.
    /// </summary>
    public class PauseMenuUI : UIScreen
    {
        [SerializeField] private RunController _run;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private string _mainMenuScene = "MainMenu";

        protected override void Awake()
        {
            base.Awake();
            if (_resumeButton != null) _resumeButton.onClick.AddListener(OnResume);
            if (_restartButton != null) _restartButton.onClick.AddListener(OnRestart);
            if (_quitButton != null) _quitButton.onClick.AddListener(OnQuit);
        }

        private void OnResume()
        {
            Hide();
            _run.Resume();
        }

        private void OnRestart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void OnQuit()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(_mainMenuScene);
        }
    }
}
