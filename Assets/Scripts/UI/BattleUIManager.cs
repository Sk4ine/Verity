using System;
using System.Collections.Generic;
using UnityEngine;
using Verity.Core;
using Verity.Data;

namespace Verity.UI
{
    public sealed class BattleUIManager : MonoBehaviour
    {
        [SerializeField] private UnitSlotView[] enemySlots;
        [SerializeField] private UnitSlotView[] playerSlots;
        [SerializeField] private Color enemyHpColor = new Color(239f / 255f, 91f / 255f, 107f / 255f);
        [SerializeField] private UIPoolManager attackArrowPool;
        [SerializeField] private UIPoolManager floatingTextPool;
        [SerializeField] private Color playerAttackArrowColor = new Color(90f / 255f, 216f / 255f, 122f / 255f);
        [SerializeField] private Color enemyAttackArrowColor = new Color(239f / 255f, 91f / 255f, 107f / 255f);
        [SerializeField] private float attackArrowSideOffset = 20f;
        [SerializeField] private float attackArrowEdgeMargin = 6f;
        [SerializeField] private Color floatingPlayerDamageColor = new Color(239f / 255f, 91f / 255f, 107f / 255f);
        [SerializeField] private Color floatingEnemyDamageColor = new Color(1f, 217f / 255f, 61f / 255f);
        [SerializeField] private Color floatingHealColor = new Color(90f / 255f, 216f / 255f, 122f / 255f);
        [SerializeField] private float floatingLifetime = 1f;
        [SerializeField] private float floatingRiseDistance = 70f;
        [SerializeField] private float floatingStartOffsetY = 70f;
        [SerializeField] private float floatingJitterStep = 28f;

        private VerityTooltipView tooltipView;
        private int floatingSpawnCounter;
        private readonly AttackArrowView[] playerBoundArrows = new AttackArrowView[Lineup.SlotCount];
        private readonly AttackArrowView[] enemyBoundArrows = new AttackArrowView[Lineup.SlotCount];
        private readonly BattleUnit[] playerUnitBySlot = new BattleUnit[Lineup.SlotCount];
        private readonly BattleUnit[] enemyUnitBySlot = new BattleUnit[Lineup.SlotCount];
        private readonly BattleUnit[] playerArrowTargets = new BattleUnit[Lineup.SlotCount];
        private readonly BattleUnit[] enemyArrowTargets = new BattleUnit[Lineup.SlotCount];

        public void Init(VerityTooltipView tooltip)
        {
            tooltipView = tooltip;
            InitializeSlots(playerSlots, false);
            InitializeSlots(enemySlots, true);
        }

        private void InitializeSlots(UnitSlotView[] slots, bool enemyStyle)
        {
            if (slots == null)
            {
                return;
            }

            for (int i = 0; i < slots.Length; i++)
            {
                UnitSlotView slot = slots[i];
                if (slot == null)
                {
                    continue;
                }

                slot.SetSlotIndex(i);
                slot.SetTooltip(tooltipView);
                if (enemyStyle)
                {
                    slot.SetHpColor(enemyHpColor);
                }
            }
        }

        public void UpdateBattle(BattleSimulation simulation, IReadOnlyList<BattleEvent> events)
        {
            if (simulation == null)
            {
                return;
            }

            UpdateBattleHp(playerSlots, playerUnitBySlot);
            UpdateBattleHp(enemySlots, enemyUnitBySlot);
            UpdateBattleStatuses(simulation);
            UpdateAttackArrows(simulation);
            ShowBattleEvents(events);
        }

        public void ShowBattleRows(BattleSimulation simulation)
        {
            HideAllAttackArrows();
            Array.Clear(playerUnitBySlot, 0, playerUnitBySlot.Length);
            Array.Clear(enemyUnitBySlot, 0, enemyUnitBySlot.Length);
            if (playerSlots == null || enemySlots == null)
            {
                return;
            }

            for (int i = 0; i < playerSlots.Length; i++)
            {
                BattleUnit unit = FindUnit(simulation.PlayerUnits, i);
                if (i < playerUnitBySlot.Length) playerUnitBySlot[i] = unit;
                if (unit != null)
                {
                    playerSlots[i].ShowBattleUnit(unit);
                }
                else
                {
                    playerSlots[i].ShowEmpty();
                }

                playerSlots[i].SetBorderDefault();
                playerSlots[i].SetInteractable(false);
            }

            for (int i = 0; i < enemySlots.Length; i++)
            {
                BattleUnit unit = FindUnit(simulation.EnemyUnits, i);
                if (i < enemyUnitBySlot.Length) enemyUnitBySlot[i] = unit;
                if (unit != null)
                {
                    enemySlots[i].ShowBattleUnit(unit);
                }
                else
                {
                    enemySlots[i].ShowEmpty();
                }

                enemySlots[i].SetBorderDefault();
                enemySlots[i].SetInteractable(false);
            }

            UpdateAttackArrows(simulation);
        }

        public void HideAllBattleUi()
        {
            HideAllAttackArrows();
            HideAllFloatingTexts();
        }

        private void UpdateBattleHp(UnitSlotView[] views, BattleUnit[] unitsBySlot)
        {
            if (views == null)
            {
                return;
            }

            for (int i = 0; i < views.Length; i++)
            {
                BattleUnit unit = i < unitsBySlot.Length ? unitsBySlot[i] : null;
                if (unit != null)
                {
                    views[i].UpdateBattleHp(unit);
                }
            }
        }

        private void UpdateBattleStatuses(BattleSimulation simulation)
        {
            UpdateStatusesForSide(playerSlots, playerUnitBySlot, simulation.Time);
            UpdateStatusesForSide(enemySlots, enemyUnitBySlot, simulation.Time);
        }

        private void UpdateStatusesForSide(UnitSlotView[] views, BattleUnit[] unitsBySlot, float time)
        {
            if (views == null)
            {
                return;
            }

            for (int i = 0; i < views.Length; i++)
            {
                BattleUnit unit = i < unitsBySlot.Length ? unitsBySlot[i] : null;
                if (unit == null)
                {
                    continue;
                }

                StatusEffect status = ResolveActiveStatus(unit, time);
                views[i].SetStatusIcon(status != null ? status.Icon : null, status != null ? status.IconColor : Color.white);
                views[i].SetHoverStatus(status);
            }
        }

        private static StatusEffect ResolveActiveStatus(BattleUnit unit, float time)
        {
            StunEffect stun = unit.GetActiveStatus<StunEffect>(time);
            if (stun != null && stun.Definition != null)
            {
                return stun.Definition;
            }

            PoisonEffect poison = unit.GetActiveStatus<PoisonEffect>(time);
            if (poison != null && poison.Definition != null)
            {
                return poison.Definition;
            }

            CloneEffect cloneEffect = unit.GetActiveStatus<CloneEffect>(time);
            if (cloneEffect != null && cloneEffect.Definition != null)
            {
                return cloneEffect.Definition;
            }

            return null;
        }

        private void UpdateAttackArrowsForSide(AttackArrowView[] boundArrows, BattleUnit[] cachedTargets, BattleUnit[] unitsBySlot, UnitSlotView[] ownSlots, UnitSlotView[] opponentSlots, BattleSimulation simulation, Color color, float sideOffset)
        {
            for (int i = 0; i < boundArrows.Length; i++)
            {
                BattleUnit unit = i < unitsBySlot.Length ? unitsBySlot[i] : null;
                BattleUnit target = null;
                if (unit != null && unit.IsAlive && !simulation.IsFinished)
                {
                    target = cachedTargets[i];
                    if (target == null || !target.IsAlive)
                    {
                        target = simulation.FindTargetFor(unit);
                        cachedTargets[i] = target;
                    }
                }
                else
                {
                    cachedTargets[i] = null;
                }

                bool hasTarget = target != null && target.Slot >= 0 && target.Slot < opponentSlots.Length && opponentSlots[target.Slot] != null;
                if (!hasTarget)
                {
                    ReleaseBoundArrow(boundArrows, i);
                    continue;
                }

                if (boundArrows[i] == null)
                {
                    if (attackArrowPool == null || !attackArrowPool.TryAcquire(out AttackArrowView acquired))
                    {
                        continue;
                    }

                    boundArrows[i] = acquired;
                }

                boundArrows[i].ShowBetween(ownSlots[i].Root, opponentSlots[target.Slot].Root, color, sideOffset, attackArrowEdgeMargin);
            }
        }

        private void UpdateAttackArrows(BattleSimulation simulation)
        {
            if (playerSlots == null || enemySlots == null)
            {
                return;
            }

            UpdateAttackArrowsForSide(playerBoundArrows, playerArrowTargets, playerUnitBySlot, playerSlots, enemySlots, simulation, playerAttackArrowColor, attackArrowSideOffset);
            UpdateAttackArrowsForSide(enemyBoundArrows, enemyArrowTargets, enemyUnitBySlot, enemySlots, playerSlots, simulation, enemyAttackArrowColor, -attackArrowSideOffset);
        }

        private void ReleaseBoundArrow(AttackArrowView[] boundArrows, int slot)
        {
            AttackArrowView arrow = boundArrows[slot];
            if (arrow == null)
            {
                return;
            }

            boundArrows[slot] = null;
            if (attackArrowPool != null)
            {
                attackArrowPool.Release(arrow);
            }
            else
            {
                arrow.Hide();
            }
        }

        private void HideAllAttackArrows()
        {
            ReleaseAllBoundArrows(playerBoundArrows);
            ReleaseAllBoundArrows(enemyBoundArrows);
            Array.Clear(playerArrowTargets, 0, playerArrowTargets.Length);
            Array.Clear(enemyArrowTargets, 0, enemyArrowTargets.Length);
        }

        private void ReleaseAllBoundArrows(AttackArrowView[] boundArrows)
        {
            for (int i = 0; i < boundArrows.Length; i++)
            {
                ReleaseBoundArrow(boundArrows, i);
            }
        }

        private void ShowBattleEvents(IReadOnlyList<BattleEvent> events)
        {
            if (events == null)
            {
                return;
            }

            for (int i = 0; i < events.Count; i++)
            {
                BattleEvent battleEvent = events[i];
                switch (battleEvent.Type)
                {
                    case BattleEventType.Attack:
                        if (battleEvent.Amount > 0)
                        {
                            UnitSlotView[] targetSlots = battleEvent.TargetSide == BattleSide.Player ? playerSlots : enemySlots;
                            Color color = battleEvent.TargetSide == BattleSide.Player ? floatingPlayerDamageColor : floatingEnemyDamageColor;
                            ShowFloatingNumber(targetSlots, battleEvent.TargetSlot, "-" + battleEvent.Amount, color);
                        }
                        break;
                    case BattleEventType.Heal:
                        if (battleEvent.Amount > 0)
                        {
                            UnitSlotView[] targetSlots = battleEvent.Side == BattleSide.Player ? playerSlots : enemySlots;
                            ShowFloatingNumber(targetSlots, battleEvent.Slot, "+" + battleEvent.Amount, floatingHealColor);
                        }
                        break;
                }
            }
        }

        private void ShowFloatingNumber(UnitSlotView[] slots, int slotIndex, string text, Color color)
        {
            if (slots == null || slotIndex < 0 || slotIndex >= slots.Length || slots[slotIndex] == null || floatingTextPool == null)
            {
                return;
            }

            if (!floatingTextPool.TryAcquire(out FloatingNumberView view))
            {
                return;
            }

            RectTransform parentRect = view.Root.parent as RectTransform;
            Vector2 screenPoint = parentRect != null
                ? RectTransformUtility.WorldToScreenPoint(null, slots[slotIndex].Root.position)
                : Vector2.zero;
            if (parentRect == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, null, out Vector2 localPoint))
            {
                floatingTextPool.Release(view);
                return;
            }

            localPoint.y += floatingStartOffsetY;
            int lane = floatingSpawnCounter % 3 - 1;
            floatingSpawnCounter++;
            localPoint.x += lane * floatingJitterStep;
            view.Show(localPoint, text, color, floatingLifetime, floatingRiseDistance);
        }

        private void HideAllFloatingTexts()
        {
            if (floatingTextPool != null)
            {
                floatingTextPool.HideAll();
            }
        }

        private static BattleUnit FindUnit(IReadOnlyList<BattleUnit> units, int slot)
        {
            for (int i = 0; i < units.Count; i++)
            {
                if (units[i].Slot == slot)
                {
                    return units[i];
                }
            }

            return null;
        }
    }
}
