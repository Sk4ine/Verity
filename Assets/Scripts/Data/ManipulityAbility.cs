using System.Collections.Generic;
using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Abilities/Manipulity", fileName = "ManipulityAbility")]
    public sealed class ManipulityAbility : VerityAbility
    {
        [SerializeField] [Min(0.1f)] private float stunInterval = 7f;
        [SerializeField] [Min(0.1f)] private float stunDuration = 3f;
        [SerializeField] private StunEffectDefinition stunEffect;

        public float StunInterval => stunInterval;
        public float StunDuration => stunDuration;

        public override void OnTick(BattleContext context, BattleUnit self, float deltaTime)
        {
            if (deltaTime <= 0f || !self.IsAlive)
            {
                return;
            }

            State state = self.GetAbilityState<State>();
            state.Timer += deltaTime;

            while (state.Timer + 1e-4f >= stunInterval)
            {
                state.Timer -= stunInterval;
                BattleSide enemySide = self.Side == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
                IReadOnlyList<BattleUnit> enemies = context.UnitsOf(enemySide);
                var candidates = new List<BattleUnit>();
                for (int i = 0; i < enemies.Count; i++)
                {
                    BattleUnit enemy = enemies[i];
                    if (!enemy.IsClone && enemy.IsAlive)
                    {
                        candidates.Add(enemy);
                    }
                }

                if (candidates.Count > 0)
                {
                    BattleUnit target = candidates[context.Rng.Next(candidates.Count)];
                    context.Stun(target, stunEffect, ScaleDuration(stunDuration, self));
                }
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
