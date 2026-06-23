using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DriftKing.Data;
using DriftKing.Economy;
using DriftKing.Garage;
using DriftKing.Shop;
using DriftKing.Audio;
using DriftKing.Utilities;

namespace DriftKing.UI
{
    /// <summary>
    /// Car shop screen. Lists every car with rarity colouring and price, lets
    /// the player buy with coins and reflects ownership immediately. Shows a
    /// short toast on insufficient funds.
    /// </summary>
    public class ShopUI : UIScreen
    {
        [SerializeField] private Transform _gridRoot;
        [SerializeField] private CarListItem _itemPrefab;
        [SerializeField] private TextMeshProUGUI _coinLabel;

        [Header("Detail / Buy")]
        [SerializeField] private TextMeshProUGUI _nameLabel;
        [SerializeField] private TextMeshProUGUI _rarityLabel;
        [SerializeField] private TextMeshProUGUI _priceLabel;
        [SerializeField] private Button _buyButton;
        [SerializeField] private GameObject _toast;
        [SerializeField] private TextMeshProUGUI _toastLabel;

        private readonly List<CarListItem> _items = new List<CarListItem>();
        private CarData _selected;

        protected override void Awake()
        {
            base.Awake();
            if (_buyButton != null) _buyButton.onClick.AddListener(OnBuy);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<CoinsChanged>(OnCoins);
            RefreshCoins();
        }

        private void OnDisable() => EventBus.Unsubscribe<CoinsChanged>(OnCoins);

        protected override void OnShown() => Rebuild();

        private void Rebuild()
        {
            foreach (var item in _items) Destroy(item.gameObject);
            _items.Clear();

            foreach (var car in GarageManager.Instance.AllCars)
            {
                var item = Instantiate(_itemPrefab, _gridRoot);
                item.Bind(car, GarageManager.Instance.IsOwned(car.Id), Select);
                _items.Add(item);
            }

            RefreshCoins();
            if (GarageManager.Instance.AllCars.Count > 0)
                Select(GarageManager.Instance.AllCars[0]);
        }

        private void Select(CarData car)
        {
            _selected = car;
            bool owned = GarageManager.Instance.IsOwned(car.Id);

            if (_nameLabel != null) _nameLabel.text = car.DisplayName;
            if (_rarityLabel != null)
            {
                _rarityLabel.text = car.Rarity.ToString().ToUpper();
                _rarityLabel.color = ShopManager.RarityColor(car.Rarity);
            }
            if (_priceLabel != null) _priceLabel.text = owned ? "OWNED" : car.PriceCoins.ToString("N0");
            if (_buyButton != null) _buyButton.interactable = !owned && CurrencyManager.Instance.CanAfford(car.PriceCoins);
        }

        private void OnBuy()
        {
            if (_selected == null) return;
            var result = ShopManager.Instance.TryBuyCar(_selected.Id);

            switch (result)
            {
                case PurchaseResult.Success:
                    if (AudioManager.Exists) AudioManager.Instance.PlaySfx(SfxId.Unlock);
                    ShowToast($"{_selected.DisplayName} unlocked!");
                    Rebuild();
                    Select(_selected);
                    break;
                case PurchaseResult.NotEnoughCoins:
                    if (AudioManager.Exists) AudioManager.Instance.PlaySfx(SfxId.Error);
                    ShowToast("Not enough coins");
                    break;
                case PurchaseResult.AlreadyOwned:
                    ShowToast("Already owned");
                    break;
            }
        }

        private void OnCoins(CoinsChanged e)
        {
            SetCoinText(e.Total);
            if (_selected != null) Select(_selected);
        }

        private void RefreshCoins() => SetCoinText(CurrencyManager.Instance.Coins);
        private void SetCoinText(long c) { if (_coinLabel != null) _coinLabel.text = c.ToString("N0"); }

        private void ShowToast(string msg)
        {
            if (_toast == null) return;
            if (_toastLabel != null) _toastLabel.text = msg;
            _toast.SetActive(true);
            CancelInvoke(nameof(HideToast));
            Invoke(nameof(HideToast), 1.6f);
        }

        private void HideToast() { if (_toast != null) _toast.SetActive(false); }
    }
}
