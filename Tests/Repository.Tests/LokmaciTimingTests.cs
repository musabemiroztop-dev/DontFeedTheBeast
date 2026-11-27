using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Player;
using NUnit.Framework;

namespace DontFeedTheBeast.Tests
{
    public sealed class LokmaciTimingTests
    {
        [Test]
        public void BombAllowsHeavyPlayerToEscapeAfterReactionTime()
        {
            double walkingSpeed = PlayerSpeed.AtWeight(2000d);
            const double reactionAndAcceleration = .65d;
            Assert.That(LokmaciTuning.BombWarning, Is.InRange(1.5f, 1.7f));
            Assert.That((LokmaciTuning.BombWarning - reactionAndAcceleration) * walkingSpeed,
                Is.GreaterThan(LokmaciTuning.BombRadius));
        }

        [Test]
        public void AllThreeAttacksCanBeAvailableAtCommonDecisionDistance()
        {
            const float distance = 4.2f;
            Assert.That(LokmaciTuning.ProjectileRange, Is.GreaterThan(distance));
            Assert.That(LokmaciTuning.BombRange, Is.GreaterThan(distance));
            Assert.That(LokmaciTuning.DashRange, Is.GreaterThan(distance));
        }
    }
}
