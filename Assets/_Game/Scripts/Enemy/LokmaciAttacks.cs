using DontFeedTheBeast.Audio;
using DontFeedTheBeast.AI;
using UnityEngine;

namespace DontFeedTheBeast.Enemy
{
    internal interface IAttackAction
    {
        float WarningSeconds { get; }
        void Warn(Vector3 target);
        void Launch();
        AttackOutcome? Step(float delta);
        void Clear();
    }

    internal sealed class FoodProjectileAttack : IAttackAction
    {
        private readonly LokmaciEnemy owner;
        private readonly Transform projectile;
        private readonly Transform warning;
        private Vector3 direction;
        private float distanceRemaining;

        public FoodProjectileAttack(LokmaciEnemy owner, Transform projectile, Transform warning)
        {
            this.owner = owner;
            this.projectile = projectile;
            this.warning = warning;
        }

        public float WarningSeconds => LokmaciTuning.ProjectileWarning;

        public void Warn(Vector3 target)
        {
            direction = LokmaciEnemy.Planar(target - owner.transform.position).normalized;
            warning.SetPositionAndRotation(owner.transform.position + Vector3.up * .07f, Quaternion.LookRotation(direction));
            float length = owner.FirstObstacle(owner.transform.position + Vector3.up * .85f, direction,
                LokmaciTuning.ProjectileRange, LokmaciTuning.ProjectileRadius);
            warning.localScale = new Vector3(.18f, 1f, length);
            warning.gameObject.SetActive(true);
        }

        public void Launch()
        {
            warning.gameObject.SetActive(false);
            projectile.SetPositionAndRotation(owner.transform.position + Vector3.up * .85f,
                Quaternion.LookRotation(direction));
            projectile.gameObject.SetActive(true);
            distanceRemaining = LokmaciTuning.ProjectileRange;
        }

        public AttackOutcome? Step(float delta)
        {
            Vector3 start = projectile.position;
            float step = Mathf.Min(distanceRemaining, LokmaciTuning.ProjectileSpeed * delta);
            float radius = LokmaciTuning.ProjectileRadius;
            foreach (Collider other in Physics.OverlapSphere(start, radius,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (owner.IsPlayer(other))
                {
                    AudioDirector.Play(SoundCue.ProjectileImpact);
                    return owner.ContactPlayer();
                }
            }

            Collider contact = null;
            float nearest = step;
            foreach (RaycastHit hit in Physics.SphereCastAll(start, radius, direction, step,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.transform.IsChildOf(owner.transform) || hit.distance > nearest)
                    continue;
                nearest = hit.distance;
                contact = hit.collider;
            }
            projectile.position += direction * nearest;
            if (contact != null)
            {
                AudioDirector.Play(SoundCue.ProjectileImpact);
                return owner.IsPlayer(contact) ? owner.ContactPlayer() : AttackOutcome.Missed;
            }

            distanceRemaining -= step;
            return distanceRemaining <= 0f ? AttackOutcome.Missed : null;
        }

        public void Clear()
        {
            warning.gameObject.SetActive(false);
            projectile.gameObject.SetActive(false);
        }
    }

    internal sealed class FoodBombAttack : IAttackAction
    {
        private readonly LokmaciEnemy owner;
        private readonly Transform warning;
        private readonly Transform burst;
        private Vector3 center;

        public FoodBombAttack(LokmaciEnemy owner, Transform warning, Transform burst)
        {
            this.owner = owner;
            this.warning = warning;
            this.burst = burst;
        }

        public float WarningSeconds => LokmaciTuning.BombWarning;

        public void Warn(Vector3 target)
        {
            center = new Vector3(target.x, owner.transform.position.y + .08f, target.z);
            warning.SetPositionAndRotation(center, Quaternion.identity);
            warning.gameObject.SetActive(true);
        }

        public void Launch()
        {
            warning.gameObject.SetActive(false);
            burst.SetPositionAndRotation(center, Quaternion.identity);
            burst.gameObject.SetActive(true);
            owner.ShowBombBurst();
        }

        public AttackOutcome? Step(float delta)
        {
            float distanceSquared = LokmaciEnemy.Planar(owner.PlayerPosition - center).sqrMagnitude;
            return distanceSquared <= LokmaciTuning.BombRadius * LokmaciTuning.BombRadius
                ? owner.ContactPlayer()
                : AttackOutcome.Missed;
        }

        public void Clear() => warning.gameObject.SetActive(false);
    }
}
