using System;
using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerDodge : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float duration = 0.22f;
        [SerializeField, Min(0.01f)] private float speed = 12f;
        [SerializeField, Min(0.01f), Tooltip("Maximum travel before collision.")]
        private float maxDistance = 2.64f;
        [SerializeField, Min(0f)] private float cooldown = 1.8f;
        [SerializeField, Min(0f)] private float energyCost = 18f;

        private readonly DodgeTiming timing = new();
        private PlayerStats stats;
        private double simulationTime;
        private float activeSpeed;

        public bool IsDodging => timing.IsActive;
        public float CooldownRemaining => timing.GetCooldownRemaining(simulationTime);
        public float EnergyCost => energyCost;
        public bool DodgeAllowed { get; set; } = true;
        public float DistanceScale { get; private set; } = 1f;
        public Vector3 Direction { get; private set; }

        /// <summary>Raised once per accepted dodge with simulation time and world direction.</summary>
        public event Action<double, Vector3> DodgeStarted;

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.Died += timing.Reset;
                stats.RunReset += timing.Reset;
            }
        }

        private void OnDestroy()
        {
            if (stats != null)
            {
                stats.Died -= timing.Reset;
                stats.RunReset -= timing.Reset;
            }
        }

        public void SetDistanceScale(float scale)
        {
            DistanceScale = Mathf.Max(0f, scale);
        }

        internal bool TryStart(Vector3 direction, double simulationTime)
        {
            this.simulationTime = simulationTime;
            float activeDuration = Mathf.Min(duration, maxDistance / speed);
            if (!isActiveAndEnabled || !DodgeAllowed || DistanceScale <= 0f ||
                (stats != null && !stats.CanSpendEnergy(energyCost)) ||
                !timing.TryStart(activeDuration, cooldown, simulationTime))
                return false;

            activeSpeed = speed * DistanceScale;
            Direction = direction.normalized;
            // Commit the cost only after the dodge state is established, before notifying listeners.
            if (stats != null)
                stats.TrySpendEnergy(energyCost);
            DodgeStarted?.Invoke(simulationTime, Direction);
            return true;
        }

        internal float Step(float deltaTime, double simulationTime)
        {
            this.simulationTime = simulationTime;
            return timing.Step(deltaTime) * activeSpeed;
        }
    }
}
