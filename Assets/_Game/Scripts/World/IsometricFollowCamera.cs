using UnityEngine;

namespace DontFeedTheBeast.World
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class IsometricFollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Range(35f, 55f)] private float pitch = 48f;
        [SerializeField, Range(0f, 360f)] private float yaw = 45f;
        [SerializeField, Min(0.1f)] private float distance = 15f;
        [SerializeField, Min(0f)] private float targetHeight = 0.85f;
        [SerializeField, Min(0.01f)] private float smoothTime = 0.18f;
        [SerializeField] private Vector2 followCenter;
        [SerializeField] private Vector2 followHalfExtents = new(11.5f, 9.5f);

        private Vector3 positionVelocity;
        private float distanceScale = 1f;

        public void SetDistanceScale(float scale)
        {
            distanceScale = Mathf.Max(0.1f, scale);
        }

        private void OnEnable()
        {
            if (target != null)
                SnapToTarget();
        }

        public void SnapToTarget()
        {
            if (target == null)
                return;

            positionVelocity = Vector3.zero;
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            transform.SetPositionAndRotation(GetDesiredPosition(rotation), rotation);
        }

        private void LateUpdate()
        {
            if (target == null || Time.deltaTime <= 0f || Time.timeScale <= 0f)
                return;

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 position = Vector3.SmoothDamp(transform.position, GetDesiredPosition(rotation),
                ref positionVelocity, smoothTime);
            transform.SetPositionAndRotation(position, rotation);
        }

        private Vector3 GetDesiredPosition(Quaternion rotation)
        {
            Vector3 pivot = target.position + Vector3.up * targetHeight;
            float halfWidth = Mathf.Max(0f, followHalfExtents.x);
            float halfDepth = Mathf.Max(0f, followHalfExtents.y);
            pivot.x = Mathf.Clamp(pivot.x, followCenter.x - halfWidth, followCenter.x + halfWidth);
            pivot.z = Mathf.Clamp(pivot.z, followCenter.y - halfDepth, followCenter.y + halfDepth);
            return pivot - rotation * Vector3.forward * (distance * distanceScale);
        }
    }
}
