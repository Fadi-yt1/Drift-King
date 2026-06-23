using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DriftKing.Data;
using DriftKing.Garage;
using DriftKing.Audio;

namespace DriftKing.UI
{
    /// <summary>
    /// Upgrade panel for the previewed car. Renders one row per upgrade type
    /// (Engine, Tires, Brakes, Turbo, Suspension) showing the 0-10 level and the
    /// next cost, and buys the next level through the UpgradeManager.
    /// </summary>
    public class UpgradeUI : MonoBehaviour
    {
        [System.Serializable]
        public struct Row
        {
            public UpgradeType type;
            public TextMeshProUGUI levelLabel;
            public TextMeshProUGUI costLabel;
            public Slider levelBar;
            public Button buyButton;
        }

        [SerializeField] private List<Row> _rows = new List<Row>();
        private CarData _car;

        private void Awake()
        {
            foreach (var row in _rows)
            {
                var captured = row.type;
                if (row.buyButton != null)
                    row.buyButton.onClick.AddListener(() => Buy(captured));
            }
        }

        public void Bind(CarData car)
        {
            _car = car;
            Refresh();
        }

        private void Refresh()
        {
            if (_car == null) return;
            var upgrades = UpgradeManager.Instance;

            foreach (var row in _rows)
            {
                int level = upgrades.GetLevel(_car.Id, row.type);
                bool maxed = upgrades.IsMaxed(_car.Id, row.type);

                if (row.levelLabel != null) row.levelLabel.text = $"Lv {level}/{UpgradeData.MaxLevel}";
                if (row.levelBar != null) row.levelBar.value = (float)level / UpgradeData.MaxLevel;
                if (row.costLabel != null)
                    row.costLabel.text = maxed ? "MAX" : upgrades.GetNextCost(_car.Id, row.type).ToString("N0");
                if (row.buyButton != null) row.buyButton.interactable = !maxed;
            }
        }

        private void Buy(UpgradeType type)
        {
            if (_car == null) return;
            bool ok = UpgradeManager.Instance.TryUpgrade(_car.Id, type);
            if (AudioManager.Exists)
                AudioManager.Instance.PlaySfx(ok ? SfxId.Purchase : SfxId.Error);
            Refresh();
        }
    }
}
