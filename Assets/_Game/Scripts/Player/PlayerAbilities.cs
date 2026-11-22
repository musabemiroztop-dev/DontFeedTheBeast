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
        private sealed class Attack
        {
            public readonly float energy;
            public readonly float cooldown;
            public readonly double unlockWeight;
            public readonly float radius;
            public readonly float forwardDot;
            public readonly int damage;
            public readonly float push;
            public readonly float stun;
            public readonly AttackTiming timing;

            public Attack(float energy, float cooldown, double unlockWeight, double relockWeight,
                float radius, float forwardDot, int damage, float push, float stun)
            {
                this.energy = energy;
                this.cooldown = cooldown;
                this.unlockWeight = unlockWeight;
                this.radius = radius;
                this.forwardDot = forwardDot;
                this.damage = damage;
                this.push = push;
                this.stun = stun;
                timing = new AttackTiming(unlockWeight, relockWeight);
            }
        }

        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private GameClock gameClock;
        [SerializeField] private LayerMask targetLayers = Physics.DefaultRaycastLayers;

        private readonly Attack shoulderBash = new(6f, 1.2f, 0d, 0d, 1.85f, 0.6f, 1, 2.5f, 0f);
        private readonly Attack bellySlam = new(24f, 5f, 40d, 37d, 2.45f, 0.15f, 3, 0f, 0.8f);
        private readonly Attack shockwave = new(36f, 9f, 80d, 77d, 3.65f, -1f, 2, 5f, 0f);
        private readonly InputAction[] actions = new InputAction[3];
        private PlayerStats stats;
        private PlayerDodge dodge;

        public event Action<PlayerAttack, Vector3, Vector3, float> AttackUsed;

        private double SimulationTime => gameClock != null ? gameClock.ElapsedTime : Time.timeAsDouble;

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

        private Attack GetAttack(PlayerAttack attack) => attack switch
        {
            PlayerAttack.ShoulderBash => shoulderBash,
            PlayerAttack.BellySlam => bellySlam,
            PlayerAttack.Shockwave => shockwave,
            _ => throw new ArgumentOutOfRangeException(nameof(attack))
        };

        public AbilityStatus GetStatus(PlayerAttack attack)
        {
            Attack definition = GetAttack(attack);
            bool unlocked = definition.timing.IsUnlocked;
            float remaining = definition.timing.RemainingAt(SimulationTime);
            bool canUse = isActiveAndEnabled && unlocked && remaining <= 0f &&
                          Time.timeScale > 0f && (gameClock == null || !gameClock.IsPaused) &&
                          (dodge == null || !dodge.IsDodging) &&
                          stats != null && stats.CanSpendEnergy(definition.energy);
            return new AbilityStatus(unlocked, definition.unlockWeight, remaining, definition.energy, canUse);
        }

        public bool TryUse(PlayerAttack attack)
        {
            if (!GetStatus(attack).CanUse)
                return false;

            Attack definition = GetAttack(attack);
            definition.timing.StartCooldown(SimulationTime, definition.cooldown);
            stats.TrySpendEnergy(definition.energy);
            Vector3 origin = transform.position;
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            ApplyHits(definition, origin, forward);
            AttackUsed?.Invoke(attack, origin, forward, definition.radius);
            return true;
        }

        private void ApplyHits(Attack attack, Vector3 origin, Vector3 forward)
        {
            Vector3 center = origin + Vector3.up * 0.85f;
            var hitTargets = new HashSet<IAttackTarget>();
            Collider[] colliders = Physics.OverlapSphere(center, attack.radius, targetLayers, QueryTriggerInteraction.Ignore);
            foreach (Collider collider in colliders)
            {
                IAttackTarget target = collider.GetComponentInParent<IAttackTarget>();
                if (target == null || hitTargets.Contains(target) || collider.transform.IsChildOf(transform))
                    continue;

                Vector3 offset = Vector3.ProjectOnPlane(collider.bounds.center - center, Vector3.up);
                Vector3 direction = offset.sqrMagnitude > 0.0001f ? offset.normalized : forward;
                if (attack.forwardDot > -1f && Vector3.Dot(forward, direction) < attack.forwardDot)
                    continue;
                if (IsObstructed(center, collider.bounds.center))
                    continue;

                hitTargets.Add(target);
                target.ReceiveHit(new AttackHit(attack.damage, direction * attack.push, attack.stun));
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
            bellySlam.timing.UpdateWeight(resources.WeightKg);
            shockwave.timing.UpdateWeight(resources.WeightKg);
        }

        private void ResetAttacks()
        {
            double weight = stats.Current.WeightKg;
            shoulderBash.timing.Reset(weight);
            bellySlam.timing.Reset(weight);
            shockwave.timing.Reset(weight);
        }
    }
}
