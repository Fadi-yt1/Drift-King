using System.Collections.Generic;
using UnityEngine;
using DriftKing.Core;
using DriftKing.Data;
using DriftKing.Save;

namespace DriftKing.Garage
{
    /// <summary>
    /// Tracks ownership and selection of cars. Resolves a car's *effective*
    /// stats by combining its base <see cref="CarData"/> with the player's
    /// purchased upgrade levels. The vehicle controller asks this manager for
    /// the tuned stats when a run starts.
    /// </summary>
    public class GarageManager : MonoSingleton<GarageManager>
    {
        [SerializeField] private GameDatabase _database;

        public GameDatabase Database => _database;

        protected override void OnSingletonAwake()
        {
            EnsureDefaults();
        }

        public void Initialize(GameDatabase database)
        {
            _database = database;
            EnsureDefaults();
        }

        /// <summary>Grants starter cars / maps the first time the game runs.</summary>
        private void EnsureDefaults()
        {
            if (_database == null)
                return;

            var data = SaveManager.Instance.Data;

            foreach (var car in _database.Cars)
            {
                if (car.OwnedByDefault && !data.ownedCarIds.Contains(car.Id))
                    data.ownedCarIds.Add(car.Id);
            }

            foreach (var map in _database.Maps)
            {
                if (map.UnlockedByDefault && !data.unlockedMapIds.Contains(map.Id))
                    data.unlockedMapIds.Add(map.Id);
            }

            if (string.IsNullOrEmpty(data.selectedCarId) || _database.GetCar(data.selectedCarId) == null)
            {
                if (data.ownedCarIds.Count > 0)
                    data.selectedCarId = data.ownedCarIds[0];
            }

            SaveManager.Instance.Save();
        }

        public bool IsOwned(string carId) => SaveManager.Instance.Data.ownedCarIds.Contains(carId);

        public CarData SelectedCar => _database.GetCar(SaveManager.Instance.Data.selectedCarId);

        public IReadOnlyList<CarData> AllCars => _database.Cars;

        public void GrantCar(string carId)
        {
            var data = SaveManager.Instance.Data;
            if (!data.ownedCarIds.Contains(carId))
            {
                data.ownedCarIds.Add(carId);
                SaveManager.Instance.Save();
            }
        }

        public bool SelectCar(string carId)
        {
            if (!IsOwned(carId))
                return false;
            SaveManager.Instance.Data.selectedCarId = carId;
            SaveManager.Instance.Save();
            return true;
        }

        /// <summary>
        /// Returns the upgraded runtime stats for a car by applying each
        /// upgrade type's multiplier to the matching base stat.
        /// </summary>
        public CarRuntimeStats GetEffectiveStats(string carId)
        {
            var car = _database.GetCar(carId);
            if (car == null)
                return default;

            var rec = SaveManager.Instance.Data.GetOrCreateUpgradeRecord(carId);

            float engineMul = MultiplierFor(UpgradeType.Engine, rec);
            float tireMul = MultiplierFor(UpgradeType.Tires, rec);
            float brakeMul = MultiplierFor(UpgradeType.Brakes, rec);
            float turboMul = MultiplierFor(UpgradeType.Turbo, rec);
            float suspMul = MultiplierFor(UpgradeType.Suspension, rec);

            return new CarRuntimeStats
            {
                topSpeedKmh = car.MaxTopSpeedKmh * (car.TopSpeed / 100f) * engineMul,
                motorTorque = car.BaseMotorTorque * turboMul,
                acceleration01 = Mathf.Clamp01(car.Acceleration / 100f * turboMul),
                handling01 = Mathf.Clamp01(car.Handling / 100f * suspMul),
                driftControl01 = Mathf.Clamp01(car.DriftControl / 100f * tireMul),
                grip01 = Mathf.Clamp01(car.Handling / 100f * tireMul),
                brakeForce = 3000f * brakeMul,
                mass = car.Mass
            };
        }

        private float MultiplierFor(UpgradeType type, CarUpgradeRecord rec)
        {
            var upgrade = _database.GetUpgrade(type);
            int level = rec.levels != null && (int)type < rec.levels.Length ? rec.levels[(int)type] : 0;
            return upgrade != null ? upgrade.GetMultiplierAtLevel(level) : 1f;
        }
    }

    /// <summary>Resolved, physics-ready stats handed to the car controller.</summary>
    public struct CarRuntimeStats
    {
        public float topSpeedKmh;
        public float motorTorque;
        public float acceleration01;
        public float handling01;
        public float driftControl01;
        public float grip01;
        public float brakeForce;
        public float mass;
    }
}
