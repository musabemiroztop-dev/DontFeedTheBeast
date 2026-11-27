using System;

namespace DontFeedTheBeast.AI
{
    public enum PlayerActionBand { Moving, Stationary, FeastRitual }
    public enum DodgeReactionBand { Early, LastMoment, RareOrUnknown }

    public static class StateEncoder
    {
        public const int StateCount = 54;
        public const double NearLimitMeters = 4d;
        public const double MidLimitMeters = 10d;
        public const double HeavyWeightKg = 80d;

        public static int Encode(double distanceMeters, PlayerActionBand action,
            double weightKg, DodgeReactionBand reaction)
        {
            if (double.IsNaN(distanceMeters) || double.IsInfinity(distanceMeters) || distanceMeters < 0)
                throw new ArgumentOutOfRangeException(nameof(distanceMeters));
            if (double.IsNaN(weightKg) || double.IsInfinity(weightKg) || weightKg < 0)
                throw new ArgumentOutOfRangeException(nameof(weightKg));
            if ((uint)action >= 3)
                throw new ArgumentOutOfRangeException(nameof(action));
            if ((uint)reaction >= 3)
                throw new ArgumentOutOfRangeException(nameof(reaction));

            int distanceBand = distanceMeters < NearLimitMeters ? 0 : distanceMeters < MidLimitMeters ? 1 : 2;
            int weightBand = weightKg < HeavyWeightKg ? 0 : 1;
            return ((distanceBand * 3 + (int)action) * 2 + weightBand) * 3 + (int)reaction;
        }
    }
}
