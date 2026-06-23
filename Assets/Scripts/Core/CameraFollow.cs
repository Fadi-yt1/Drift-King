using UnityEngine;

namespace DriftKing.Core
{
    /// <summary>
    /// Smooth chase camera tuned for drifting: it trails the car, leans into
    /// the slide and pulls back slightly with speed for a sense of velocity.
    /// Uses FixedUpdate-friendly damping in LateUpdate to avoid jitter.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 3.2f, -6.5f);
        [SerializeField] private float _positionDamping = 8f;
        [SerializeField] private float _rotationDamping = 6f;
        [SerializeField] private float _lookAtHeight = 1.2f;
        [SerializeField] private float _speedZoom = 0.01f;

        private Rigidbody _targetBody;

        public void SetTarget(Transform target)
        {
            _target = target;
            _targetBody = target != null ? target.GetComponentInParent<Rigidbody>() : null;
        }

        private void LateUpdate()
        {
            if (_target == null)
                return;

            float speed = _targetBody != null ? _targetBody.linearVelocity.magnitude : 0f;
            Vector3 dynamicOffset = _offset + Vector3.back * speed * _speedZoom;

            Vector3 desiredPos = _target.TransformPoint(dynamicOffset);
            transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * _positionDamping);

            Vector3 lookTarget = _target.position + Vector3.up * _lookAtHeight;
            Quaternion desiredRot = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * _rotationDamping);
        }
    }
}
