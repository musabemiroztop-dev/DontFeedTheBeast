#nullable enable
using System;
using System.Collections.Generic;

namespace DontFeedTheBeast.AI
{
    public readonly struct AttackID : IEquatable<AttackID>
    {
        private readonly Guid value;

        private AttackID(Guid value) => this.value = value;
        internal static AttackID Create() => new AttackID(Guid.NewGuid());
        public bool Equals(AttackID other) => value.Equals(other.value);
        public override bool Equals(object? obj) => obj is AttackID other && Equals(other);
        public override int GetHashCode() => value.GetHashCode();
        public override string ToString() => value.ToString();
    }

    public readonly struct AttackAttempt
    {
        public AttackID ID { get; }
        public int State { get; }
        public AttackActions Action { get; }

        internal AttackAttempt(AttackID id, int state, AttackActions action)
        {
            ID = id;
            State = state;
            Action = action;
        }
    }

    public enum AttackOutcome { Hit, Displaced, Missed, Interrupted, Invulnerable, TechnicalCancel }

    public readonly struct AttackResolution
    {
        public AttackAttempt Attempt { get; }
        public AttackOutcome Outcome { get; }
        public double? Reward { get; }
        public double QBefore { get; }
        public double QAfter { get; }

        internal AttackResolution(AttackAttempt attempt, AttackOutcome outcome, double? reward,
            double qBefore, double qAfter)
        {
            Attempt = attempt;
            Outcome = outcome;
            Reward = reward;
            QBefore = qBefore;
            QAfter = qAfter;
        }
    }

    internal sealed class AttackAttemptTracker
    {
        private readonly Dictionary<AttackID, AttackAttempt> pending = new Dictionary<AttackID, AttackAttempt>();

        internal AttackAttempt Begin(int state, AttackActions action)
        {
            var attempt = new AttackAttempt(AttackID.Create(), state, action);
            pending.Add(attempt.ID, attempt);
            return attempt;
        }

        internal bool TryResolve(AttackID id, AttackOutcome outcome, QLearningPolicy policy,
            int? nextState, AttackActions nextValidActions, out AttackResolution resolution)
        {
            resolution = default;
            if (!pending.TryGetValue(id, out AttackAttempt attempt))
                return false;

            double? reward = outcome switch
            {
                AttackOutcome.Hit => 10d,
                AttackOutcome.Displaced => 1d,
                AttackOutcome.Missed => -3d,
                AttackOutcome.Interrupted => -4d,
                AttackOutcome.Invulnerable => 0d,
                AttackOutcome.TechnicalCancel => null,
                _ => throw new ArgumentOutOfRangeException(nameof(outcome))
            };
            double before = policy.GetValue(attempt.State, attempt.Action);
            if (reward is double trainingReward)
                policy.Update(attempt.State, attempt.Action, trainingReward, nextState, nextValidActions);

            pending.Remove(id);
            resolution = new AttackResolution(attempt, outcome, reward, before, policy.GetValue(attempt.State, attempt.Action));
            return true;
        }
    }
}
