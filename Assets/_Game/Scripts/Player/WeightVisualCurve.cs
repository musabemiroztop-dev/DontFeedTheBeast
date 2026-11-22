namespace DontFeedTheBeast.Player
{
    public static class WeightVisualCurve
    {
        public static double Evaluate(double weightKg)
        {
            const double minimumWeightKg = 10d;
            if (double.IsNaN(weightKg) || weightKg <= minimumWeightKg)
                return 0d;

            double gainedWeight = weightKg - minimumWeightKg;
            // The faster term distinguishes light silhouettes. The slower term reserves
            // visible growth at high weights while the combined curve approaches one.
            return 1d - 0.52d * (42d / (42d + gainedWeight))
                      - 0.48d * (360d / (360d + gainedWeight));
        }
    }
}
