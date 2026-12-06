using Unity.Profiling;
using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator))]
    public sealed class ChefFootPlacement : MonoBehaviour
    {
        private static readonly ProfilerMarker SolveMarker = new("Chef.FootPlacement");
        private static readonly int Walk = Animator.StringToHash("Walk");
        private const float SwingEnd = .5f;
        private const float SoleOffset = .156f;
        private const float SupportedTravel = .64f;

        private sealed class Leg
        {
            public Transform Thigh, Shin, Foot;
            public Vector3 Anchor;
            public Quaternion AnchorRotation;
            public Quaternion RestRotation;
            public Vector3 RestOffset, SwingStart;
            public float Blend;
            public bool Planted;
            public bool ReachLimited;
        }

        private readonly Leg left = new();
        private readonly Leg right = new();
        private readonly RaycastHit[] groundHits = new RaycastHit[8];
        private Animator animator;
        private CharacterController controller;
        private Transform hips;
        private Vector3 previous;
        private Vector3 animatedHips;
        private float hipDrop;
        private Vector3 hipCounter;
        private bool hasMoved;
        private bool holdingStop;
        private float originalAnimatorSpeed;
        private float gaitTime, stanceShare = .5f;

        public bool LeftReachLimited => left.ReachLimited;
        public bool RightReachLimited => right.ReachLimited;
        public bool HasProceduralSupport(bool leftFoot) =>
            Mathf.Repeat(gaitTime + (leftFoot ? 0f : .5f), 1f) < stanceShare;

        private void OnEnable()
        {
            animator = GetComponent<Animator>();
            originalAnimatorSpeed = animator.speed;
            controller = GetComponentInParent<CharacterController>();
            var bones = GetComponentsInChildren<Transform>(true);
            foreach (var bone in bones)
            {
                switch (bone.name)
                {
                    case "Hips": hips = bone; break;
                    case "Thigh.L": left.Thigh = bone; break;
                    case "Shin.L": left.Shin = bone; break;
                    case "Foot.L": left.Foot = bone; break;
                    case "Thigh.R": right.Thigh = bone; break;
                    case "Shin.R": right.Shin = bone; break;
                    case "Foot.R": right.Foot = bone; break;
                }
            }
            foreach (var leg in new[] { left, right })
            {
                if (!leg.Foot)
                    continue;
                leg.RestOffset = transform.InverseTransformPoint(leg.Foot.position);
                leg.RestRotation = Quaternion.Inverse(transform.rotation) * leg.Foot.rotation;
            }
            previous = transform.position;
        }

        private void OnDisable()
        {
            if (animator)
                animator.speed = originalAnimatorSpeed;
            if (hips && hipDrop > 0f)
                hips.localPosition = animatedHips;
            hipDrop = 0f;
            hipCounter = Vector3.zero;
            hasMoved = holdingStop = false;
            left.Blend = right.Blend = 0f;
            left.Planted = right.Planted = false;
        }

        // Verified against Unity's imported Foot.L/Foot.R sole heights. Export
        // flips the spatial side relative to the Blender world-X measurement.
        public static bool IsSupportPhase(float normalizedTime, bool leftFoot) =>
            Mathf.Repeat(normalizedTime + (leftFoot ? .5f : 0f), 1f) >= SwingEnd;

        private void LateUpdate()
        {
            using var sample = SolveMarker.Auto();
            float dt = Time.deltaTime;
            Vector3 delta = Vector3.ProjectOnPlane(transform.position - previous, Vector3.up);
            previous = transform.position;
            if (dt <= 0f || !animator.isInitialized || !hips || !left.Foot || !right.Foot ||
                !left.Thigh || !right.Thigh || !left.Shin || !right.Shin)
                return;

            var state = animator.GetCurrentAnimatorStateInfo(0);
            bool walking = state.shortNameHash == Walk ||
                animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).shortNameHash == Walk;
            bool grounded = !controller || controller.isGrounded;
            float speed = delta.magnitude / dt;
            if (delta.sqrMagnitude > 1f)
            {
                left.Planted = right.Planted = false;
                left.Blend = right.Blend = 0f;
                hasMoved = false;
                hipCounter = Vector3.zero;
                speed = 0f;
            }

            bool supporting = grounded && walking;
            hasMoved |= supporting && speed > .12f;
            bool stop = grounded && hasMoved && speed <= .12f;
            if (stop && !holdingStop)
            {
                Settle(left);
                Settle(right);
            }
            holdingStop = stop;
            // The original animation still supplies torso, arms and swing. The limit
            // keeps the added cadence from turning into a rapid shuffle.
            float rate = supporting ? Mathf.Clamp(.8f + .41f * speed, 1f, 3.15f) : 1f;
            animator.speed = Mathf.MoveTowards(animator.speed, originalAnimatorSpeed * rate, 12f * dt);
            float nextDrop = supporting || stop ? Mathf.Lerp(.055f, .095f, Mathf.InverseLerp(0f, 4f, speed)) : 0f;
            hipDrop = Mathf.MoveTowards(hipDrop, nextDrop, .75f * dt);
            animatedHips = hips.localPosition;
            hips.position -= Vector3.up * hipDrop;
            Vector3 leftPull = AnchorPull(left);
            Vector3 rightPull = AnchorPull(right);
            Vector3 pull = leftPull.sqrMagnitude > rightPull.sqrMagnitude ? leftPull : rightPull;
            Vector3 counterTarget = grounded ? Vector3.ClampMagnitude(pull, .14f) : Vector3.zero;
            hipCounter = Vector3.MoveTowards(hipCounter, counterTarget, 3f * dt);
            hips.position += hipCounter;

            Vector3 velocity = speed > .12f ? delta / dt : Vector3.zero;
            // Keep the full support interval and fit its travel within the rig's
            // reach. Faster motion blends towards a running duty factor.
            float frequency = Mathf.Lerp(1.1f, 2.75f, Mathf.InverseLerp(.2f, 6f, speed));
            stanceShare = Mathf.Lerp(.53f, .31f, Mathf.InverseLerp(3.15f, 5.9f, speed));
            frequency = Mathf.Clamp(Mathf.Max(frequency, speed * stanceShare / SupportedTravel), 1.1f, 3f);
            float previousPhase = gaitTime;
            if (supporting && speed > .12f)
                gaitTime = Mathf.Repeat(gaitTime + frequency * dt, 1f);
            Step(left, previousPhase, gaitTime, supporting || stop, velocity, frequency, dt);
            Step(right, previousPhase + .5f, gaitTime + .5f, supporting || stop, velocity, frequency, dt);
        }

        private void Settle(Leg leg)
        {
            if (!leg.Planted)
            {
                leg.Anchor = TryGround(leg.Foot.position, out Vector3 ground) ? ground : leg.Foot.position;
                leg.AnchorRotation = transform.rotation * leg.RestRotation;
                leg.Planted = true;
            }
        }

        private static Vector3 AnchorPull(Leg leg)
        {
            if (!leg.Planted)
                return Vector3.zero;
            Vector3 offset = leg.Anchor - leg.Thigh.position;
            Vector3 planar = Vector3.ProjectOnPlane(offset, Vector3.up);
            float length = (Vector3.Distance(leg.Thigh.position, leg.Shin.position) +
                            Vector3.Distance(leg.Shin.position, leg.Foot.position)) * .985f;
            float reach = Mathf.Sqrt(Mathf.Max(0f, length * length - offset.y * offset.y));
            return planar - Vector3.ClampMagnitude(planar, reach);
        }

        private void Step(Leg leg, float previousPhase, float phase, bool supporting,
            Vector3 velocity, float frequency, float dt)
        {
            phase = Mathf.Repeat(phase, 1f);
            bool contact = phase < stanceShare || velocity.sqrMagnitude < .0144f;
            Vector3 rest = transform.TransformPoint(leg.RestOffset);
            float leadTime = .5f * stanceShare / frequency;
            Vector3 placement = rest + Vector3.ClampMagnitude(velocity * leadTime, .38f);
            Quaternion footRotation = transform.rotation * leg.RestRotation;
            leg.ReachLimited = false;
            if (!supporting)
            {
                leg.Planted = false;
                leg.Blend = Mathf.MoveTowards(leg.Blend, 0f, 5f * dt);
                if (leg.Blend > 0f)
                {
                    Vector3 settling = Vector3.Lerp(leg.Foot.position, leg.Anchor, leg.Blend);
                    if (TryGround(settling, out Vector3 ground))
                        settling.y = Mathf.Max(ground.y, settling.y);
                    Solve(leg, settling);
                    leg.Foot.rotation = Quaternion.Slerp(leg.Foot.rotation, leg.AnchorRotation, leg.Blend);
                }
                return;
            }

            if (contact)
            {
                if (!leg.Planted || phase < Mathf.Repeat(previousPhase, 1f))
                {
                    leg.Anchor = TryGround(placement, out Vector3 ground) ? ground : leg.Foot.position;
                    leg.AnchorRotation = footRotation;
                    leg.Planted = true;
                }
            }
            else
            {
                if (leg.Planted || leg.Blend == 0f)
                {
                    leg.SwingStart = leg.Blend > 0f ? leg.Anchor : leg.Foot.position;
                    leg.Planted = false;
                }
                float swing = Mathf.InverseLerp(stanceShare, 1f, phase);
                // Predict the landing ahead of the moving hips, then close the arc
                // towards the same position that will be planted on wraparound.
                Vector3 destination = placement + velocity * ((1f - phase) / frequency);
                if (TryGround(destination, out Vector3 ground))
                    destination.y = ground.y;
                float lift = Mathf.Lerp(.11f, .19f, Mathf.InverseLerp(2f, 5.9f, velocity.magnitude));
                leg.Anchor = Vector3.Lerp(leg.SwingStart, destination, Mathf.SmoothStep(0f, 1f, swing))
                    + Vector3.up * (lift * Mathf.Sin(Mathf.PI * swing));
                leg.AnchorRotation = footRotation;
            }

            leg.Blend = Mathf.MoveTowards(leg.Blend, 1f, 15f * dt);
            Quaternion original = leg.Foot.rotation;
            leg.ReachLimited = Solve(leg, Vector3.Lerp(leg.Foot.position, leg.Anchor, leg.Blend));
            leg.Foot.rotation = Quaternion.Slerp(original, leg.AnchorRotation, leg.Blend);
        }

        private bool TryGround(Vector3 ankle, out Vector3 ground)
        {
            var ray = new Ray(ankle + Vector3.up * .28f, Vector3.down);
            int count = Physics.RaycastNonAlloc(ray, groundHits, .85f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            int nearest = -1;
            for (int i = 0; i < count; i++)
            {
                var hit = groundHits[i];
                if (hit.normal.y > .85f && (!controller || !hit.collider.transform.IsChildOf(controller.transform))
                    && (nearest < 0 || hit.distance < groundHits[nearest].distance))
                    nearest = i;
            }
            ground = nearest < 0 ? ankle : groundHits[nearest].point + Vector3.up * SoleOffset;
            return nearest >= 0;
        }

        private bool Solve(Leg leg, Vector3 desired)
        {
            Vector3 hip = leg.Thigh.position;
            Vector3 knee = leg.Shin.position;
            Vector3 ankle = leg.Foot.position;
            float upper = Vector3.Distance(hip, knee);
            float lower = Vector3.Distance(knee, ankle);
            Vector3 offset = desired - hip;
            float distance = offset.magnitude;
            if (distance < .001f)
                return true;
            Vector3 axis = offset / distance;
            float maximum = (upper + lower) * .994f;
            float length = Mathf.Clamp(distance, Mathf.Abs(upper - lower) + .025f, maximum);
            Vector3 bend = Vector3.ProjectOnPlane(transform.forward, axis).normalized;
            Vector3 authoredBend = Vector3.ProjectOnPlane(knee - hip, axis);
            if (Vector3.Dot(authoredBend, bend) > .005f)
                bend = Vector3.Slerp(bend, authoredBend.normalized, .25f);
            float along = (upper * upper - lower * lower + length * length) / (2f * length);
            float height = Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
            Vector3 nextKnee = hip + axis * along + bend * height;
            Vector3 nextAnkle = hip + axis * length;
            leg.Thigh.rotation = Quaternion.FromToRotation(knee - hip, nextKnee - hip) * leg.Thigh.rotation;
            leg.Shin.rotation = Quaternion.FromToRotation(leg.Foot.position - leg.Shin.position,
                nextAnkle - leg.Shin.position) * leg.Shin.rotation;
            return distance > maximum;
        }
    }
}
