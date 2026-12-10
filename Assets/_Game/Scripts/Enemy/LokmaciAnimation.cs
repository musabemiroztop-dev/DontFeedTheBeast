using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using UnityEngine;

namespace DontFeedTheBeast.Enemy
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator))]
    public sealed class LokmaciAnimation : MonoBehaviour
    {
        private static readonly int Idle = State("Idle");
        private static readonly int Walk = State("Walk");
        private static readonly int Throw = State("Throw");
        private static readonly int Bomb = State("Bomb");
        private static readonly int ChargeReady = State("ChargeReady");
        private static readonly int Charge = State("Charge");
        private static readonly int Hit = State("Hit");
        private static readonly int Death = State("Death");
        private const float ThrowRelease = 21f / 34f;
        private const float BombRelease = 50f / 65f;
        internal const float DeathSeconds = 28f / 30f;

        private Animator animator;
        private GameClock clock;
        private Vector3 previousPosition;
        private int state;
        private double holdUntil;
        private bool windingUp;
        private bool charging;
        private bool dead;

        private static int State(string name) => Animator.StringToHash("Base Layer." + name);

        private void Awake()
        {
            animator = GetComponent<Animator>();
            animator.applyRootMotion = false;
            previousPosition = transform.position;
            state = Idle;
        }

        internal void Bind(GameClock source) => clock = source;

        internal void Warn(AttackActions action, float seconds)
        {
            windingUp = true;
            charging = false;
            switch (action)
            {
                case AttackActions.A1:
                    Play(Throw, speed: (21f / 30f) / seconds);
                    break;
                case AttackActions.A2:
                    Play(Bomb, speed: (50f / 30f) / seconds);
                    break;
                case AttackActions.A3:
                    Play(ChargeReady, speed: (28f / 30f) / seconds);
                    break;
            }
        }

        internal void Launch(AttackActions action)
        {
            windingUp = false;
            switch (action)
            {
                case AttackActions.A1:
                    Play(Throw, ThrowRelease, hold: 13f / 30f);
                    break;
                case AttackActions.A2:
                    Play(Bomb, BombRelease, hold: 15f / 30f);
                    break;
                case AttackActions.A3:
                    charging = true;
                    Play(Charge, hold: .16f);
                    break;
            }
        }

        internal void Finish(AttackOutcome outcome)
        {
            windingUp = false;
            charging = false;
            if (outcome is AttackOutcome.Interrupted or AttackOutcome.TechnicalCancel)
                Play(Idle);
        }

        internal void PlayHit()
        {
            // A hit without a stun leaves an in-progress attack telegraph legible.
            if (!windingUp && !charging)
                Play(Hit, hold: 14f / 30f);
        }

        internal void PlayDeath()
        {
            dead = true;
            Play(Death);
        }

        private void LateUpdate()
        {
            Vector3 travel = transform.position - previousPosition;
            previousPosition = transform.position;
            if (!clock || clock.DeltaTime <= 0f || dead || windingUp || charging || clock.ElapsedTime < holdUntil)
                return;

            float speed = LokmaciEnemy.Planar(travel).magnitude / clock.DeltaTime;
            int next = speed > .15f ? Walk : Idle;
            if (state != next)
                Play(next);
        }

        private void Play(int next, float normalizedTime = 0f, float speed = 1f, float hold = 0f)
        {
            state = next;
            holdUntil = (clock ? clock.ElapsedTime : 0d) + hold;
            animator.speed = speed;
            animator.Play(next, 0, normalizedTime);
        }
    }
}
