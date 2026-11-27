using DontFeedTheBeast.AI;
using UnityEngine;

namespace DontFeedTheBeast.Enemy
{
    [DisallowMultipleComponent]
    public sealed class DashAttack : MonoBehaviour, IAttackAction
    {
        [SerializeField] private BoxCollider hitbox;
        [SerializeField] private Transform warning;
        private LokmaciEnemy owner;
        private Vector3 direction;
        private float remaining;

        public bool HitboxActive => hitbox != null && hitbox.enabled;
        float IAttackAction.WarningSeconds => LokmaciTuning.DashWarning;

        private void Awake() => owner = GetComponent<LokmaciEnemy>();

        void IAttackAction.Warn(Vector3 target)
        {
            direction = LokmaciEnemy.Planar(target - transform.position).normalized;
            remaining = owner.FirstObstacle(transform.position + Vector3.up * .65f, direction,
                LokmaciTuning.DashRange, .45f);
            warning.SetPositionAndRotation(transform.position + Vector3.up * .09f, Quaternion.LookRotation(direction));
            warning.localScale = new Vector3(hitbox.size.x, 1f, Mathf.Max(.01f, remaining));
            warning.gameObject.SetActive(true);
        }

        void IAttackAction.Launch()
        {
            warning.gameObject.SetActive(false);
            hitbox.enabled = true;
        }

        AttackOutcome? IAttackAction.Step(float delta)
        {
            if (OverlapsPlayer())
                return owner.ContactPlayer();

            float distance = Mathf.Min(remaining, LokmaciTuning.DashSpeed * delta);
            Vector3 previous = transform.position;
            owner.Move(direction * distance, delta);
            if (OverlapsPlayer())
                return owner.ContactPlayer();

            remaining -= distance;
            bool blocked = LokmaciEnemy.Planar(transform.position - previous).sqrMagnitude < distance * distance * .1f;
            return remaining <= 0f || blocked ? AttackOutcome.Missed : null;
        }

        void IAttackAction.Clear()
        {
            hitbox.enabled = false;
            warning.gameObject.SetActive(false);
        }

        private bool OverlapsPlayer()
        {
            if (!hitbox.enabled)
                return false;
            Vector3 center = hitbox.transform.TransformPoint(hitbox.center);
            Vector3 halfSize = Vector3.Scale(hitbox.size * .5f, hitbox.transform.lossyScale);
            foreach (Collider contact in Physics.OverlapBox(center, halfSize, hitbox.transform.rotation,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (owner.IsPlayer(contact))
                    return true;
            }
            return false;
        }
    }
}
