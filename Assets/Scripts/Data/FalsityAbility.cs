using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Abilities/Falsity", fileName = "FalsityAbility")]
    public sealed class FalsityAbility : VerityAbility
    {
        [SerializeField] [Min(1)] private int cloneHp = 9;
        [SerializeField] private CloneEffectDefinition cloneEffect;

        public int CloneHp => cloneHp;

        public override void OnBattleStart(BattleContext context, BattleUnit self)
        {
            context.SpawnClone(self, Mathf.Max(1, ScalePower(cloneHp, self)), cloneEffect);
        }
    }
}
