using System;
using UnityEngine;
using DriftKing.Core;
using DriftKing.Data;
using DriftKing.Economy;
using DriftKing.Garage;

namespace DriftKing.Shop
{
    public enum PurchaseResult { Success, AlreadyOwned, NotEnoughCoins, InvalidCar }

    /// <summary>
    /// Coin-based store front. Validates the purchase, spends coins and grants
    /// the car. Designed so an IAP (real-money) path could be added later behind
    /// the same <see cref="TryBuyCar"/> entry point.
    /// </summary>
    public class ShopManager : MonoSingleton<ShopManager>
    {
        public event Action<CarData> OnCarPurchased;

        private GameDatabase Database => GarageManager.Instance.Database;

        public PurchaseResult TryBuyCar(string carId)
        {
            var car = Database.GetCar(carId);
            if (car == null)
                return PurchaseResult.InvalidCar;

            if (GarageManager.Instance.IsOwned(carId))
                return PurchaseResult.AlreadyOwned;

            if (!CurrencyManager.Instance.CanAfford(car.PriceCoins))
                return PurchaseResult.NotEnoughCoins;

            if (!CurrencyManager.Instance.TrySpend(car.PriceCoins))
                return PurchaseResult.NotEnoughCoins;

            GarageManager.Instance.GrantCar(carId);
            OnCarPurchased?.Invoke(car);
            return PurchaseResult.Success;
        }

        public static Color RarityColor(CarRarity rarity) => rarity switch
        {
            CarRarity.Common => new Color(0.75f, 0.78f, 0.82f),
            CarRarity.Rare => new Color(0.27f, 0.59f, 0.96f),
            CarRarity.Epic => new Color(0.66f, 0.34f, 0.95f),
            CarRarity.Legendary => new Color(0.98f, 0.74f, 0.18f),
            _ => Color.white
        };
    }
}
