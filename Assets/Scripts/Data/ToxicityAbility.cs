using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Abilities/Toxicity", fileName = "ToxicityAbility")]
    public sealed class ToxicityAbility : VerityAbility
    {
        [SerializeField] [Min(0.1f)] private float poisonDuration = 5f;
        [SerializeField] [Min(0)] private int poisonDamagePerSecond = 2;
        [SerializeField] private PoisonEffectDefinition poisonEffect;

        public float PoisonDuration => poisonDuration;
        public int PoisonDamagePerSecond => poisonDamagePerSecond;

        public override void OnDealDamage(BattleContext context, BattleUnit self, BattleUnit target, int damageDealt)
        {
            if (damageDealt <= 0 || target == null || target.IsClone || context.IsPoisonTick)
            {
                return;
            }

            context.Poison(self, target, poisonEffect, ScaleDuration(poisonDuration, self), ScalePower(poisonDamagePerSecond, self));
        }
    }
}
