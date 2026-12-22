using System;
using System.Collections.Generic;
using Verity.Data;

namespace Verity.Core
{
    public readonly struct EncounterPlan
    {
        public IReadOnlyList<VerityInstance> EnemyLineup { get; }
        public bool IsFinal { get; }

        public EncounterPlan(IReadOnlyList<VerityInstance> enemyLineup, bool isFinal)
        {
            EnemyLineup = enemyLineup ?? throw new ArgumentNullException(nameof(enemyLineup));
            IsFinal = isFinal;
        }
    }

    public abstract class RunDirector
    {
        public abstract EncounterPlan GenerateEncounter(int round, RunState state);
    }

    public sealed class DefaultRunDirector : RunDirector
    {
        private readonly VerityCatalog catalog;
        private readonly Random rng;
        private readonly int totalRounds;
        private readonly int[] enemyCountsByRound = { 2, 3, 3, 4, 5 };

        public DefaultRunDirector(VerityCatalog catalog, Random rng, int totalRounds = 5, int[] enemyCountsByRound = null)
        {
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            this.rng = rng ?? throw new ArgumentNullException(nameof(rng));
            this.totalRounds = Math.Max(1, totalRounds);
            if (enemyCountsByRound != null && enemyCountsByRound.Length > 0)
            {
                this.enemyCountsByRound = enemyCountsByRound;
            }
        }

        private int GetEnemyCountForRound(int round)
        {
            int index = Math.Min(round - 1, enemyCountsByRound.Length - 1);
            int count = enemyCountsByRound[index];
            return Math.Clamp(count, 1, Lineup.SlotCount);
        }

        public override EncounterPlan GenerateEncounter(int round, RunState state)
        {
            if (round < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(round));
            }

            List<VerityDefinition> pool = catalog.GetRoulettePool();
            if (pool.Count == 0)
            {
                throw new InvalidOperationException("VerityCatalog has no definitions with positive roulette weight.");
            }

            int enemyCount = GetEnemyCountForRound(round);
            var enemyLineup = new VerityInstance[enemyCount];
            for (int i = 0; i < enemyLineup.Length; i++)
            {
                enemyLineup[i] = RouletteService.RollInstance(catalog, rng, round);
            }

            return new EncounterPlan(enemyLineup, round >= totalRounds);
        }
    }
}
