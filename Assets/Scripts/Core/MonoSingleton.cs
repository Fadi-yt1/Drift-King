using UnityEngine;

namespace DriftKing.Core
{
    /// <summary>
    /// Generic base class for MonoBehaviour singletons.
    /// Use only for true cross-scene managers (audio, save, ads, etc.).
    /// Avoid abusing singletons - prefer dependency injection / the EventBus
    /// for gameplay objects.
    /// </summary>
    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        private static T _instance;
        private static bool _isQuitting;
        private static readonly object Lock = new object();

        /// <summary>When true, the singleton survives scene loads.</summary>
        protected virtual bool Persistent => true;

        public static T Instance
        {
            get
            {
                if (_isQuitting)
                    return null;

                lock (Lock)
                {
                    if (_instance != null)
                        return _instance;

                    _instance = FindFirstObjectByType<T>();
                    if (_instance == null)
                    {
                        var go = new GameObject($"[{typeof(T).Name}]");
                        _instance = go.AddComponent<T>();
                    }

                    return _instance;
                }
            }
        }

        public static bool Exists => _instance != null && !_isQuitting;

        protected virtual void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = (T)this;
            if (Persistent && transform.parent == null)
                DontDestroyOnLoad(gameObject);

            OnSingletonAwake();
        }

        /// <summary>Override instead of Awake to add initialization logic.</summary>
        protected virtual void OnSingletonAwake() { }

        protected virtual void OnApplicationQuit() => _isQuitting = true;

        protected virtual void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }
    }
}
