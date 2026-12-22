using System;
using UnityEngine;
using UnityEngine.UI;

namespace Verity.UI
{
    public sealed class AttackArrowView : MonoBehaviour, IPooledView
    {
        [SerializeField] private RectTransform shaft;
        [SerializeField] private Image shaftImage;
        [SerializeField] private RectTransform head;
        [SerializeField] private Image headImage;

        private RectTransform Rect => (RectTransform)transform;

        public event Action<IPooledView> Released;

        public void ReturnToPool()
        {
            Hide();
            Released?.Invoke(this);
        }

        public void ShowBetween(RectTransform fromRect, RectTransform toRect, Color color, float sideOffset, float edgeMargin)
        {
            RectTransform parentRect = transform.parent as RectTransform;
            if (parentRect == null || fromRect == null || toRect == null
                || !TryGetLocalPoint(parentRect, fromRect, out Vector2 from)
                || !TryGetLocalPoint(parentRect, toRect, out Vector2 to))
            {
                Hide();
                return;
            }

            Vector2 delta = to - from;
            float distance = delta.magnitude;
            if (distance < 1f)
            {
                Hide();
                return;
            }

            Vector2 direction = delta / distance;
            float fromExtent = RayRectExtent(SizeInParent(fromRect, parentRect), direction);
            float toExtent = RayRectExtent(SizeInParent(toRect, parentRect), direction);
            Vector2 offset = new Vector2(sideOffset, 0f);
            Vector2 start = from + direction * (fromExtent + edgeMargin) + offset;
            Vector2 tip = to - direction * (toExtent + edgeMargin) + offset;
            float tipDistance = Vector2.Distance(start, tip);
            if (tipDistance < 1f)
            {
                Hide();
                return;
            }

            float headWidth = head != null ? Mathf.Max(0f, head.sizeDelta.x) : 0f;
            float shaftLength = Mathf.Max(0f, tipDistance - headWidth * 0.5f);

            Rect.anchoredPosition = start;
            Rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

            if (shaft != null)
            {
                shaft.anchoredPosition = Vector2.zero;
                shaft.sizeDelta = new Vector2(shaftLength, shaft.sizeDelta.y);
            }

            if (head != null)
            {
                head.anchoredPosition = new Vector2(shaftLength, 0f);
            }

            if (shaftImage != null)
            {
                shaftImage.color = color;
            }

            if (headImage != null)
            {
                headImage.color = color;
            }

            if (!Rect.gameObject.activeSelf)
            {
                Rect.gameObject.SetActive(true);
            }
        }

        public void Hide()
        {
            if (Rect.gameObject.activeSelf)
            {
                Rect.gameObject.SetActive(false);
            }
        }

        private static bool TryGetLocalPoint(RectTransform parentRect, RectTransform rect, out Vector2 localPoint)
        {
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, rect.position);
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, null, out localPoint);
        }

        private static Vector2 SizeInParent(RectTransform rect, RectTransform parentRect)
        {
            Vector2 size = rect.rect.size;
            Vector3 rectScale = rect.lossyScale;
            Vector3 parentScale = parentRect.lossyScale;
            if (Mathf.Abs(parentScale.x) > 0.0001f)
            {
                size.x *= rectScale.x / parentScale.x;
            }

            if (Mathf.Abs(parentScale.y) > 0.0001f)
            {
                size.y *= rectScale.y / parentScale.y;
            }

            return size;
        }

        private static float RayRectExtent(Vector2 size, Vector2 direction)
        {
            float tx = Mathf.Abs(direction.x) > 0.0001f
                ? size.x * 0.5f / Mathf.Abs(direction.x)
                : float.MaxValue;
            float ty = Mathf.Abs(direction.y) > 0.0001f
                ? size.y * 0.5f / Mathf.Abs(direction.y)
                : float.MaxValue;
            return Mathf.Min(tx, ty);
        }
    }
}
