using DontFeedTheBeast.Audio;
using System;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using UnityEngine;
using Random = System.Random;

namespace DontFeedTheBeast.Enemy
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController), typeof(DashAttack), typeof(AudioSource))]
    public sealed class LokmaciEnemy : MonoBehaviour, IAttackTarget
    {
        [SerializeField, Min(1)] private int maximumHealth = 8;
        [SerializeField] private Transform projectile, projectileWarning, bombWarning, bombBurst, healthFill;
        [SerializeField] private AudioClip projectileSound, bombSound, dashSound;

        private CharacterController motor;
        private Camera view;
        private PlayerStats player;
        private GameClock clock;
        private PlayerDodge dodge;
        private PlayerAttackStateSource stateSource;
        private DodgeReactionHistory reactions;
        private QLearningPolicy policy;
        private AttackCoordinator coordinator;
        private IAttackAction a1, a2, running;
        private DashAttack a3;
        private AttackAttempt attempt;
        private Rect bounds;
        private Vector3 healthScale;
        private double warningStart, warningEnd, readyAt, stunnedUntil, burstUntil;
        private double? dodgeAt;
        private bool launched;
        private Vector3 knockback;

        private AudioClip currentSound;
        private LokmaciAnimation presentation;

        public int Health { get; private set; }
        public long TrainingCount => policy?.TrainingCount ?? 0;
        public AttackAttempt? CurrentAttack => running == null ? null : attempt;
        public AttackResolution? LastResolution { get; private set; }
        public event Action Defeated;
        internal event Action<AttackResolution> AttackResolved;
        internal event Action<AttackDecision> AttackSelected;
        internal bool IsApplyingDamage { get; private set; }
        internal Vector3 PlayerPosition => player.transform.position;
        internal bool TryReadCurrentState(out int state) => stateSource.TryRead(transform.position, out state);
        internal LokmaciAnimation Presentation => presentation;

        public void Initialize(PlayerStats target, GameClock gameClock, Rect arenaBounds,
            QLearningPolicy learning, Random random, DodgeReactionHistory history)
        {
            if (coordinator != null)
                throw new InvalidOperationException("Lokmaci is already initialized.");

            player = target;
            clock = gameClock;
            bounds = arenaBounds;
            reactions = history;
            policy = learning;
            coordinator = new AttackCoordinator(policy, random);
            dodge = player.GetComponent<PlayerDodge>();
            stateSource = new PlayerAttackStateSource(player, player.GetComponent<CharacterController>(), clock, reactions);
            motor = GetComponent<CharacterController>();
            view = Camera.main;

            presentation = GetComponentInChildren<LokmaciAnimation>();
            presentation?.Bind(clock);
            healthScale = healthFill.localScale;
            Health = maximumHealth;
            a1 = new FoodProjectileAttack(this, projectile, projectileWarning);
            a2 = new FoodBombAttack(this, bombWarning, bombBurst);
            a3 = GetComponent<DashAttack>();
            readyAt = clock.ElapsedTime + LokmaciTuning.RecoverySeconds;
            player.RunReset += CancelAttack;
            if (dodge != null)
                dodge.DodgeStarted += OnDodge;
        }

        private void OnDisable()
        {
            CancelAttack();
            if (player != null)
                player.RunReset -= CancelAttack;
            if (dodge != null)
                dodge.DodgeStarted -= OnDodge;
        }

        private void LateUpdate()
        {
            if (view != null)
                healthFill.parent.rotation = view.transform.rotation;
        }

        private void Update()
        {
            if (coordinator == null || Health <= 0)
                return;
            if (!player.Current.IsAlive)
            {
                CancelAttack();
                return;
            }

            float delta = clock.DeltaTime;
            if (delta <= 0f)
                return;
            double now = clock.ElapsedTime;
            if (bombBurst.gameObject.activeSelf && now >= burstUntil)
                bombBurst.gameObject.SetActive(false);

            if (running != null)
            {
                if (now < warningEnd)
                    return;
                if (!launched)
                {
                    launched = true;
                    AudioDirector.EndWarning();
                    running.Launch();
                    presentation?.Launch(attempt.Action);
                    AudioDirector.Play(attempt.Action switch
                    {
                        AttackActions.A1 => SoundCue.ProjectileThrow,
                        AttackActions.A2 => SoundCue.BombBurst,
                        _ => SoundCue.DashRush
                    }, currentSound);
                }

                if (running.Step(delta) is AttackOutcome outcome)
                    FinishAttack(outcome);
                return;
            }

            if (knockback.sqrMagnitude > .01f)
            {
                Move(knockback * delta, delta);
                knockback = Vector3.MoveTowards(knockback, Vector3.zero, 13f * delta);
            }
            if (now < stunnedUntil)
                return;

            Vector3 target = Planar(PlayerPosition - transform.position);
            float distance = target.magnitude;
            if (now >= readyAt &&
                stateSource.TryRead(transform.position, out int state) &&
                coordinator.TryBeginAttack(state, GetValidActions(target), out attempt))
            {
                (running, currentSound) = attempt.Action switch
                {
                    AttackActions.A1 => (a1, projectileSound),
                    AttackActions.A2 => (a2, bombSound),
                    AttackActions.A3 => (a3, dashSound),
                    _ => throw new InvalidOperationException("Unknown attack selected by the policy.")
                };
                Face(target);
                warningStart = now;
                warningEnd = now + running.WarningSeconds;
                dodgeAt = null;
                launched = false;
                bombBurst.gameObject.SetActive(false);
                running.Warn(PlayerPosition);
                AttackSelected?.Invoke(coordinator.LastDecision);
                presentation?.Warn(attempt.Action, running.WarningSeconds);
                if (attempt.Action == AttackActions.A2)
                    AudioDirector.Play(SoundCue.BombWarning);
                else if (attempt.Action == AttackActions.A3)
                    AudioDirector.Play(SoundCue.DashWarning);
                return;
            }

            if (distance > 4.2f)
            {
                Vector3 direction = target / distance;
                if (FirstObstacle(transform.position + Vector3.up * .5f, direction, 1.3f, .4f) < 1.3f)
                {
                    Vector3 right = Vector3.Cross(Vector3.up, direction);
                    Vector3 left = -right;
                    if (FirstObstacle(transform.position + Vector3.up * .5f, right, 1.3f, .4f) <
                        FirstObstacle(transform.position + Vector3.up * .5f, left, 1.3f, .4f))
                        right = left;
                    direction = right;
                }
                Face(direction);
                Move(direction * (3.2f * delta), delta);
            }
        }

        private AttackActions GetValidActions(Vector3 target)
        {
            float distance = target.magnitude;
            AttackActions result = distance <= LokmaciTuning.BombRange ? AttackActions.A2 : AttackActions.None;
            if (distance < .05f)
                return result;
            Vector3 direction = target / distance;
            if (distance <= LokmaciTuning.ProjectileRange &&
                FirstObstacle(transform.position + Vector3.up * .85f, direction, distance, LokmaciTuning.ProjectileRadius) >= distance)
                result |= AttackActions.A1;
            if (a3.CanWarn(PlayerPosition))
                result |= AttackActions.A3;
            return result;
        }

        internal void Move(Vector3 offset, float delta)
        {
            Vector3 origin = transform.position;
            Vector3 end = origin + offset;
            end.x = Mathf.Clamp(end.x, bounds.xMin, bounds.xMax);
            end.z = Mathf.Clamp(end.z, bounds.yMin, bounds.yMax);
            end.y = origin.y - 2f * delta;
            motor.Move(end - origin);
        }

        internal float FirstObstacle(Vector3 origin, Vector3 direction, float range, float radius)
        {
            float nearest = range;
            foreach (RaycastHit hit in Physics.SphereCastAll(origin, radius, direction, range,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                Transform other = hit.collider.transform;
                if (other.IsChildOf(transform) || other.IsChildOf(player.transform))
                    continue;
                nearest = Mathf.Min(nearest, hit.distance);
            }
            return nearest;
        }

        internal bool IsPlayer(Collider other) => other.transform.IsChildOf(player.transform);

        internal AttackOutcome ContactPlayer()
        {
            if (!player.Current.IsAlive)
                return AttackOutcome.TechnicalCancel;
            IsApplyingDamage = true;
            try
            {
                return player.TryTakeDamage(1) ? AttackOutcome.Hit : AttackOutcome.Invulnerable;
            }
            finally
            {
                IsApplyingDamage = false;
            }
        }

        internal void ShowBombBurst() => burstUntil = clock.ElapsedTime + .24d;

        private void FinishAttack(AttackOutcome outcome)
        {
            if (running == null)
                return;
            running.Clear();
            running = null;
            AudioDirector.EndWarning();
            presentation?.Finish(outcome);

            int? next = null;
            AttackActions mask = AttackActions.None;
            if (outcome != AttackOutcome.TechnicalCancel)
            {
                if (clock.ElapsedTime >= warningEnd)
                    reactions.RecordWarning(warningStart, warningEnd, dodgeAt);
                if (Health > 0 && stateSource.TryRead(transform.position, out int state))
                {
                    next = state;
                    mask = GetValidActions(Planar(PlayerPosition - transform.position));
                }
            }

            readyAt = clock.ElapsedTime + LokmaciTuning.RecoverySeconds;
            if (coordinator.TryResolve(attempt.ID, outcome, out AttackResolution resolution, next, mask))
            {
                LastResolution = resolution;
                if (attempt.Action == AttackActions.A3 && outcome == AttackOutcome.Hit)
                    AudioDirector.Play(SoundCue.DashImpact);
                AttackResolved?.Invoke(resolution);
            }
        }

        internal void CancelAttack()
        {
            FinishAttack(AttackOutcome.TechnicalCancel);
            if (bombBurst != null)
                bombBurst.gameObject.SetActive(false);

        }

        private void OnDodge(double time, Vector3 _)
        {
            if (running != null && time >= warningStart && time < warningEnd && !dodgeAt.HasValue)
                dodgeAt = time;
        }

        public void ReceiveHit(AttackHit hit)
        {
            if (coordinator == null || Health <= 0 || clock.DeltaTime <= 0f || !player.Current.IsAlive)
                return;

            int previousHealth = Health;
            Health = Mathf.Max(0, Health - Mathf.Max(0, hit.Damage));
            healthFill.localScale = new Vector3(healthScale.x * Health / maximumHealth, healthScale.y, healthScale.z);
            knockback = Planar(hit.Knockback);
            if (Health == 0)
            {
                CancelAttack();
                presentation?.PlayDeath();
                AudioDirector.Play(SoundCue.LokmaciDeath);
                Defeated?.Invoke();
                return;
            }
            if (hit.StunSeconds > 0f)
            {
                stunnedUntil = Math.Max(stunnedUntil, clock.ElapsedTime + hit.StunSeconds);
                FinishAttack(AttackOutcome.Interrupted);
            }
            if (Health < previousHealth)
            {
                presentation?.PlayHit();
                AudioDirector.Play(SoundCue.LokmaciHit);
            }
        }

        private void Face(Vector3 direction)
        {
            if (direction.sqrMagnitude > .001f)
                transform.rotation = Quaternion.LookRotation(direction);
        }

        internal static Vector3 Planar(Vector3 vector) => new Vector3(vector.x, 0f, vector.z);
    }
}
