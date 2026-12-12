using System;

namespace DontFeedTheBeast.AI
{
    internal readonly struct AttackDecision
    {
        internal AttackDecision(AttackAttempt attempt, AttackActions available, double epsilon, bool explored, int candidates)
        {
            Attempt = attempt;
            Available = available;
            Epsilon = epsilon;
            Explored = explored;
            CandidateCount = candidates;
        }

        internal AttackAttempt Attempt { get; }
        internal AttackActions Available { get; }
        internal double Epsilon { get; }
        internal bool Explored { get; }
        internal int CandidateCount { get; }
    }

    // Game loop entry point. The caller supplies an opportunity and the physically available actions.
    public sealed class AttackCoordinator
    {
        private readonly QLearningPolicy policy;
        private readonly AttackAttemptTracker attempts = new AttackAttemptTracker();
        private readonly Random random;
        internal AttackDecision LastDecision { get; private set; }

        public AttackCoordinator(QLearningPolicy policy, Random random)
        {
            this.policy = policy ?? throw new ArgumentNullException(nameof(policy));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public bool TryBeginAttack(int state, AttackActions validActions, out AttackAttempt attempt)
        {
            double epsilon = policy.Epsilon;
            AttackActions selected = policy.SelectAction(state, validActions, epsilon, random,
                out bool explored, out int candidates);
            if (selected == AttackActions.None)
            {
                attempt = default;
                return false;
            }

            attempt = attempts.Begin(state, selected);
            LastDecision = new AttackDecision(attempt, validActions, epsilon, explored, candidates);
            return true;
        }

        // The executor reports one final outcome. Use Displaced only if no HP was lost.
        // A null next state is terminal and contributes no continuation value.
        public bool TryResolve(AttackID id, AttackOutcome outcome, out AttackResolution resolution,
            int? nextState = null,
            AttackActions nextValidActions = AttackActions.All) =>
            attempts.TryResolve(id, outcome, policy, nextState, nextValidActions, out resolution);
    }
}
