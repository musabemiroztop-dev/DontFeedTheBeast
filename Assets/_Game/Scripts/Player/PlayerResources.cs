using System;

namespace DontFeedTheBeast.Player
{
    public enum PlayerActivity
    {
        Resting,
        Walking,
        Sprinting,
        Dodging
    }

    public readonly struct PlayerResourceSnapshot
    {
        internal PlayerResourceSnapshot(double weightKg, double hunger, double energy, int health)
        {
            WeightKg = weightKg;
            Hunger = hunger;
            Energy = energy;
            Health = health;
        }

        public double WeightKg { get; }
        public double Hunger { get; }
        public double Energy { get; }
        public int Health { get; }
        public bool IsAlive => Health > 0;
    }

    internal sealed class PlayerResources
    {
        public const double MinimumWeightKg = 10d;
        public const double MaximumHunger = 100d;
        public const double MaximumEnergy = 100d;
        public const int MaximumHealth = 5;

        private readonly PlayerResourceRates rates;
        private double weightKg;
        private double hunger;
        private double energy;
        private int health;
        private double timeAtFullHunger;
        private double protectedUntil;
        private int lastDamageFrame;

        public PlayerResources(PlayerResourceRates rates)
        {
            this.rates = rates.Validated();
            Reset();
        }

        public PlayerResourceSnapshot Current => new(weightKg, hunger, energy, health);

        public void Reset()
        {
            weightKg = 60d;
            hunger = 20d;
            energy = MaximumEnergy;
            health = MaximumHealth;
            timeAtFullHunger = 0d;
            protectedUntil = 0d;
            lastDamageFrame = -1;
        }

        public bool ApplyResourceDelta(double weightDelta, double hungerDelta, double energyDelta)
        {
            double nextWeight = weightKg + weightDelta;
            if (health == 0 || !IsFinite(nextWeight) || !IsFinite(hungerDelta) || !IsFinite(energyDelta))
                return false;

            weightKg = Math.Max(MinimumWeightKg, nextWeight);
            hunger = Math.Clamp(hunger + hungerDelta, 0d, MaximumHunger);
            energy = Math.Clamp(energy + energyDelta, 0d, MaximumEnergy);
            if (hunger < MaximumHunger)
                timeAtFullHunger = 0d;
            return true;
        }

        public bool CanSpendEnergy(double amount)
        {
            return health > 0 && IsFinite(amount) && amount >= 0d && amount <= energy;
        }

        public bool TrySpendEnergy(double amount)
        {
            if (!CanSpendEnergy(amount))
                return false;
            energy -= amount;
            return true;
        }

        public double GetCombatProtectionRemaining(double simulationTime)
        {
            return Math.Max(0d, protectedUntil - simulationTime);
        }

        public bool TryTakeDamage(int hearts, double simulationTime, int frame)
        {
            if (hearts <= 0 || health == 0 || lastDamageFrame == frame || simulationTime < protectedUntil)
                return false;

            ApplyDamage(hearts, frame);
            protectedUntil = simulationTime + rates.CombatProtectionSeconds;
            return true;
        }

        public void Advance(double deltaTime, PlayerActivity activity, int frame)
        {
            if (health == 0 || deltaTime <= 0d)
                return;

            double hungerRate = rates.HungerGainPerSecond;
            switch (activity)
            {
                case PlayerActivity.Sprinting:
                    weightKg = Math.Max(MinimumWeightKg, weightKg - rates.SprintWeightLossPerSecond * deltaTime);
                    energy = Math.Max(0d, energy - rates.SprintEnergyCostPerSecond * deltaTime);
                    hungerRate += rates.SprintExtraHungerPerSecond;
                    break;
                case PlayerActivity.Walking:
                    weightKg = Math.Max(MinimumWeightKg, weightKg - rates.WalkWeightLossPerSecond * deltaTime);
                    energy = Math.Min(MaximumEnergy, energy + rates.WalkEnergyRecoveryPerSecond * deltaTime);
                    break;
                case PlayerActivity.Resting:
                    energy = Math.Min(MaximumEnergy, energy + rates.RestEnergyRecoveryPerSecond * deltaTime);
                    break;
            }

            AdvanceHunger(deltaTime, hungerRate, frame);
        }

        private void AdvanceHunger(double deltaTime, double hungerRate, int frame)
        {
            double previousHunger = hunger;
            hunger = Math.Min(MaximumHunger, hunger + hungerRate * deltaTime);
            if (hunger < MaximumHunger)
                return;

            double timeBeforeCap = previousHunger >= MaximumHunger
                ? 0d
                : (MaximumHunger - previousHunger) / hungerRate;
            timeAtFullHunger += Math.Max(0d, deltaTime - timeBeforeCap);

            // Starvation has its own timer. A combat hit in this frame defers the due tick.
            if (timeAtFullHunger >= rates.StarvationIntervalSeconds && lastDamageFrame != frame)
            {
                timeAtFullHunger -= rates.StarvationIntervalSeconds;
                ApplyDamage(1, frame);
            }
        }

        private void ApplyDamage(int hearts, int frame)
        {
            health = Math.Max(0, health - hearts);
            lastDamageFrame = frame;
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
