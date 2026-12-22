using System;
using Verity.Data;

namespace Verity.Core
{
    public enum AcquisitionPhase
    {
        None,
        Offering,
        ChoosingReplacement,
        ResolvedTaken,
        ResolvedLeft
    }

    public sealed class AcquisitionFlow
    {
        private readonly Roster roster;

        public AcquisitionPhase Phase { get; private set; } = AcquisitionPhase.None;
        public bool IsModalOpen => Phase == AcquisitionPhase.Offering || Phase == AcquisitionPhase.ChoosingReplacement;
        public VerityInstance Offer { get; private set; }
        public int PlacedSlot { get; private set; } = -1;
        public int ReplacedSlot { get; private set; } = -1;

        public AcquisitionFlow(Roster roster)
        {
            this.roster = roster ?? throw new ArgumentNullException(nameof(roster));
        }

        public void Present(VerityInstance offer)
        {
            if (offer == null)
            {
                throw new ArgumentNullException(nameof(offer));
            }

            Offer = offer;
            PlacedSlot = -1;
            ReplacedSlot = -1;
            Phase = AcquisitionPhase.Offering;
        }

        public bool Take()
        {
            RequirePhase(AcquisitionPhase.Offering);
            int freeSlot = roster.FindFirstEmptySlot();
            if (freeSlot >= 0)
            {
                roster.Set(freeSlot, Offer);
                PlacedSlot = freeSlot;
                Phase = AcquisitionPhase.ResolvedTaken;
                return true;
            }

            Phase = AcquisitionPhase.ChoosingReplacement;
            return false;
        }

        public void ChooseReplacement(int rosterSlot)
        {
            RequirePhase(AcquisitionPhase.ChoosingReplacement);
            if (rosterSlot < 0 || rosterSlot >= Roster.SlotCount)
            {
                throw new ArgumentOutOfRangeException(nameof(rosterSlot));
            }

            roster.Replace(rosterSlot, Offer);
            ReplacedSlot = rosterSlot;
            Phase = AcquisitionPhase.ResolvedTaken;
        }

        public void CancelReplacement()
        {
            RequirePhase(AcquisitionPhase.ChoosingReplacement);
            Phase = AcquisitionPhase.Offering;
        }

        public void Leave()
        {
            if (!IsModalOpen)
            {
                throw new InvalidOperationException("No active offer.");
            }

            PlacedSlot = -1;
            ReplacedSlot = -1;
            Phase = AcquisitionPhase.ResolvedLeft;
        }

        public void Reset()
        {
            Offer = null;
            PlacedSlot = -1;
            ReplacedSlot = -1;
            Phase = AcquisitionPhase.None;
        }

        private void RequirePhase(AcquisitionPhase expected)
        {
            if (Phase != expected)
            {
                throw new InvalidOperationException($"Expected phase {expected}, actual {Phase}.");
            }
        }
    }
}
