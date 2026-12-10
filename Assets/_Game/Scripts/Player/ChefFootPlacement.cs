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
        private static readonly int Idle = Animator.StringToHash("Idle");
        private static readonly int Sprint = Animator.StringToHash("Sprint");
        private const float SwingEnd = .5f;
        private const float SoleOffset = .156f;
        private const float SupportedTravel = .64f;
        private const float PivotDuration = .095f;

        private sealed class Leg
        {
            public Transform Thigh, Shin, Foot;
            public Vector3 Anchor;
            public Quaternion AnchorRotation;
            public Quaternion RestRotation;
            public Vector3 RestOffset, SwingStart;
            public float Blend;
            public float PivotTime, PivotHold;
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
        private float previousYaw, turningTime, groundRecoveryTime;
        private Vector3 animatedHips;
        private float hipDrop;
        private float recoveryHipDrop;
        private Vector3 hipCounter;
        private bool hasMoved;
        private bool holdingStop;
        private float originalAnimatorSpeed;
        private float gaitTime, stanceShare = .5f;

        public bool LeftReachLimited => left.ReachLimited;
        public bool RightReachLimited => right.ReachLimited;
        public bool EnablePivotSteps { get; set; } = true;
        public bool IsPivotSwing(bool leftFoot) => (leftFoot ? left : right).PivotTime > 0f;
        public bool HasProceduralSupport(bool leftFoot) => EnablePivotSteps
            ? (leftFoot ? left : right).Planted
            : Mathf.Repeat(gaitTime + (leftFoot ? 0f : .5f), 1f) < stanceShare;

#if UNITY_EDITOR
        public (Vector3 Hip, Vector3 Target, float Reach, float PivotSeconds, float SwingSeconds,
            Vector3 HipCorrection) ReadGaitDiagnostics(bool leftFoot)
        {
            Leg leg = leftFoot ? left : right;
            float phase = Mathf.Repeat(gaitTime + (leftFoot ? 0f : .5f), 1f);
            return (leg.Thigh.position, leg.Anchor, Reach(leg) * .994f, leg.PivotTime,
                leg.Planted ? 0f : (1f - phase) / diagnosticFrequency,
                hipCounter - Vector3.up * (hipDrop + recoveryHipDrop));
        }

        private float diagnosticFrequency = 1f;
#endif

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
            previousYaw = transform.eulerAngles.y;
        }

        private void OnDisable()
        {
            if (hips && (hipDrop > 0f || recoveryHipDrop > 0f || hipCounter.sqrMagnitude > 0f))
                hips.localPosition = animatedHips;
            ResetPlacement();
        }

        private void ResetPlacement()
        {
            if (animator)
                animator.speed = originalAnimatorSpeed;
            hipDrop = 0f;
            recoveryHipDrop = 0f;
            hipCounter = Vector3.zero;
            hasMoved = holdingStop = false;
            left.Blend = right.Blend = 0f;
            left.Planted = right.Planted = false;
            left.PivotTime = right.PivotTime = left.PivotHold = right.PivotHold = 0f;
            turningTime = 0f;
            groundRecoveryTime = 0f;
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
            float yaw = transform.eulerAngles.y;
            float yawTravel = Mathf.DeltaAngle(previousYaw, yaw);
            previousYaw = yaw;
            if (dt <= 0f || !animator.isInitialized || !hips || !left.Foot || !right.Foot ||
                !left.Thigh || !right.Thigh || !left.Shin || !right.Shin)
                return;

            var state = animator.GetCurrentAnimatorStateInfo(0);
            int next = animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0).shortNameHash : state.shortNameHash;
            if (!IsLocomotion(state.shortNameHash) || !IsLocomotion(next))
            {
                ResetPlacement();
                return;
            }
            bool walking = state.shortNameHash != Idle || next != Idle;
            bool grounded = !controller || controller.isGrounded;
            float speed = delta.magnitude / dt;
            if (delta.sqrMagnitude > 1f)
            {
                ResetPlacement();
                speed = 0f;
            }

            bool supporting = grounded && walking;
            if (EnablePivotSteps && supporting && Mathf.Abs(yawTravel) > 120f * dt)
            {
                turningTime = .42f;
                // Finish the first regular stance after the turn on the ground
                // even if the pivot planner has already stopped predicting yaw.
                groundRecoveryTime = .70f;
            }
            else
            {
                turningTime = Mathf.Max(0f, turningTime - dt);
                groundRecoveryTime = Mathf.Max(0f, groundRecoveryTime - dt);
            }
            bool turning = EnablePivotSteps && grounded && (turningTime > 0f || left.PivotTime > 0f || right.PivotTime > 0f);
            bool finishingPivot = turning && (left.PivotTime > 0f || right.PivotTime > 0f);
            bool preserveGround = turning || grounded && groundRecoveryTime > 0f;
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
            // Horizontal correction cannot reach the floor when even a target
            // directly below the hip is beyond the two-bone reach.
            float requiredDrop = preserveGround ? Mathf.Max(VerticalReachExcess(left), VerticalReachExcess(right)) : 0f;
            recoveryHipDrop = Mathf.Max(Mathf.Min(requiredDrop, .095f),
                Mathf.MoveTowards(recoveryHipDrop, 0f, .8f * dt));
            hips.position -= Vector3.up * recoveryHipDrop;

            Vector3 velocity = speed > .12f ? delta / dt : Vector3.zero;
            // Keep the full support interval and fit its travel within the rig's
            // reach. Faster motion blends towards a running duty factor.
            float frequency = Mathf.Lerp(1.1f, 2.75f, Mathf.InverseLerp(.2f, 6f, speed));
            stanceShare = Mathf.Lerp(.53f, .31f, Mathf.InverseLerp(3.15f, 5.9f, speed));
            frequency = Mathf.Clamp(Mathf.Max(frequency, speed * stanceShare / SupportedTravel), 1.1f, 3f);
#if UNITY_EDITOR
            diagnosticFrequency = frequency;
#endif
            float previousPhase = gaitTime;
            if (supporting && speed > .12f)
                gaitTime = Mathf.Repeat(gaitTime + frequency * dt, 1f);
            if (turning && supporting && !stop)
                PlanPivot(velocity, Mathf.Clamp(yawTravel / dt, -900f, 900f));
            // Animator can reach Idle for a few frames at the reversal cusp.
            // Finish an active pivot with the same opposite anchor through it.
            bool placeFeet = supporting || stop || finishingPivot;
            Step(left, right, previousPhase, gaitTime, placeFeet, turning, preserveGround, velocity, frequency, dt);
            Step(right, left, previousPhase + .5f, gaitTime + .5f, placeFeet, turning, preserveGround, velocity, frequency, dt);
        }

        private static bool IsLocomotion(int state) => state == Idle || state == Walk || state == Sprint;

        private void PlanPivot(Vector3 velocity, float yawRate)
        {
            if (left.PivotTime > 0f || right.PivotTime > 0f || !left.Planted && !right.Planted)
                return;

            float leftLoad = left.Planted ? PredictedReach(left, velocity, yawRate) : 0f;
            float rightLoad = right.Planted ? PredictedReach(right, velocity, yawRate) : 0f;
            if (Mathf.Max(leftLoad, rightLoad) < .86f)
                return;

            Leg loaded = leftLoad > rightLoad ? left : right;
            Leg other = loaded == left ? right : left;
            // With one support leg, finish the other foot's step before release.
            Leg stepping = HasGroundSupport(other) ? loaded : other;
            Leg support = stepping == left ? right : left;
            if (!HasGroundSupport(support))
                return;
            stepping.SwingStart = stepping.Planted ? stepping.Anchor : stepping.Foot.position;
            stepping.Planted = false;
            stepping.PivotTime = PivotDuration;
            stepping.PivotHold = 0f;
        }

        private float PredictedReach(Leg leg, Vector3 velocity, float yawRate)
        {
            Vector3 hip = leg.Thigh.position;
            Vector3 aroundRoot = hip - hips.position;
            Vector3 turn = Quaternion.AngleAxis(yawRate * PivotDuration, Vector3.up) * aroundRoot - aroundRoot;
            float current = Vector3.Distance(leg.Anchor, hip);
            float lookAhead = Vector3.Distance(leg.Anchor, hip + turn + velocity * PivotDuration);
            return Mathf.Max(current, lookAhead) / Reach(leg);
        }

        private void Settle(Leg leg)
        {
            // A reversal can briefly take root speed through zero. Finish the
            // active swing before letting the stopping logic plant that foot.
            if (!leg.Planted && leg.PivotTime <= 0f && TryGround(leg.Foot.position, out Vector3 ground))
            {
                leg.Anchor = ground;
                leg.AnchorRotation = transform.rotation * leg.RestRotation;
                leg.Planted = true;
            }
        }

        private bool HasGroundSupport(Leg leg) =>
            leg.Planted && TryGround(leg.Foot.position, out Vector3 ground) &&
            Mathf.Abs(leg.Foot.position.y - ground.y) <= .03f;

        private static float VerticalReachExcess(Leg leg) =>
            leg.Planted ? Mathf.Max(0f, leg.Thigh.position.y - leg.Anchor.y - Reach(leg) * .985f) : 0f;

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

        private void Step(Leg leg, Leg other, float previousPhase, float phase, bool supporting,
            bool turning, bool preserveGround, Vector3 velocity, float frequency, float dt)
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

            leg.PivotHold = Mathf.Max(0f, leg.PivotHold - dt);
            if (turning && leg.PivotTime > 0f)
            {
                leg.PivotTime = Mathf.Max(0f, leg.PivotTime - dt);
                float progress = 1f - leg.PivotTime / PivotDuration;
                Vector3 destination = rest + Vector3.ClampMagnitude(velocity * .045f, .18f);
                bool canLand = TryGround(destination, out Vector3 ground);
                if (canLand)
                    destination = WithinGroundReach(leg, ground, .075f);
                leg.Anchor = Vector3.Lerp(leg.SwingStart, destination, Mathf.SmoothStep(0f, 1f, progress))
                    + Vector3.up * (.075f * Mathf.Sin(Mathf.PI * progress));
                leg.AnchorRotation = footRotation;
                if (leg.PivotTime <= 0f)
                {
                    leg.Planted = canLand && Vector3.Distance(leg.Anchor, leg.Thigh.position) <= Reach(leg) * .994f;
                    leg.PivotHold = leg.Planted ? .025f : 0f;
                }
                ApplyLeg(leg, dt, preserveGround: true);
                return;
            }

            if (turning && (other.PivotTime > 0f || leg.PivotHold > 0f))
            {
                ApplyLeg(leg, dt, preserveGround: true);
                return;
            }

            if (contact)
            {
                // A pivot hold can carry a planted foot across a cycle wrap.
                // Keep that world anchor until the leg actually leaves support.
                if (!leg.Planted || !EnablePivotSteps && phase < Mathf.Repeat(previousPhase, 1f))
                {
                    leg.Anchor = TryGround(placement, out Vector3 ground)
                        ? turning ? WithinGroundReach(leg, ground, .08f) : ground
                        : leg.Foot.position;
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

            ApplyLeg(leg, dt, preserveGround);
        }

        private void ApplyLeg(Leg leg, float dt, bool preserveGround)
        {
            leg.Blend = Mathf.MoveTowards(leg.Blend, 1f, 15f * dt);
            Quaternion original = leg.Foot.rotation;
            Vector3 desired = Vector3.Lerp(leg.Foot.position, leg.Anchor, leg.Blend);
            if (preserveGround && leg.Planted &&
                Vector3.Distance(desired, leg.Thigh.position) > Reach(leg) * .994f)
            {
                // If a fast input outruns the handoff, retain the floor plane.
                // The measured XZ displacement still includes the reach correction.
                Vector3 reachable = WithinGroundReach(leg, desired, .008f);
                leg.ReachLimited = (reachable - desired).sqrMagnitude > .000001f;
                desired = reachable;
            }
            leg.ReachLimited |= Solve(leg, desired);
            leg.Foot.rotation = Quaternion.Slerp(original, leg.AnchorRotation, leg.Blend);
        }

        private static float Reach(Leg leg) =>
            Vector3.Distance(leg.Thigh.position, leg.Shin.position) + Vector3.Distance(leg.Shin.position, leg.Foot.position);

        private static Vector3 WithinGroundReach(Leg leg, Vector3 point, float margin)
        {
            Vector3 hip = leg.Thigh.position;
            float radius = Reach(leg) - margin;
            float y = point.y - hip.y;
            float planarReach = Mathf.Sqrt(Mathf.Max(0f, radius * radius - y * y));
            Vector3 horizontal = Vector3.ProjectOnPlane(point - hip, Vector3.up);
            Vector3 result = hip + Vector3.ClampMagnitude(horizontal, planarReach);
            result.y = point.y;
            return result;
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
