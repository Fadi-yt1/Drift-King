using UnityEngine;
using DriftKing.Core;

namespace DriftKing.Vehicle
{
    /// <summary>
    /// Detects hard impacts and reports them to the <see cref="RunController"/>
    /// so the crash/continue flow can trigger. A relative-velocity threshold
    /// avoids treating gentle wall scrapes (which are part of drifting) as
    /// crashes.
    /// </summary>
    [RequireComponent(typeof(CarController))]
    public class CarCollisionReporter : MonoBehaviour
    {
        [SerializeField] private RunController _run;
        [Tooltip("Impact speed (m/s) above which a collision counts as a crash.")]
        [SerializeField] private float _crashImpulseThreshold = 9f;
        [SerializeField] private LayerMask _crashLayers = ~0;

        private void Awake()
        {
            if (_run == null)
                _run = FindFirstObjectByType<RunController>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_run == null)
                return;
            if ((_crashLayers.value & (1 << collision.gameObject.layer)) == 0)
                return;
            if (collision.relativeVelocity.magnitude >= _crashImpulseThreshold)
                _run.ReportCrash();
        }
    }
}
