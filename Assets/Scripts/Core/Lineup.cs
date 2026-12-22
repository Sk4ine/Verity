using System;
using Verity.Data;

namespace Verity.Core
{
    public sealed class Lineup
    {
        public const int SlotCount = 5;
        private const int Empty = -1;

        private readonly int[] rosterSlots = new int[SlotCount];

        public Lineup()
        {
            Clear();
        }

        public int GetRosterSlot(int lineupSlot)
        {
            ValidateLineupSlot(lineupSlot);
            return rosterSlots[lineupSlot];
        }

        public bool IsSlotAssigned(int lineupSlot)
        {
            return GetRosterSlot(lineupSlot) >= 0;
        }

        public int AssignedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < SlotCount; i++)
                {
                    if (rosterSlots[i] >= 0)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public int FindLineupSlotOf(int rosterSlot)
        {
            for (int i = 0; i < SlotCount; i++)
            {
                if (rosterSlots[i] == rosterSlot)
                {
                    return i;
                }
            }

            return -1;
        }

        public bool Assign(int lineupSlot, int rosterSlot, Roster roster)
        {
            ValidateLineupSlot(lineupSlot);
            if (roster == null)
            {
                throw new ArgumentNullException(nameof(roster));
            }

            if (rosterSlot < 0 || rosterSlot >= Roster.SlotCount)
            {
                throw new ArgumentOutOfRangeException(nameof(rosterSlot));
            }

            if (roster.Get(rosterSlot) == null)
            {
                return false;
            }

            int previousLineupSlot = FindLineupSlotOf(rosterSlot);
            if (previousLineupSlot >= 0)
            {
                rosterSlots[previousLineupSlot] = Empty;
            }

            rosterSlots[lineupSlot] = rosterSlot;
            return true;
        }

        public void RemoveAt(int lineupSlot)
        {
            ValidateLineupSlot(lineupSlot);
            rosterSlots[lineupSlot] = Empty;
        }

        public void RemoveRosterSlot(int rosterSlot)
        {
            int lineupSlot = FindLineupSlotOf(rosterSlot);
            if (lineupSlot >= 0)
            {
                rosterSlots[lineupSlot] = Empty;
            }
        }

        public void SwapRosterSlots(int first, int second)
        {
            if (first == second)
            {
                return;
            }

            for (int i = 0; i < SlotCount; i++)
            {
                if (rosterSlots[i] == first)
                {
                    rosterSlots[i] = second;
                }
                else if (rosterSlots[i] == second)
                {
                    rosterSlots[i] = first;
                }
            }
        }

        public void Clear()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                rosterSlots[i] = Empty;
            }
        }

        public bool IsValid(Roster roster)
        {
            if (roster == null)
            {
                return false;
            }

            var seen = new bool[Roster.SlotCount];
            for (int i = 0; i < SlotCount; i++)
            {
                int rosterSlot = rosterSlots[i];
                if (rosterSlot < 0 || rosterSlot >= Roster.SlotCount)
                {
                    return false;
                }

                if (seen[rosterSlot])
                {
                    return false;
                }

                seen[rosterSlot] = true;

                if (roster.Get(rosterSlot) == null)
                {
                    return false;
                }
            }

            return true;
        }

        public bool HasAnyValid(Roster roster)
        {
            if (roster == null)
            {
                return false;
            }

            for (int i = 0; i < SlotCount; i++)
            {
                int rosterSlot = rosterSlots[i];
                if (rosterSlot >= 0 && rosterSlot < Roster.SlotCount && roster.Get(rosterSlot) != null)
                {
                    return true;
                }
            }

            return false;
        }

        public VerityInstance[] BuildPartialInstances(Roster roster)
        {
            if (roster == null)
            {
                throw new ArgumentNullException(nameof(roster));
            }

            var instances = new VerityInstance[SlotCount];
            for (int i = 0; i < SlotCount; i++)
            {
                instances[i] = Resolve(i, roster);
            }

            return instances;
        }

        public VerityInstance Resolve(int lineupSlot, Roster roster)
        {
            ValidateLineupSlot(lineupSlot);
            if (roster == null)
            {
                throw new ArgumentNullException(nameof(roster));
            }

            int rosterSlot = rosterSlots[lineupSlot];
            if (rosterSlot < 0 || rosterSlot >= Roster.SlotCount)
            {
                return null;
            }

            return roster.Get(rosterSlot);
        }

        public void PruneInvalid(Roster roster)
        {
            if (roster == null)
            {
                throw new ArgumentNullException(nameof(roster));
            }

            for (int i = 0; i < SlotCount; i++)
            {
                int rosterSlot = rosterSlots[i];
                if (rosterSlot < 0 || rosterSlot >= Roster.SlotCount || roster.Get(rosterSlot) == null)
                {
                    rosterSlots[i] = Empty;
                }
            }
        }

        private static void ValidateLineupSlot(int lineupSlot)
        {
            if (lineupSlot < 0 || lineupSlot >= SlotCount)
            {
                throw new ArgumentOutOfRangeException(nameof(lineupSlot));
            }
        }
    }
}
