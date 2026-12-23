using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Status Effects/Stun", fileName = "StunEffect")]
    public sealed class StunEffectDefinition : StatusEffect
    {
        public override ActiveStatusEffect CreateRuntime(BattleUnit source, float startTime, float duration, int damagePerSecond)
        {
            return new StunEffect(this, source, startTime, duration);
        }
    }
}
