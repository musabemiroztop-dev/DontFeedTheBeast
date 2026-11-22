using DontFeedTheBeast.Player;
using NUnit.Framework;

namespace DontFeedTheBeast.Repository.Tests;

public sealed class PlayerSpeedTests
{
    [TestCase(10, 7.0)]
    [TestCase(40, 6.34523)]
    [TestCase(60, 5.89097)]
    [TestCase(80, 5.49980)]
    [TestCase(120, 4.9)]
    [TestCase(320, 3.66677)]
    [TestCase(1000, 3.02828)]
    [TestCase(10000, 2.81192)]
    public void WeightUsesThePrototypeSpeedCurve(double weight, double expected)
    {
        float speed = PlayerSpeed.AtWeight(weight);
        Assert.That(speed, Is.EqualTo(expected).Within(0.0001));
        Assert.That(speed, Is.GreaterThan(0f));
    }

    [TestCase(false, true, 1f, 5.9f)]
    [TestCase(true, true, 1f, 7.375f)]
    [TestCase(true, false, 1f, 5.9f)]
    [TestCase(true, true, 0.8f, 5.9f)]
    [TestCase(true, true, 0f, 0f)]
    public void AppliesSprintPermissionAndExternalSpeedScale(
        bool sprintHeld, bool sprintAllowed, float speedScale, float expected)
    {
        Assert.That(PlayerSpeed.Resolve(5.9f, 1.25f, speedScale, sprintHeld, sprintAllowed),
            Is.EqualTo(expected).Within(0.001f));
    }
}
