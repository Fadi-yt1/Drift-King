using UnityEngine;

namespace DriftKing.Vehicle
{
    /// <summary>
    /// Abstracts player input so the <see cref="CarController"/> never touches
    /// raw Input APIs directly (Single Responsibility / testability). Supports
    /// on-screen touch buttons (mobile) and keyboard (editor) via the same
    /// normalized -1..1 throttle / steer / handbrake values.
    /// </summary>
    public class CarInputHandler : MonoBehaviour
    {
        [Header("Tuning")]
        [SerializeField] private float _steerSmooth = 8f;

        // Values written by the on-screen UI buttons (mobile).
        private float _uiSteer;      // -1 left .. +1 right
        private float _uiThrottle;   // -1 reverse/brake .. +1 forward
        private bool _uiHandbrake;
        private bool _useUiInput;

        public float Steer { get; private set; }
        public float Throttle { get; private set; }
        public bool Handbrake { get; private set; }

        private float _smoothedSteer;

        private void Update()
        {
            float rawSteer;
            float rawThrottle;
            bool handbrake;

            if (_useUiInput)
            {
                rawSteer = _uiSteer;
                rawThrottle = _uiThrottle;
                handbrake = _uiHandbrake;
            }
            else
            {
                // Editor / keyboard fallback.
                rawSteer = Input.GetAxisRaw("Horizontal");
                rawThrottle = Input.GetAxisRaw("Vertical");
                handbrake = Input.GetKey(KeyCode.Space);
            }

            _smoothedSteer = Mathf.Lerp(_smoothedSteer, rawSteer, Time.deltaTime * _steerSmooth);
            Steer = _smoothedSteer;
            Throttle = rawThrottle;
            Handbrake = handbrake;
        }

        // ---- Called by the on-screen HUD buttons ----
        public void SetSteer(float value) { _uiSteer = Mathf.Clamp(value, -1f, 1f); _useUiInput = true; }
        public void SetThrottle(float value) { _uiThrottle = Mathf.Clamp(value, -1f, 1f); _useUiInput = true; }
        public void SetHandbrake(bool value) { _uiHandbrake = value; _useUiInput = true; }

        public void PressAccelerate() => SetThrottle(1f);
        public void PressBrake() => SetThrottle(-1f);
        public void ReleasePedals() => SetThrottle(0f);
        public void SteerLeftDown() => SetSteer(-1f);
        public void SteerRightDown() => SetSteer(1f);
        public void SteerRelease() => SetSteer(0f);
        public void HandbrakeDown() => SetHandbrake(true);
        public void HandbrakeUp() => SetHandbrake(false);
    }
}
