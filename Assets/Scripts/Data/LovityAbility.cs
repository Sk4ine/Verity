using System.Collections.Generic;
using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Abilities/Lovity", fileName = "LovityAbility")]
    public sealed class LovityAbility : VerityAbility
    {
        [SerializeField] [Min(0.1f)] private float healInterval = 3f;
        [SerializeField] [Min(1)] private int healAmount = 2;
        [SerializeField] private bool includeSelf = true;

        public float HealInterval => healInterval;
        public int HealAmount => healAmount;
        public bool IncludeSelf => includeSelf;

        public override void OnTick(BattleContext context, BattleUnit self, float deltaTime)
        {
            if (deltaTime <= 0f || !self.IsAlive)
            {
                return;
            }

            State state = self.GetAbilityState<State>();
            state.Timer += deltaTime;

            while (state.Timer + 1e-4f >= healInterval)
            {
                state.Timer -= healInterval;
                HealLowestAlly(context, self);
            }
        }

        private void HealLowestAlly(BattleContext context, BattleUnit self)
        {
            IReadOnlyList<BattleUnit> allies = context.UnitsOf(self.Side);
            BattleUnit best = null;
            for (int i = 0; i < allies.Count; i++)
            {
                BattleUnit ally = allies[i];
                if (!ally.IsAlive || ally.IsClone)
                {
                    continue;
                }

                if (!includeSelf && ally == self)
                {
                    continue;
                }

                if (best == null || ally.Hp < best.Hp)
                {
                    best = ally;
                }
            }

            if (best != null)
            {
                context.Heal(best, ScalePower(healAmount, self));
            }
        }

        private sealed class State
        {
            public float Timer;

            public State()
            {
            }
        }
    }
}
