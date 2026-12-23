using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Status Effects/Poison", fileName = "PoisonEffect")]
    public sealed class PoisonEffectDefinition : StatusEffect
    {
        public override ActiveStatusEffect CreateRuntime(BattleUnit source, float startTime, float duration, int damagePerSecond)
        {
            return new PoisonEffect(this, source, startTime, duration, damagePerSecond);
        }
    }
}
