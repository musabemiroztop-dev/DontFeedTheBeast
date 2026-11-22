using UnityEngine;

namespace DontFeedTheBeast.Player
{
    public readonly struct AttackHit
    {
        public AttackHit(int damage, Vector3 knockback, float stunSeconds)
        {
            Damage = damage;
            Knockback = knockback;
            StunSeconds = stunSeconds;
        }

        public int Damage { get; }
        public Vector3 Knockback { get; }
        public float StunSeconds { get; }
    }

    public interface IAttackTarget
    {
        void ReceiveHit(AttackHit hit);
    }
}
