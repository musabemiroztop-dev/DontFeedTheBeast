using System;

namespace DontFeedTheBeast.AI
{
    // Game loop entry point. The caller supplies an opportunity and the physically available actions.
    public sealed class AttackCoordinator
    {
        private readonly QLearningPolicy policy;
        private readonly AttackAttemptTracker attempts = new AttackAttemptTracker();
        private readonly Random random;

        public AttackCoordinator(QLearningPolicy policy, Random random)
        {
            this.policy = policy ?? throw new ArgumentNullException(nameof(policy));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public bool TryBeginAttack(int state, AttackActions validActions, out AttackAttempt attempt)
        {
            AttackActions selected = policy.SelectAction(state, validActions, policy.Epsilon, random);
            if (selected == AttackActions.None)
            {
                attempt = default;
                return false;
            }

            attempt = attempts.Begin(state, selected);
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
