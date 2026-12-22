using System;
using System.Collections.Generic;
using Verity.Data;

namespace Verity.Core
{
    public static class RouletteService
    {
        public static VerityInstance RollInstance(VerityCatalog catalog, Random rng, int level = 1)
        {
            VerityDefinition definition = Roll(catalog, rng);
            if (definition == null)
            {
                return null;
            }

            VerityAffix affix = null;
            if (rng.NextDouble() < catalog.AffixChance)
            {
                affix = RollAffix(catalog, rng);
            }

            return new VerityInstance(definition, affix, level);
        }

        public static VerityAffix RollAffix(VerityCatalog catalog, Random rng)
        {
            if (catalog == null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            List<VerityAffix> pool = catalog.GetAffixPool();
            if (pool.Count == 0)
            {
                return null;
            }

            long totalWeight = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                totalWeight += pool[i].RouletteWeight;
            }

            if (totalWeight <= 0)
            {
                return null;
            }

            double pick = rng.NextDouble() * totalWeight;
            double cumulative = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                cumulative += pool[i].RouletteWeight;
                if (pick < cumulative)
                {
                    return pool[i];
                }
            }

            return pool[pool.Count - 1];
        }

        public static VerityDefinition Roll(VerityCatalog catalog, Random rng)
        {
            if (catalog == null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            List<VerityDefinition> pool = catalog.GetRoulettePool();
            if (pool.Count == 0)
            {
                return null;
            }

            long totalWeight = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                totalWeight += pool[i].RouletteWeight;
            }

            if (totalWeight <= 0)
            {
                return null;
            }

            double pick = rng.NextDouble() * totalWeight;
            double cumulative = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                cumulative += pool[i].RouletteWeight;
                if (pick < cumulative)
                {
                    return pool[i];
                }
            }

            return pool[pool.Count - 1];
        }
    }
}
