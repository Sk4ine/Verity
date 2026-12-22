using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace Verity.UI
{
    public sealed class VerityTooltipView : MonoBehaviour
    {
        [SerializeField] private RectTransform root;
        [SerializeField] private Text titleText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text descriptionText;

        private UnitSlotView owner;
        private Canvas canvas;
        private RectTransform canvasRect;

        private void Awake()
        {
            canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvasRect = (RectTransform)canvas.transform;
            }
        }

        public void Show(UnitSlotView slot)
        {
            if (slot == null || slot.HoverDefinition == null)
            {
                return;
            }

            owner = slot;
            root.gameObject.SetActive(true);
            Refresh();
            PositionAt(slot.Root);
        }

        public void HideIfOwner(UnitSlotView slot)
        {
            if (owner == slot)
            {
                Hide();
            }
        }

        public void Hide()
        {
            owner = null;
            if (root != null)
            {
                root.gameObject.SetActive(false);
            }
        }

        public void RefreshIfOwner(UnitSlotView slot)
        {
            if (owner == slot)
            {
                Refresh();
            }
        }

        private void Refresh()
        {
            if (owner == null || owner.HoverDefinition == null)
            {
                return;
            }

            titleText.text = owner.HoverLevel > 1
                ? owner.HoverDefinition.DisplayName + " ур. " + owner.HoverLevel
                : owner.HoverDefinition.DisplayName;
            statsText.text = FormatStats();
            string description = owner.HoverDefinition.Description;
            if (owner.HoverAffix != null)
            {
                string affixLine = "Аффикс: " + owner.HoverAffix.DisplayName;
                if (!string.IsNullOrWhiteSpace(owner.HoverAffix.Description))
                {
                    affixLine += " — " + owner.HoverAffix.Description;
                }

                description = string.IsNullOrEmpty(description) ? affixLine : description + "\n" + affixLine;
            }

            if (owner.HoverStatus != null)
            {
                string statusLine = "Статус: " + owner.HoverStatus.DisplayName;
                if (!string.IsNullOrWhiteSpace(owner.HoverStatus.Description))
                {
                    statusLine += " — " + owner.HoverStatus.Description;
                }

                description = string.IsNullOrEmpty(description) ? statusLine : description + "\n" + statusLine;
            }

            descriptionText.text = description;
        }

        private string FormatStats()
        {
            return "HP " + owner.HoverHp + "/" + owner.HoverMaxHp
                   + " | ATK " + owner.HoverAttack
                   + " | " + owner.HoverAttackInterval.ToString("0.0", CultureInfo.InvariantCulture) + "s";
        }

        private void PositionAt(RectTransform slotRect)
        {
            if (canvasRect == null || slotRect == null)
            {
                return;
            }

            var corners = new Vector3[4];
            slotRect.GetWorldCorners(corners);

            Vector3 topCenterWorld = (corners[1] + corners[2]) * 0.5f;
            Vector3 bottomCenterWorld = (corners[0] + corners[3]) * 0.5f;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    RectTransformUtility.WorldToScreenPoint(null, topCenterWorld),
                    null,
                    out Vector2 topCenterLocal))
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                RectTransformUtility.WorldToScreenPoint(null, bottomCenterWorld),
                null,
                out Vector2 bottomCenterLocal);

            Vector2 tooltipSize = root.sizeDelta;
            Rect canvasBounds = canvasRect.rect;
            float halfWidth = tooltipSize.x * 0.5f;
            float halfHeight = tooltipSize.y * 0.5f;
            const float gap = 8f;
            const float margin = 8f;

            float x = Mathf.Clamp(
                topCenterLocal.x,
                canvasBounds.xMin + halfWidth + margin,
                canvasBounds.xMax - halfWidth - margin);

            float yAbove = topCenterLocal.y + halfHeight + gap;
            float yBelow = bottomCenterLocal.y - halfHeight - gap;
            float y = yAbove + halfHeight <= canvasBounds.yMax - margin
                ? yAbove
                : Mathf.Clamp(yBelow, canvasBounds.yMin + halfHeight + margin, canvasBounds.yMax - halfHeight - margin);

            root.anchoredPosition = new Vector2(x, y);
        }
    }
}
