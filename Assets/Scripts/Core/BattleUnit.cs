using System;
using System.Collections.Generic;
using Verity.Data;

namespace Verity.Core
{
    public sealed class BattleUnit
    {
        private object abilityState;
        private readonly List<ActiveStatusEffect> statusEffects = new List<ActiveStatusEffect>();

        public BattleSide Side { get; }
        public int Slot { get; }
        public VerityDefinition Definition { get; }
        public VerityAffix Affix { get; }
        public int Level { get; }
        public VerityAbility Ability { get; }
        public bool IsClone { get; }
        public BattleUnit CloneOwner { get; }
        public int MaxHp { get; }
        public int Hp { get; internal set; }
        public int Attack { get; }
        public float AttackInterval { get; }
        public float NextAttackTime { get; internal set; }
        public IReadOnlyList<ActiveStatusEffect> StatusEffects => statusEffects;
        public bool IsAlive => Hp > 0;

        public float StunExpiresAt
        {
            get
            {
                StunEffect stun = GetStatus<StunEffect>();
                return stun != null ? stun.ExpiresAt : 0f;
            }
        }

        internal BattleUnit(BattleSide side, int slot, VerityInstance instance)
            : this(side, slot, instance.Definition, instance.Affix, instance.Level, instance.Attack, instance.AttackInterval, instance.MaxHp, false, null)
        {
        }

        internal BattleUnit(
            BattleSide side,
            int slot,
            VerityDefinition definition,
            VerityAffix affix,
            int level,
            int attack,
            float attackInterval,
            int maxHp,
            bool isClone,
            BattleUnit cloneOwner)
        {
            Side = side;
            Slot = slot;
            Definition = definition;
            Affix = affix;
            Level = Math.Max(1, level);
            IsClone = isClone;
            CloneOwner = cloneOwner;
            Ability = isClone ? null : definition.Ability;
            MaxHp = Math.Max(1, maxHp);
            Hp = MaxHp;
            Attack = Math.Max(0, attack);
            AttackInterval = attackInterval;
            NextAttackTime = AttackInterval;
        }

        public bool IsStunnedAt(float time)
        {
            return HasStatus<StunEffect>(time);
        }

        public bool IsPoisonedAt(float time)
        {
            return HasStatus<PoisonEffect>(time);
        }

        public bool IsCloneMarkedAt(float time)
        {
            return HasStatus<CloneEffect>(time);
        }

        public bool HasStatus<T>(float time) where T : ActiveStatusEffect
        {
            return GetActiveStatus<T>(time) != null;
        }

        public T GetStatus<T>() where T : ActiveStatusEffect
        {
            for (int i = 0; i < statusEffects.Count; i++)
            {
                if (statusEffects[i] is T typed)
                {
                    return typed;
                }
            }

            return null;
        }

        public T GetActiveStatus<T>(float time) where T : ActiveStatusEffect
        {
            for (int i = 0; i < statusEffects.Count; i++)
            {
                if (statusEffects[i] is T typed && typed.IsActiveAt(time))
                {
                    return typed;
                }
            }

            return null;
        }

        internal void AddStatus(ActiveStatusEffect effect)
        {
            if (effect != null)
            {
                statusEffects.Add(effect);
            }
        }

        internal void RemoveExpiredStatuses(float time)
        {
            statusEffects.RemoveAll(effect => !effect.IsActiveAt(time));
        }

        public T GetAbilityState<T>() where T : class, new()
        {
            if (abilityState is T state)
            {
                return state;
            }

            state = new T();
            abilityState = state;
            return state;
        }
    }
}
