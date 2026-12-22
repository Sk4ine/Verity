using System;
using Verity.Data;

namespace Verity.Core
{
    public sealed class VerityInstance
    {
        public VerityInstance(VerityDefinition definition, VerityAffix affix = null, int level = 1)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Affix = affix;
            Level = Math.Max(1, level);
        }

        public VerityDefinition Definition { get; }
        public VerityAffix Affix { get; }
        public int Level { get; }

        public string DisplayName => Definition.DisplayName;

        public int MaxHp => ApplyLevelGrowth(
            ApplyModifier(Definition.MaxHp, Affix?.HpFlat ?? 0, Affix?.HpMultiplier ?? 1f, 1),
            Definition.HpGrowthPerLevel, 1);
        public int Attack => ApplyLevelGrowth(
            ApplyModifier(Definition.Attack, Affix?.AttackFlat ?? 0, Affix?.AttackMultiplier ?? 1f, 0),
            Definition.AttackGrowthPerLevel, 0);
        public float AttackInterval => Math.Max(0.05f, Definition.AttackInterval * (Affix?.AttackIntervalMultiplier ?? 1f));

        private int ApplyLevelGrowth(int value, float growthPerLevel, int minimum)
        {
            if (Level <= 1 || growthPerLevel <= 0f)
            {
                return value;
            }

            double grown = value * (1.0 + growthPerLevel * (Level - 1));
            int result = (int)Math.Round(grown, MidpointRounding.AwayFromZero);
            return Math.Max(minimum, result);
        }

        private static int ApplyModifier(int baseValue, int flat, float multiplier, int minimum)
        {
            double value = (baseValue + flat) * multiplier;
            int result = (int)Math.Round(value, MidpointRounding.AwayFromZero);
            return Math.Max(minimum, result);
        }
    }
}
