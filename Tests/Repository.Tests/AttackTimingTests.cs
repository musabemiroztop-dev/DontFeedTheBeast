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
        Assert.That(timing.TryStart(100d, duration, () => true), Is.True);
        Assert.That(timing.RemainingAt(100d), Is.EqualTo(duration));
        Assert.That(timing.RemainingAt(100d + duration / 2d), Is.EqualTo(duration / 2f));
        Assert.That(timing.RemainingAt(100d + duration), Is.Zero);
        Assert.That(timing.TryStart(200d, duration, () => true), Is.True);
        timing.Reset(60d);
        Assert.That(timing.RemainingAt(200d), Is.Zero);
    }

    [Test]
    public void DeclinedPaymentLeavesCooldownReadyForARetry()
    {
        var timing = new AttackTiming(0d, 0d);
        timing.Reset(60d);
        int charges = 0;

        Assert.That(timing.TryStart(10d, 5f, () =>
        {
            charges++;
            Assert.That(timing.RemainingAt(10d), Is.Zero);
            return false;
        }), Is.False);
        Assert.That(timing.RemainingAt(10d), Is.Zero);

        Assert.That(timing.TryStart(10d, 5f, () =>
        {
            charges++;
            Assert.That(timing.RemainingAt(10d), Is.Zero);
            return true;
        }), Is.True);
        Assert.That(charges, Is.EqualTo(2));
        Assert.That(timing.RemainingAt(10d), Is.EqualTo(5f));
    }

    [Test]
    public void LockedCoolingDownAndReentrantUsesDoNotCharge()
    {
        var timing = new AttackTiming(40d, 37d);
        timing.Reset(30d);
        int charges = 0;
        bool Pay()
        {
            charges++;
            return true;
        }

        Assert.That(timing.TryStart(10d, 5f, Pay), Is.False);
        timing.UpdateWeight(40d);
        Assert.That(timing.TryStart(10d, 0f, () =>
        {
            Assert.That(timing.TryStart(10d, 5f, Pay), Is.False);
            return Pay();
        }), Is.True);
        Assert.That(timing.TryStart(10d, 5f, Pay), Is.True);
        Assert.That(timing.TryStart(11d, 5f, Pay), Is.False);
        Assert.That(charges, Is.EqualTo(2));
    }
}
