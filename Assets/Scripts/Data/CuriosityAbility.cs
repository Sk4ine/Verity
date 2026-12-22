using System.Collections.Generic;
using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Abilities/Curiosity", fileName = "CuriosityAbility")]
    public sealed class CuriosityAbility : VerityAbility
    {
        [SerializeField] [Min(0)] private int bonusPerHit = 2;

        public int BonusPerHit => bonusPerHit;

        public override BattleUnit SelectTarget(BattleContext context, BattleUnit self, IReadOnlyList<BattleUnit> opponents)
        {
            State state = self.GetAbilityState<State>();
            if (state.Target != null && state.Target.IsAlive && !state.Target.IsClone)
            {
                return state.Target;
            }

            state.Target = context.FindDefaultTarget(self);
            state.BonusDamage = 0;
            return state.Target;
        }

        public override void OnBeforeAttack(BattleContext context, BattleUnit self, BattleUnit target, ref int damage)
        {
            State state = self.GetAbilityState<State>();
            damage += state.BonusDamage;
        }

        public override void OnDealDamage(BattleContext context, BattleUnit self, BattleUnit target, int damageDealt)
        {
            if (damageDealt <= 0)
            {
                return;
            }

            State state = self.GetAbilityState<State>();
            state.BonusDamage += ScalePower(bonusPerHit, self);
        }

        private sealed class State
        {
            public BattleUnit Target;
            public int BonusDamage;

            public State()
            {
            }
        }
    }
}
