using DontFeedTheBeast.Food;
using NUnit.Framework;

namespace DontFeedTheBeast.Repository.Tests;

public sealed class FoodLifetimeTests
{
    [Test]
    public void ASpawnedFoodCanBeCollectedExactlyOnce()
    {
        var food = new FoodLifetime(10, 24, 4);

        Assert.That(food.TryCollect(10), Is.True);
        Assert.That(food.TryCollect(11), Is.False);
        Assert.That(food.IsCollected, Is.True);
        Assert.That(food.IsWarning(32), Is.False);
    }

    [TestCase(29.99, false)]
    [TestCase(30, true)]
    [TestCase(33.99, true)]
    [TestCase(34, false)]
    public void WarningUsesTheLastFourSeconds(double now, bool expected)
    {
        var food = new FoodLifetime(10, 24, 4);

        Assert.That(food.IsWarning(now), Is.EqualTo(expected));
    }

    [Test]
    public void AnExpiredFoodNeverAwardsResources()
    {
        var food = new FoodLifetime(10, 24, 4);

        Assert.That(food.IsExpired(34), Is.True);
        Assert.That(food.TryCollect(34), Is.False);
        Assert.That(food.TryCollect(35), Is.False);
        Assert.That(food.IsCollected, Is.False);
    }
}
