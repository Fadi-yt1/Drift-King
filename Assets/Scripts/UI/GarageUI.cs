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
    /// Garage screen: browse owned cars, view their stat bars (top speed,
    /// acceleration, handling, drift control), select the active car and open
    /// the upgrade panel. Car rows are spawned from a prefab into a scroll view.
    /// </summary>
    public class GarageUI : UIScreen
    {
        [Header("Car List")]
        [SerializeField] private Transform _listRoot;
        [SerializeField] private CarListItem _itemPrefab;

        [Header("Detail Panel")]
        [SerializeField] private TextMeshProUGUI _nameLabel;
        [SerializeField] private Image _thumbnail;
        [SerializeField] private Slider _topSpeedBar;
        [SerializeField] private Slider _accelerationBar;
        [SerializeField] private Slider _handlingBar;
        [SerializeField] private Slider _driftBar;
        [SerializeField] private Button _selectButton;
        [SerializeField] private UpgradeUI _upgradePanel;

        private readonly List<CarListItem> _items = new List<CarListItem>();
        private CarData _previewed;

        protected override void Awake()
        {
            base.Awake();
            if (_selectButton != null) _selectButton.onClick.AddListener(OnSelect);
        }

        protected override void OnShown() => Rebuild();

        private void Rebuild()
        {
            foreach (var item in _items) Destroy(item.gameObject);
            _items.Clear();

            foreach (var car in GarageManager.Instance.AllCars)
            {
                if (!GarageManager.Instance.IsOwned(car.Id))
                    continue;
                var item = Instantiate(_itemPrefab, _listRoot);
                item.Bind(car, owned: true, onClick: Preview);
                _items.Add(item);
            }

            Preview(GarageManager.Instance.SelectedCar);
        }

        private void Preview(CarData car)
        {
            if (car == null) return;
            _previewed = car;

            if (_nameLabel != null) _nameLabel.text = car.DisplayName;
            if (_thumbnail != null) _thumbnail.sprite = car.Thumbnail;
            SetBar(_topSpeedBar, car.TopSpeed);
            SetBar(_accelerationBar, car.Acceleration);
            SetBar(_handlingBar, car.Handling);
            SetBar(_driftBar, car.DriftControl);

            bool isSelected = GarageManager.Instance.SelectedCar != null &&
                              GarageManager.Instance.SelectedCar.Id == car.Id;
            if (_selectButton != null) _selectButton.interactable = !isSelected;
            if (_upgradePanel != null) _upgradePanel.Bind(car);
        }

        private static void SetBar(Slider bar, float value0to100)
        {
            if (bar != null) bar.value = value0to100 / 100f;
        }

        private void OnSelect()
        {
            if (_previewed == null) return;
            GarageManager.Instance.SelectCar(_previewed.Id);
            if (AudioManager.Exists) AudioManager.Instance.PlayClick();
            Preview(_previewed);
        }
    }
}
