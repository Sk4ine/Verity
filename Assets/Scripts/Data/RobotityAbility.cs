using System;
using System.Collections.Generic;
using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Abilities/Robotity", fileName = "RobotityAbility")]
    public sealed class RobotityAbility : VerityAbility
    {
        [SerializeField] [Range(0f, 1f)] private float bounceChance = 0.35f;
        [SerializeField] [Min(0)] private int bounceDamagePercent = 50;

        public float BounceChance => bounceChance;
        public int BounceDamagePercent => bounceDamagePercent;

        public override void OnDealDamage(BattleContext context, BattleUnit self, BattleUnit target, int damageDealt)
        {
            if (damageDealt <= 0 || target == null || target.IsClone)
            {
                return;
            }

            if (context.Rng.NextDouble() >= ScaleChance(bounceChance, self))
            {
                return;
            }

            int bounceDamage = (int)Math.Round(damageDealt * (bounceDamagePercent / 100f), MidpointRounding.AwayFromZero);
            if (bounceDamage <= 0)
            {
                return;
            }

            BattleSide enemySide = self.Side == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            IReadOnlyList<BattleUnit> enemies = context.UnitsOf(enemySide);
            var candidates = new List<BattleUnit>();
            for (int i = 0; i < enemies.Count; i++)
            {
                BattleUnit enemy = enemies[i];
                if (enemy == target || enemy.IsClone || !enemy.IsAlive)
                {
                    continue;
                }

                if (Math.Abs(enemy.Slot - target.Slot) == 1)
                {
                    candidates.Add(enemy);
                }
            }

            if (candidates.Count == 0)
            {
                return;
            }

            BattleUnit bounceTarget = candidates[context.Rng.Next(candidates.Count)];
            context.DealDamage(self, bounceTarget, bounceDamage);
        }
    }
}
