using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Status Effects/Clone", fileName = "CloneEffect")]
    public sealed class CloneEffectDefinition : StatusEffect
    {
        public override ActiveStatusEffect CreateRuntime(BattleUnit source, float startTime, float duration, int damagePerSecond)
        {
            return new CloneEffect(this, source, startTime, duration);
        }
    }
}
