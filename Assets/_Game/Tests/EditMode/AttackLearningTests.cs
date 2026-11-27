using System;
using DontFeedTheBeast.AI;
using NUnit.Framework;

namespace DontFeedTheBeast.Tests
{
    public sealed class AttackLearningTests
    {
        [Test]
        public void EncoderEnumeratesEveryStateInOrder()
        {
            int expected = 0;
            foreach (double distance in new[] { 0d, 4d, 10d })
            foreach (PlayerActionBand action in Enum.GetValues(typeof(PlayerActionBand)))
            foreach (double weight in new[] { 79.99d, 80d })
            foreach (DodgeReactionBand dodge in Enum.GetValues(typeof(DodgeReactionBand)))
                Assert.That(StateEncoder.Encode(distance, action, weight, dodge), Is.EqualTo(expected++));

            Assert.That(expected, Is.EqualTo(54));
            Assert.That(StateEncoder.Encode(3.999, PlayerActionBand.Moving, 60, DodgeReactionBand.Early), Is.Zero);
            Assert.That(StateEncoder.Encode(9.999, PlayerActionBand.Moving, 60, DodgeReactionBand.Early), Is.EqualTo(18));
        }

        [Test]
        public void DodgeBandUsesRecentValidWarningsAndRequiresAMajority()
        {
            var history = new DodgeReactionHistory();
            history.RecordWarning(0, 2, 0.2);
            history.RecordWarning(2, 4, 2.2);
            Assert.That(history.Band, Is.EqualTo(DodgeReactionBand.RareOrUnknown));
            history.RecordWarning(4, 6, null);
            Assert.That(history.Band, Is.EqualTo(DodgeReactionBand.Early));
            history.RecordWarning(6, 8, 7);
            history.RecordWarning(8, 10, 9.5);
            Assert.That(history.Band, Is.EqualTo(DodgeReactionBand.RareOrUnknown));
            history.RecordWarning(10, 12, 11.5);
            Assert.That(history.Band, Is.EqualTo(DodgeReactionBand.LastMoment));
            history.Clear();
            Assert.That(history.Band, Is.EqualTo(DodgeReactionBand.RareOrUnknown));
        }

        [Test]
        public void PolicyStartsWith162ZeroValuesAndChoosesLearnedActionPerState()
        {
            var policy = new QLearningPolicy();
            var random = new FixedRandom(.9, 0);
            var actions = new[] { AttackActions.A1, AttackActions.A2, AttackActions.A3 };
            int count = 0;
            for (int state = 0; state < StateEncoder.StateCount; state++)
            foreach (AttackActions action in actions)
            {
                Assert.That(policy.GetValue(state, action), Is.Zero);
                count++;
            }
            Assert.That(count, Is.EqualTo(QLearningPolicy.ValueCount).And.EqualTo(162));
            Assert.That(policy.Epsilon, Is.EqualTo(.65));

            policy.Update(0, AttackActions.A2, 10, null);
            policy.Update(53, AttackActions.A3, 10, null);
            Assert.That(policy.SelectAction(0, AttackActions.All, 0, random), Is.EqualTo(AttackActions.A2));
            Assert.That(policy.SelectAction(53, AttackActions.All, 0, random), Is.EqualTo(AttackActions.A3));
            Assert.That(policy.SelectAction(0, AttackActions.A1, 0, random), Is.EqualTo(AttackActions.A1));
            Assert.That(policy.SelectAction(0, AttackActions.None, 0, random), Is.EqualTo(AttackActions.None));
            Assert.Throws<ArgumentOutOfRangeException>(() => policy.SelectAction(0, (AttackActions)8, 0, random));
        }

        [Test]
        public void EpsilonExplorationAndTiesSampleOnlyEligibleActions()
        {
            var policy = new QLearningPolicy();
            for (int i = 0; i < 3; i++)
                Assert.That(policy.SelectAction(0, AttackActions.All, 0, new FixedRandom(.9, i)),
                    Is.EqualTo((AttackActions)(1 << i)));

            policy.Update(0, AttackActions.A2, 10, null);
            var mask = AttackActions.A1 | AttackActions.A2;
            Assert.That(policy.SelectAction(0, mask, .65, new FixedRandom(.64, 0)), Is.EqualTo(AttackActions.A1));
            Assert.That(policy.SelectAction(0, mask, .65, new FixedRandom(.64, 1)), Is.EqualTo(AttackActions.A2));
            Assert.That(policy.SelectAction(0, mask, .65, new FixedRandom(.65, 0)), Is.EqualTo(AttackActions.A2));
        }

        [Test]
        public void UpdateUsesOnlyValidNextValuesAndDoesNotBootstrapTerminalOrEmptyState()
        {
            var policy = new QLearningPolicy();
            policy.Update(1, AttackActions.A1, 10, null);
            policy.Update(1, AttackActions.A3, 100, null);
            policy.Update(0, AttackActions.A2, -3, 1, AttackActions.A1 | AttackActions.A2);
            Assert.That(policy.GetValue(0, AttackActions.A2), Is.EqualTo(-.2475).Within(1e-10));
            Assert.That(policy.GetValue(0, AttackActions.A1), Is.Zero);
            Assert.That(policy.GetValue(1, AttackActions.A1), Is.EqualTo(1.5));
            Assert.That(policy.GetValue(1, AttackActions.A3), Is.EqualTo(15));

            policy.Update(0, AttackActions.A3, 10, 1, AttackActions.None);
            policy.Update(0, AttackActions.A2, 10, null);
            Assert.That(policy.GetValue(0, AttackActions.A3), Is.EqualTo(1.5));
            Assert.That(policy.GetValue(0, AttackActions.A2), Is.EqualTo(1.289625).Within(1e-10));

            policy.Update(2, AttackActions.A1, -10, null);
            policy.Update(3, AttackActions.A2, 0, 2, AttackActions.A1);
            Assert.That(policy.GetValue(3, AttackActions.A2), Is.EqualTo(-.2025).Within(1e-10));
        }

        [TestCase(AttackOutcome.Hit, 10)]
        [TestCase(AttackOutcome.Displaced, 1)]
        [TestCase(AttackOutcome.Missed, -3)]
        [TestCase(AttackOutcome.Interrupted, -4)]
        [TestCase(AttackOutcome.Invulnerable, 0)]
        public void EachGameplayOutcomeProducesOneResolutionAndOneUpdate(AttackOutcome outcome, double reward)
        {
            var policy = new QLearningPolicy();
            var coordinator = new AttackCoordinator(policy, new Random(8));
            Assert.That(coordinator.TryBeginAttack(12, AttackActions.A3, out AttackAttempt attempt), Is.True);
            Assert.That(attempt.Action, Is.EqualTo(AttackActions.A3));
            Assert.That(coordinator.TryResolve(attempt.ID, outcome, out AttackResolution resolution), Is.True);
            Assert.That(resolution.Attempt.ID, Is.EqualTo(attempt.ID));
            Assert.That(resolution.Outcome, Is.EqualTo(outcome));
            Assert.That(resolution.Reward, Is.EqualTo(reward));
            Assert.That(coordinator.TryResolve(attempt.ID, AttackOutcome.Missed, out _), Is.False);
            Assert.That(policy.TrainingCount, Is.EqualTo(1));
            Assert.That(policy.GetValue(12, AttackActions.A3), Is.EqualTo(reward * .15));
            Assert.That(policy.Epsilon, Is.LessThan(.65));
        }

        [Test]
        public void MissingOpportunityAndTechnicalCancellationDoNotTrain()
        {
            var policy = new QLearningPolicy();
            var coordinator = new AttackCoordinator(policy, new Random(1));
            Assert.That(coordinator.TryBeginAttack(0, AttackActions.None, out AttackAttempt empty), Is.False);
            Assert.That(coordinator.TryResolve(empty.ID, AttackOutcome.Hit, out _), Is.False);
            Assert.That(coordinator.TryBeginAttack(0, AttackActions.A1, out AttackAttempt first), Is.True);
            Assert.That(coordinator.TryBeginAttack(0, AttackActions.A2, out AttackAttempt second), Is.True);
            Assert.That(first.ID, Is.Not.EqualTo(second.ID));
            Assert.That(coordinator.TryResolve(first.ID, AttackOutcome.TechnicalCancel, out AttackResolution result), Is.True);
            Assert.That(result.Reward, Is.Null);
            Assert.That(coordinator.TryResolve(first.ID, AttackOutcome.Hit, out _), Is.False);
            Assert.That(policy.TrainingCount, Is.Zero);
            Assert.That(policy.Epsilon, Is.EqualTo(.65));

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                coordinator.TryResolve(second.ID, AttackOutcome.Hit, out _, 54));
            Assert.That(coordinator.TryResolve(second.ID, AttackOutcome.Hit, out _), Is.True);
            Assert.That(policy.TrainingCount, Is.EqualTo(1));
        }

        [Test]
        public void CoordinatorSelectsUsingThePolicyAndExplorationHasAFloor()
        {
            var policy = new QLearningPolicy();
            for (int i = 0; i < 1000; i++)
                policy.Update(7, AttackActions.A2, 10, null);
            Assert.That(policy.Epsilon, Is.EqualTo(.08));
            var coordinator = new AttackCoordinator(policy, new FixedRandom(.99, 0));
            Assert.That(coordinator.TryBeginAttack(7, AttackActions.All, out AttackAttempt attack), Is.True);
            Assert.That(attack.State, Is.EqualTo(7));
            Assert.That(attack.Action, Is.EqualTo(AttackActions.A2));
        }

        private sealed class FixedRandom : Random
        {
            private readonly double sample;
            private readonly int choice;

            public FixedRandom(double sample, int choice)
            {
                this.sample = sample;
                this.choice = choice;
            }

            public override double NextDouble() => sample;

            public override int Next(int maxValue)
            {
                Assert.That(choice, Is.InRange(0, maxValue - 1));
                return choice;
            }
        }
    }
}
