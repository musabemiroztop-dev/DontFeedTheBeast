using DontFeedTheBeast.Audio;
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
        private PlayerStats stats;
        private InputAction move;
        private InputAction sprint;
        private InputAction dodgeAction;
        private bool dodgeRequested;
        private bool moveRequiresRelease;
        private bool sprintRequiresRelease;
        private Vector3 planarVelocity;
        private float verticalSpeed;

        // An external speed scale composes with the player's weight-based speed.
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
            stats = GetComponent<PlayerStats>();
            move = inputActions.FindAction("Player/Move", throwIfNotFound: true).Clone();
            sprint = inputActions.FindAction("Player/Sprint", throwIfNotFound: true).Clone();
            sprint.AddBinding("<Keyboard>/rightShift");
            if (dodge != null)
            {
                dodgeAction = inputActions.FindAction("Player/Dodge", throwIfNotFound: true).Clone();
                dodgeAction.performed += RequestDodge;
            }
            if (gameClock != null)
            {
                gameClock.Paused += ClearDodgeRequest;
                gameClock.Resumed += RequireInputRelease;
            }
            if (stats != null)
                stats.RunReset += ResetMovement;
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
            ResetMovement();
        }

        private void OnDestroy()
        {
            if (gameClock != null)
            {
                gameClock.Paused -= ClearDodgeRequest;
                gameClock.Resumed -= RequireInputRelease;
            }
            if (stats != null)
                stats.RunReset -= ResetMovement;
            move?.Dispose();
            sprint?.Dispose();
            if (dodgeAction != null)
            {
                dodgeAction.performed -= RequestDodge;
                dodgeAction.Dispose();
            }
        }

        private void ClearDodgeRequest() => dodgeRequested = false;

        private void RequireInputRelease()
        {
            ClearDodgeRequest();
            planarVelocity = Vector3.zero;
            moveRequiresRelease = move.ReadValue<Vector2>().sqrMagnitude > 0.0001f;
            sprintRequiresRelease = sprint.IsPressed();
        }

        private void ResetMovement()
        {
            ClearDodgeRequest();
            moveRequiresRelease = false;
            sprintRequiresRelease = false;
            planarVelocity = Vector3.zero;
            verticalSpeed = 0f;
        }

        private void RequestDodge(InputAction.CallbackContext context)
        {
            if (GameClock.AcceptsInput(context.time))
                dodgeRequested = true;
        }

        private void Update()
        {
            bool tryDodge = dodgeRequested;
            dodgeRequested = false;
            float deltaTime = gameClock != null ? gameClock.DeltaTime : Time.deltaTime;
            if (deltaTime <= 0f || Time.timeScale <= 0f)
                return;
            if (stats != null && !stats.Current.IsAlive)
            {
                planarVelocity = Vector3.zero;
                verticalSpeed = 0f;
                sprintRequiresRelease = false;
                AudioDirector.TrackSteps(false, false, 0f, 0f);
                return;
            }

            Vector3 direction = ReadMoveDirection();
            bool moving = direction.sqrMagnitude > 0.0001f;
            bool sprintHeld = sprint.IsPressed();
            if (!sprintHeld)
                sprintRequiresRelease = false;
            else if (stats != null && stats.Current.Energy <= 0d)
                sprintRequiresRelease = true;

            double simulationTime = gameClock != null ? gameClock.ElapsedTime : Time.timeAsDouble;
            if (tryDodge && dodge != null)
            {
                Vector3 dodgeDirection = moving ? direction : Vector3.ProjectOnPlane(transform.forward, Vector3.up);
                dodge.TryStart(dodgeDirection, simulationTime);
                if (Time.timeScale <= 0f || (stats != null && !stats.Current.IsAlive))
                    return;
            }

            bool dodging = dodge != null && dodge.isActiveAndEnabled && dodge.IsDodging;
            float dodgeDistance = dodge != null ? dodge.Step(deltaTime, simulationTime) : 0f;
            Vector3 planarDisplacement;
            bool sprinting = false;
            if (dodging)
            {
                planarVelocity = Vector3.zero;
                planarDisplacement = dodge.Direction * dodgeDistance;
                TurnTowards(dodge.Direction, deltaTime);
            }
            else
            {
                float walkingSpeed = stats != null ? PlayerSpeed.AtWeight(stats.Current.WeightKg) : walkSpeed;
                sprinting = moving && sprintHeld && SprintAllowed && !sprintRequiresRelease;
                float speed = PlayerSpeed.Resolve(walkingSpeed, sprintMultiplier, SpeedScale, sprinting, true);
                Vector3 targetVelocity = moving ? direction * speed : Vector3.zero;
                planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity,
                    (moving ? acceleration : deceleration) * deltaTime);
                planarDisplacement = planarVelocity * deltaTime;
                if (moving)
                    TurnTowards(direction, deltaTime);
            }

            Vector3 positionBeforeMove = transform.position;
            verticalSpeed = controller.isGrounded ? -2f : verticalSpeed + Physics.gravity.y * deltaTime;
            controller.Move(planarDisplacement + Vector3.up * (verticalSpeed * deltaTime));
            if (stats != null)
            {
                Vector3 displacement = Vector3.ProjectOnPlane(transform.position - positionBeforeMove, Vector3.up);
                float minimumTravel = 0.01f * deltaTime;
                bool traveled = displacement.sqrMagnitude > minimumTravel * minimumTravel;
                PlayerActivity activity = PlayerActivity.Resting;
                if (dodging)
                    activity = PlayerActivity.Dodging;
                else if (traveled)
                    activity = sprinting ? PlayerActivity.Sprinting : PlayerActivity.Walking;
                stats.ReportActivity(activity);
                AudioDirector.TrackSteps(traveled && !dodging && controller.isGrounded,
                    sprinting, displacement.magnitude, deltaTime);
            }
        }

        private Vector3 ReadMoveDirection()
        {
            Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            if (input.sqrMagnitude <= 0.0001f)
                moveRequiresRelease = false;
            if (moveRequiresRelease)
                return Vector3.zero;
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
