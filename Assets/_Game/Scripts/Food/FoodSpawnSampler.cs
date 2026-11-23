using System;

namespace DontFeedTheBeast.Food
{
    internal static class FoodSpawnSampler
    {
        internal const int MaximumAttempts = 32;

        internal static bool TryFind(Random random, float minX, float maxX, float minZ, float maxZ,
            Func<(float X, float Z), bool> isClear, out (float X, float Z) position)
        {
            if (minX < maxX && minZ < maxZ)
            {
                for (int attempt = 0; attempt < MaximumAttempts; attempt++)
                {
                    // Averaging two uniform samples favors the center. The uniform branch keeps
                    // the probability positive across the entire rectangle, including corners.
                    bool favorCenter = random.NextDouble() < 0.55d;
                    var candidate = (SampleAxis(random, minX, maxX, favorCenter),
                        SampleAxis(random, minZ, maxZ, favorCenter));
                    if (isClear(candidate))
                    {
                        position = candidate;
                        return true;
                    }
                }
            }

            position = default;
            return false;
        }

        private static float SampleAxis(Random random, float min, float max, bool favorCenter)
        {
            double fraction = random.NextDouble();
            if (favorCenter)
                fraction = (fraction + random.NextDouble()) * 0.5d;
            return (float)(min + (max - min) * fraction);
        }
    }
}
