using System.Collections;
using System.Linq;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using DontFeedTheBeast.Enemy;

namespace DontFeedTheBeast.Tests
{
    public sealed partial class GameplayTests
    {
        private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";
        private Keyboard keyboard;
        private InputSettings.BackgroundBehavior originalBackgroundBehavior;
        private float originalMaximumDeltaTime;
#if UNITY_EDITOR
        private InputSettings.EditorInputBehaviorInPlayMode originalEditorInputBehavior;
#endif
        private Scene scene;
        private Transform player;
        private Camera camera;
        private GameClock clock;
        private PlayerDodge dodge;
        private PlayerStats stats;

        [UnitySetUp]
        public IEnumerator LoadGameplay()
        {
            originalMaximumDeltaTime = Time.maximumDeltaTime;
            Time.maximumDeltaTime = 0.05f;
            originalBackgroundBehavior = InputSystem.settings.backgroundBehavior;
#if UNITY_EDITOR
            originalEditorInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync(ScenePath, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(ScenePath);
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.TryGetComponent(out CharacterController controller))
                    player = controller.transform;
                if (root.TryGetComponent(out Camera sceneCamera))
                    camera = sceneCamera;
                if (root.TryGetComponent(out GameClock sceneClock))
                    clock = sceneClock;
                if (root.TryGetComponent(out FoodSpawnDirector food))
                    food.enabled = false;
                if (root.TryGetComponent(out LokmaciDirector enemy))
                    enemy.enabled = false;
            }

            Assert.That(player, Is.Not.Null);
            Assert.That(camera, Is.Not.Null);
            Assert.That(clock, Is.Not.Null);
            camera.GetComponent<DontFeedTheBeast.World.IsometricFollowCamera>().SkipIntroduction(includeFutureRuns: true);
            dodge = player.GetComponent<PlayerDodge>();
            Assert.That(dodge, Is.Not.Null);
            stats = player.GetComponent<PlayerStats>();
            Assert.That(stats, Is.Not.Null);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator UnloadGameplay()
        {
            if (scene.IsValid() && scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(scene);
            if (keyboard != null)
                InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = originalBackgroundBehavior;
            Time.maximumDeltaTime = originalMaximumDeltaTime;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = originalEditorInputBehavior;
#endif
            player = null;
            camera = null;
            clock = null;
            dodge = null;
            stats = null;
        }

        [UnityTest]
        public IEnumerator WasdFollowsCameraAxesAndPlayerTurnsAndStops()
        {
            Key[] keys = { Key.W, Key.S, Key.A, Key.D };
            Vector3 forward = Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up).normalized;
            Vector3 right = camera.transform.right;
            Vector3[] directions = { forward, -forward, -right, right };

            for (int index = 0; index < keys.Length; index++)
            {
                Vector3 start = player.position;
                SetKeys(keys[index]);
                yield return new WaitForSeconds(0.3f);

                Vector3 displacement = Horizontal(player.position - start);
                Assert.That(displacement.magnitude, Is.GreaterThan(0.75f), keys[index].ToString());
                Assert.That(Vector3.Dot(displacement.normalized, directions[index]), Is.GreaterThan(0.99f));
                Assert.That(Vector3.Dot(player.forward, directions[index]), Is.GreaterThan(0.95f));

                SetKeys();
                Vector3 release = player.position;
                yield return new WaitForSeconds(0.35f);
                Vector3 stopped = player.position;
                Assert.That(Horizontal(stopped - release).magnitude, Is.InRange(0.08f, 1f));
                yield return new WaitForSeconds(0.15f);
                Assert.That(Horizontal(player.position - stopped).magnitude, Is.LessThan(0.03f));
            }
        }

        [UnityTest]
        public IEnumerator DiagonalMaintainsSpeedAndShiftMultipliesIt()
        {
            SetKeys(Key.D);
            yield return new WaitForSeconds(0.35f);
            float startTime = Time.time;
            Vector3 start = player.position;
            yield return new WaitForSeconds(0.2f);
            float walk = Horizontal(player.position - start).magnitude / (Time.time - startTime);

            SetKeys(Key.W, Key.D);
            yield return new WaitForSeconds(0.3f);
            startTime = Time.time;
            start = player.position;
            yield return new WaitForSeconds(0.2f);
            float diagonal = Horizontal(player.position - start).magnitude / (Time.time - startTime);

            SetKeys(Key.W, Key.D, Key.LeftShift);
            yield return new WaitForSeconds(0.25f);
            startTime = Time.time;
            start = player.position;
            yield return new WaitForSeconds(0.2f);
            float sprint = Horizontal(player.position - start).magnitude / (Time.time - startTime);

            Assert.That(walk, Is.EqualTo(5.9f).Within(0.15f));
            Assert.That(diagonal / walk, Is.EqualTo(1f).Within(0.04f));
            Assert.That(sprint / walk, Is.EqualTo(1.25f).Within(0.05f));
        }

        [UnityTest]
        public IEnumerator BuffetCounterBlocksForwardMovement()
        {
            SetKeys(Key.W);
            yield return new WaitForSeconds(1.5f);
            Vector3 stopped = player.position;
            Assert.That(stopped.x, Is.InRange(2f, 3.5f));
            Assert.That(stopped.z, Is.InRange(2f, 3.5f));
            yield return new WaitForSeconds(0.25f);
            Assert.That(Horizontal(player.position - stopped).magnitude, Is.LessThan(0.1f));
        }

        [UnityTest]
        public IEnumerator WallsContainPlayerAndCameraKeepsPlayerInFrame()
        {
            Vector3 cameraStart = camera.transform.position;
            SetKeys(Key.W, Key.D, Key.LeftShift);
            yield return new WaitForSeconds(3.45f);
            Vector3 stopped = player.position;
            Assert.That(stopped.x, Is.InRange(19f, 19.99f));
            yield return new WaitForSeconds(0.35f);
            Assert.That(Horizontal(player.position - stopped).magnitude, Is.LessThan(0.1f));
            Assert.That(camera.transform.position.x - cameraStart.x, Is.InRange(15f, 18.4f));

            Vector3 viewport = camera.WorldToViewportPoint(player.position + Vector3.up);
            Assert.That(viewport.z, Is.Positive);
            Assert.That(viewport.x, Is.InRange(0.1f, 0.9f));
            Assert.That(viewport.y, Is.InRange(0.1f, 0.9f));
        }

        [UnityTest]
        public IEnumerator CameraKeepsPlayerVisibleInTheNearCorner()
        {
            SetKeys(Key.S, Key.D, Key.RightShift);
            yield return new WaitForSeconds(2.95f);
            Assert.That(player.position.z, Is.InRange(-16.99f, -16f));

            SetKeys(Key.S, Key.A, Key.RightShift);
            yield return new WaitForSeconds(3.45f);
            Assert.That(player.position.x, Is.InRange(-19.99f, -19f));
            SetKeys();
            yield return new WaitForSeconds(0.8f);

            stats.ApplyResourceDelta(weightKg: 1940d);
            yield return null;
            var chef = player.Find("Replaceable Player Visual/Chef Prototype");
            Assert.That(chef, Is.Not.Null);
            float crownHeight = chef.GetComponentsInChildren<Renderer>().Max(renderer => renderer.bounds.max.y);
            Vector3 feet = camera.WorldToViewportPoint(player.position);
            Vector3 head = camera.WorldToViewportPoint(new Vector3(player.position.x, crownHeight, player.position.z));
            Assert.That(feet.x, Is.InRange(0.1f, 0.9f));
            Assert.That(feet.y, Is.GreaterThan(0.1f));
            Assert.That(head.y, Is.LessThan(0.9f));
        }

        [UnityTest]
        public IEnumerator CameraKeepsItsAngleWhileApproachingAndLeavingTheNearCorner()
        {
            var controller = player.GetComponent<CharacterController>();
            controller.enabled = false;
            player.position = new Vector3(-13f, .045f, -10f);
            controller.enabled = true;
            camera.GetComponent<DontFeedTheBeast.World.IsometricFollowCamera>().SnapToTarget();
            float cameraOffsetAtStart = camera.projectionMatrix.m12;
            Vector3 previousCameraPosition = camera.transform.position;

            // Walk towards the near corner, then sprint back into the arena.
            for (int leg = 0; leg < 2; leg++)
            {
                if (leg == 0)
                    SetKeys(Key.S);
                else
                    SetKeys(Key.W, Key.LeftShift);

                float end = Time.time + (leg == 0 ? 1.6f : 1.45f);
                while (Time.time < end)
                {
                    // The coroutine resumes before the next LateUpdate. The
                    // measured camera step belongs to the frame being yielded.
                    float cameraDeltaTime = Time.deltaTime;
                    yield return null;
                    Vector3 chef = camera.WorldToViewportPoint(player.position + Vector3.up);
                    float cameraStep = Vector3.Distance(previousCameraPosition, camera.transform.position);
                    Assert.That(cameraStep, Is.LessThan(14f * cameraDeltaTime + .02f));
                    previousCameraPosition = camera.transform.position;
                    Assert.That(Quaternion.Angle(camera.transform.rotation, Quaternion.Euler(50f, 45f, 0f)), Is.LessThan(.1f));
                    Assert.That(Mathf.Abs(camera.transform.position.x), Is.LessThan(22.5f));
                    Assert.That(Mathf.Abs(camera.transform.position.z), Is.LessThan(19.5f));
                    Assert.That(chef.x, Is.InRange(.12f, .88f));
                    Assert.That(chef.y, Is.InRange(.15f, .88f));
                }

                if (leg == 0)
                {
                    Assert.That(player.position.x, Is.LessThan(-17f));
                    Assert.That(camera.projectionMatrix.m12, Is.LessThan(cameraOffsetAtStart - .1f));
                }
            }
            SetKeys();
            Assert.That(player.position.x, Is.GreaterThan(-16f));
            Assert.That(camera.projectionMatrix.m12, Is.GreaterThan(-.6f));
        }

        [UnityTest]
        public IEnumerator NorthWallContainsPlayer()
        {
            SetKeys(Key.W, Key.A, Key.LeftShift);
            yield return new WaitForSeconds(2.95f);
            Vector3 stopped = player.position;
            Assert.That(stopped.z, Is.InRange(16f, 16.99f));
            yield return new WaitForSeconds(0.35f);
            Assert.That(Horizontal(player.position - stopped).magnitude, Is.LessThan(0.1f));
        }

        [UnityTest]
        public IEnumerator DodgeUsesFacingAndRequiresANewPressAfterCooldown()
        {
            int starts = 0;
            double firstStart = -1d;
            double latestStart = -1d;
            Vector3 reportedDirection = Vector3.zero;
            dodge.DodgeStarted += (time, direction) =>
            {
                if (starts == 0)
                    firstStart = time;
                starts++;
                latestStart = time;
                reportedDirection = direction;
            };

            Vector3 initialPosition = player.position;
            Vector3 initialFacing = player.forward;
            SetKeys(Key.Space);
            yield return new WaitForSeconds(0.3f);
            Vector3 displacement = Horizontal(player.position - initialPosition);
            Assert.That(starts, Is.EqualTo(1));
            Assert.That(displacement.magnitude, Is.EqualTo(2.64f).Within(0.08f));
            Assert.That(Vector3.Dot(displacement.normalized, initialFacing), Is.GreaterThan(0.99f));
            Assert.That(Vector3.Dot(reportedDirection, initialFacing), Is.GreaterThan(0.99f));
            Assert.That(player.position.y, Is.EqualTo(initialPosition.y).Within(0.1f));
            Assert.That(dodge.EnergyCost, Is.EqualTo(18f));
            Assert.That(dodge.CooldownRemaining, Is.EqualTo(1.5f).Within(0.15f));

            SetKeys();
            yield return null;
            SetKeys(Key.Space);
            yield return new WaitForSeconds(0.12f);
            Assert.That(starts, Is.EqualTo(1));
            yield return new WaitForSeconds(1.65f);
            Assert.That(dodge.CooldownRemaining, Is.Zero);
            Assert.That(starts, Is.EqualTo(1), "Held Space must not replay a rejected press.");

            SetKeys();
            yield return null;
            SetKeys(Key.Space);
            yield return null;
            Assert.That(starts, Is.EqualTo(2));
            Assert.That(latestStart - firstStart, Is.GreaterThanOrEqualTo(1.8d));
        }

        [UnityTest]
        public IEnumerator DodgeLocksCameraRelativeInputDirectionAndKeepsFeetGrounded()
        {
            Vector3 start = player.position;
            Vector3 right = Horizontal(camera.transform.right).normalized;
            SetKeys(Key.D, Key.Space);
            yield return new WaitForSeconds(0.06f);
            Assert.That(dodge.IsDodging, Is.True);
            SetKeys(Key.A, Key.Space);
            yield return new WaitForSeconds(0.08f);

            Vector3 displacement = Horizontal(player.position - start);
            Assert.That(displacement.magnitude, Is.GreaterThan(1.2f));
            Assert.That(Vector3.Dot(displacement.normalized, right), Is.GreaterThan(0.99f));
            Assert.That(Vector3.Dot(dodge.Direction, right), Is.GreaterThan(0.99f));
            Assert.That(player.position.y, Is.EqualTo(start.y).Within(0.1f));
        }

        [UnityTest]
        public IEnumerator DodgeCollidesWithCounterAndArenaWall()
        {
            PlacePlayer(new Vector3(2.35f, 0.035f, 2.35f));
            SetKeys(Key.W, Key.Space);
            yield return new WaitForSeconds(0.08f);
            SetKeys();
            yield return new WaitForSeconds(0.24f);
            Assert.That(player.position.x, Is.InRange(2.75f, 3.5f));
            Assert.That(player.position.z, Is.InRange(2.75f, 3.5f));

            yield return new WaitForSeconds(1.65f);
            PlacePlayer(new Vector3(18.55f, 0.035f, 0f));
            SetKeys(Key.W, Key.D, Key.Space);
            yield return new WaitForSeconds(0.08f);
            Assert.That(dodge.IsDodging, Is.True);
            SetKeys();
            yield return new WaitForSeconds(0.24f);
            Assert.That(player.position.x, Is.InRange(19.05f, 19.99f));
            Assert.That(player.position.y, Is.InRange(-0.06f, 0.08f));
        }

        [UnityTest]
        public IEnumerator PauseFreezesClockPhysicsMovementAndAnActiveDodge()
        {
            SetKeys(Key.Space);
            yield return new WaitForSeconds(0.06f);
            Assert.That(dodge.IsDodging, Is.True);
            clock.Pause();
            Vector3 pausedPosition = player.position;
            Vector3 pausedCameraPosition = camera.transform.position;
            double pausedTime = clock.ElapsedTime;
            double pausedPhysicsTime = Time.fixedTimeAsDouble;
            float remaining = dodge.CooldownRemaining;

            SetKeys(Key.W);
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(clock.IsPaused, Is.True);
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(clock.ElapsedTime, Is.EqualTo(pausedTime));
            Assert.That(Time.fixedTimeAsDouble, Is.EqualTo(pausedPhysicsTime));
            Assert.That(player.position, Is.EqualTo(pausedPosition));
            Assert.That(camera.transform.position, Is.EqualTo(pausedCameraPosition));
            Assert.That(dodge.IsDodging, Is.True);
            Assert.That(dodge.CooldownRemaining, Is.EqualTo(remaining));

            SetKeys();
            clock.Resume();
            yield return new WaitForSeconds(0.25f);
            Assert.That(clock.IsPaused, Is.False);
            Assert.That(clock.ElapsedTime, Is.GreaterThan(pausedTime));
            Assert.That(Time.fixedTimeAsDouble, Is.GreaterThan(pausedPhysicsTime));
            Assert.That(dodge.IsDodging, Is.False);
            Assert.That(dodge.CooldownRemaining, Is.LessThan(remaining));
            Assert.That(Horizontal(player.position - pausedPosition).magnitude, Is.GreaterThan(0.8f));
        }

        [UnityTest]
        public IEnumerator MovementAndDodgePressedWhilePausedRequireFreshInput()
        {
            int starts = 0;
            dodge.DodgeStarted += (_, _) => starts++;
            Vector3 start = player.position;
            clock.Pause();
            SetKeys(Key.Space, Key.W);
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(starts, Is.Zero);
            Assert.That(player.position, Is.EqualTo(start));
            Assert.That(dodge.CooldownRemaining, Is.Zero);

            clock.Resume();
            yield return new WaitForSeconds(0.2f);
            Assert.That(starts, Is.Zero);
            Assert.That(Horizontal(player.position - start).magnitude, Is.LessThan(0.02f));

            SetKeys();
            yield return null;
            SetKeys(Key.W);
            yield return new WaitForSeconds(0.2f);
            Assert.That(Horizontal(player.position - start).magnitude, Is.GreaterThan(0.4f));

            SetKeys(Key.W, Key.Space);
            yield return null;
            Assert.That(starts, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator UnloadingPausedGameplayRestoresPreviousTimeScale()
        {
            float originalScale = Time.timeScale;
            try
            {
                Time.timeScale = 0.65f;
                clock.Pause();
                clock.Pause();
                Assert.That(Time.timeScale, Is.Zero);
                yield return SceneManager.UnloadSceneAsync(scene);
                Assert.That(Time.timeScale, Is.EqualTo(0.65f));
            }
            finally
            {
                if (clock != null)
                    clock.Resume();
                Time.timeScale = originalScale;
            }
        }

        private void PlacePlayer(Vector3 position)
        {
            var controller = player.GetComponent<CharacterController>();
            controller.enabled = false;
            player.position = position;
            controller.enabled = true;
        }

        private void SetKeys(params Key[] keys)
        {
            // Inject device state without routing OS events through the Editor's focused view.
            InputState.Change(keyboard, new KeyboardState(keys), InputUpdateType.Dynamic);
            foreach (Key key in keys)
                Assert.That(keyboard[key].isPressed, Is.True, $"Simulated key {key} was not processed.");
        }

        private static Vector3 Horizontal(Vector3 vector)
        {
            return Vector3.ProjectOnPlane(vector, Vector3.up);
        }
    }
}
