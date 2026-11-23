using DontFeedTheBeast.Core;
using UnityEngine;

namespace DontFeedTheBeast.World
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class IsometricFollowCamera : MonoBehaviour
    {
        private const float MaximumIntroductionFrameStep = 0.1f;

        [SerializeField] private Transform target;
        [SerializeField] private GameClock gameClock;
        [SerializeField, Range(35f, 55f)] private float pitch = 48f;
        [SerializeField, Range(0f, 360f)] private float yaw = 45f;
        [SerializeField, Min(0.1f)] private float distance = 15f;
        [SerializeField, Min(0f)] private float targetHeight = 0.85f;
        [SerializeField, Min(0.01f)] private float smoothTime = 0.18f;
        [SerializeField] private Vector2 followCenter;
        [SerializeField] private Vector2 followHalfExtents = new(11.5f, 9.5f);

        [Header("Coliseum Introduction")]
        [SerializeField, Min(0f)] private float introductionDuration = 3.6f;
        [SerializeField, Min(0f)] private float introductionHoldDuration = 0.9f;
        [SerializeField, Min(0.1f)] private float introductionDistance = 72f;
        [SerializeField, Range(35f, 75f)] private float introductionPitch = 57f;
        [SerializeField, Range(-90f, 90f)] private float introductionYawOffset = -22f;
        [SerializeField, Min(0f)] private float introductionPivotHeight = 2.2f;

        private Vector3 positionVelocity;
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
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            transform.SetPositionAndRotation(GetFollowPivot() - rotation * Vector3.forward * (distance * distanceScale), rotation);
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
            Vector3 desiredPosition = GetFollowPivot() - rotation * Vector3.forward * (distance * distanceScale);
            Vector3 position = Vector3.SmoothDamp(transform.position, desiredPosition, ref positionVelocity, smoothTime);
            transform.SetPositionAndRotation(position, rotation);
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
            Quaternion rotation = Quaternion.Euler(Mathf.Lerp(introductionPitch, pitch, blend),
                Mathf.Lerp(yaw + introductionYawOffset, yaw, blend), 0f);
            Vector3 panoramaPivot = new(followCenter.x, introductionPivotHeight, followCenter.y);
            Vector3 pivot = Vector3.Lerp(panoramaPivot, GetFollowPivot(), blend);
            float orbitDistance = Mathf.Lerp(introductionDistance, distance * distanceScale, blend);
            transform.SetPositionAndRotation(pivot - rotation * Vector3.forward * orbitDistance, rotation);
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
