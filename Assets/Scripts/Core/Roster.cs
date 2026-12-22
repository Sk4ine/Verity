using System;
using Verity.Data;

namespace Verity.Core
{
    public sealed class Roster
    {
        public const int SlotCount = 7;

        private readonly VerityInstance[] slots = new VerityInstance[SlotCount];

        public VerityInstance this[int index] => Get(index);

        public int Count
        {
            get
            {
                int count = 0;
                for (int i = 0; i < SlotCount; i++)
                {
                    if (slots[i] != null)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public bool HasEmptySlot => FindFirstEmptySlot() >= 0;

        public VerityInstance Get(int index)
        {
            ValidateIndex(index);
            return slots[index];
        }

        public int FindFirstEmptySlot()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                if (slots[i] == null)
                {
                    return i;
                }
            }

            return -1;
        }

        public VerityInstance Replace(int index, VerityInstance definition)
        {
            ValidateIndex(index);
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            VerityInstance previous = slots[index];
            slots[index] = definition;
            return previous;
        }

        public void Set(int index, VerityInstance definition)
        {
            ValidateIndex(index);
            slots[index] = definition;
        }

        public void Swap(int first, int second)
        {
            ValidateIndex(first);
            ValidateIndex(second);
            (slots[first], slots[second]) = (slots[second], slots[first]);
        }

        private static void ValidateIndex(int index)
        {
            if (index < 0 || index >= SlotCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
        }
    }
}
