using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DriftKing.Data;
using DriftKing.Shop;

namespace DriftKing.UI
{
    /// <summary>
    /// Reusable row used in both the garage list and the shop grid. Displays the
    /// car name, thumbnail, rarity colour and either "owned"/price, and forwards
    /// clicks to its owner via a callback (no hard dependency on either screen).
    /// </summary>
    public class CarListItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameLabel;
        [SerializeField] private TextMeshProUGUI _statusLabel;
        [SerializeField] private Image _thumbnail;
        [SerializeField] private Image _rarityFrame;
        [SerializeField] private Button _button;

        private CarData _car;
        private Action<CarData> _onClick;

        public CarData Car => _car;

        private void Awake()
        {
            if (_button != null) _button.onClick.AddListener(() => _onClick?.Invoke(_car));
        }

        public void Bind(CarData car, bool owned, Action<CarData> onClick)
        {
            _car = car;
            _onClick = onClick;

            if (_nameLabel != null) _nameLabel.text = car.DisplayName;
            if (_thumbnail != null) _thumbnail.sprite = car.Thumbnail;
            if (_rarityFrame != null) _rarityFrame.color = ShopManager.RarityColor(car.Rarity);
            if (_statusLabel != null)
                _statusLabel.text = owned ? "OWNED"
                    : car.PriceCoins <= 0 ? "FREE"
                    : car.PriceCoins.ToString("N0");
        }
    }
}
