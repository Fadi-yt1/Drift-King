using TMPro;
using UnityEngine;

namespace DriftKing.UI
{
    /// <summary>
    /// A single floating score / bonus label that rises and fades. Pooled by
    /// <see cref="FloatingScoreSpawner"/> to avoid runtime allocation. Operates
    /// in screen space; the spawner converts a world point to an anchored UI
    /// position.
    /// </summary>
    public class ScorePopup : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private float _lifetime = 1.1f;
        [SerializeField] private float _riseSpeed = 90f;
        [SerializeField] private AnimationCurve _alpha = AnimationCurve.EaseInOut(0, 1, 1, 0);

        private RectTransform _rect;
        private float _elapsed;
        private System.Action<GameObject> _onComplete;

        private void Awake() => _rect = GetComponent<RectTransform>();

        public void Play(string text, Color color, System.Action<GameObject> onComplete)
        {
            _label.text = text;
            _label.color = color;
            _elapsed = 0f;
            _onComplete = onComplete;
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            float t = _elapsed / _lifetime;

            _rect.anchoredPosition += Vector2.up * _riseSpeed * Time.unscaledDeltaTime;
            var c = _label.color;
            c.a = _alpha.Evaluate(t);
            _label.color = c;

            if (_elapsed >= _lifetime)
                _onComplete?.Invoke(gameObject);
        }
    }
}
