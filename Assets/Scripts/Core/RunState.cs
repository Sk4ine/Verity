using System;
using System.Collections.Generic;

namespace Verity.Core
{
    public sealed class RoundRecord
    {
        public int Round { get; }
        public bool PlayerWon { get; }
        public IReadOnlyList<string> PlayerVerityIds { get; }
        public IReadOnlyList<string> EnemyVerityIds { get; }

        public RoundRecord(int round, bool playerWon, IReadOnlyList<string> playerVerityIds, IReadOnlyList<string> enemyVerityIds)
        {
            Round = round;
            PlayerWon = playerWon;
            PlayerVerityIds = playerVerityIds;
            EnemyVerityIds = enemyVerityIds;
        }
    }

    public sealed class RunState
    {
        public RunState(int startingCurrency = 0)
        {
            Currency = Math.Max(0, startingCurrency);
        }

        public Roster Roster { get; } = new Roster();
        public Lineup Lineup { get; } = new Lineup();
        public int CurrentRound { get; internal set; } = 1;
        public int Currency { get; internal set; }
        public List<RoundRecord> History { get; } = new List<RoundRecord>();
    }
}
