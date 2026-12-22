using System;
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

        public IReadOnlyList<VerityDefinition> Definitions => definitions;
        public IReadOnlyList<VerityAffix> Affixes => affixes;
        public float AffixChance => Mathf.Clamp01(affixChance);
        public int StartingCurrency => Mathf.Max(0, startingCurrency);
        public int RouletteCost => Mathf.Max(0, rouletteCost);
        public int UpgradeCost => Mathf.Max(0, upgradeCost);
        public int RoundWinReward => Mathf.Max(0, roundWinReward);
        public float RoundRewardGrowthPerRound => Mathf.Max(0f, roundRewardGrowthPerRound);

        public List<VerityAffix> GetAffixPool()
        {
            var pool = new List<VerityAffix>();
            for (int i = 0; i < affixes.Count; i++)
            {
                VerityAffix candidate = affixes[i];
                if (candidate != null && candidate.RouletteWeight > 0)
                {
                    pool.Add(candidate);
                }
            }

            return pool;
        }

        public bool TryGetById(string id, out VerityDefinition definition)
        {
            definition = null;
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            for (int i = 0; i < definitions.Count; i++)
            {
                VerityDefinition candidate = definitions[i];
                if (candidate != null && string.Equals(candidate.Id, id, StringComparison.Ordinal))
                {
                    definition = candidate;
                    return true;
                }
            }

            return false;
        }

        public List<VerityDefinition> GetRoulettePool()
        {
            var pool = new List<VerityDefinition>();
            for (int i = 0; i < definitions.Count; i++)
            {
                VerityDefinition candidate = definitions[i];
                if (candidate != null && candidate.RouletteWeight > 0)
                {
                    pool.Add(candidate);
                }
            }

            return pool;
        }
    }
}
