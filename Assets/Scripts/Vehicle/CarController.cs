using UnityEngine;
using DriftKing.Garage;
using DriftKing.Utilities;

namespace DriftKing.Vehicle
{
    /// <summary>
    /// Realistic WheelCollider-based car controller tuned for arcade drifting.
    /// Stats come from <see cref="GarageManager.GetEffectiveStats"/> so engine,
    /// turbo, tire, brake and suspension upgrades all change real handling.
    ///
    /// Drift behaviour is achieved by reducing rear-wheel sideways friction
    /// while the handbrake is held or while steering hard at speed, then
    /// measuring the slip angle for the scoring system.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class CarController : MonoBehaviour
    {
        [Header("Wheels (FL, FR, RL, RR)")]
        [SerializeField] private WheelCollider _frontLeft;
        [SerializeField] private WheelCollider _frontRight;
        [SerializeField] private WheelCollider _rearLeft;
        [SerializeField] private WheelCollider _rearRight;

        [Header("Wheel Meshes")]
        [SerializeField] private Transform _frontLeftMesh;
        [SerializeField] private Transform _frontRightMesh;
        [SerializeField] private Transform _rearLeftMesh;
        [SerializeField] private Transform _rearRightMesh;

        [Header("Steering / Drift")]
        [SerializeField] private float _maxSteerAngle = 30f;
        [SerializeField] private float _driftSidewaysStiffness = 0.55f;
        [SerializeField] private float _gripSidewaysStiffness = 1.6f;
        [SerializeField] private float _downforce = 50f;

        [Header("References")]
        [SerializeField] private CarInputHandler _input;

        private Rigidbody _rb;
        private CarRuntimeStats _stats;
        private WheelFrictionCurve _rearBaseFriction;

        public float SpeedKmh => _rb != null ? _rb.linearVelocity.magnitude * 3.6f : 0f;
        public bool IsGrounded { get; private set; }

        /// <summary>Slip/drift angle in degrees between facing and velocity.</summary>
        public float DriftAngle { get; private set; }

        /// <summary>True when the car is sliding enough to count as a drift.</summary>
        public bool IsDrifting { get; private set; }

        private const float DriftAngleThreshold = 12f;
        private const float DriftMinSpeedKmh = 25f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            if (_input == null)
                _input = GetComponent<CarInputHandler>();
            _rearBaseFriction = _rearLeft.sidewaysFriction;
        }

        /// <summary>Applies the selected/upgraded stats. Call when a run begins.</summary>
        public void ApplyStats(CarRuntimeStats stats)
        {
            _stats = stats;
            _rb.mass = Mathf.Max(500f, stats.mass);
            _rb.centerOfMass = new Vector3(0f, -0.3f, 0f); // keep it planted
        }

        private void FixedUpdate()
        {
            if (_input == null)
                return;

            ApplyMotor();
            ApplySteering();
            ApplyBraking();
            ApplyDriftFriction();
            ApplyDownforce();
            UpdateDriftState();
        }

        private void Update()
        {
            SyncWheelMesh(_frontLeft, _frontLeftMesh);
            SyncWheelMesh(_frontRight, _frontRightMesh);
            SyncWheelMesh(_rearLeft, _rearLeftMesh);
            SyncWheelMesh(_rearRight, _rearRightMesh);
        }

        private void ApplyMotor()
        {
            float throttle = _input.Throttle;
            bool overTopSpeed = SpeedKmh >= _stats.topSpeedKmh;
            float torque = (overTopSpeed && throttle > 0f) ? 0f : throttle * _stats.motorTorque;

            // Rear-wheel drive feels better for drifting.
            _rearLeft.motorTorque = torque;
            _rearRight.motorTorque = torque;
        }

        private void ApplySteering()
        {
            // Speed-sensitive steering keeps high-speed control while allowing
            // sharp low-speed turn-in. Suspension/handling widens the window.
            float speedFactor = Mathf.Clamp01(SpeedKmh / 140f);
            float steerLimit = Mathf.Lerp(_maxSteerAngle, _maxSteerAngle * 0.45f, speedFactor);
            steerLimit *= Mathf.Lerp(0.85f, 1.15f, _stats.handling01);

            float steer = _input.Steer * steerLimit;
            _frontLeft.steerAngle = steer;
            _frontRight.steerAngle = steer;
        }

        private void ApplyBraking()
        {
            bool braking = _input.Throttle < -0.05f && Vector3.Dot(_rb.linearVelocity, transform.forward) > 1f;
            float brake = braking ? _stats.brakeForce : 0f;

            _frontLeft.brakeTorque = brake;
            _frontRight.brakeTorque = brake;
            _rearLeft.brakeTorque = brake * 0.6f;
            _rearRight.brakeTorque = brake * 0.6f;
        }

        private void ApplyDriftFriction()
        {
            // Lower rear sideways grip when handbrake is held or when steering
            // hard at speed -> the car breaks traction and slides.
            bool wantDrift = _input.Handbrake ||
                             (Mathf.Abs(_input.Steer) > 0.6f && SpeedKmh > 45f);

            float targetStiffness = wantDrift
                ? Mathf.Lerp(_driftSidewaysStiffness * 0.7f, _driftSidewaysStiffness, _stats.driftControl01)
                : Mathf.Lerp(_gripSidewaysStiffness * 0.85f, _gripSidewaysStiffness, _stats.grip01);

            var friction = _rearBaseFriction;
            friction.stiffness = targetStiffness;
            _rearLeft.sidewaysFriction = friction;
            _rearRight.sidewaysFriction = friction;

            if (_input.Handbrake)
            {
                _rearLeft.brakeTorque = Mathf.Max(_rearLeft.brakeTorque, _stats.brakeForce * 0.25f);
                _rearRight.brakeTorque = Mathf.Max(_rearRight.brakeTorque, _stats.brakeForce * 0.25f);
            }
        }

        private void ApplyDownforce()
        {
            if (IsGrounded)
                _rb.AddForce(-transform.up * _downforce * _rb.linearVelocity.magnitude);
        }

        private void UpdateDriftState()
        {
            IsGrounded = _frontLeft.isGrounded || _rearLeft.isGrounded ||
                         _frontRight.isGrounded || _rearRight.isGrounded;

            Vector3 velocity = _rb.linearVelocity;
            velocity.y = 0f;

            if (velocity.sqrMagnitude < 0.5f)
            {
                DriftAngle = 0f;
                IsDrifting = false;
                return;
            }

            float angle = Vector3.Angle(transform.forward, velocity.normalized);
            // Ignore reversing (angle near 180) as drift.
            DriftAngle = angle > 90f ? 0f : angle;

            IsDrifting = IsGrounded &&
                         DriftAngle >= DriftAngleThreshold &&
                         SpeedKmh >= DriftMinSpeedKmh;
        }

        private static void SyncWheelMesh(WheelCollider collider, Transform mesh)
        {
            if (collider == null || mesh == null)
                return;
            collider.GetWorldPose(out var pos, out var rot);
            mesh.SetPositionAndRotation(pos, rot);
        }

        /// <summary>Hard reset used by "continue after crash" and respawn.</summary>
        public void ResetVelocity()
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        public Rigidbody Body => _rb;
    }
}
