using System.Collections.Generic;
using UnityEngine;
using DriftKing.Data;
using DriftKing.Missions;
using DriftKing.Save;

namespace DriftKing.UI
{
    /// <summary>
    /// Mission screen. Lists every mission with its objective text, a progress
    /// bar and a Claim button for completed-but-unclaimed rewards.
    /// </summary>
    public class MissionUI : UIScreen
    {
        [SerializeField] private Transform _listRoot;
        [SerializeField] private MissionListItem _itemPrefab;

        private readonly List<MissionListItem> _items = new List<MissionListItem>();

        protected override void OnShown() => Rebuild();

        private void Rebuild()
        {
            foreach (var item in _items) Destroy(item.gameObject);
            _items.Clear();

            foreach (var mission in MissionManager.Instance.AllMissions)
            {
                var rec = MissionManager.Instance.GetRecord(mission.Id);
                var item = Instantiate(_itemPrefab, _listRoot);
                item.Bind(mission, rec, OnClaim);
                _items.Add(item);
            }
        }

        private void OnClaim(string missionId)
        {
            if (MissionManager.Instance.TryClaimReward(missionId))
                Rebuild();
        }
    }
}
