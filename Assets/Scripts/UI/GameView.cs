using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Verity.Core;

namespace Verity.UI
{
    public sealed class GameView : MonoBehaviour
    {
        [SerializeField] private BattleUIManager battleUI;
        [SerializeField] private PrepUIManager prepUI;
        [SerializeField] private ShopUIManager shopUI;
        [SerializeField] private DragManager dragManager;
        [SerializeField] private ScreenManager screenManager;

        [SerializeField] private TMP_Text rosterHeaderText;
        [SerializeField] private TMP_Text currencyText;
        [SerializeField] private TMP_Text rouletteCostText;
        [SerializeField] private TMP_Text upgradeCostText;
        [SerializeField] private Button startButton;
        [SerializeField] private AcquisitionDialogView acquisitionDialog;
        [SerializeField] private ResultDialogView resultDialog;
        [SerializeField] private VerityTooltipView tooltipView;

        private bool lastModalOpen;
        private int lastCurrency;
        private int lastRouletteCost;
        private GamePhase lastPhase = GamePhase.Preparation;

        public AcquisitionDialogView AcquisitionDialog => acquisitionDialog;

        public bool ShopOpen => screenManager != null && screenManager.ShopOpen;
        public bool CanAffordRoulette => lastCurrency >= lastRouletteCost;
        public GamePhase LastPhase => lastPhase;
        public bool LastModalOpen => lastModalOpen;

        public event Action RouletteClicked;
        public event Action UpgradeSlotClicked;
        public event Action UpgradeButtonClicked;
        public event Action StartBattleClicked;
        public event Action<int> LineupSlotClicked;
        public event Action<int> RosterSlotClicked;
        public event Action ResultActionClicked;
        public event Action<int, int> RosterDroppedOnLineup;
        public event Action<int> RosterDroppedOnUpgrade;
        public event Action<int, int> RosterSlotDragMoved;

        private void Awake()
        {
            if (resultDialog != null)
            {
                resultDialog.ButtonClicked += () => ResultActionClicked?.Invoke();
            }

            if (acquisitionDialog != null)
            {
                acquisitionDialog.SetTooltipView(tooltipView);
            }

            if (battleUI != null)
            {
                battleUI.Init(tooltipView);
                battleUI.HideAllBattleUi();
            }

            if (prepUI != null)
            {
                prepUI.Init(tooltipView);
                prepUI.LineupSlotClicked += index => LineupSlotClicked?.Invoke(index);
                prepUI.RosterSlotClicked += index => RosterSlotClicked?.Invoke(index);
            }

            if (shopUI != null)
            {
                shopUI.Init(this, tooltipView);
                shopUI.RouletteClicked += () => RouletteClicked?.Invoke();
                shopUI.UpgradeSlotClicked += () => UpgradeSlotClicked?.Invoke();
                shopUI.UpgradeButtonClicked += () => UpgradeButtonClicked?.Invoke();
            }

            if (dragManager != null)
            {
                dragManager.Init(this, tooltipView);
                dragManager.DroppedOnLineup += (rosterSlot, lineupSlot) => RosterDroppedOnLineup?.Invoke(rosterSlot, lineupSlot);
                dragManager.DroppedOnUpgrade += rosterSlot => RosterDroppedOnUpgrade?.Invoke(rosterSlot);
                dragManager.DragMovedInRoster += (fromRosterSlot, toRosterSlot) => RosterSlotDragMoved?.Invoke(fromRosterSlot, toRosterSlot);
            }

            if (screenManager != null)
            {
                screenManager.Init(this);
                if (shopUI != null)
                {
                    screenManager.ShopHidden += shopUI.HandleShopHidden;
                }
            }
        }

        public void OnRouletteButtonClicked()
        {
            if (shopUI != null)
            {
                shopUI.OnRouletteButtonClicked();
            }
            else
            {
                RouletteClicked?.Invoke();
            }
        }

        public void OnStartBattleButtonClicked()
        {
            StartBattleClicked?.Invoke();
        }

        public void OnShopButtonClicked()
        {
            if (screenManager != null)
            {
                screenManager.SetShopOpen(true);
            }
        }

        public void OnBackToPrepButtonClicked()
        {
            if (screenManager != null)
            {
                screenManager.SetShopOpen(false);
            }
        }

        public void OnUpgradeButtonClicked()
        {
            if (shopUI != null)
            {
                shopUI.OnUpgradeButtonClicked();
            }
        }

        public void Refresh(RunController controller, int? selectedRosterSlot)
        {
            if (controller == null)
            {
                return;
            }

            lastPhase = controller.Phase;
            if (screenManager != null)
            {
                screenManager.ApplyScreens();
            }

            GamePhase phase = controller.Phase;
            RunState state = controller.State;

            bool modalOpen = controller.Acquisition.IsModalOpen;
            bool showingBattle = controller.ActiveBattle != null
                                 && (phase == GamePhase.Battle || phase == GamePhase.Result || phase == GamePhase.RunWon || phase == GamePhase.RunLost);

            if (showingBattle)
            {
                if (battleUI != null)
                {
                    battleUI.ShowBattleRows(controller.ActiveBattle);
                }
            }
            else
            {
                if (battleUI != null)
                {
                    battleUI.HideAllBattleUi();
                }

                if (prepUI != null)
                {
                    prepUI.ShowPreparationRows(controller, modalOpen);
                }
            }

            if (prepUI != null)
            {
                prepUI.ShowRoster(controller, selectedRosterSlot, modalOpen);
            }

            if (shopUI != null)
            {
                shopUI.ShowUpgradeSlot(controller, modalOpen);
                shopUI.RefreshUpgradeButton(controller, modalOpen);
            }

            if (rosterHeaderText != null)
            {
                rosterHeaderText.text = "КОЛЛЕКЦИЯ " + state.Roster.Count + "/" + Roster.SlotCount;
            }

            lastCurrency = state.Currency;
            lastRouletteCost = controller.RouletteCost;
            lastModalOpen = modalOpen;
            if (currencyText != null)
            {
                currencyText.text = state.Currency.ToString();
            }

            if (rouletteCostText != null)
            {
                rouletteCostText.text = controller.RouletteCost.ToString();
            }

            if (upgradeCostText != null)
            {
                upgradeCostText.text = controller.UpgradeCost.ToString();
            }

            if (startButton != null)
            {
                startButton.interactable = controller.CanStartBattle;
            }

            if (phase == GamePhase.Preparation && modalOpen)
            {
                acquisitionDialog.Show(controller.Acquisition.Phase, controller.Acquisition.Offer, state.Roster);
            }
            else
            {
                acquisitionDialog.Hide();
            }

            switch (phase)
            {
                case GamePhase.Result:
                    resultDialog.ShowWin(state.CurrentRound);
                    break;
                case GamePhase.RunWon:
                    resultDialog.ShowFinal();
                    break;
                case GamePhase.RunLost:
                    resultDialog.ShowLost(state.CurrentRound);
                    break;
                default:
                    resultDialog.Hide();
                    break;
            }
        }

        public void UpdateBattle(BattleSimulation simulation, System.Collections.Generic.IReadOnlyList<BattleEvent> events)
        {
            if (battleUI != null)
            {
                battleUI.UpdateBattle(simulation, events);
            }
        }
    }
}
