using System.Collections.Generic;
using UnityEngine;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Verity Catalog", fileName = "VerityCatalog")]
    public sealed class VerityCatalog : ScriptableObject
    {
        [SerializeField] private List<VerityDefinition> definitions = new List<VerityDefinition>();
        [SerializeField] private List<VerityAffix> affixes = new List<VerityAffix>();
        [SerializeField] [Range(0f, 1f)] private float affixChance = 0.25f;
        [SerializeField] [Min(0)] private int startingCurrency = 100;
        [SerializeField] [Min(0)] private int rouletteCost = 10;
        [SerializeField] [Min(0)] private int upgradeCost = 25;
        [SerializeField] [Min(0)] private int roundWinReward = 30;
        [SerializeField] [Min(0)] private float roundRewardGrowthPerRound = 0.1f;

        public float AffixChance => Mathf.Clamp01(affixChance);
        public int StartingCurrency => Mathf.Max(0, startingCurrency);
        public int RouletteCost => Mathf.Max(0, rouletteCost);
        public int UpgradeCost => Mathf.Max(0, upgradeCost);
        public int RoundWinReward => Mathf.Max(0, roundWinReward);
        public float RoundRewardGrowthPerRound => Mathf.Max(0f, roundRewardGrowthPerRound);

        public List<VerityAffix> GetAffixPool()
        {
            return BuildWeightedPool(affixes);
        }

        public List<VerityDefinition> GetRoulettePool()
        {
            return BuildWeightedPool(definitions);
        }

        private static List<T> BuildWeightedPool<T>(List<T> source) where T : class, IRouletteWeighted
        {
            var pool = new List<T>();
            for (int i = 0; i < source.Count; i++)
            {
                T candidate = source[i];
                if (candidate != null && candidate.RouletteWeight > 0)
                {
                    pool.Add(candidate);
                }
            }

            return pool;
        }
    }
}
