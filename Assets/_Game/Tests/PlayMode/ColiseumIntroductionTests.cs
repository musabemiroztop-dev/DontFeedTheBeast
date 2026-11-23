using System.Collections;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed class ColiseumIntroductionTests
    {
        private const string GameplayPath = "Assets/_Game/Scenes/Gameplay.unity";
        private Scene scene;
        private GameClock clock;
        private IsometricFollowCamera followCamera;
        private FoodSpawnDirector food;
        private Canvas hud;
        private PlayerStats player;
        private float initialTimeScale;
        private Keyboard keyboard;
        private InputSettings.BackgroundBehavior originalBackgroundBehavior;
#if UNITY_EDITOR
        private InputSettings.EditorInputBehaviorInPlayMode originalEditorInputBehavior;
#endif

        [UnitySetUp]
        public IEnumerator LoadGameplay()
        {
            initialTimeScale = Time.timeScale;
            originalBackgroundBehavior = InputSystem.settings.backgroundBehavior;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            originalEditorInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync(GameplayPath, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(GameplayPath);
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                clock ??= root.GetComponentInChildren<GameClock>();
                followCamera ??= root.GetComponentInChildren<IsometricFollowCamera>();
                food ??= root.GetComponentInChildren<FoodSpawnDirector>();
                if (root.name == "Gameplay HUD")
                    hud = root.GetComponent<Canvas>();
                player ??= root.GetComponentInChildren<PlayerStats>();
            }
            Assert.That(clock, Is.Not.Null);
            Assert.That(followCamera, Is.Not.Null);
            Assert.That(food, Is.Not.Null);
            Assert.That(hud, Is.Not.Null);
            Assert.That(player, Is.Not.Null);
            Assert.That(followCamera.IsIntroductionPlaying, Is.True);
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
            Time.timeScale = initialTimeScale;
            clock = null;
            followCamera = null;
            food = null;
            hud = null;
            player = null;
        }

        [UnityTest]
        public IEnumerator IntroductionFramingTransitionsWhileGameplayIsHeld()
        {
            Vector3 openingPosition = followCamera.transform.position;
            Vector3 playerPosition = player.transform.position;
            PlayerResourceSnapshot resources = player.Current;
            InputState.Change(keyboard, new KeyboardState(Key.W, Key.Space), InputUpdateType.Dynamic);
            Assert.That(keyboard.spaceKey.isPressed, Is.True);
            yield return new WaitForSecondsRealtime(0.8f);

            Assert.That(followCamera.IsIntroductionPlaying, Is.True);
            Assert.That(clock.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(clock.RunElapsedTime, Is.Zero);
            Assert.That(food.ActiveFoods, Is.Empty);
            Assert.That(hud.enabled, Is.False);
            Assert.That(player.transform.position, Is.EqualTo(playerPosition));
            Assert.That(player.Current.Hunger, Is.EqualTo(resources.Hunger));
            Assert.That(player.Current.WeightKg, Is.EqualTo(resources.WeightKg));
            Assert.That(player.Current.Energy, Is.EqualTo(resources.Energy));
            Assert.That(Vector3.Distance(followCamera.transform.position, openingPosition), Is.GreaterThan(1f));

            InputState.Change(keyboard, new KeyboardState(Key.Space), InputUpdateType.Dynamic);
            double timeout = Time.realtimeSinceStartupAsDouble + 4d;
            while (followCamera.IsIntroductionPlaying && Time.realtimeSinceStartupAsDouble < timeout)
                yield return null;

            Assert.That(followCamera.IsIntroductionPlaying, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(initialTimeScale));
            yield return null;
            yield return null;
            Assert.That(clock.RunElapsedTime, Is.Positive);
            Assert.That(food.ActiveFoods.Count, Is.EqualTo(food.ActiveLimit));
            Assert.That(hud.enabled, Is.True);
            Assert.That(player.GetComponent<PlayerDodge>().IsDodging, Is.False);
            Assert.That(player.Current.Energy, Is.EqualTo(resources.Energy));
            Assert.That(Quaternion.Angle(followCamera.transform.rotation, Quaternion.Euler(48f, 45f, 0f)),
                Is.LessThan(0.01f));
        }

        [UnityTest]
        public IEnumerator UserPauseHoldsCameraAndSurvivesSkippingIntroduction()
        {
            clock.Pause();
            Vector3 previousPosition = followCamera.transform.position;
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(followCamera.transform.position, Is.EqualTo(previousPosition));
            Assert.That(followCamera.IsIntroductionPlaying, Is.True);

            clock.Resume();
            Assert.That(clock.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.Zero);

            clock.Pause();
            followCamera.SkipIntroduction();
            Assert.That(followCamera.IsIntroductionPlaying, Is.False);
            Assert.That(clock.IsPaused, Is.True);
            Assert.That(Time.timeScale, Is.Zero);

            clock.Resume();
            Assert.That(Time.timeScale, Is.EqualTo(initialTimeScale));
        }
    }
}
