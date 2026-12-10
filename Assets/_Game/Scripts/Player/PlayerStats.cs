using System;
using DontFeedTheBeast.Core;
using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [DefaultExecutionOrder(10)]
    [DisallowMultipleComponent]
    public sealed class PlayerStats : MonoBehaviour
    {
        [SerializeField] private PlayerStatsBalance balance;
        [SerializeField] private GameClock gameClock;

        private PlayerResources resources;
        private PlayerActivity activity;

        public const double MinimumWeightKg = PlayerResources.MinimumWeightKg;
        public const double MaximumHunger = PlayerResources.MaximumHunger;
        public const double MaximumEnergy = PlayerResources.MaximumEnergy;
        public const int MaximumHealth = PlayerResources.MaximumHealth;

        public PlayerResourceSnapshot Current => Resources.Current;
        public PlayerActivity LastActivity { get; private set; }
        public double CombatProtectionRemaining => Resources.GetCombatProtectionRemaining(SimulationTime);

        public event Action<PlayerResourceSnapshot> ResourcesChanged;
        public event Action Died;
        public event Action RunReset;

        private PlayerResources Resources => resources ??= new PlayerResources(
            balance != null ? balance.Rates : PlayerResourceRates.Default);
        private double SimulationTime => gameClock != null ? gameClock.ElapsedTime : Time.timeAsDouble;
        private bool CanMutate => isActiveAndEnabled && Time.timeScale > 0f &&
                                  (gameClock == null || !gameClock.IsPaused);

        // Explicit lifecycle reset. The shared clock and unrelated scene state are preserved.
        public void ResetForRun()
        {
            PlayerResourceSnapshot before = Current;
            Resources.Reset();
            activity = PlayerActivity.Resting;
            LastActivity = PlayerActivity.Resting;
            gameClock?.MarkRunStart();
            PublishChanges(before);
            RunReset?.Invoke();
        }

        public bool ApplyResourceDelta(double weightKg = 0d, double hunger = 0d, double energy = 0d)
        {
            if (!CanMutate)
                return false;

            PlayerResourceSnapshot before = Current;
            bool accepted = Resources.ApplyResourceDelta(weightKg, hunger, energy);
            PublishChanges(before);
            return accepted;
        }

        public bool CanSpendEnergy(double amount)
        {
            return CanMutate && Resources.CanSpendEnergy(amount);
        }

        public bool TrySpendEnergy(double amount)
        {
            if (!CanMutate)
                return false;

            PlayerResourceSnapshot before = Current;
            bool spent = Resources.TrySpendEnergy(amount);
            PublishChanges(before);
            return spent;
        }

        public bool TryTakeDamage(int hearts)
        {
            if (!CanMutate)
                return false;

            PlayerResourceSnapshot before = Current;
            bool damaged = Resources.TryTakeDamage(hearts, SimulationTime, Time.frameCount);
            PublishChanges(before);
            return damaged;
        }

        internal void ReportActivity(PlayerActivity performed)
        {
            activity = performed;
            LastActivity = performed;
        }

        private void Update()
        {
            PlayerActivity performed = activity;
            activity = PlayerActivity.Resting;
            float deltaTime = gameClock != null ? gameClock.DeltaTime : Time.deltaTime;
            if (!CanMutate || deltaTime <= 0f || !Current.IsAlive)
                return;

            PlayerResourceSnapshot before = Current;
            Resources.Advance(deltaTime, performed, Time.frameCount);
            PublishChanges(before);
        }

        private void PublishChanges(PlayerResourceSnapshot before)
        {
            PlayerResourceSnapshot after = Current;
            bool died = before.IsAlive && !after.IsAlive;
            if (before.WeightKg != after.WeightKg || before.Hunger != after.Hunger ||
                before.Energy != after.Energy || before.Health != after.Health)
                ResourcesChanged?.Invoke(after);
            if (died)
            {
                gameClock?.MarkRunEnd();
                Died?.Invoke();
            }
        }
    }
}
