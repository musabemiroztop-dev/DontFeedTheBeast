using DontFeedTheBeast.Player;
using NUnit.Framework;

namespace DontFeedTheBeast.Repository.Tests;

public sealed class PlayerSpeedTests
{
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
