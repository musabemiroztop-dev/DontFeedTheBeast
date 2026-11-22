using System;

namespace DontFeedTheBeast.Player
{
    internal sealed class AttackTiming
    {
        private readonly double unlockWeight;
        private readonly double relockWeight;
        private double readyAt;

        public AttackTiming(double unlockWeight, double relockWeight)
        {
            this.unlockWeight = unlockWeight;
            this.relockWeight = relockWeight;
        }

        public bool IsUnlocked { get; private set; }

        public void UpdateWeight(double weight)
        {
            IsUnlocked = weight >= (IsUnlocked ? relockWeight : unlockWeight);
        }

        public void Reset(double weight)
        {
            IsUnlocked = weight >= unlockWeight;
            readyAt = 0d;
        }

        public float RemainingAt(double time) => (float)Math.Max(0d, readyAt - time);

        public void StartCooldown(double time, float cooldown) => readyAt = time + cooldown;
    }
}
