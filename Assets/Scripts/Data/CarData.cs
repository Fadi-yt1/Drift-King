using UnityEngine;

namespace DriftKing.Data
{
    /// <summary>
    /// Immutable design-time definition of a car. Authored as a ScriptableObject
    /// asset in the Unity Editor so designers can balance the garage without
    /// touching code. Runtime mutable state (owned? upgrade levels) lives in
    /// the save file, never here.
    /// </summary>
    [CreateAssetMenu(fileName = "Car_", menuName = "Drift King/Car Data", order = 0)]
    public class CarData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Stable unique id. NEVER change after release - it is the save key.")]
        [SerializeField] private string _id = "car_000";
        [SerializeField] private string _displayName = "Drift Machine";
        [TextArea] [SerializeField] private string _description;
        [SerializeField] private CarRarity _rarity = CarRarity.Common;

        [Header("Presentation")]
        [SerializeField] private GameObject _prefab;
        [SerializeField] private Sprite _thumbnail;

        [Header("Economy")]
        [Tooltip("Price in coins. 0 means owned by default (starter car).")]
        [SerializeField] private long _priceCoins = 0;
        [SerializeField] private bool _ownedByDefault;

        [Header("Base Stats (0-100 design scale)")]
        [Range(0, 100)] [SerializeField] private float _topSpeed = 60f;
        [Range(0, 100)] [SerializeField] private float _acceleration = 60f;
        [Range(0, 100)] [SerializeField] private float _handling = 60f;
        [Range(0, 100)] [SerializeField] private float _driftControl = 60f;

        [Header("Physics Mapping")]
        [Tooltip("Real top speed in km/h that a stat value of 100 maps to.")]
        [SerializeField] private float _maxTopSpeedKmh = 280f;
        [Tooltip("Engine torque applied at full throttle (Nm).")]
        [SerializeField] private float _baseMotorTorque = 1500f;
        [Tooltip("Mass of the chassis in kg.")]
        [SerializeField] private float _mass = 1300f;

        public string Id => _id;
        public string DisplayName => _displayName;
        public string Description => _description;
        public CarRarity Rarity => _rarity;
        public GameObject Prefab => _prefab;
        public Sprite Thumbnail => _thumbnail;
        public long PriceCoins => _priceCoins;
        public bool OwnedByDefault => _ownedByDefault;

        public float TopSpeed => _topSpeed;
        public float Acceleration => _acceleration;
        public float Handling => _handling;
        public float DriftControl => _driftControl;

        public float MaxTopSpeedKmh => _maxTopSpeedKmh;
        public float BaseMotorTorque => _baseMotorTorque;
        public float Mass => _mass;

        /// <summary>Convenience for shop sorting / rough power rating.</summary>
        public float OverallRating => (_topSpeed + _acceleration + _handling + _driftControl) * 0.25f;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(_id))
                _id = name.ToLowerInvariant().Replace(' ', '_');
        }
#endif
    }
}
