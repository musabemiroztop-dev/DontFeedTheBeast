using DontFeedTheBeast.Player;
using NUnit.Framework;

namespace DontFeedTheBeast.Repository.Tests;

public sealed class DodgeTimingTests
{
    [Test]
    public void DodgeUsesOnlyTheActivePortionOfALongFrame()
    {
        var timing = new DodgeTiming();
        Assert.That(timing.TryStart(0.22f, 1.8f, 10d), Is.True);
        Assert.That(timing.Step(0.5f), Is.EqualTo(0.22f));
        Assert.That(timing.IsActive, Is.False);
        Assert.That(timing.GetCooldownRemaining(10d), Is.EqualTo(1.8f));
        Assert.That(timing.GetCooldownRemaining(10.5d), Is.EqualTo(1.3f).Within(0.0001f));
        Assert.That(timing.TryStart(0.22f, 1.8f, 11.799d), Is.False);
        Assert.That(timing.Step(1.5f), Is.Zero);
        Assert.That(timing.TryStart(0.22f, 1.8f, 11.8d), Is.True);
    }

    [Test]
    public void ZeroSimulationDeltaPreservesDodgeAndCooldown()
    {
        var timing = new DodgeTiming();
        timing.TryStart(0.22f, 1.8f, 10d);
        Assert.That(timing.Step(0f), Is.Zero);
        Assert.That(timing.IsActive, Is.True);
        Assert.That(timing.GetCooldownRemaining(10d), Is.EqualTo(1.8f));
        Assert.That(timing.Step(0.22f), Is.EqualTo(0.22f));
        Assert.That(timing.IsActive, Is.False);
    }

    [Test]
    public void AnActiveDodgeCannotBeRestartedWithZeroCooldown()
    {
        var timing = new DodgeTiming();
        Assert.That(timing.TryStart(0.25f, 0f, 10d), Is.True);
        Assert.That(timing.TryStart(0.25f, 0f, 10.1d), Is.False);
        timing.Step(0.25f);
        Assert.That(timing.TryStart(0.25f, 0f, 10.25d), Is.True);
    }
}
