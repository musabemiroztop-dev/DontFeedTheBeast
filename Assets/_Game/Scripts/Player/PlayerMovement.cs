using UnityEngine;
using UnityEngine.InputSystem;

namespace DontFeedTheBeast.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private Transform movementCamera;
        [SerializeField, Min(0f)] private float walkSpeed = 5.9f;
        [SerializeField, Min(1f)] private float sprintMultiplier = 1.25f;
        [SerializeField, Min(0.01f)] private float acceleration = 36f;
        [SerializeField, Min(0.01f)] private float deceleration = 28f;
        [SerializeField, Min(0.01f)] private float turnDegreesPerSecond = 900f;

        private CharacterController controller;
        private InputAction move;
        private InputAction sprint;
        private Vector3 planarVelocity;
        private float verticalSpeed;

        // The walk speed is tuned for the GDD's 60 kg starting weight.
        // Future weight and energy components can supply these modifiers.
        public float SpeedScale { get; private set; } = 1f;
        public bool SprintAllowed { get; set; } = true;

        public void SetSpeedScale(float scale)
        {
            SpeedScale = Mathf.Max(0f, scale);
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            move = inputActions.FindAction("Player/Move", throwIfNotFound: true).Clone();
            sprint = inputActions.FindAction("Player/Sprint", throwIfNotFound: true).Clone();
            sprint.AddBinding("<Keyboard>/rightShift");
        }

        private void OnEnable()
        {
            move.Enable();
            sprint.Enable();
        }

        private void OnDisable()
        {
            move?.Disable();
            sprint?.Disable();
            planarVelocity = Vector3.zero;
            verticalSpeed = 0f;
        }

        private void OnDestroy()
        {
            move?.Dispose();
            sprint?.Dispose();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            Transform view = movementCamera != null ? movementCamera : Camera.main?.transform;
            Vector3 right = view != null
                ? Vector3.ProjectOnPlane(view.right, Vector3.up).normalized
                : Vector3.right;
            Vector3 forward = Vector3.Cross(right, Vector3.up);
            Vector3 direction = right * input.x + forward * input.y;
            float speed = PlayerSpeed.Resolve(walkSpeed, sprintMultiplier, SpeedScale,
                sprint.IsPressed(), SprintAllowed);

            bool moving = direction.sqrMagnitude > 0.0001f;
            Vector3 targetVelocity = moving ? direction * speed : Vector3.zero;
            planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity,
                (moving ? acceleration : deceleration) * deltaTime);

            if (moving)
            {
                Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, facing,
                    turnDegreesPerSecond * deltaTime);
            }

            verticalSpeed = controller.isGrounded ? -2f : verticalSpeed + Physics.gravity.y * deltaTime;
            controller.Move((planarVelocity + Vector3.up * verticalSpeed) * deltaTime);
        }
    }
}
