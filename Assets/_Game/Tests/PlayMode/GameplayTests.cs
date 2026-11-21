using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed class GameplayTests
    {
        private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";
        private Keyboard keyboard;
        private InputSettings.BackgroundBehavior originalBackgroundBehavior;
#if UNITY_EDITOR
        private InputSettings.EditorInputBehaviorInPlayMode originalEditorInputBehavior;
#endif
        private Scene scene;
        private Transform player;
        private Camera camera;

        [UnitySetUp]
        public IEnumerator LoadGameplay()
        {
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
            }

            Assert.That(player, Is.Not.Null);
            Assert.That(camera, Is.Not.Null);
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
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = originalEditorInputBehavior;
#endif
            player = null;
            camera = null;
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
            yield return new WaitForSeconds(2.5f);
            Vector3 stopped = player.position;
            Assert.That(stopped.x, Is.InRange(12.5f, 14f));
            yield return new WaitForSeconds(0.35f);
            Assert.That(Horizontal(player.position - stopped).magnitude, Is.LessThan(0.1f));
            Assert.That(camera.transform.position.x - cameraStart.x, Is.InRange(6f, 12.3f));

            Vector3 viewport = camera.WorldToViewportPoint(player.position + Vector3.up);
            Assert.That(viewport.z, Is.Positive);
            Assert.That(viewport.x, Is.InRange(0.1f, 0.9f));
            Assert.That(viewport.y, Is.InRange(0.1f, 0.9f));
        }

        [UnityTest]
        public IEnumerator CameraKeepsPlayerVisibleInTheNearCorner()
        {
            SetKeys(Key.S, Key.D, Key.RightShift);
            yield return new WaitForSeconds(2f);
            Assert.That(player.position.z, Is.InRange(-12f, -11f));

            SetKeys(Key.S, Key.A, Key.RightShift);
            yield return new WaitForSeconds(2.5f);
            Assert.That(player.position.x, Is.InRange(-14f, -13f));
            SetKeys();
            yield return new WaitForSeconds(0.8f);

            Vector3 feet = camera.WorldToViewportPoint(player.position);
            Vector3 head = camera.WorldToViewportPoint(player.position + 2.15f * Vector3.up);
            Assert.That(feet.x, Is.InRange(0.1f, 0.9f));
            Assert.That(feet.y, Is.GreaterThan(0.1f));
            Assert.That(head.y, Is.LessThan(0.9f));
        }

        [UnityTest]
        public IEnumerator NorthWallContainsPlayer()
        {
            SetKeys(Key.W, Key.A, Key.LeftShift);
            yield return new WaitForSeconds(2.2f);
            Vector3 stopped = player.position;
            Assert.That(stopped.z, Is.InRange(11f, 12f));
            yield return new WaitForSeconds(0.35f);
            Assert.That(Horizontal(player.position - stopped).magnitude, Is.LessThan(0.1f));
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
