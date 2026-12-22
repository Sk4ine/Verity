using System;
using System.Collections.Generic;
using Verity.Data;

namespace Verity.Core
{
    public enum GamePhase
    {
        Preparation,
        Battle,
        Result,
        RunWon,
        RunLost
    }

    public sealed class RunController
    {
        private readonly VerityCatalog catalog;
        private readonly RunDirector director;
        private readonly Random rng;

        public RunState State { get; private set; }
        public GamePhase Phase { get; private set; }
        public EncounterPlan CurrentEncounter { get; private set; }
        public AcquisitionFlow Acquisition { get; private set; }
        public BattleSimulation ActiveBattle { get; private set; }
        public int RouletteCost => catalog.RouletteCost;
        public int UpgradeCost => catalog.UpgradeCost;
        public bool? LastBattlePlayerWon { get; private set; }
        public bool LastBattleWasFinal { get; private set; }

        public event Action Changed;

        public RunController(VerityCatalog catalog, RunDirector director, Random rng = null)
        {
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            this.director = director ?? throw new ArgumentNullException(nameof(director));
            this.rng = rng ?? new Random();
            StartNewRun();
        }

        public bool CanStartBattle => Phase == GamePhase.Preparation
                                      && Acquisition.Phase != AcquisitionPhase.Offering
                                      && Acquisition.Phase != AcquisitionPhase.ChoosingReplacement
                                      && State.Lineup.HasAnyValid(State.Roster);

        public void StartNewRun()
        {
            State = new RunState(catalog.StartingCurrency);
            Acquisition = new AcquisitionFlow(State.Roster);
            UpgradeTargetRosterSlot = null;
            ActiveBattle = null;
            LastBattlePlayerWon = null;
            LastBattleWasFinal = false;
            CurrentEncounter = director.GenerateEncounter(State.CurrentRound, State);
            Phase = GamePhase.Preparation;
            RaiseChanged();
        }

        public VerityInstance RollRoulette()
        {
            if (Phase != GamePhase.Preparation)
            {
                return null;
            }

            if (Acquisition.Phase == AcquisitionPhase.Offering || Acquisition.Phase == AcquisitionPhase.ChoosingReplacement)
            {
                return null;
            }

            if (State.Currency < catalog.RouletteCost)
            {
                return null;
            }

            VerityInstance rolled = RouletteService.RollInstance(catalog, rng, State.CurrentRound);
            if (rolled != null)
            {
                State.Currency -= catalog.RouletteCost;
                Acquisition.Present(rolled);
                RaiseChanged();
            }

            return rolled;
        }

        public int? UpgradeTargetRosterSlot { get; private set; }

        public void SetUpgradeTarget(int rosterSlot)
        {
            if (Phase != GamePhase.Preparation)
            {
                return;
            }

            if (rosterSlot < 0)
            {
                if (UpgradeTargetRosterSlot.HasValue)
                {
                    UpgradeTargetRosterSlot = null;
                    RaiseChanged();
                }

                return;
            }

            if (rosterSlot >= Roster.SlotCount || State.Roster.Get(rosterSlot) == null)
            {
                return;
            }

            UpgradeTargetRosterSlot = rosterSlot;
            RaiseChanged();
        }

        public bool UpgradeVerity()
        {
            if (Phase != GamePhase.Preparation || !UpgradeTargetRosterSlot.HasValue)
            {
                return false;
            }

            int slot = UpgradeTargetRosterSlot.Value;
            VerityInstance instance = State.Roster.Get(slot);
            if (instance == null)
            {
                UpgradeTargetRosterSlot = null;
                RaiseChanged();
                return false;
            }

            if (State.Currency < catalog.UpgradeCost)
            {
                return false;
            }

            State.Currency -= catalog.UpgradeCost;
            State.Roster.Set(slot, new VerityInstance(instance.Definition, instance.Affix, instance.Level + 1));
            RaiseChanged();
            return true;
        }

        public bool TakeOffered()
        {
            if (Phase != GamePhase.Preparation || Acquisition.Phase != AcquisitionPhase.Offering)
            {
                return false;
            }

            bool placed = Acquisition.Take();
            RaiseChanged();
            return placed;
        }

        public void ChooseReplacement(int rosterSlot)
        {
            if (Phase != GamePhase.Preparation || Acquisition.Phase != AcquisitionPhase.ChoosingReplacement)
            {
                return;
            }

            Acquisition.ChooseReplacement(rosterSlot);
            RaiseChanged();
        }

        public void CancelReplacement()
        {
            if (Phase != GamePhase.Preparation || Acquisition.Phase != AcquisitionPhase.ChoosingReplacement)
            {
                return;
            }

            Acquisition.CancelReplacement();
            RaiseChanged();
        }

        public void LeaveOffered()
        {
            if (Phase != GamePhase.Preparation)
            {
                return;
            }

            if (Acquisition.Phase != AcquisitionPhase.Offering && Acquisition.Phase != AcquisitionPhase.ChoosingReplacement)
            {
                return;
            }

            Acquisition.Leave();
            RaiseChanged();
        }

        public void DismissResolvedOffer()
        {
            if (Acquisition.Phase == AcquisitionPhase.ResolvedTaken || Acquisition.Phase == AcquisitionPhase.ResolvedLeft)
            {
                Acquisition.Reset();
                RaiseChanged();
            }
        }

        public bool MoveRosterSlot(int fromRosterSlot, int toRosterSlot)
        {
            if (Phase != GamePhase.Preparation)
            {
                return false;
            }

            if (fromRosterSlot < 0 || fromRosterSlot >= Roster.SlotCount
                || toRosterSlot < 0 || toRosterSlot >= Roster.SlotCount
                || fromRosterSlot == toRosterSlot
                || State.Roster.Get(fromRosterSlot) == null)
            {
                return false;
            }

            State.Roster.Swap(fromRosterSlot, toRosterSlot);
            State.Lineup.SwapRosterSlots(fromRosterSlot, toRosterSlot);
            if (UpgradeTargetRosterSlot == fromRosterSlot)
            {
                UpgradeTargetRosterSlot = toRosterSlot;
            }
            else if (UpgradeTargetRosterSlot == toRosterSlot)
            {
                UpgradeTargetRosterSlot = fromRosterSlot;
            }

            RaiseChanged();
            return true;
        }

        public bool SelectRosterSlot(int lineupSlot, int rosterSlot)
        {
            if (Phase != GamePhase.Preparation)
            {
                return false;
            }

            bool assigned = State.Lineup.Assign(lineupSlot, rosterSlot, State.Roster);
            if (assigned)
            {
                RaiseChanged();
            }

            return assigned;
        }

        public void ClearLineupSlot(int lineupSlot)
        {
            if (Phase != GamePhase.Preparation)
            {
                return;
            }

            State.Lineup.RemoveAt(lineupSlot);
            RaiseChanged();
        }

        public BattleSimulation StartBattle()
        {
            if (!CanStartBattle)
            {
                return null;
            }

            VerityInstance[] playerInstances = State.Lineup.BuildPartialInstances(State.Roster);
            ActiveBattle = new BattleSimulation(playerInstances, CurrentEncounter.EnemyLineup, rng.Next());
            Phase = GamePhase.Battle;
            LastBattlePlayerWon = null;
            LastBattleWasFinal = CurrentEncounter.IsFinal;
            RaiseChanged();
            return ActiveBattle;
        }

        public void NotifyBattleFinished(BattleSide winner)
        {
            if (Phase != GamePhase.Battle || ActiveBattle == null)
            {
                return;
            }

            bool playerWon = winner == BattleSide.Player;
            if (playerWon)
            {
                float multiplier = 1f + catalog.RoundRewardGrowthPerRound * Math.Max(0, State.CurrentRound - 1);
                State.Currency += (int)Math.Round(catalog.RoundWinReward * multiplier);
            }

            LastBattlePlayerWon = playerWon;
            LastBattleWasFinal = CurrentEncounter.IsFinal;

            var playerIds = new List<string>();
            for (int i = 0; i < ActiveBattle.PlayerUnits.Count; i++)
            {
                BattleUnit unit = ActiveBattle.PlayerUnits[i];
                if (!unit.IsClone)
                {
                    playerIds.Add(unit.Definition.Id);
                }
            }

            var enemyIds = new List<string>();
            for (int i = 0; i < ActiveBattle.EnemyUnits.Count; i++)
            {
                BattleUnit unit = ActiveBattle.EnemyUnits[i];
                if (!unit.IsClone)
                {
                    enemyIds.Add(unit.Definition.Id);
                }
            }

            State.History.Add(new RoundRecord(State.CurrentRound, playerWon, playerIds, enemyIds));

            if (!playerWon)
            {
                Phase = GamePhase.RunLost;
            }
            else if (CurrentEncounter.IsFinal)
            {
                Phase = GamePhase.RunWon;
            }
            else
            {
                Phase = GamePhase.Result;
            }

            RaiseChanged();
        }

        public void ContinueToNextRound()
        {
            if (Phase != GamePhase.Result)
            {
                return;
            }

            State.CurrentRound++;
            ActiveBattle = null;
            LastBattlePlayerWon = null;
            Acquisition.Reset();
            CurrentEncounter = director.GenerateEncounter(State.CurrentRound, State);
            Phase = GamePhase.Preparation;
            RaiseChanged();
        }

        private void RaiseChanged()
        {
            Changed?.Invoke();
        }
    }
}
