using DontFeedTheBeast.Core;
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
        [SerializeField] private GameClock gameClock;
        [SerializeField, Min(0f)] private float walkSpeed = 5.9f;
        [SerializeField, Min(1f)] private float sprintMultiplier = 1.25f;
        [SerializeField, Min(0.01f)] private float acceleration = 36f;
        [SerializeField, Min(0.01f)] private float deceleration = 28f;
        [SerializeField, Min(0.01f)] private float turnDegreesPerSecond = 900f;

        private CharacterController controller;
        private PlayerDodge dodge;
        private InputAction move;
        private InputAction sprint;
        private InputAction dodgeAction;
        private bool dodgeRequested;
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
            dodge = GetComponent<PlayerDodge>();
            move = inputActions.FindAction("Player/Move", throwIfNotFound: true).Clone();
            sprint = inputActions.FindAction("Player/Sprint", throwIfNotFound: true).Clone();
            sprint.AddBinding("<Keyboard>/rightShift");
            if (dodge != null)
            {
                dodgeAction = inputActions.FindAction("Player/Dodge", throwIfNotFound: true).Clone();
                dodgeAction.performed += RequestDodge;
            }
        }

        private void OnEnable()
        {
            move.Enable();
            sprint.Enable();
            dodgeAction?.Enable();
        }

        private void OnDisable()
        {
            move?.Disable();
            sprint?.Disable();
            dodgeAction?.Disable();
            dodgeRequested = false;
            planarVelocity = Vector3.zero;
            verticalSpeed = 0f;
        }

        private void OnDestroy()
        {
            move?.Dispose();
            sprint?.Dispose();
            if (dodgeAction != null)
            {
                dodgeAction.performed -= RequestDodge;
                dodgeAction.Dispose();
            }
        }

        private void RequestDodge(InputAction.CallbackContext context)
        {
            if (Time.timeScale > 0f && (gameClock == null || !gameClock.IsPaused))
                dodgeRequested = true;
        }

        private void Update()
        {
            bool tryDodge = dodgeRequested;
            dodgeRequested = false;
            float deltaTime = gameClock != null ? gameClock.DeltaTime : Time.deltaTime;
            if (deltaTime <= 0f || Time.timeScale <= 0f)
                return;

            Vector3 direction = ReadMoveDirection();
            bool moving = direction.sqrMagnitude > 0.0001f;
            double simulationTime = gameClock != null ? gameClock.ElapsedTime : Time.timeAsDouble;
            if (tryDodge && dodge != null)
            {
                Vector3 dodgeDirection = moving ? direction : Vector3.ProjectOnPlane(transform.forward, Vector3.up);
                dodge.TryStart(dodgeDirection, simulationTime);
                if (Time.timeScale <= 0f)
                    return;
            }

            bool dodging = dodge != null && dodge.isActiveAndEnabled && dodge.IsDodging;
            float dodgeDistance = dodge != null ? dodge.Step(deltaTime, simulationTime) : 0f;
            Vector3 planarDisplacement;
            if (dodging)
            {
                planarVelocity = Vector3.zero;
                planarDisplacement = dodge.Direction * dodgeDistance;
                TurnTowards(dodge.Direction, deltaTime);
            }
            else
            {
                float speed = PlayerSpeed.Resolve(walkSpeed, sprintMultiplier, SpeedScale,
                    sprint.IsPressed(), SprintAllowed);
                Vector3 targetVelocity = moving ? direction * speed : Vector3.zero;
                planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity,
                    (moving ? acceleration : deceleration) * deltaTime);
                planarDisplacement = planarVelocity * deltaTime;
                if (moving)
                    TurnTowards(direction, deltaTime);
            }

            verticalSpeed = controller.isGrounded ? -2f : verticalSpeed + Physics.gravity.y * deltaTime;
            controller.Move(planarDisplacement + Vector3.up * (verticalSpeed * deltaTime));
        }

        private Vector3 ReadMoveDirection()
        {
            Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            Transform view = movementCamera != null ? movementCamera : Camera.main?.transform;
            Vector3 right = view != null
                ? Vector3.ProjectOnPlane(view.right, Vector3.up).normalized
                : Vector3.right;
            Vector3 forward = Vector3.Cross(right, Vector3.up);
            return right * input.x + forward * input.y;
        }

        private void TurnTowards(Vector3 direction, float deltaTime)
        {
            Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnDegreesPerSecond * deltaTime);
        }
    }
}
