using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DriftKing.Data;
using DriftKing.Save;

namespace DriftKing.UI
{
    /// <summary>Single achievement row: icon, title, progress, reward claim.</summary>
    public class AchievementListItem : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _description;
        [SerializeField] private TextMeshProUGUI _rewardLabel;
        [SerializeField] private Slider _progressBar;
        [SerializeField] private GameObject _lockedOverlay;
        [SerializeField] private Button _claimButton;

        private string _id;
        private Action<string> _onClaim;

        private void Awake()
        {
            if (_claimButton != null)
                _claimButton.onClick.AddListener(() => _onClaim?.Invoke(_id));
        }

        public void Bind(AchievementData ach, AchievementRecord record, float progress01, Action<string> onClaim)
        {
            _id = ach.Id;
            _onClaim = onClaim;

            if (_icon != null && ach.Icon != null) _icon.sprite = ach.Icon;
            if (_title != null) _title.text = ach.Title;
            if (_description != null) _description.text = ach.Description;
            if (_rewardLabel != null) _rewardLabel.text = $"+{ach.RewardCoins:N0}";
            if (_progressBar != null) _progressBar.value = progress01;

            bool unlocked = record != null && record.unlocked;
            bool claimed = record != null && record.rewardClaimed;
            if (_lockedOverlay != null) _lockedOverlay.SetActive(!unlocked);
            if (_claimButton != null)
            {
                _claimButton.gameObject.SetActive(unlocked && !claimed);
                _claimButton.interactable = unlocked && !claimed;
            }
        }
    }
}
