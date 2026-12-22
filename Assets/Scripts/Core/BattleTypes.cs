namespace Verity.Core
{
    public enum BattleSide
    {
        Player = 0,
        Enemy = 1
    }

    public enum BattleEventType
    {
        Attack,
        Heal
    }

    public struct BattleEvent
    {
        public BattleEventType Type;
        public float Time;
        public BattleSide Side;
        public int Slot;
        public BattleSide TargetSide;
        public int TargetSlot;
        public int Amount;

        public static BattleEvent Attack(float time, BattleSide attackerSide, int attackerSlot, BattleSide targetSide, int targetSlot, int amount)
        {
            return new BattleEvent
            {
                Type = BattleEventType.Attack,
                Time = time,
                Side = attackerSide,
                Slot = attackerSlot,
                TargetSide = targetSide,
                TargetSlot = targetSlot,
                Amount = amount
            };
        }

        public static BattleEvent Heal(float time, BattleSide side, int slot, int amount)
        {
            return new BattleEvent
            {
                Type = BattleEventType.Heal,
                Time = time,
                Side = side,
                Slot = slot,
                Amount = amount
            };
        }

    }
}
