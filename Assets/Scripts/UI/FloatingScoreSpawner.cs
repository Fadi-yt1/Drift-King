using UnityEngine;
using DriftKing.Utilities;

namespace DriftKing.UI
{
    /// <summary>
    /// Listens for scoring events and spawns pooled <see cref="ScorePopup"/>
    /// labels in the HUD - banked drift scores, near-miss bonuses and combo
    /// call-outs. Subscribing to the EventBus keeps it fully decoupled from the
    /// scoring system.
    /// </summary>
    [RequireComponent(typeof(ObjectPool))]
    public class FloatingScoreSpawner : MonoBehaviour
    {
        [SerializeField] private Camera _worldCamera;
        [SerializeField] private RectTransform _canvasRect;
        [SerializeField] private Color _scoreColor = new Color(1f, 0.92f, 0.3f);
        [SerializeField] private Color _nearMissColor = new Color(0.4f, 0.9f, 1f);

        private ObjectPool _pool;

        private void Awake() => _pool = GetComponent<ObjectPool>();

        private void OnEnable()
        {
            EventBus.Subscribe<DriftEnded>(OnDriftEnded);
            EventBus.Subscribe<NearMiss>(OnNearMiss);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<DriftEnded>(OnDriftEnded);
            EventBus.Unsubscribe<NearMiss>(OnNearMiss);
        }

        private void OnDriftEnded(DriftEnded e)
        {
            if (e.BankedScore <= 0) return;
            SpawnCentered($"+{e.BankedScore:N0}", _scoreColor);
        }

        private void OnNearMiss(NearMiss e)
        {
            SpawnAtWorld(e.WorldPosition, $"NEAR MISS +{e.Bonus:N0}", _nearMissColor);
        }

        private void SpawnCentered(string text, Color color)
        {
            var go = _pool.Get(Vector3.zero, Quaternion.identity);
            if (go == null) return;
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(_canvasRect, false);
            rect.anchoredPosition = new Vector2(0f, 60f);
            go.GetComponent<ScorePopup>().Play(text, color, _pool.Release);
        }

        private void SpawnAtWorld(Vector3 worldPos, string text, Color color)
        {
            if (_worldCamera == null) { SpawnCentered(text, color); return; }

            Vector3 screen = _worldCamera.WorldToScreenPoint(worldPos);
            if (screen.z < 0f) return;

            var go = _pool.Get(Vector3.zero, Quaternion.identity);
            if (go == null) return;
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(_canvasRect, false);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRect, screen, null, out var local);
            rect.anchoredPosition = local;
            go.GetComponent<ScorePopup>().Play(text, color, _pool.Release);
        }
    }
}
