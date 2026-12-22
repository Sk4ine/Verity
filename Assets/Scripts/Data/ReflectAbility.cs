using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Abilities/Reflect", fileName = "ReflectAbility")]
    public sealed class ReflectAbility : VerityAbility
    {
        [SerializeField] [Range(0f, 1f)] private float reflectChance = 0.5f;

        public float ReflectChance => reflectChance;

        public override void OnTakeDamage(BattleContext context, BattleUnit self, BattleUnit attacker, int damageTaken)
        {
            if (attacker == null || !attacker.IsAlive || damageTaken <= 0)
            {
                return;
            }

            State state = self.GetAbilityState<State>();
            if (state.IsReflecting)
            {
                return;
            }

            if (context.Rng.NextDouble() >= ScaleChance(reflectChance, self))
            {
                return;
            }

            state.IsReflecting = true;
            try
            {
                context.DealDamage(self, attacker, damageTaken);
            }
            finally
            {
                state.IsReflecting = false;
            }
        }

        private sealed class State
        {
            public bool IsReflecting;

            public State()
            {
            }
        }
    }
}
