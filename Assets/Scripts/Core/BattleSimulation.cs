using System;
using System.Collections.Generic;
using Verity.Data;

namespace Verity.Core
{
    public sealed class BattleSimulation
    {
        private const float TieEpsilon = 1e-5f;
        private const float CloneEffectDuration = 9999f;

        private readonly List<BattleUnit> playerUnits = new List<BattleUnit>();
        private readonly List<BattleUnit> enemyUnits = new List<BattleUnit>();
        private readonly List<BattleEvent> pendingEvents = new List<BattleEvent>();
        private readonly List<BattleEvent> frameEvents = new List<BattleEvent>();
        private readonly BattleContext context;
        private readonly Random rng;
        private List<BattleEvent> outputEvents;

        public float Time { get; private set; }
        public bool IsFinished { get; private set; }
        public bool IsPoisonTick { get; private set; }
        public BattleSide? Winner { get; private set; }
        public IReadOnlyList<BattleUnit> PlayerUnits => playerUnits;
        public IReadOnlyList<BattleUnit> EnemyUnits => enemyUnits;
        public Random Rng => rng;

        public BattleSimulation(
            IReadOnlyList<VerityInstance> playerLineup,
            IReadOnlyList<VerityInstance> enemyLineup,
            int seed = 0)
        {
            if (playerLineup == null)
            {
                throw new ArgumentNullException(nameof(playerLineup));
            }

            if (enemyLineup == null)
            {
                throw new ArgumentNullException(nameof(enemyLineup));
            }

            rng = new Random(seed);
            context = new BattleContext(this);
            outputEvents = pendingEvents;
            CreateUnits(BattleSide.Player, playerLineup, playerUnits);
            CreateUnits(BattleSide.Enemy, enemyLineup, enemyUnits);
            FireBattleStart(playerUnits);
            FireBattleStart(enemyUnits);
            outputEvents = null;
            CheckFinished(null);
        }

        public BattleUnit FindTargetFor(BattleUnit attacker)
        {
            if (attacker == null)
            {
                throw new ArgumentNullException(nameof(attacker));
            }

            return FindTarget(attacker);
        }

        public BattleUnit FindDefaultTarget(BattleUnit attacker)
        {
            if (attacker == null)
            {
                throw new ArgumentNullException(nameof(attacker));
            }

            List<BattleUnit> opponents = attacker.Side == BattleSide.Player ? enemyUnits : playerUnits;
            for (int i = 0; i < opponents.Count; i++)
            {
                BattleUnit candidate = opponents[i];
                if (!candidate.IsClone && candidate.IsAlive && candidate.Slot == attacker.Slot)
                {
                    return candidate;
                }
            }

            BattleUnit best = null;
            int bestDistance = int.MaxValue;
            for (int i = 0; i < opponents.Count; i++)
            {
                BattleUnit candidate = opponents[i];
                if (candidate.IsClone || !candidate.IsAlive)
                {
                    continue;
                }

                int distance = Math.Abs(candidate.Slot - attacker.Slot);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            return best;
        }

        public IReadOnlyList<BattleUnit> UnitsOf(BattleSide side)
        {
            return side == BattleSide.Player ? playerUnits : enemyUnits;
        }

        public BattleUnit SpawnClone(BattleUnit owner, int maxHp, CloneEffectDefinition cloneDefinition = null)
        {
            if (IsFinished || owner == null || !owner.IsAlive || maxHp <= 0)
            {
                return null;
            }

            List<BattleUnit> units = owner.Side == BattleSide.Player ? playerUnits : enemyUnits;
            int cloneSlot = -1;
            for (int offset = -1; offset <= 1; offset += 2)
            {
                int candidate = owner.Slot + offset;
                if (candidate < 0 || candidate >= Lineup.SlotCount)
                {
                    continue;
                }

                bool occupied = false;
                for (int i = 0; i < units.Count; i++)
                {
                    if (units[i].IsAlive && units[i].Slot == candidate)
                    {
                        occupied = true;
                        break;
                    }
                }

                if (!occupied)
                {
                    cloneSlot = candidate;
                    break;
                }
            }

            if (cloneSlot < 0)
            {
                return null;
            }

            int cloneAttack = (int)Math.Round(owner.Attack * 0.5, MidpointRounding.AwayFromZero);
            var clone = new BattleUnit(owner.Side, cloneSlot, owner.Definition, owner.Affix, owner.Level, cloneAttack, owner.AttackInterval, maxHp, true, owner);
            units.Add(clone);
            if (cloneDefinition != null)
            {
                clone.AddStatus(new CloneEffect(cloneDefinition, owner, Time, CloneEffectDuration));
            }

            return clone;
        }

        public IReadOnlyList<BattleEvent> Advance(float deltaTime)
        {
            frameEvents.Clear();
            if (pendingEvents.Count > 0)
            {
                frameEvents.AddRange(pendingEvents);
                pendingEvents.Clear();
            }

            if (deltaTime < 0f)
            {
                deltaTime = 0f;
            }

            if (IsFinished)
            {
                return frameEvents;
            }

            float targetTime = Time + deltaTime;
            outputEvents = frameEvents;
            try
            {
                TickStatuses(deltaTime);
                if (!IsFinished)
                {
                    TickAbilities(playerUnits, deltaTime);
                }
                if (!IsFinished)
                {
                    TickAbilities(enemyUnits, deltaTime);
                }

                while (!IsFinished)
                {
                    BattleUnit attacker = FindNextAttacker(targetTime, out float fireTime);
                    if (attacker == null)
                    {
                        break;
                    }

                    Time = fireTime;
                    Fire(attacker);
                    attacker.NextAttackTime = fireTime + attacker.AttackInterval;
                }
            }
            finally
            {
                outputEvents = null;
            }

            if (!IsFinished)
            {
                Time = targetTime;
            }

            return frameEvents;
        }

        internal void Heal(BattleUnit unit, int amount)
        {
            if (IsFinished || unit == null || unit.IsClone || !unit.IsAlive || amount <= 0)
            {
                return;
            }

            int before = unit.Hp;
            unit.Hp = Math.Min(unit.MaxHp, unit.Hp + amount);
            int healed = unit.Hp - before;
            if (healed > 0)
            {
                Emit(BattleEvent.Heal(Time, unit.Side, unit.Slot, healed));
            }
        }

        internal void Stun(BattleUnit target, StunEffectDefinition definition, float duration)
        {
            if (IsFinished || target == null || target.IsClone || !target.IsAlive || duration <= 0f || definition == null)
            {
                return;
            }

            StunEffect existing = target.GetActiveStatus<StunEffect>(Time);
            if (existing != null)
            {
                existing.Refresh(Time, duration);
            }
            else
            {
                target.AddStatus(new StunEffect(definition, null, Time, duration));
            }
        }

        internal void Poison(BattleUnit source, BattleUnit target, PoisonEffectDefinition definition, float duration, int damagePerSecond)
        {
            if (IsFinished || target == null || target.IsClone || !target.IsAlive || duration <= 0f || damagePerSecond <= 0 || definition == null)
            {
                return;
            }

            PoisonEffect existing = target.GetActiveStatus<PoisonEffect>(Time);
            if (existing != null)
            {
                existing.Refresh(Time, duration);
                existing.DamagePerSecond = damagePerSecond;
                existing.Source = source;
            }
            else
            {
                target.AddStatus(new PoisonEffect(definition, source, Time, duration, damagePerSecond));
            }
        }

        internal void DealStatusDamage(BattleUnit source, BattleUnit target, int amount)
        {
            IsPoisonTick = true;
            AbilityDamage(source, target, amount);
            IsPoisonTick = false;
        }

        private void TickStatuses(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            TickStatusesForSide(playerUnits, deltaTime);
            if (!IsFinished)
            {
                TickStatusesForSide(enemyUnits, deltaTime);
            }
        }

        private void TickStatusesForSide(List<BattleUnit> units, float deltaTime)
        {
            for (int i = 0; i < units.Count; i++)
            {
                BattleUnit unit = units[i];
                if (!unit.IsAlive)
                {
                    continue;
                }

                unit.RemoveExpiredStatuses(Time);
                IReadOnlyList<ActiveStatusEffect> effects = unit.StatusEffects;
                for (int j = 0; j < effects.Count; j++)
                {
                    effects[j].OnTick(this, unit, deltaTime);
                    if (IsFinished || !unit.IsAlive)
                    {
                        break;
                    }
                }

                if (IsFinished)
                {
                    return;
                }
            }
        }

        internal void AbilityDamage(BattleUnit source, BattleUnit target, int amount)
        {
            if (IsFinished || source == null || target == null || amount <= 0 || !target.IsAlive)
            {
                return;
            }

            Emit(BattleEvent.Attack(Time, source.Side, source.Slot, target.Side, target.Slot, amount));
            ApplyDamage(source, target, amount);
        }

        private void CreateUnits(BattleSide side, IReadOnlyList<VerityInstance> lineup, List<BattleUnit> target)
        {
            for (int i = 0; i < lineup.Count; i++)
            {
                VerityInstance instance = lineup[i];
                if (instance == null || instance.Definition == null)
                {
                    continue;
                }

                target.Add(new BattleUnit(side, i, instance));
            }
        }

        private void FireBattleStart(List<BattleUnit> units)
        {
            for (int i = 0; i < units.Count; i++)
            {
                BattleUnit unit = units[i];
                VerityAbility ability = unit.Ability;
                if (ability != null)
                {
                    ability.OnBattleStart(context, unit);
                }
            }
        }

        private void TickAbilities(List<BattleUnit> units, float deltaTime)
        {
            for (int i = 0; i < units.Count; i++)
            {
                if (IsFinished)
                {
                    return;
                }

                BattleUnit unit = units[i];
                if (!unit.IsAlive)
                {
                    continue;
                }

                VerityAbility ability = unit.Ability;
                if (ability != null)
                {
                    ability.OnTick(context, unit, deltaTime);
                }
            }
        }

        private BattleUnit FindNextAttacker(float limitTime, out float fireTime)
        {
            BattleUnit best = null;
            float bestTime = 0f;

            for (int i = 0; i < playerUnits.Count; i++)
            {
                BattleUnit unit = playerUnits[i];
                if (!unit.IsAlive)
                {
                    continue;
                }

                float effectiveTime = unit.StunExpiresAt > unit.NextAttackTime
                    ? unit.StunExpiresAt
                    : unit.NextAttackTime;

                if (effectiveTime <= limitTime + TieEpsilon)
                {
                    if (best == null || effectiveTime < bestTime - TieEpsilon)
                    {
                        best = unit;
                        bestTime = effectiveTime;
                    }
                }
            }

            for (int i = 0; i < enemyUnits.Count; i++)
            {
                BattleUnit unit = enemyUnits[i];
                if (!unit.IsAlive)
                {
                    continue;
                }

                float effectiveTime = unit.StunExpiresAt > unit.NextAttackTime
                    ? unit.StunExpiresAt
                    : unit.NextAttackTime;

                if (effectiveTime <= limitTime + TieEpsilon)
                {
                    if (best == null || effectiveTime < bestTime - TieEpsilon)
                    {
                        best = unit;
                        bestTime = effectiveTime;
                    }
                }
            }

            fireTime = bestTime;
            return best;
        }

        private BattleUnit FindTarget(BattleUnit attacker)
        {
            List<BattleUnit> opponents = attacker.Side == BattleSide.Player ? enemyUnits : playerUnits;

            BattleUnit target = null;
            VerityAbility ability = attacker.Ability;
            if (ability != null)
            {
                BattleUnit chosen = ability.SelectTarget(context, attacker, opponents);
                if (chosen != null
                    && chosen.IsAlive
                    && !chosen.IsClone
                    && chosen.Side != attacker.Side
                    && opponents.Contains(chosen))
                {
                    target = chosen;
                }
            }

            if (target == null)
            {
                target = FindDefaultTarget(attacker);
            }

            return target;
        }

        private void Fire(BattleUnit attacker)
        {
            BattleUnit target = FindTarget(attacker);
            if (target == null)
            {
                return;
            }

            int damage = attacker.Attack;
            VerityAbility ability = attacker.Ability;
            if (ability != null)
            {
                ability.OnBeforeAttack(context, attacker, target, ref damage);
            }

            if (damage < 0)
            {
                damage = 0;
            }

            Emit(BattleEvent.Attack(Time, attacker.Side, attacker.Slot, target.Side, target.Slot, damage));
            if (damage > 0)
            {
                ApplyDamage(attacker, target, damage);
            }
        }

        private void ApplyDamage(BattleUnit attacker, BattleUnit target, int damage)
        {
            if (IsFinished || target == null || !target.IsAlive || damage <= 0)
            {
                return;
            }

            int dealt = Math.Min(target.Hp, damage);
            target.Hp -= dealt;

            VerityAbility attackerAbility = attacker != null ? attacker.Ability : null;
            if (attackerAbility != null)
            {
                attackerAbility.OnDealDamage(context, attacker, target, dealt);
            }

            VerityAbility targetAbility = target.Ability;
            if (targetAbility != null)
            {
                targetAbility.OnTakeDamage(context, target, attacker, dealt);
            }

            if (target.Hp <= 0)
            {
                if (targetAbility != null)
                {
                    targetAbility.OnDeath(context, target);
                }
            }

            CheckFinished(attacker != null ? attacker.Side : (BattleSide?)null);
        }

        private void CheckFinished(BattleSide? preferredWinner)
        {
            if (IsFinished)
            {
                return;
            }

            int playerAlive = CountAlive(playerUnits);
            int enemyAlive = CountAlive(enemyUnits);
            if (playerAlive > 0 && enemyAlive > 0)
            {
                return;
            }

            BattleSide winner;
            if (enemyAlive == 0 && playerAlive > 0)
            {
                winner = BattleSide.Player;
            }
            else if (playerAlive == 0 && enemyAlive > 0)
            {
                winner = BattleSide.Enemy;
            }
            else
            {
                winner = preferredWinner ?? BattleSide.Player;
            }

            IsFinished = true;
            Winner = winner;
        }

        private static int CountAlive(List<BattleUnit> units)
        {
            int count = 0;
            for (int i = 0; i < units.Count; i++)
            {
                if (!units[i].IsClone && units[i].IsAlive)
                {
                    count++;
                }
            }

            return count;
        }

        private void Emit(BattleEvent battleEvent)
        {
            if (outputEvents != null)
            {
                outputEvents.Add(battleEvent);
            }
            else
            {
                pendingEvents.Add(battleEvent);
            }
        }
    }
}
