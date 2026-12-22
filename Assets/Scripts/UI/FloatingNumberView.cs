using System;
using TMPro;
using UnityEngine;

namespace Verity.UI
{
    public sealed class FloatingNumberView : MonoBehaviour, IPooledView
    {
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private CanvasGroup canvasGroup;

        private bool active;
        private float elapsed;
        private float lifetime = 1f;
        private float riseDistance;
        private Vector2 startPosition;

        public RectTransform Root => (RectTransform)transform;

        public event Action<IPooledView> Released;

        public void Show(Vector2 localPosition, string text, Color color, float lifetime, float riseDistance)
        {
            this.lifetime = Mathf.Max(0.05f, lifetime);
            this.riseDistance = riseDistance;
            startPosition = localPosition;
            elapsed = 0f;
            active = true;

            Root.anchoredPosition = startPosition;
            if (label != null)
            {
                label.text = text;
                label.color = color;
            }

            SetAlpha(1f);
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
        }

        public void Hide()
        {
            active = false;
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!active)
            {
                return;
            }

            elapsed += Time.unscaledDeltaTime;
            float t = lifetime > 0f ? elapsed / lifetime : 1f;
            if (t >= 1f)
            {
                Hide();
                Released?.Invoke(this);
                return;
            }

            Root.anchoredPosition = startPosition + Vector2.up * (riseDistance * t);
            SetAlpha(t < 0.5f ? 1f : 1f - (t - 0.5f) / 0.5f);
        }

        private void SetAlpha(float alpha)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = alpha;
            }
            else if (label != null)
            {
                Color color = label.color;
                color.a = alpha;
                label.color = color;
            }
        }
    }
}
