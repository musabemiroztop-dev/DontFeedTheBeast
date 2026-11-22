using DontFeedTheBeast.Core;
using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class AbilityTestTarget : MonoBehaviour, IAttackTarget
    {
        [SerializeField, Min(1)] private int maximumHealth = 12;
        [SerializeField] private GameClock gameClock;
        [SerializeField] private PlayerStats player;
        [SerializeField] private Transform healthFill;
        [SerializeField] private GameObject stunMarker;

        private CharacterController controller;
        private Vector3 startPosition;
        private Vector3 fullHealthScale;
        private Vector3 velocity;
        private double stunUntil;

        public int Health { get; private set; }
        public bool IsStunned => SimulationTime < stunUntil;

        private double SimulationTime => gameClock != null ? gameClock.ElapsedTime : Time.timeAsDouble;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            startPosition = transform.position;
            if (healthFill != null)
                fullHealthScale = healthFill.localScale;
            if (player != null)
                player.RunReset += ResetTarget;
            ResetTarget();
        }

        private void OnDestroy()
        {
            if (player != null)
                player.RunReset -= ResetTarget;
        }

        public void ReceiveHit(AttackHit hit)
        {
            if (Health == 0)
                return;

            Health = Mathf.Max(0, Health - hit.Damage);
            velocity = hit.Knockback;
            stunUntil = System.Math.Max(stunUntil, SimulationTime + hit.StunSeconds);
            RefreshIndicators();
        }

        private void Update()
        {
            float delta = gameClock != null ? gameClock.DeltaTime : Time.deltaTime;
            if (delta > 0f && velocity.sqrMagnitude > 0f)
            {
                controller.Move(velocity * delta);
                velocity = Vector3.MoveTowards(velocity, Vector3.zero, 13f * delta);
            }
            RefreshIndicators();
        }

        private void RefreshIndicators()
        {
            if (healthFill != null)
            {
                Vector3 scale = fullHealthScale;
                scale.x *= (float)Health / maximumHealth;
                healthFill.localScale = scale;
            }
            if (stunMarker != null)
                stunMarker.SetActive(IsStunned && Health > 0);
        }

        private void ResetTarget()
        {
            Health = maximumHealth;
            stunUntil = 0d;
            velocity = Vector3.zero;
            controller.enabled = false;
            transform.position = startPosition;
            controller.enabled = true;
            RefreshIndicators();
        }
    }
}
