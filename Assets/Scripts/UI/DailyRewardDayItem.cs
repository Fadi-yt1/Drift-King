using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DriftKing.Data;

namespace DriftKing.UI
{
    public enum DayStatus { Claimed, Claimable, Locked }

    /// <summary>One day tile in the 7-day reward strip.</summary>
    public class DailyRewardDayItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _dayLabel;
        [SerializeField] private TextMeshProUGUI _amountLabel;
        [SerializeField] private Image _icon;
        [SerializeField] private GameObject _claimedTick;
        [SerializeField] private GameObject _highlight;
        [SerializeField] private CanvasGroup _group;

        public void Bind(int dayNumber, DailyRewardEntry reward, DayStatus status)
        {
            if (_dayLabel != null) _dayLabel.text = $"Day {dayNumber}";
            if (_amountLabel != null)
                _amountLabel.text = !string.IsNullOrEmpty(reward.carIdReward) ? "CAR" : reward.coins.ToString("N0");
            if (_icon != null && reward.icon != null) _icon.sprite = reward.icon;

            if (_claimedTick != null) _claimedTick.SetActive(status == DayStatus.Claimed);
            if (_highlight != null) _highlight.SetActive(status == DayStatus.Claimable);
            if (_group != null) _group.alpha = status == DayStatus.Locked ? 0.55f : 1f;
        }
    }
}
