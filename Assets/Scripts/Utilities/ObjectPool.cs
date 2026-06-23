using System.Collections.Generic;
using UnityEngine;

namespace DriftKing.Utilities
{
    /// <summary>
    /// Simple, allocation-friendly object pool for frequently spawned
    /// GameObjects such as score popups and tire-smoke bursts. Pooling is
    /// essential on low-end Android devices to avoid GC spikes that break
    /// the 60 FPS target.
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject _prefab;
        [SerializeField] private int _initialSize = 16;
        [SerializeField] private bool _expandable = true;

        private readonly Queue<GameObject> _available = new Queue<GameObject>();
        private Transform _root;

        public GameObject Prefab => _prefab;

        public void Initialize(GameObject prefab, int initialSize, bool expandable = true)
        {
            _prefab = prefab;
            _initialSize = initialSize;
            _expandable = expandable;
            Prewarm();
        }

        private void Awake()
        {
            _root = transform;
            if (_prefab != null && _available.Count == 0)
                Prewarm();
        }

        private void Prewarm()
        {
            for (int i = 0; i < _initialSize; i++)
                _available.Enqueue(CreateInstance());
        }

        private GameObject CreateInstance()
        {
            var go = Instantiate(_prefab, _root);
            go.SetActive(false);
            return go;
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            GameObject instance;
            if (_available.Count > 0)
                instance = _available.Dequeue();
            else if (_expandable)
                instance = CreateInstance();
            else
                return null;

            instance.transform.SetPositionAndRotation(position, rotation);
            instance.SetActive(true);
            return instance;
        }

        public void Release(GameObject instance)
        {
            if (instance == null)
                return;
            instance.SetActive(false);
            instance.transform.SetParent(_root, false);
            _available.Enqueue(instance);
        }
    }
}
