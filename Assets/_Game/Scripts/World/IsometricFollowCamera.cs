using DontFeedTheBeast.Core;
using UnityEngine;

namespace DontFeedTheBeast.World
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class IsometricFollowCamera : MonoBehaviour
    {
        private const float MaximumIntroductionFrameStep = 0.1f;
        private const float HorizontalFramingMargin = .30f;
        private const float LowerFramingMargin = .36f;

        [SerializeField] private Transform target;
        [SerializeField] private GameClock gameClock;
        [SerializeField, Range(35f, 55f)] private float pitch = 50f;
        [SerializeField, Range(0f, 360f)] private float yaw = 45f;
        [SerializeField, Min(0.1f)] private float distance = 17f;
        [SerializeField, Min(0f)] private float targetHeight = 0.85f;
        [SerializeField, Min(0.01f)] private float smoothTime = 0.18f;
        [SerializeField] private Vector2 followCenter;
        [SerializeField] private Vector2 followHalfExtents = new(11.5f, 9.5f);
        [Tooltip("Safe ground footprint for the gameplay camera, relative to the follow center. Zero disables the limit.")]
        [SerializeField] private Vector2 cameraHalfExtents;

        [Header("Coliseum Introduction")]
        [SerializeField, Min(0f)] private float introductionDuration = 3.6f;
        [SerializeField, Min(0f)] private float introductionHoldDuration = 0.9f;
        [SerializeField, Min(0.1f)] private float introductionDistance = 72f;
        [SerializeField, Range(35f, 75f)] private float introductionPitch = 57f;
        [SerializeField, Range(-90f, 90f)] private float introductionYawOffset = -22f;
        [SerializeField, Min(0f)] private float introductionPivotHeight = 2.2f;

        private Vector3 positionVelocity;
        private Vector2 framingOffset;
        private Vector2 framingVelocity;
        private Camera view;
        private float distanceScale = 1f;
        private float introductionElapsed;
        private bool skipFutureIntroductions;
        private int introductionPlaySession = -1;
        private int introductionStartFrame;

        public bool IsIntroductionPlaying { get; private set; }

        public void SetDistanceScale(float scale)
        {
            distanceScale = Mathf.Max(0.1f, scale);
        }

        private bool UsesArenaBounds => cameraHalfExtents.x > 0f && cameraHalfExtents.y > 0f;

        private void Awake() => view = GetComponent<Camera>();

        private void OnEnable()
        {
            if (gameClock != null)
                gameClock.RunStarted += PlayIntroduction;

            if (introductionPlaySession != GameClock.PlaySession)
            {
                introductionPlaySession = GameClock.PlaySession;
                skipFutureIntroductions = false;
                IsIntroductionPlaying = false;
                PlayIntroduction();
            }

            if (!IsIntroductionPlaying)
                SnapToTarget();
        }

        private void OnDisable()
        {
            if (gameClock != null)
                gameClock.RunStarted -= PlayIntroduction;
            if (IsIntroductionPlaying)
                EndIntroduction();
            if (UsesArenaBounds)
                view.ResetProjectionMatrix();
        }

        public void SkipIntroduction(bool includeFutureRuns = false)
        {
            if (includeFutureRuns)
                skipFutureIntroductions = true;
            if (!IsIntroductionPlaying)
                return;

            SnapToTarget();
            EndIntroduction();
        }

        private void PlayIntroduction()
        {
            if (skipFutureIntroductions || target == null || gameClock == null || introductionDuration <= 0f ||
                !gameClock.BeginIntroduction())
                return;

            IsIntroductionPlaying = true;
            introductionStartFrame = Time.frameCount;
            introductionElapsed = 0f;
            ApplyIntroductionPose(0f);
        }

        private void EndIntroduction()
        {
            IsIntroductionPlaying = false;
            if (gameClock != null)
                gameClock.EndIntroduction();
        }

        public void SnapToTarget()
        {
            if (target == null)
                return;

            positionVelocity = Vector3.zero;
            framingVelocity = Vector2.zero;
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 position = KeepCameraInsideArena(GetOrbitPosition(GetFollowPivot(), rotation, distance * distanceScale), rotation);
            framingOffset = GetFramingOffset(position, rotation);
            ApplyPose(position, rotation, framingOffset);
        }

        private void LateUpdate()
        {
            if (IsIntroductionPlaying)
            {
                AdvanceIntroduction();
                return;
            }

            if (target == null || Time.deltaTime <= 0f || Time.timeScale <= 0f)
                return;

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPosition = KeepCameraInsideArena(GetOrbitPosition(GetFollowPivot(), rotation, distance * distanceScale), rotation);
            Vector3 position = Vector3.SmoothDamp(transform.position, desiredPosition, ref positionVelocity, smoothTime);
            Vector2 desiredOffset = GetFramingOffset(desiredPosition, rotation);
            framingOffset = Vector2.SmoothDamp(framingOffset, desiredOffset, ref framingVelocity, smoothTime);
            ApplyPose(position, rotation, framingOffset);
        }

        private void AdvanceIntroduction()
        {
            if (target == null || gameClock == null || !gameClock.isActiveAndEnabled)
            {
                SkipIntroduction();
                return;
            }

            if (gameClock.IsPaused || Time.frameCount == introductionStartFrame)
                return;

            // Loading and Editor stalls can make a single unscaled frame longer than the shot.
            // Limit progress per frame so a stall cannot skip the reveal or approach.
            introductionElapsed += Mathf.Min(Time.unscaledDeltaTime, MaximumIntroductionFrameStep);
            if (introductionElapsed >= introductionDuration)
            {
                SkipIntroduction();
                return;
            }

            ApplyIntroductionPose(introductionElapsed);
        }

        private void ApplyIntroductionPose(float elapsed)
        {
            float hold = Mathf.Min(introductionHoldDuration, introductionDuration * 0.75f);
            float blend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(hold, introductionDuration, elapsed));
            Vector3 followPivot = GetFollowPivot();
            float followDistance = distance * distanceScale;
            Quaternion followRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 orbitEnd = GetOrbitPosition(followPivot, followRotation, followDistance);
            Vector3 followPosition = KeepCameraInsideArena(orbitEnd, followRotation);
            Quaternion rotation = Quaternion.Euler(Mathf.Lerp(introductionPitch, pitch, blend),
                Mathf.Lerp(yaw + introductionYawOffset, yaw, blend), 0f);
            Vector3 panoramaPivot = new(followCenter.x, introductionPivotHeight, followCenter.y);
            Vector3 pivot = Vector3.Lerp(panoramaPivot, followPivot, blend);
            float orbitDistance = Mathf.Lerp(introductionDistance, followDistance, blend);
            Vector3 position = GetOrbitPosition(pivot, rotation, orbitDistance) + (followPosition - orbitEnd) * blend;
            ApplyPose(position, rotation, GetFramingOffset(followPosition, followRotation) * blend);
        }

        private static Vector3 GetOrbitPosition(Vector3 pivot, Quaternion rotation, float orbitDistance) =>
            pivot - rotation * Vector3.forward * orbitDistance;

        private Vector3 KeepCameraInsideArena(Vector3 position, Quaternion rotation)
        {
            if (!UsesArenaBounds)
                return position;

            Vector3 clamped = position;
            clamped.x = Mathf.Clamp(position.x, followCenter.x - cameraHalfExtents.x, followCenter.x + cameraHalfExtents.x);
            clamped.z = Mathf.Clamp(position.z, followCenter.y - cameraHalfExtents.y, followCenter.y + cameraHalfExtents.y);

            // Recover the lost view depth vertically so the edge clamp does not magnify the chef.
            Vector3 forward = rotation * Vector3.forward;
            clamped.y += Mathf.Max(0f, Vector3.Dot(clamped - position, forward)) / -forward.y;
            return clamped;
        }

        private Vector2 GetFramingOffset(Vector3 position, Quaternion rotation)
        {
            if (!UsesArenaBounds)
                return Vector2.zero;

            Vector3 focus = Quaternion.Inverse(rotation) * (target.position + Vector3.up * targetHeight - position);
            float halfHeight = Mathf.Max(focus.z, view.nearClipPlane) * Mathf.Tan(view.fieldOfView * .5f * Mathf.Deg2Rad);
            float x = .5f + focus.x / (2f * halfHeight * view.aspect);
            float y = .5f + focus.y / (2f * halfHeight);
            return new Vector2(Mathf.Clamp(x, HorizontalFramingMargin, 1f - HorizontalFramingMargin) - x,
                Mathf.Max(0f, LowerFramingMargin - y));
        }

        private void ApplyPose(Vector3 position, Quaternion rotation, Vector2 offset)
        {
            transform.SetPositionAndRotation(position, rotation);
            if (!UsesArenaBounds)
                return;

            // Shift the optical center in viewport units without turning the rig or changing the field of view.
            Matrix4x4 projection = Matrix4x4.Perspective(view.fieldOfView, view.aspect, view.nearClipPlane, view.farClipPlane);
            projection.m02 = -2f * offset.x;
            projection.m12 = -2f * offset.y;
            view.projectionMatrix = projection;
        }

        private Vector3 GetFollowPivot()
        {
            Vector3 pivot = target.position + Vector3.up * targetHeight;
            float halfWidth = Mathf.Max(0f, followHalfExtents.x);
            float halfDepth = Mathf.Max(0f, followHalfExtents.y);
            pivot.x = Mathf.Clamp(pivot.x, followCenter.x - halfWidth, followCenter.x + halfWidth);
            pivot.z = Mathf.Clamp(pivot.z, followCenter.y - halfDepth, followCenter.y + halfDepth);
            return pivot;
        }
    }
}
