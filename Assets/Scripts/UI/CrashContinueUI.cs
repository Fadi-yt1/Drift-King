using UnityEngine;
using UnityEngine.UI;
using DriftKing.Core;
using DriftKing.Ads;
using DriftKing.Utilities;

namespace DriftKing.UI
{
    /// <summary>
    /// Shown when the car crashes. Offers a one-time rewarded-ad "Continue"
    /// that respawns the car and resumes the run; otherwise the player can end
    /// the run and see results.
    /// </summary>
    public class CrashContinueUI : UIScreen
    {
        [SerializeField] private RunController _run;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _endRunButton;

        protected override void Awake()
        {
            base.Awake();
            if (_continueButton != null) _continueButton.onClick.AddListener(OnContinue);
            if (_endRunButton != null) _endRunButton.onClick.AddListener(OnEndRun);
        }

        private void OnEnable() => EventBus.Subscribe<CarCrashed>(OnCrashed);
        private void OnDisable() => EventBus.Unsubscribe<CarCrashed>(OnCrashed);

        private void OnCrashed(CarCrashed _)
        {
            if (_continueButton != null)
                _continueButton.gameObject.SetActive(_run.CanContinue);
            Show();
        }

        private void OnContinue()
        {
            if (!AdManager.Exists) { ResumeRun(); return; }
            AdManager.Instance.ShowContinueAfterCrash(onReward: ResumeRun);
        }

        private void ResumeRun()
        {
            Hide();
            _run.ContinueAfterCrash();
        }

        private void OnEndRun()
        {
            Hide();
            _run.FinishRun();
        }
    }
}
