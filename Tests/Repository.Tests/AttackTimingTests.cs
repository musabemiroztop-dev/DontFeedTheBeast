using DontFeedTheBeast.Player;
using NUnit.Framework;

namespace DontFeedTheBeast.Tests;

public sealed class AttackTimingTests
{
    [TestCase(40d, 37d)]
    [TestCase(80d, 77d)]
    public void UnlockUsesInclusiveThresholdAndStrictRelock(double unlock, double relock)
    {
        var timing = new AttackTiming(unlock, relock);
        timing.Reset(unlock - 1d);
        Assert.That(timing.IsUnlocked, Is.False);
        timing.UpdateWeight(unlock);
        Assert.That(timing.IsUnlocked, Is.True);
        timing.UpdateWeight(relock);
        Assert.That(timing.IsUnlocked, Is.True);
        timing.UpdateWeight(relock - 0.01d);
        timing.UpdateWeight(unlock - 0.01d);
        Assert.That(timing.IsUnlocked, Is.False);
        timing.UpdateWeight(unlock);
        Assert.That(timing.IsUnlocked, Is.True);
    }

    [TestCase(1.2f)]
    [TestCase(5f)]
    [TestCase(9f)]
    public void CooldownUsesSuppliedClockAndResets(float duration)
    {
        var timing = new AttackTiming(0d, 0d);
        timing.Reset(10d);
        Assert.That(timing.IsUnlocked, Is.True);
        timing.StartCooldown(100d, duration);
        Assert.That(timing.RemainingAt(100d), Is.EqualTo(duration));
        Assert.That(timing.RemainingAt(100d + duration / 2d), Is.EqualTo(duration / 2f));
        Assert.That(timing.RemainingAt(100d + duration), Is.Zero);
        timing.StartCooldown(200d, duration);
        timing.Reset(60d);
        Assert.That(timing.RemainingAt(200d), Is.Zero);
    }
}
