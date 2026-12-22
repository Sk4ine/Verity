using System.Collections.Generic;
using UnityEngine;
using Verity.Core;
using Verity.Data;
using Verity.UI;

namespace Verity.Runtime
{
    public sealed class GameController : MonoBehaviour
    {
        [SerializeField] private GameView view;

        private RunController controller;
        private int? selectedRosterSlot;
        private bool initialized;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (initialized)
            {
                return;
            }

            if (view == null)
            {
                Debug.LogError("Verity: GameView is not assigned on GameController in the Inspector.");
                return;
            }

            initialized = true;

            VerityCatalog catalog = LoadCatalog();
            if (catalog == null)
            {
                return;
            }

            var rng = new System.Random();
            RunDirector director = new DefaultRunDirector(catalog, rng, 5);
            controller = new RunController(catalog, director, rng);

            WireEvents();

            controller.Changed += HandleControllerChanged;
            HandleControllerChanged();
        }

        private void Update()
        {
            if (!initialized || view == null || controller == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            if (controller.Phase == GamePhase.Battle
                && controller.ActiveBattle != null
                && !controller.ActiveBattle.IsFinished)
            {
                IReadOnlyList<BattleEvent> events = controller.ActiveBattle.Advance(deltaTime);
                view.UpdateBattle(controller.ActiveBattle, events);
                if (controller.ActiveBattle.IsFinished && controller.ActiveBattle.Winner.HasValue)
                {
                    controller.NotifyBattleFinished(controller.ActiveBattle.Winner.Value);
                }
            }
        }

        private void WireEvents()
        {
            view.RouletteClicked += HandleRouletteClicked;
            view.UpgradeSlotClicked += HandleUpgradeSlotClicked;
            view.UpgradeButtonClicked += HandleUpgradeButtonClicked;
            view.StartBattleClicked += HandleStartBattleClicked;
            view.LineupSlotClicked += HandleLineupSlotClicked;
            view.RosterDroppedOnLineup += HandleRosterDroppedOnLineup;
            view.RosterDroppedOnUpgrade += HandleRosterDroppedOnUpgrade;
            view.RosterSlotDragMoved += HandleRosterSlotDragMoved;
            view.RosterSlotClicked += HandleRosterSlotClicked;
            view.ResultActionClicked += HandleResultActionClicked;

            view.AcquisitionDialog.TakeClicked += HandleTakeClicked;
            view.AcquisitionDialog.LeaveClicked += HandleLeaveClicked;
            view.AcquisitionDialog.CancelClicked += HandleCancelClicked;
            view.AcquisitionDialog.ReplaceSlotClicked += HandleReplaceSlotClicked;
        }

        private void HandleControllerChanged()
        {
            if (controller.Phase != GamePhase.Preparation)
            {
                selectedRosterSlot = null;
            }

            view.Refresh(controller, selectedRosterSlot);
        }

        private void HandleRouletteClicked()
        {
            if (controller.Phase != GamePhase.Preparation || IsAcquisitionModalOpen())
            {
                return;
            }

            selectedRosterSlot = null;
            controller.RollRoulette();
            view.Refresh(controller, selectedRosterSlot);
        }

        private void HandleUpgradeSlotClicked()
        {
            if (controller.Phase != GamePhase.Preparation || IsAcquisitionModalOpen())
            {
                return;
            }

            controller.SetUpgradeTarget(-1);
        }

        private void HandleUpgradeButtonClicked()
        {
            if (controller.Phase != GamePhase.Preparation || IsAcquisitionModalOpen())
            {
                return;
            }

            controller.UpgradeVerity();
        }

        private void HandleStartBattleClicked()
        {
            if (!controller.CanStartBattle)
            {
                return;
            }

            selectedRosterSlot = null;
            controller.StartBattle();
        }

        private void HandleLineupSlotClicked(int lineupSlot)
        {
            if (controller.Phase != GamePhase.Preparation || IsAcquisitionModalOpen())
            {
                return;
            }

            if (selectedRosterSlot.HasValue)
            {
                int rosterSlot = selectedRosterSlot.Value;
                selectedRosterSlot = null;
                controller.SelectRosterSlot(lineupSlot, rosterSlot);
            }
            else
            {
                controller.ClearLineupSlot(lineupSlot);
            }

            view.Refresh(controller, selectedRosterSlot);
        }

        private void HandleRosterDroppedOnLineup(int rosterSlot, int lineupSlot)
        {
            if (controller.Phase != GamePhase.Preparation || IsAcquisitionModalOpen())
            {
                return;
            }

            controller.SelectRosterSlot(lineupSlot, rosterSlot);
        }

        private void HandleRosterDroppedOnUpgrade(int rosterSlot)
        {
            if (controller.Phase != GamePhase.Preparation || IsAcquisitionModalOpen())
            {
                return;
            }

            controller.SetUpgradeTarget(rosterSlot);
        }

        private void HandleRosterSlotDragMoved(int fromRosterSlot, int toRosterSlot)
        {
            if (controller.Phase != GamePhase.Preparation || IsAcquisitionModalOpen())
            {
                return;
            }

            if (selectedRosterSlot == fromRosterSlot)
            {
                selectedRosterSlot = toRosterSlot;
            }
            else if (selectedRosterSlot == toRosterSlot)
            {
                selectedRosterSlot = fromRosterSlot;
            }

            controller.MoveRosterSlot(fromRosterSlot, toRosterSlot);
        }

        private void HandleRosterSlotClicked(int rosterSlot)
        {
            if (controller.Phase != GamePhase.Preparation || IsAcquisitionModalOpen())
            {
                return;
            }

            if (controller.State.Roster.Get(rosterSlot) == null)
            {
                return;
            }

            if (view.ShopOpen)
            {
                selectedRosterSlot = null;
                controller.SetUpgradeTarget(rosterSlot);
                return;
            }

            selectedRosterSlot = selectedRosterSlot.HasValue && selectedRosterSlot.Value == rosterSlot
                ? (int?)null
                : rosterSlot;
            view.Refresh(controller, selectedRosterSlot);
        }

        private void HandleTakeClicked()
        {
            if (controller.Phase != GamePhase.Preparation || controller.Acquisition.Phase != AcquisitionPhase.Offering)
            {
                return;
            }

            bool placed = controller.TakeOffered();
            if (placed)
            {
                controller.DismissResolvedOffer();
            }
        }

        private void HandleLeaveClicked()
        {
            if (controller.Phase != GamePhase.Preparation)
            {
                return;
            }

            if (controller.Acquisition.Phase == AcquisitionPhase.Offering
                || controller.Acquisition.Phase == AcquisitionPhase.ChoosingReplacement)
            {
                controller.LeaveOffered();
                controller.DismissResolvedOffer();
            }
        }

        private void HandleCancelClicked()
        {
            if (controller.Phase != GamePhase.Preparation)
            {
                return;
            }

            controller.CancelReplacement();
        }

        private void HandleReplaceSlotClicked(int rosterSlot)
        {
            if (controller.Phase != GamePhase.Preparation || controller.Acquisition.Phase != AcquisitionPhase.ChoosingReplacement)
            {
                return;
            }

            controller.ChooseReplacement(rosterSlot);
            controller.DismissResolvedOffer();
        }

        private void HandleResultActionClicked()
        {
            if (controller.Phase == GamePhase.Result)
            {
                selectedRosterSlot = null;
                controller.ContinueToNextRound();
            }
            else if (controller.Phase == GamePhase.RunWon || controller.Phase == GamePhase.RunLost)
            {
                selectedRosterSlot = null;
                controller.StartNewRun();
            }
        }

        private bool IsAcquisitionModalOpen()
        {
            return controller.Acquisition.Phase == AcquisitionPhase.Offering
                   || controller.Acquisition.Phase == AcquisitionPhase.ChoosingReplacement;
        }

        private static VerityCatalog LoadCatalog()
        {
            VerityCatalog catalog = Resources.Load<VerityCatalog>("VerityCatalog");
            if (catalog != null && catalog.GetRoulettePool().Count > 0)
            {
                return catalog;
            }

            Debug.LogError("Verity: VerityCatalog asset not found in Resources or its roulette pool is empty.");
            return null;
        }
    }
}
