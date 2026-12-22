using Verity.Data;

namespace Verity.Core
{
    public sealed class StunEffect : ActiveStatusEffect
    {
        public StunEffect(StunEffectDefinition definition, BattleUnit source, float startTime, float duration)
            : base(definition, source, startTime, duration)
        {
        }

        public override void OnTick(BattleSimulation simulation, BattleUnit target, float deltaTime)
        {
        }
    }
}
