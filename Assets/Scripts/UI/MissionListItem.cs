using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DriftKing.Data;
using DriftKing.Save;

namespace DriftKing.UI
{
    /// <summary>Single mission row: title, description, progress and claim.</summary>
    public class MissionListItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _description;
        [SerializeField] private TextMeshProUGUI _rewardLabel;
        [SerializeField] private Slider _progressBar;
        [SerializeField] private Button _claimButton;
        [SerializeField] private GameObject _completedTick;

        private string _missionId;
        private Action<string> _onClaim;

        private void Awake()
        {
            if (_claimButton != null)
                _claimButton.onClick.AddListener(() => _onClaim?.Invoke(_missionId));
        }

        public void Bind(MissionData mission, MissionRecord record, Action<string> onClaim)
        {
            _missionId = mission.Id;
            _onClaim = onClaim;

            if (_title != null) _title.text = mission.Title;
            if (_description != null) _description.text = mission.Description;
            if (_rewardLabel != null) _rewardLabel.text = $"+{mission.RewardCoins:N0}";

            float progress01 = record != null ? Mathf.Clamp01(record.progress / mission.TargetValue) : 0f;
            if (_progressBar != null) _progressBar.value = progress01;

            bool completed = record != null && record.completed;
            bool claimed = record != null && record.rewardClaimed;
            if (_completedTick != null) _completedTick.SetActive(completed);
            if (_claimButton != null)
            {
                _claimButton.gameObject.SetActive(completed && !claimed);
                _claimButton.interactable = completed && !claimed;
            }
        }
    }
}
