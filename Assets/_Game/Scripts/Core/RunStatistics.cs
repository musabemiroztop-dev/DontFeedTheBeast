using System;

namespace DontFeedTheBeast.Core
{
    public sealed class RunStatistics
    {
        private double peakWeightKg;
        private int foodCount;

        public RunStatistics(double startingWeightKg) => peakWeightKg = startingWeightKg;

        public void ObserveWeight(double weightKg) => peakWeightKg = Math.Max(peakWeightKg, weightKg);

        public void RecordFood() => foodCount++;

        public RunResult Finish(int score, double elapsedSeconds, long initialTrainingCount,
            long trainingCount, int previousHighScore) =>
            new RunResult(score, elapsedSeconds, peakWeightKg, foodCount, trainingCount,
                Math.Max(0, trainingCount - initialTrainingCount), Math.Max(score, previousHighScore));
    }

    public readonly struct RunResult
    {
        public readonly int Score;
        public readonly double ElapsedSeconds;
        public readonly double PeakWeightKg;
        public readonly int FoodCount;
        public readonly long TrainingCount;
        public readonly long TrainingGained;
        public readonly int HighScore;

        internal RunResult(int score, double elapsedSeconds, double peakWeightKg, int foodCount,
            long trainingCount, long trainingGained, int highScore)
        {
            Score = score;
            ElapsedSeconds = elapsedSeconds;
            PeakWeightKg = peakWeightKg;
            FoodCount = foodCount;
            TrainingCount = trainingCount;
            TrainingGained = trainingGained;
            HighScore = highScore;
        }
    }
}
