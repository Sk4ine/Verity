using Verity.Data;

namespace Verity.Core
{
    public sealed class PoisonEffect : ActiveStatusEffect
    {
        private float accumulator;

        public PoisonEffect(PoisonEffectDefinition definition, BattleUnit source, float startTime, float duration, int damagePerSecond)
            : base(definition, source, startTime, duration)
        {
            DamagePerSecond = damagePerSecond;
        }

        public int DamagePerSecond { get; internal set; }

        internal override void RefreshFrom(BattleUnit source, float startTime, float duration, int damagePerSecond)
        {
            base.RefreshFrom(source, startTime, duration, damagePerSecond);
            DamagePerSecond = damagePerSecond;
        }

        public override void OnTick(BattleSimulation simulation, BattleUnit target, float deltaTime)
        {
            accumulator += DamagePerSecond * deltaTime;
            int damage = (int)accumulator;
            if (damage <= 0)
            {
                return;
            }

            accumulator -= damage;
            simulation.DealStatusDamage(Source, target, damage);
        }
    }
}
