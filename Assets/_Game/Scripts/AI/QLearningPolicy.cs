using System;

namespace DontFeedTheBeast.AI
{
    [Flags]
    public enum AttackActions { None = 0, A1 = 1, A2 = 2, A3 = 4, All = A1 | A2 | A3 }

    public sealed class QLearningPolicy
    {
        public const int ActionCount = 3;
        public const int ValueCount = StateEncoder.StateCount * ActionCount;
        public const double Alpha = 0.15d;
        public const double Gamma = 0.90d;
        public const double InitialEpsilon = 0.65d;
        public const double MinimumEpsilon = 0.08d;
        public const double EpsilonDecay = 0.995d;

        private readonly double[] values = new double[ValueCount];

        public long TrainingCount { get; private set; }
        public double Epsilon => Math.Max(MinimumEpsilon, InitialEpsilon * Math.Pow(EpsilonDecay, TrainingCount));

        public double GetValue(int state, AttackActions action) => values[GetIndex(state, action)];

        public AttackActions SelectAction(int state, AttackActions validActions, double epsilon, Random random)
        {
            ValidateState(state);
            ValidateMask(validActions);
            if (double.IsNaN(epsilon) || epsilon < 0 || epsilon > 1)
                throw new ArgumentOutOfRangeException(nameof(epsilon));
            if (random == null)
                throw new ArgumentNullException(nameof(random));
            if (validActions == AttackActions.None)
                return AttackActions.None;

            bool explore = random.NextDouble() < epsilon;
            double bestValue = double.NegativeInfinity;
            AttackActions candidates = AttackActions.None;
            int count = 0;
            for (int index = 0; index < ActionCount; index++)
            {
                var action = (AttackActions)(1 << index);
                if ((validActions & action) == 0)
                    continue;

                double value = explore ? 0 : values[state * ActionCount + index];
                if (value < bestValue)
                    continue;
                if (value > bestValue)
                {
                    candidates = AttackActions.None;
                    count = 0;
                    bestValue = value;
                }
                candidates |= action;
                count++;
            }

            int choice = random.Next(count);
            for (int index = 0; index < ActionCount; index++)
            {
                var action = (AttackActions)(1 << index);
                if ((candidates & action) != 0 && choice-- == 0)
                    return action;
            }
            throw new InvalidOperationException("No candidate for a nonempty action mask.");
        }

        public void Update(int state, AttackActions action, double reward, int? nextState,
            AttackActions nextValidActions = AttackActions.All)
        {
            int index = GetIndex(state, action);
            if (double.IsNaN(reward) || double.IsInfinity(reward))
                throw new ArgumentOutOfRangeException(nameof(reward));
            ValidateMask(nextValidActions);

            double continuation = 0;
            if (nextState is int next)
            {
                ValidateState(next);
                if (nextValidActions != AttackActions.None)
                {
                    continuation = double.NegativeInfinity;
                    for (int column = 0; column < ActionCount; column++)
                    {
                        if ((nextValidActions & (AttackActions)(1 << column)) != 0)
                            continuation = Math.Max(continuation, values[next * ActionCount + column]);
                    }
                }
            }

            double value = values[index];
            values[index] = value + Alpha * (reward + Gamma * continuation - value);
            TrainingCount++;
        }

        private static int GetIndex(int state, AttackActions action)
        {
            ValidateState(state);
            int column = action switch
            {
                AttackActions.A1 => 0,
                AttackActions.A2 => 1,
                AttackActions.A3 => 2,
                _ => throw new ArgumentOutOfRangeException(nameof(action))
            };
            return state * ActionCount + column;
        }

        private static void ValidateState(int state)
        {
            if ((uint)state >= StateEncoder.StateCount)
                throw new ArgumentOutOfRangeException(nameof(state));
        }

        private static void ValidateMask(AttackActions actions)
        {
            if ((actions & ~AttackActions.All) != 0)
                throw new ArgumentOutOfRangeException(nameof(actions));
        }
    }
}
