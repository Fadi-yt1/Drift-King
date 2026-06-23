using System.Collections.Generic;
using UnityEngine;
using DriftKing.Achievements;

namespace DriftKing.UI
{
    /// <summary>
    /// Achievement screen. Lists all achievements with unlock state, progress
    /// and a claim button for their coin reward. Includes a button to open the
    /// native (Play Games) achievements UI once linked.
    /// </summary>
    public class AchievementUI : UIScreen
    {
        [SerializeField] private Transform _listRoot;
        [SerializeField] private AchievementListItem _itemPrefab;

        private readonly List<AchievementListItem> _items = new List<AchievementListItem>();

        protected override void OnShown() => Rebuild();

        private void Rebuild()
        {
            foreach (var item in _items) Destroy(item.gameObject);
            _items.Clear();

            var manager = AchievementManager.Instance;
            foreach (var ach in manager.AllAchievements)
            {
                var rec = manager.GetRecord(ach.Id);
                var item = Instantiate(_itemPrefab, _listRoot);
                item.Bind(ach, rec, manager.GetProgress01(ach), OnClaim);
                _items.Add(item);
            }
        }

        private void OnClaim(string achievementId)
        {
            if (AchievementManager.Instance.TryClaimReward(achievementId))
                Rebuild();
        }

        public void OpenPlayGamesUI() => Leaderboard.LeaderboardManager.Instance.ShowAchievements();
    }
}
