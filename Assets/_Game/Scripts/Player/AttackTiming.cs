using System;

namespace DontFeedTheBeast.Player
{
    internal sealed class AttackTiming
    {
        private readonly double unlockWeight;
        private readonly double relockWeight;
        private double readyAt;
        private bool isStarting;

        public AttackTiming(double unlockWeight, double relockWeight)
        {
            this.unlockWeight = unlockWeight;
            this.relockWeight = relockWeight;
        }

        public bool IsUnlocked { get; private set; }
        public double UnlockWeightKg => unlockWeight;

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

        public bool CanStart(double time) => IsUnlocked && !isStarting && time >= readyAt;

        public bool TryStart(double time, float cooldown, Func<bool> trySpendEnergy)
        {
            if (!CanStart(time))
                return false;

            // Spending can notify resource listeners synchronously.
            isStarting = true;
            try
            {
                if (!trySpendEnergy())
                    return false;

                readyAt = time + cooldown;
                return true;
            }
            finally
            {
                isStarting = false;
            }
        }
    }
}
