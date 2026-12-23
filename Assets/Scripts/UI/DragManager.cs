using System;
using UnityEngine;
using UnityEngine.UI;
using Verity.Core;

namespace Verity.UI
{
    public sealed class DragManager : MonoBehaviour
    {
        [SerializeField] private UnitSlotView[] rosterSlots;
        [SerializeField] private UnitSlotView[] lineupSlots;
        [SerializeField] private UnitSlotView upgradeSlot;
        [SerializeField] private RectTransform dragGhost;
        [SerializeField] private Image dragGhostImage;

        private GameView owner;
        private VerityTooltipView tooltipView;
        private int draggingRosterSlot = -1;
        private int hoveredLineupSlot = -1;
        private int hoveredRosterSlot = -1;
        private Color hoveredRosterPrevColor;

        public event Action<int, int> DroppedOnLineup;
        public event Action<int> DroppedOnUpgrade;
        public event Action<int, int> DragMovedInRoster;

        public void Init(GameView gameView, VerityTooltipView tooltip)
        {
            owner = gameView;
            tooltipView = tooltip;
            if (rosterSlots == null)
            {
                return;
            }

            for (int i = 0; i < rosterSlots.Length; i++)
            {
                UnitSlotView slot = rosterSlots[i];
                if (slot == null)
                {
                    continue;
                }

                slot.DragStarted += HandleRosterDragStarted;
                slot.DragMoved += HandleRosterDragMoved;
                slot.DragEnded += HandleRosterDragEnded;
            }
        }

        private void HandleRosterDragStarted(UnitSlotView slot, Vector2 screenPosition)
        {
            if (owner == null || owner.LastPhase != GamePhase.Preparation || slot.HoverDefinition == null)
            {
                return;
            }

            draggingRosterSlot = slot.SlotIndex;
            hoveredLineupSlot = -1;

            if (tooltipView != null)
            {
                tooltipView.Hide();
            }

            if (dragGhost != null)
            {
                if (dragGhostImage != null)
                {
                    dragGhostImage.sprite = slot.HoverDefinition.Icon;
                    dragGhostImage.enabled = slot.HoverDefinition.Icon != null;
                }

                MoveDragGhost(screenPosition);
                dragGhost.gameObject.SetActive(true);
            }
        }

        private void HandleRosterDragMoved(UnitSlotView slot, Vector2 screenPosition)
        {
            if (draggingRosterSlot < 0)
            {
                return;
            }

            MoveDragGhost(screenPosition);
            UpdateDragHighlight(screenPosition);
        }

        private void HandleRosterDragEnded(UnitSlotView slot, Vector2 screenPosition)
        {
            if (draggingRosterSlot < 0)
            {
                return;
            }

            UpdateDragHighlight(screenPosition);
            int lineupSlot = hoveredLineupSlot;
            int rosterSlot = draggingRosterSlot;
            int targetRosterSlot = hoveredRosterSlot;
            EndDrag();
            if (targetRosterSlot >= 0 && targetRosterSlot != rosterSlot)
            {
                DragMovedInRoster?.Invoke(rosterSlot, targetRosterSlot);
            }
            else if (lineupSlot >= 0)
            {
                if (owner != null && owner.ShopOpen)
                {
                    DroppedOnUpgrade?.Invoke(rosterSlot);
                }
                else
                {
                    DroppedOnLineup?.Invoke(rosterSlot, lineupSlot);
                }
            }
        }

        private void EndDrag()
        {
            draggingRosterSlot = -1;
            if (hoveredLineupSlot >= 0)
            {
                SetLineupHighlight(hoveredLineupSlot, false);
                hoveredLineupSlot = -1;
            }

            if (hoveredRosterSlot >= 0)
            {
                SetRosterHighlight(hoveredRosterSlot, false);
                hoveredRosterSlot = -1;
            }

            if (dragGhost != null)
            {
                dragGhost.gameObject.SetActive(false);
            }
        }

        private void MoveDragGhost(Vector2 screenPosition)
        {
            if (dragGhost == null)
            {
                return;
            }

            RectTransform parentRect = dragGhost.parent as RectTransform;
            if (parentRect == null)
            {
                return;
            }

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPosition, null, out Vector2 localPoint))
            {
                dragGhost.anchoredPosition = localPoint;
            }
        }

        private void UpdateDragHighlight(Vector2 screenPosition)
        {
            int newHovered = FindLineupSlotAt(screenPosition);
            if (newHovered != hoveredLineupSlot)
            {
                if (hoveredLineupSlot >= 0)
                {
                    SetLineupHighlight(hoveredLineupSlot, false);
                }

                hoveredLineupSlot = newHovered;
                if (hoveredLineupSlot >= 0)
                {
                    SetLineupHighlight(hoveredLineupSlot, true);
                }
            }

            int newHoveredRoster = FindRosterSlotAt(screenPosition);
            if (newHoveredRoster != hoveredRosterSlot)
            {
                if (hoveredRosterSlot >= 0)
                {
                    SetRosterHighlight(hoveredRosterSlot, false);
                }

                hoveredRosterSlot = newHoveredRoster;
                if (hoveredRosterSlot >= 0)
                {
                    SetRosterHighlight(hoveredRosterSlot, true);
                }
            }
        }

        private int FindLineupSlotAt(Vector2 screenPosition)
        {
            if (owner != null && owner.ShopOpen)
            {
                return upgradeSlot != null
                       && RectTransformUtility.RectangleContainsScreenPoint(upgradeSlot.Root, screenPosition, null)
                    ? 0
                    : -1;
            }

            if (lineupSlots == null)
            {
                return -1;
            }

            for (int i = 0; i < lineupSlots.Length; i++)
            {
                if (lineupSlots[i] != null && RectTransformUtility.RectangleContainsScreenPoint(lineupSlots[i].Root, screenPosition, null))
                {
                    return i;
                }
            }

            return -1;
        }

        private void SetLineupHighlight(int lineupSlot, bool highlighted)
        {
            if (owner != null && owner.ShopOpen)
            {
                if (upgradeSlot != null)
                {
                    if (highlighted)
                    {
                        upgradeSlot.SetBorderDragHighlight();
                    }
                    else
                    {
                        upgradeSlot.SetBorderDefault();
                    }
                }

                return;
            }

            if (lineupSlots == null || lineupSlot < 0 || lineupSlot >= lineupSlots.Length || lineupSlots[lineupSlot] == null)
            {
                return;
            }

            if (highlighted)
            {
                lineupSlots[lineupSlot].SetBorderDragHighlight();
            }
            else
            {
                lineupSlots[lineupSlot].SetBorderDefault();
            }
        }

        private int FindRosterSlotAt(Vector2 screenPosition)
        {
            if (rosterSlots == null)
            {
                return -1;
            }

            for (int i = 0; i < rosterSlots.Length; i++)
            {
                if (i == draggingRosterSlot || rosterSlots[i] == null)
                {
                    continue;
                }

                if (RectTransformUtility.RectangleContainsScreenPoint(rosterSlots[i].Root, screenPosition, null))
                {
                    return i;
                }
            }

            return -1;
        }

        private void SetRosterHighlight(int rosterSlot, bool highlighted)
        {
            if (rosterSlots == null || rosterSlot < 0 || rosterSlot >= rosterSlots.Length || rosterSlots[rosterSlot] == null)
            {
                return;
            }

            if (highlighted)
            {
                hoveredRosterPrevColor = rosterSlots[rosterSlot].OutlineColor;
                rosterSlots[rosterSlot].SetBorderDragHighlight();
            }
            else
            {
                rosterSlots[rosterSlot].SetOutline(hoveredRosterPrevColor);
            }
        }
    }
}
