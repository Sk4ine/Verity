using System;
using Verity.Data;

namespace Verity.Core
{
    public abstract class ActiveStatusEffect
    {
        protected ActiveStatusEffect(StatusEffect definition, BattleUnit source, float startTime, float duration)
        {
            Definition = definition;
            Source = source;
            ExpiresAt = startTime + Math.Max(0f, duration);
        }

        public StatusEffect Definition { get; }
        public BattleUnit Source { get; internal set; }
        public float ExpiresAt { get; private set; }

        public bool IsActiveAt(float time)
        {
            return ExpiresAt > time;
        }

        internal void Refresh(float startTime, float duration)
        {
            float until = startTime + Math.Max(0f, duration);
            if (until > ExpiresAt)
            {
                ExpiresAt = until;
            }
        }

        internal virtual void RefreshFrom(BattleUnit source, float startTime, float duration, int damagePerSecond)
        {
            Refresh(startTime, duration);
            Source = source;
        }

        public abstract void OnTick(BattleSimulation simulation, BattleUnit target, float deltaTime);
    }
}
