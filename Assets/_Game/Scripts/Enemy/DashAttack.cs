using DontFeedTheBeast.AI;
using UnityEngine;

namespace DontFeedTheBeast.Enemy
{
    [DisallowMultipleComponent]
    public sealed class DashAttack : MonoBehaviour, IAttackAction
    {
        private const float CoverClearance = .01f;
        private const float MovementTolerance = .02f;

        [SerializeField] private BoxCollider hitbox;
        [SerializeField] private Transform warning;
        private LokmaciEnemy owner;
        private Bounds warningMeshBounds;
        private DashBox startBox;
        private Vector3 direction;
        private float remaining;
        private float traveled;

        public bool HitboxActive => hitbox != null && hitbox.enabled;
        float IAttackAction.WarningSeconds => LokmaciTuning.DashWarning;

        private void Awake()
        {
            owner = GetComponent<LokmaciEnemy>();
            warningMeshBounds = ReadWarningBounds();
        }

        internal bool CanWarn(Vector3 target)
        {
            Vector3 offset = LokmaciEnemy.Planar(target - transform.position);
            float distance = offset.magnitude;
            if (distance < .05f || distance > LokmaciTuning.DashRange)
                return false;

            Vector3 aim = offset / distance;
            DashBox box = GetAimedBox(aim);
            float front = Vector3.Dot(box.Center - transform.position, aim) + box.HalfSize.z;
            float requiredTravel = Mathf.Max(0f, distance - front);
            return BlockingDistance(box, aim, requiredTravel) > requiredTravel;
        }

        void IAttackAction.Warn(Vector3 target)
        {
            direction = LokmaciEnemy.Planar(target - transform.position).normalized;
            startBox = GetAimedBox(direction);
            traveled = 0f;
            float obstruction = BlockingDistance(startBox, direction, LokmaciTuning.DashRange);
            remaining = Mathf.Clamp(obstruction - CoverClearance, 0f, LokmaciTuning.DashRange);
            ShowWarning();
        }

        void IAttackAction.Launch()
        {
            warning.gameObject.SetActive(false);
            hitbox.enabled = true;
        }

        AttackOutcome? IAttackAction.Step(float delta)
        {
            if (!HitboxActive)
                return AttackOutcome.Missed;

            // Damage stays inside the promised straight lane even if the controller slides.
            DashBox box = startBox.ExtendForward(direction, 0f, traveled);
            float requested = Mathf.Min(remaining, LokmaciTuning.DashSpeed * delta);
            float obstruction = BlockingDistance(box, direction, requested);
            if (obstruction <= 0f)
                return AttackOutcome.Missed;

            float distance = Mathf.Clamp(obstruction - CoverClearance, 0f, requested);
            Vector3 previous = transform.position;
            if (distance > 0f)
                owner.Move(direction * distance, delta);
            Vector3 movement = LokmaciEnemy.Planar(transform.position - previous);
            float advance = Mathf.Clamp(Vector3.Dot(movement, direction), 0f, distance);
            if (OverlapsPlayer(box.ExtendForward(direction, advance)))
                return owner.ContactPlayer();

            traveled += advance;
            remaining -= advance;
            Vector3 slide = movement - Vector3.Dot(movement, direction) * direction;
            bool stopped = advance + MovementTolerance < requested ||
                           slide.sqrMagnitude > MovementTolerance * MovementTolerance;
            return remaining <= CoverClearance || stopped || distance <= 0f ? AttackOutcome.Missed : null;
        }

        void IAttackAction.Clear()
        {
            hitbox.enabled = false;
            warning.gameObject.SetActive(false);
        }

        private DashBox GetAimedBox(Vector3 aim)
        {
            Quaternion turn = Quaternion.LookRotation(aim) * Quaternion.Inverse(transform.rotation);
            Vector3 localOffset = hitbox.transform.TransformPoint(hitbox.center) - transform.position;
            Vector3 halfSize = Vector3.Scale(hitbox.size * .5f, hitbox.transform.lossyScale);
            return new DashBox(transform.position + turn * localOffset, halfSize, turn * hitbox.transform.rotation);
        }

        private float BlockingDistance(DashBox box, Vector3 aim, float distance)
        {
            // Include the gap behind the forward hitbox so it cannot reach through a thin wall.
            float gap = Mathf.Max(0f, Vector3.Dot(box.Center - transform.position, aim) - box.HalfSize.z);
            DashBox coverProbe = box.ExtendForward(-aim, gap);
            float nearest = float.PositiveInfinity;
            foreach (RaycastHit hit in Physics.BoxCastAll(coverProbe.Center, coverProbe.HalfSize, aim, coverProbe.Rotation,
                         Mathf.Max(distance, CoverClearance), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (!hit.collider.transform.IsChildOf(transform) && !owner.IsPlayer(hit.collider))
                    nearest = Mathf.Min(nearest, hit.distance);
            }
            return nearest;
        }

        private bool OverlapsPlayer(DashBox box)
        {
            foreach (Collider contact in Physics.OverlapBox(box.Center, box.HalfSize, box.Rotation,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (owner.IsPlayer(contact))
                    return true;
            }
            return false;
        }

        private void ShowWarning()
        {
            Vector3 rear = startBox.Center - direction * startBox.HalfSize.z;
            rear.y = transform.position.y + .09f;
            var scale = new Vector3(2f * startBox.HalfSize.x / warningMeshBounds.size.x, 1f,
                (2f * startBox.HalfSize.z + remaining) / warningMeshBounds.size.z);
            Vector3 meshStart = new(warningMeshBounds.center.x * scale.x, 0f, warningMeshBounds.min.z * scale.z);
            warning.SetPositionAndRotation(rear - startBox.Rotation * meshStart, startBox.Rotation);
            warning.localScale = scale;
            warning.gameObject.SetActive(true);
        }

        private Bounds ReadWarningBounds()
        {
            var result = new Bounds();
            bool hasShape = false;
            foreach (MeshFilter marker in warning.GetComponentsInChildren<MeshFilter>(true))
            {
                Bounds bounds = marker.sharedMesh.bounds;
                Matrix4x4 toWarning = warning.worldToLocalMatrix * marker.transform.localToWorldMatrix;
                for (int corner = 0; corner < 8; corner++)
                {
                    Vector3 point = new((corner & 1) == 0 ? bounds.min.x : bounds.max.x,
                        (corner & 2) == 0 ? bounds.min.y : bounds.max.y,
                        (corner & 4) == 0 ? bounds.min.z : bounds.max.z);
                    Vector3 local = toWarning.MultiplyPoint3x4(point);
                    if (hasShape)
                        result.Encapsulate(local);
                    else
                    {
                        result = new Bounds(local, Vector3.zero);
                        hasShape = true;
                    }
                }
            }
            return result;
        }

        private readonly struct DashBox
        {
            public readonly Vector3 Center;
            public readonly Vector3 HalfSize;
            public readonly Quaternion Rotation;

            public DashBox(Vector3 center, Vector3 halfSize, Quaternion rotation)
            {
                Center = center;
                HalfSize = halfSize;
                Rotation = rotation;
            }

            public DashBox ExtendForward(Vector3 aim, float length, float offset = 0f) =>
                new(Center + aim * (offset + length * .5f), HalfSize + Vector3.forward * (length * .5f), Rotation);
        }
    }
}
