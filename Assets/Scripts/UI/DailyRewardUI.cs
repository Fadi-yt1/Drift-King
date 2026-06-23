using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DriftKing.Data;
using DriftKing.DailyRewards;
using DriftKing.Audio;

namespace DriftKing.UI
{
    /// <summary>
    /// Daily reward screen showing the 7-day cycle. Highlights the day that can
    /// be claimed now, greys out already-claimed days and shows future days.
    /// The Claim button is enabled only when today's reward is available.
    /// </summary>
    public class DailyRewardUI : UIScreen
    {
        [SerializeField] private Transform _dayRoot;
        [SerializeField] private DailyRewardDayItem _dayPrefab;
        [SerializeField] private Button _claimButton;
        [SerializeField] private TextMeshProUGUI _statusLabel;

        private readonly List<DailyRewardDayItem> _items = new List<DailyRewardDayItem>();

        protected override void Awake()
        {
            base.Awake();
            if (_claimButton != null) _claimButton.onClick.AddListener(OnClaim);
        }

        protected override void OnShown() => Rebuild();

        private void Rebuild()
        {
            foreach (var item in _items) Destroy(item.gameObject);
            _items.Clear();

            var manager = DailyRewardManager.Instance;
            int claimableIndex = manager.GetCurrentDayIndex();
            var state = manager.GetState();
            bool canClaim = state == DailyClaimState.Available;

            for (int i = 0; i < manager.CycleLength; i++)
            {
                var reward = manager.PreviewReward(i);
                var item = Instantiate(_dayPrefab, _dayRoot);

                DayStatus status;
                if (i < claimableIndex) status = DayStatus.Claimed;
                else if (i == claimableIndex && canClaim) status = DayStatus.Claimable;
                else status = DayStatus.Locked;

                item.Bind(i + 1, reward, status);
                _items.Add(item);
            }

            if (_claimButton != null) _claimButton.interactable = canClaim;
            if (_statusLabel != null)
                _statusLabel.text = canClaim ? "Reward ready!" : "Come back tomorrow";
        }

        private void OnClaim()
        {
            if (DailyRewardManager.Instance.TryClaim(out _))
            {
                if (AudioManager.Exists) AudioManager.Instance.PlaySfx(SfxId.Reward);
                Rebuild();
            }
        }
    }
}
