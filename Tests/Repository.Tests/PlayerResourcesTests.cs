using DontFeedTheBeast.Player;
using NUnit.Framework;

namespace DontFeedTheBeast.Repository.Tests;

public sealed class PlayerResourcesTests
{
    private PlayerResources resources = null!;

    [SetUp]
    public void StartRun()
    {
        resources = new PlayerResources(PlayerResourceRates.Default);
    }

    [Test]
    public void StartsWithTheGddResourcesAndClampsChanges()
    {
        Assert.That(resources.Current.WeightKg, Is.EqualTo(60));
        Assert.That(resources.Current.Hunger, Is.EqualTo(20));
        Assert.That(resources.Current.Energy, Is.EqualTo(100));
        Assert.That(resources.Current.Health, Is.EqualTo(5));

        Assert.That(resources.ApplyResourceDelta(-200, -200, -200), Is.True);
        Assert.That(resources.Current.WeightKg, Is.EqualTo(10));
        Assert.That(resources.Current.Hunger, Is.Zero);
        Assert.That(resources.Current.Energy, Is.Zero);

        Assert.That(resources.ApplyResourceDelta(10000, 200, 200), Is.True);
        Assert.That(resources.Current.WeightKg, Is.EqualTo(10010));
        Assert.That(resources.Current.Hunger, Is.EqualTo(100));
        Assert.That(resources.Current.Energy, Is.EqualTo(100));
        Assert.That(resources.ApplyResourceDelta(double.NaN, -10, 0), Is.False);
        Assert.That(resources.Current.Hunger, Is.EqualTo(100));
    }

    [TestCase(PlayerActivity.Walking, 59.9, 21, 58)]
    [TestCase(PlayerActivity.Sprinting, 59.5, 21.6, 32)]
    [TestCase(PlayerActivity.Resting, 60, 21, 64)]
    [TestCase(PlayerActivity.Dodging, 60, 21, 50)]
    public void EachActivityAppliesOnlyItsOwnRates(PlayerActivity activity,
        double expectedWeight, double expectedHunger, double expectedEnergy)
    {
        resources.ApplyResourceDelta(0, 0, -50);
        resources.Advance(2, activity, 1);
        Assert.That(resources.Current.WeightKg, Is.EqualTo(expectedWeight).Within(0.0001));
        Assert.That(resources.Current.Hunger, Is.EqualTo(expectedHunger).Within(0.0001));
        Assert.That(resources.Current.Energy, Is.EqualTo(expectedEnergy).Within(0.0001));
    }

    [Test]
    public void EnergySpendingIsAllOrNothing()
    {
        resources.ApplyResourceDelta(0, 0, -83);
        Assert.That(resources.TrySpendEnergy(18), Is.False);
        Assert.That(resources.Current.Energy, Is.EqualTo(17));
        resources.ApplyResourceDelta(0, 0, 1);
        Assert.That(resources.TrySpendEnergy(18), Is.True);
        Assert.That(resources.Current.Energy, Is.Zero);
        Assert.That(resources.TrySpendEnergy(18), Is.False);
        resources.Advance(1, PlayerActivity.Walking, 1);
        Assert.That(resources.Current.Energy, Is.EqualTo(4));
    }

    [Test]
    public void StarvationCountsOnlyTimeAtTheCapAndClearsWhenFed()
    {
        resources.ApplyResourceDelta(0, 79, 0);
        resources.Advance(13, PlayerActivity.Resting, 1);
        Assert.That(resources.Current.Health, Is.EqualTo(5));
        resources.Advance(1, PlayerActivity.Resting, 2);
        Assert.That(resources.Current.Health, Is.EqualTo(4));

        resources.Advance(6, PlayerActivity.Resting, 3);
        resources.ApplyResourceDelta(0, -1, 0);
        resources.Advance(13, PlayerActivity.Resting, 4);
        Assert.That(resources.Current.Health, Is.EqualTo(4));
        resources.Advance(1, PlayerActivity.Resting, 5);
        Assert.That(resources.Current.Health, Is.EqualTo(3));
    }

    [Test]
    public void CombatAndStarvationShareOnlyTheSameFrameDamageGuard()
    {
        resources.ApplyResourceDelta(0, 80, 0);
        Assert.That(resources.TryTakeDamage(1, 12, 5), Is.True);
        Assert.That(resources.TryTakeDamage(1, 12, 5), Is.False);
        resources.Advance(12, PlayerActivity.Resting, 5);
        Assert.That(resources.Current.Health, Is.EqualTo(4));
        resources.Advance(0.02, PlayerActivity.Resting, 6);
        Assert.That(resources.Current.Health, Is.EqualTo(3));
        Assert.That(resources.TryTakeDamage(1, 12.02, 6), Is.False);
        Assert.That(resources.TryTakeDamage(1, 13.19, 7), Is.False);
        Assert.That(resources.TryTakeDamage(1, 13.21, 8), Is.True);
    }

    [Test]
    public void DeathFreezesResourcesAndResetClearsHealthTimers()
    {
        Assert.That(resources.TryTakeDamage(500, 1, 1), Is.True);
        Assert.That(resources.Current.Health, Is.Zero);
        Assert.That(resources.ApplyResourceDelta(10, 10, 0), Is.False);
        resources.Advance(20, PlayerActivity.Sprinting, 2);
        Assert.That(resources.Current.WeightKg, Is.EqualTo(60));
        Assert.That(resources.Current.Hunger, Is.EqualTo(20));
        Assert.That(resources.Current.Energy, Is.EqualTo(100));
        Assert.That(resources.TrySpendEnergy(18), Is.False);
        Assert.That(resources.TryTakeDamage(1, 30, 3), Is.False);
        resources.Reset();
        Assert.That(resources.Current.IsAlive, Is.True);
        Assert.That(resources.TryTakeDamage(1, 1, 1), Is.True);
    }
}
