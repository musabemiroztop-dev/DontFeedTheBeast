using System;

namespace DontFeedTheBeast.Player
{
    [Serializable]
    internal struct PlayerResourceRates
    {
        public float WalkWeightLossPerSecond;
        public float SprintWeightLossPerSecond;
        public float SprintEnergyCostPerSecond;
        public float WalkEnergyRecoveryPerSecond;
        public float RestEnergyRecoveryPerSecond;
        public float HungerGainPerSecond;
        public float SprintExtraHungerPerSecond;
        public float StarvationIntervalSeconds;
        public float CombatProtectionSeconds;

        public static PlayerResourceRates Default => new()
        {
            WalkWeightLossPerSecond = 0.05f,
            SprintWeightLossPerSecond = 0.25f,
            SprintEnergyCostPerSecond = 9f,
            WalkEnergyRecoveryPerSecond = 4f,
            RestEnergyRecoveryPerSecond = 7f,
            HungerGainPerSecond = 0.5f,
            SprintExtraHungerPerSecond = 0.3f,
            StarvationIntervalSeconds = 12f,
            CombatProtectionSeconds = 1.2f
        };

        public PlayerResourceRates Validated()
        {
            return new PlayerResourceRates
            {
                WalkWeightLossPerSecond = NonNegative(WalkWeightLossPerSecond),
                SprintWeightLossPerSecond = NonNegative(SprintWeightLossPerSecond),
                SprintEnergyCostPerSecond = NonNegative(SprintEnergyCostPerSecond),
                WalkEnergyRecoveryPerSecond = NonNegative(WalkEnergyRecoveryPerSecond),
                RestEnergyRecoveryPerSecond = NonNegative(RestEnergyRecoveryPerSecond),
                HungerGainPerSecond = NonNegative(HungerGainPerSecond),
                SprintExtraHungerPerSecond = NonNegative(SprintExtraHungerPerSecond),
                StarvationIntervalSeconds = Math.Max(0.01f, NonNegative(StarvationIntervalSeconds)),
                CombatProtectionSeconds = NonNegative(CombatProtectionSeconds)
            };
        }

        private static float NonNegative(float value)
        {
            return float.IsNaN(value) || float.IsInfinity(value) ? 0f : Math.Max(0f, value);
        }
    }
}
