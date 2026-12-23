using System;
using UnityEngine;
using UnityEngine.UI;
using Verity.Core;

namespace Verity.UI
{
    public sealed class ShopUIManager : MonoBehaviour
    {
        [SerializeField] private UnitSlotView upgradeSlot;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private LeverAnimationNotifier leverAnimationNotifier;

        private GameView owner;
        private bool pendingRouletteRoll;

        public event Action RouletteClicked;
        public event Action UpgradeSlotClicked;
        public event Action UpgradeButtonClicked;

        public void Init(GameView gameView, VerityTooltipView tooltip)
        {
            owner = gameView;
            if (leverAnimationNotifier != null)
            {
                leverAnimationNotifier.PullFinished += HandleLeverPullFinished;
            }

            if (upgradeSlot != null)
            {
                upgradeSlot.SetSlotIndex(0);
                upgradeSlot.SetTooltip(tooltip);
                upgradeSlot.Clicked += _ => UpgradeSlotClicked?.Invoke();
            }
        }

        public void OnRouletteButtonClicked()
        {
            if (owner == null || owner.LastPhase != GamePhase.Preparation || owner.LastModalOpen || !owner.CanAffordRoulette)
            {
                return;
            }

            if (leverAnimationNotifier == null)
            {
                RouletteClicked?.Invoke();
                return;
            }

            if (pendingRouletteRoll)
            {
                return;
            }

            pendingRouletteRoll = true;
            leverAnimationNotifier.BeginPull();
        }

        private void HandleLeverPullFinished()
        {
            if (!pendingRouletteRoll)
            {
                return;
            }

            pendingRouletteRoll = false;
            RouletteClicked?.Invoke();
        }

        public void HandleShopHidden()
        {
            pendingRouletteRoll = false;
            if (leverAnimationNotifier != null)
            {
                leverAnimationNotifier.ResetPullAnimation();
            }
        }

        public void OnUpgradeButtonClicked()
        {
            UpgradeButtonClicked?.Invoke();
        }

        public void ShowUpgradeSlot(RunController controller, bool modalOpen)
        {
            if (upgradeSlot == null)
            {
                return;
            }

            VerityInstance instance = controller.UpgradeTargetRosterSlot.HasValue
                ? controller.State.Roster.Get(controller.UpgradeTargetRosterSlot.Value)
                : null;
            if (instance != null)
            {
                upgradeSlot.ShowInstance(instance);
            }
            else
            {
                upgradeSlot.ShowEmpty();
            }

            upgradeSlot.SetBorderDefault();
            upgradeSlot.SetInteractable(instance != null
                                        && controller.Phase == GamePhase.Preparation
                                        && !modalOpen);
        }

        public void RefreshUpgradeButton(RunController controller, bool modalOpen)
        {
            if (upgradeButton != null)
            {
                upgradeButton.interactable = controller.Phase == GamePhase.Preparation && !modalOpen
                                             && controller.UpgradeTargetRosterSlot.HasValue
                                             && controller.State.Currency >= controller.UpgradeCost;
            }
        }
    }
}
