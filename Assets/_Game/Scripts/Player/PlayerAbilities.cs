using System;
using System.Collections.Generic;
using DontFeedTheBeast.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DontFeedTheBeast.Player
{
    public enum PlayerAttack { ShoulderBash, BellySlam, Shockwave }

    public readonly struct AbilityStatus
    {
        public AbilityStatus(bool isUnlocked, double unlockWeightKg, float cooldownRemaining,
            float energyCost, bool canUse)
        {
            IsUnlocked = isUnlocked;
            UnlockWeightKg = unlockWeightKg;
            CooldownRemaining = cooldownRemaining;
            EnergyCost = energyCost;
            CanUse = canUse;
        }

        public bool IsUnlocked { get; }
        public double UnlockWeightKg { get; }
        public float CooldownRemaining { get; }
        public float EnergyCost { get; }
        public bool CanUse { get; }
    }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerStats))]
    public sealed class PlayerAbilities : MonoBehaviour
    {
        [Serializable]
        private struct AttackSettings
        {
            [SerializeField, Min(0f)] private float energyCost;
            [SerializeField, Min(0f)] private float cooldownSeconds;
            [SerializeField, Min(0)] private int damage;
            [SerializeField, Min(0f)] private float range;
            [SerializeField, Min(0f)] private float knockback;
            [SerializeField, Min(0f)] private float stunSeconds;

            public float EnergyCost => energyCost;
            public float CooldownSeconds => cooldownSeconds;
            public int Damage => damage;
            public float Range => range;
            public float Knockback => knockback;
            public float StunSeconds => stunSeconds;
        }

        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private GameClock gameClock;
        [SerializeField] private LayerMask targetLayers = Physics.DefaultRaycastLayers;
        [SerializeField] private AttackSettings shoulderBash;
        [SerializeField] private AttackSettings bellySlam;
        [SerializeField] private AttackSettings shockwave;

        internal const int BellySlamUnlockKg = 40;
        internal const int ShockwaveUnlockKg = 80;
        private readonly AttackTiming shoulderBashTiming = new(0d, 0d);
        private readonly AttackTiming bellySlamTiming = new(BellySlamUnlockKg, 37d);
        private readonly AttackTiming shockwaveTiming = new(ShockwaveUnlockKg, 77d);
        private readonly InputAction[] actions = new InputAction[3];
        private PlayerStats stats;
        private PlayerDodge dodge;

        public event Action<PlayerAttack, Vector3, Vector3, float> AttackUsed;

        private double SimulationTime => gameClock != null ? gameClock.ElapsedTime : Time.timeAsDouble;
        private bool CanAct => isActiveAndEnabled && stats != null && Time.timeScale > 0f &&
                               (gameClock != null ? gameClock.DeltaTime : Time.deltaTime) > 0f &&
                               (dodge == null || !dodge.IsDodging);

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();
            dodge = GetComponent<PlayerDodge>();
            actions[0] = CloneAction("ShoulderBash");
            actions[1] = CloneAction("BellySlam");
            actions[2] = CloneAction("Shockwave");
            stats.ResourcesChanged += UpdateUnlocks;
            stats.RunReset += ResetAttacks;
            ResetAttacks();
        }

        private InputAction CloneAction(string actionName)
        {
            if (inputActions == null)
                return null;
            InputAction action = inputActions.FindAction("Player/" + actionName, throwIfNotFound: true).Clone();
            action.performed += OnAttackPressed;
            return action;
        }

        private void OnEnable()
        {
            foreach (InputAction action in actions)
                action?.Enable();
        }

        private void OnDisable()
        {
            foreach (InputAction action in actions)
                action?.Disable();
        }

        private void OnDestroy()
        {
            stats.ResourcesChanged -= UpdateUnlocks;
            stats.RunReset -= ResetAttacks;
            foreach (InputAction action in actions)
            {
                if (action == null)
                    continue;
                action.performed -= OnAttackPressed;
                action.Dispose();
            }
        }

        private void OnAttackPressed(InputAction.CallbackContext context)
        {
            if (GameClock.AcceptsInput(context.time))
                TryUse((PlayerAttack)Array.IndexOf(actions, context.action));
        }

        private (AttackSettings Settings, AttackTiming Timing, float ForwardDot) GetAttack(PlayerAttack attack) => attack switch
        {
            PlayerAttack.ShoulderBash => (shoulderBash, shoulderBashTiming, 0.6f),
            PlayerAttack.BellySlam => (bellySlam, bellySlamTiming, 0.15f),
            PlayerAttack.Shockwave => (shockwave, shockwaveTiming, -1f),
            _ => throw new ArgumentOutOfRangeException(nameof(attack))
        };

        public AbilityStatus GetStatus(PlayerAttack attack)
        {
            var (settings, timing, _) = GetAttack(attack);
            double time = SimulationTime;
            bool canUse = CanAct && timing.CanStart(time) && stats.CanSpendEnergy(settings.EnergyCost);
            return new AbilityStatus(timing.IsUnlocked, timing.UnlockWeightKg, timing.RemainingAt(time),
                settings.EnergyCost, canUse);
        }

        public bool TryUse(PlayerAttack attack)
        {
            var (settings, timing, forwardDot) = GetAttack(attack);
            if (!CanAct || !timing.TryStart(SimulationTime, settings.CooldownSeconds,
                    () => stats.TrySpendEnergy(settings.EnergyCost)))
                return false;

            Vector3 origin = transform.position;
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            ApplyHits(settings, forwardDot, origin, forward);
            AttackUsed?.Invoke(attack, origin, forward, settings.Range);
            return true;
        }

        private void ApplyHits(AttackSettings settings, float forwardDot, Vector3 origin, Vector3 forward)
        {
            Vector3 center = origin + Vector3.up * 0.85f;
            var hitTargets = new HashSet<IAttackTarget>();
            Collider[] colliders = Physics.OverlapSphere(center, settings.Range, targetLayers, QueryTriggerInteraction.Ignore);
            foreach (Collider collider in colliders)
            {
                IAttackTarget target = collider.GetComponentInParent<IAttackTarget>();
                if (target == null || hitTargets.Contains(target) || collider.transform.IsChildOf(transform))
                    continue;

                Vector3 offset = Vector3.ProjectOnPlane(collider.bounds.center - center, Vector3.up);
                Vector3 direction = offset.sqrMagnitude > 0.0001f ? offset.normalized : forward;
                if (forwardDot > -1f && Vector3.Dot(forward, direction) < forwardDot)
                    continue;
                if (IsObstructed(center, collider.bounds.center))
                    continue;

                hitTargets.Add(target);
                target.ReceiveHit(new AttackHit(settings.Damage, direction * settings.Knockback, settings.StunSeconds));
            }
        }

        private bool IsObstructed(Vector3 origin, Vector3 targetPoint)
        {
            Vector3 offset = targetPoint - origin;
            float distance = offset.magnitude;
            if (distance <= 0.001f)
                return false;

            foreach (RaycastHit hit in Physics.RaycastAll(origin, offset / distance, distance,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                Collider obstacle = hit.collider;
                if (!obstacle.transform.IsChildOf(transform) &&
                    obstacle.GetComponentInParent<IAttackTarget>() == null)
                    return true;
            }
            return false;
        }

        private void UpdateUnlocks(PlayerResourceSnapshot resources)
        {
            bellySlamTiming.UpdateWeight(resources.WeightKg);
            shockwaveTiming.UpdateWeight(resources.WeightKg);
        }

        private void ResetAttacks()
        {
            double weight = stats.Current.WeightKg;
            shoulderBashTiming.Reset(weight);
            bellySlamTiming.Reset(weight);
            shockwaveTiming.Reset(weight);
        }
    }
}
