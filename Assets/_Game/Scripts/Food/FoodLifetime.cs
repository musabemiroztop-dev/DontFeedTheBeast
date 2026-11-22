using System;

namespace DontFeedTheBeast.Food
{
    public sealed class FoodLifetime
    {
        private readonly double expiresAt;
        private readonly double warnsAt;

        public FoodLifetime(double spawnedAt, double duration, double warningDuration)
        {
            expiresAt = spawnedAt + duration;
            warnsAt = expiresAt - Math.Min(duration, warningDuration);
        }

        public bool IsCollected { get; private set; }

        public bool IsExpired(double now) => now >= expiresAt;

        public bool IsWarning(double now) => !IsCollected && now >= warnsAt && !IsExpired(now);

        public bool TryCollect(double now)
        {
            if (IsCollected || IsExpired(now))
                return false;

            IsCollected = true;
            return true;
        }
    }
}
