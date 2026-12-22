using System;
using System.Collections.Generic;
using Verity.Data;

namespace Verity.Core
{
    public sealed class BattleContext
    {
        private readonly BattleSimulation simulation;

        internal BattleContext(BattleSimulation simulation)
        {
            this.simulation = simulation;
        }

        public IReadOnlyList<BattleUnit> PlayerUnits => simulation.PlayerUnits;
        public IReadOnlyList<BattleUnit> EnemyUnits => simulation.EnemyUnits;
        public float Time => simulation.Time;
        public Random Rng => simulation.Rng;

        public IReadOnlyList<BattleUnit> UnitsOf(BattleSide side)
        {
            return simulation.UnitsOf(side);
        }

        public void Heal(BattleUnit unit, int amount)
        {
            simulation.Heal(unit, amount);
        }

        public void DealDamage(BattleUnit source, BattleUnit target, int amount)
        {
            simulation.AbilityDamage(source, target, amount);
        }

        public void Stun(BattleUnit target, StunEffectDefinition definition, float duration)
        {
            simulation.Stun(target, definition, duration);
        }

        public void Poison(BattleUnit source, BattleUnit target, PoisonEffectDefinition definition, float duration, int damagePerSecond)
        {
            simulation.Poison(source, target, definition, duration, damagePerSecond);
        }

        public bool IsPoisonTick => simulation.IsPoisonTick;

        public BattleUnit SpawnClone(BattleUnit owner, int maxHp, CloneEffectDefinition cloneDefinition = null)
        {
            return simulation.SpawnClone(owner, maxHp, cloneDefinition);
        }

        public BattleUnit FindDefaultTarget(BattleUnit unit)
        {
            return simulation.FindDefaultTarget(unit);
        }
    }
}
