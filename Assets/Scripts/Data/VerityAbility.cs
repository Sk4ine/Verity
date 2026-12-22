using System.Collections.Generic;
using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    public abstract class VerityAbility : ScriptableObject
    {
        [SerializeField] private float powerPerLevel = 0.1f;

        public float PowerPerLevel => Mathf.Max(0f, powerPerLevel);

        protected float GetLevelFactor(BattleUnit self)
        {
            int level = self != null ? Mathf.Max(1, self.Level) : 1;
            return 1f + PowerPerLevel * (level - 1);
        }

        protected int ScalePower(int baseValue, BattleUnit self)
        {
            return Mathf.Max(0, Mathf.RoundToInt(baseValue * GetLevelFactor(self)));
        }

        protected float ScaleDuration(float baseValue, BattleUnit self)
        {
            return Mathf.Max(0f, baseValue * GetLevelFactor(self));
        }

        protected float ScaleChance(float baseChance, BattleUnit self)
        {
            return Mathf.Clamp01(baseChance * GetLevelFactor(self));
        }

        private void OnValidate()
        {
            if (powerPerLevel < 0f) powerPerLevel = 0f;
        }

        public virtual void OnBattleStart(BattleContext context, BattleUnit self)
        {
        }

        public virtual void OnTick(BattleContext context, BattleUnit self, float deltaTime)
        {
        }

        public virtual BattleUnit SelectTarget(BattleContext context, BattleUnit self, IReadOnlyList<BattleUnit> opponents)
        {
            return null;
        }

        public virtual void OnBeforeAttack(BattleContext context, BattleUnit self, BattleUnit target, ref int damage)
        {
        }

        public virtual void OnDealDamage(BattleContext context, BattleUnit self, BattleUnit target, int damageDealt)
        {
        }

        public virtual void OnTakeDamage(BattleContext context, BattleUnit self, BattleUnit attacker, int damageTaken)
        {
        }

        public virtual void OnDeath(BattleContext context, BattleUnit self)
        {
        }
    }
}
