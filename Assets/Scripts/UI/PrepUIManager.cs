using System;
using UnityEngine;
using Verity.Core;

namespace Verity.UI
{
    public sealed class PrepUIManager : MonoBehaviour
    {
        [SerializeField] private UnitSlotView[] enemyPreviewSlots;
        [SerializeField] private UnitSlotView[] lineupSlots;
        [SerializeField] private UnitSlotView[] rosterSlots;
        [SerializeField] private Color enemyHpColor = new Color(239f / 255f, 91f / 255f, 107f / 255f);

        private VerityTooltipView tooltipView;

        public event Action<int> LineupSlotClicked;
        public event Action<int> RosterSlotClicked;

        public void Init(VerityTooltipView tooltip)
        {
            tooltipView = tooltip;
            InitializeSlots(enemyPreviewSlots, true);
            InitializeSlots(lineupSlots, false, slot => slot.Clicked += index => LineupSlotClicked?.Invoke(index));
            InitializeSlots(rosterSlots, false, slot => slot.Clicked += index => RosterSlotClicked?.Invoke(index));
        }

        private void InitializeSlots(UnitSlotView[] slots, bool enemyStyle, Action<UnitSlotView> subscribe = null)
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

                subscribe?.Invoke(slot);
            }
        }

        public void ShowPreparationRows(RunController controller, bool modalOpen)
        {
            if (enemyPreviewSlots != null)
            {
                System.Collections.Generic.IReadOnlyList<VerityInstance> enemies = controller.CurrentEncounter.EnemyLineup;
                for (int i = 0; i < enemyPreviewSlots.Length; i++)
                {
                    VerityInstance enemy = i < enemies.Count ? enemies[i] : null;
                    enemyPreviewSlots[i].ShowInstance(enemy);
                    enemyPreviewSlots[i].SetBorderDefault();
                    enemyPreviewSlots[i].SetInteractable(false);
                }
            }

            if (lineupSlots != null)
            {
                for (int i = 0; i < lineupSlots.Length; i++)
                {
                    VerityInstance chosen = controller.State.Lineup.Resolve(i, controller.State.Roster);
                    if (chosen != null)
                    {
                        lineupSlots[i].ShowInstance(chosen);
                    }
                    else
                    {
                        lineupSlots[i].ShowEmpty();
                    }

                    lineupSlots[i].SetBorderDefault();
                    lineupSlots[i].SetInteractable(controller.Phase == GamePhase.Preparation && !modalOpen);
                }
            }
        }

        public void ShowRoster(RunController controller, int? selectedRosterSlot, bool modalOpen)
        {
            if (rosterSlots == null)
            {
                return;
            }

            RunState state = controller.State;
            for (int i = 0; i < rosterSlots.Length; i++)
            {
                VerityInstance instance = state.Roster.Get(i);
                int lineupSlot = state.Lineup.FindLineupSlotOf(i);
                if (instance != null)
                {
                    rosterSlots[i].ShowInstance(instance);
                }
                else
                {
                    rosterSlots[i].ShowEmpty();
                }

                bool selected = selectedRosterSlot.HasValue && selectedRosterSlot.Value == i;
                if (selected)
                {
                    rosterSlots[i].SetBorderSelected();
                }
                else if (lineupSlot >= 0)
                {
                    rosterSlots[i].SetBorderAssigned();
                }
                else
                {
                    rosterSlots[i].SetBorderDefault();
                }

                rosterSlots[i].SetInteractable(controller.Phase == GamePhase.Preparation && !modalOpen);
            }
        }
    }
}
