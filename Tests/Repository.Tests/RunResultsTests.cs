using DontFeedTheBeast.Core;
using NUnit.Framework;

namespace DontFeedTheBeast.Tests;

public sealed class RunResultsTests
{
    [Test]
    public void KeepsPeakWeightAndCountsOnlyReportedCollections()
    {
        var run = new RunStatistics(60);
        run.ObserveWeight(124);
        run.ObserveWeight(78);
        run.RecordFood();
        run.RecordFood();

        var result = run.Finish(135, 242.25, 8, 11, 90);
        Assert.Multiple(() =>
        {
            Assert.That(result.Score, Is.EqualTo(135));
            Assert.That(result.ElapsedSeconds, Is.EqualTo(242.25));
            Assert.That(result.PeakWeightKg, Is.EqualTo(124));
            Assert.That(result.FoodCount, Is.EqualTo(2));
            Assert.That(result.TrainingCount, Is.EqualTo(11));
            Assert.That(result.TrainingGained, Is.EqualTo(3));
            Assert.That(result.HighScore, Is.EqualTo(135));
        });
    }

    [Test]
    public void LowerScoreKeepsTheRecordAndProfileResetCannotReportNegativeLearning()
    {
        var result = new RunStatistics(60).Finish(5, 0, 17, 3, 120);
        Assert.That(result.HighScore, Is.EqualTo(120));
        Assert.That(result.TrainingGained, Is.Zero);
    }
}
