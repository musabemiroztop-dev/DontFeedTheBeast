using System;

namespace DontFeedTheBeast.Player
{
    internal sealed class DodgeTiming
    {
        private float activeRemaining;
        private double readyAt;

        public bool IsActive => activeRemaining > 0f;

        public float GetCooldownRemaining(double simulationTime)
        {
            return (float)Math.Max(0d, readyAt - simulationTime);
        }

        public void Reset()
        {
            activeRemaining = 0f;
            readyAt = 0d;
        }

        public bool TryStart(float duration, float cooldown, double simulationTime)
        {
            if (IsActive || simulationTime < readyAt || duration <= 0f)
                return false;

            activeRemaining = duration;
            readyAt = simulationTime + cooldown;
            return true;
        }

        public float Step(float deltaTime)
        {
            float activeDelta = Math.Min(deltaTime, activeRemaining);
            activeRemaining -= activeDelta;
            return activeDelta;
        }
    }
}
