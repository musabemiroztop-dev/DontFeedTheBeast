using System;
using System.Collections.Generic;

namespace DontFeedTheBeast.Food
{
    public enum FoodRarity
    {
        Common,
        Uncommon,
        Rare
    }

    internal static class FoodSpawnSampler
    {
        internal const int MaximumAttempts = 32;

        internal static T PickByRarity<T>(Random random, IReadOnlyList<T> catalog, Func<T, FoodRarity> getRarity)
        {
            int totalWeight = 0;
            for (int i = 0; i < catalog.Count; i++)
                totalWeight += Weight(getRarity(catalog[i]));

            int roll = random.Next(totalWeight);
            for (int i = 0; i < catalog.Count - 1; i++)
            {
                T food = catalog[i];
                roll -= Weight(getRarity(food));
                if (roll < 0)
                    return food;
            }

            return catalog[catalog.Count - 1];
        }

        private static int Weight(FoodRarity rarity) => rarity switch
        {
            FoodRarity.Rare => 1,
            FoodRarity.Uncommon => 3,
            _ => 6
        };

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
