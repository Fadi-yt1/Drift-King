using UnityEngine;

namespace DriftKing.UI
{
    /// <summary>
    /// Base class for a full-screen UI panel. Provides show/hide with an
    /// optional CanvasGroup fade so screens can be swapped consistently by the
    /// <see cref="UIManager"/>.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIScreen : MonoBehaviour
    {
        [SerializeField] private bool _hiddenOnAwake = true;

        protected CanvasGroup CanvasGroup { get; private set; }

        public bool IsVisible { get; private set; }

        protected virtual void Awake()
        {
            CanvasGroup = GetComponent<CanvasGroup>();
            if (_hiddenOnAwake)
                SetVisible(false, instant: true);
        }

        public virtual void Show()
        {
            SetVisible(true, instant: false);
            OnShown();
        }

        public virtual void Hide()
        {
            SetVisible(false, instant: false);
            OnHidden();
        }

        protected virtual void OnShown() { }
        protected virtual void OnHidden() { }

        private void SetVisible(bool visible, bool instant)
        {
            IsVisible = visible;
            gameObject.SetActive(visible);
            CanvasGroup.alpha = visible ? 1f : 0f;
            CanvasGroup.interactable = visible;
            CanvasGroup.blocksRaycasts = visible;
        }
    }
}
