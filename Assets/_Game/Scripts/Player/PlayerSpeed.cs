using System;

namespace DontFeedTheBeast.Player
{
    internal static class PlayerSpeed
    {
        public static float AtWeight(double weightKg)
        {
            double normalizedWeight = (Math.Max(weightKg, PlayerResources.MinimumWeightKg) -
                                       PlayerResources.MinimumWeightKg) / 110d;
            return (float)(2.8d + 4.2d / (1d + Math.Pow(normalizedWeight, 1.3d)));
        }

        public static float Resolve(float walkSpeed, float sprintMultiplier, float speedScale,
            bool sprintHeld, bool sprintAllowed)
        {
            return walkSpeed * speedScale * (sprintHeld && sprintAllowed ? sprintMultiplier : 1f);
        }
    }
}
