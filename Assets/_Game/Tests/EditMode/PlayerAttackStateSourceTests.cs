using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using NUnit.Framework;
using UnityEngine;

namespace DontFeedTheBeast.Tests
{
    public sealed class PlayerAttackStateSourceTests
    {
        [Test]
        public void ReadsPlayerStatsAndPlanarDistanceAndHonorsGameClockPause()
        {
            var root = new GameObject("Attack state test");
            var clock = root.AddComponent<GameClock>();
            try
            {
                var stats = root.AddComponent<PlayerStats>();
                var controller = root.AddComponent<CharacterController>();
                var history = new DodgeReactionHistory();
                var source = new PlayerAttackStateSource(stats, controller, clock, history);
                var origin = new Vector3(4, 20, 0);
                Assert.That(source.TryRead(origin, out int state), Is.True);
                Assert.That(state, Is.EqualTo(StateEncoder.Encode(4, PlayerActionBand.Stationary,
                    stats.Current.WeightKg, DodgeReactionBand.RareOrUnknown)));

                Assert.That(stats.ApplyResourceDelta(weightKg: 40), Is.True);
                history.RecordWarning(0, 2, 1.5);
                history.RecordWarning(2, 4, 3.5);
                history.RecordWarning(4, 6, 5.5);
                Assert.That(source.TryRead(origin, out state, isInFeastRitual: true), Is.True);
                Assert.That(state, Is.EqualTo(StateEncoder.Encode(4, PlayerActionBand.FeastRitual,
                    stats.Current.WeightKg, DodgeReactionBand.LastMoment)));
                clock.Pause();
                Assert.That(source.TryRead(origin, out _), Is.False);
            }
            finally
            {
                clock.Resume();
                Object.DestroyImmediate(root);
            }
        }
    }
}
