using System.Linq;
using System;
using System.Collections;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.UI;
using DontFeedTheBeast.World;
using DontFeedTheBeast.Audio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace DontFeedTheBeast.Tests
{
    public sealed class StageSevenFlowTests
    {
        private const string GameplayPath = "Assets/_Game/Scenes/Gameplay.unity";
        private const string MainMenuPath = "Assets/_Game/Scenes/MainMenu.unity";

        private Keyboard keyboard;
        private float originalTimeScale;
        private bool originalAudioPause;
        private bool hadHighScore;
        private int originalHighScore;
        private InputSettings.BackgroundBehavior originalBackground;
#if UNITY_EDITOR
        private InputSettings.EditorInputBehaviorInPlayMode originalEditorInput;
#endif

        [UnitySetUp]
        public IEnumerator OpenGameplay()
        {
            originalTimeScale = Time.timeScale;
            originalAudioPause = AudioListener.pause;
            hadHighScore = PlayerPrefs.HasKey(RunRecord.HighScoreKey);
            originalHighScore = RunRecord.HighScore;
            originalBackground = InputSystem.settings.backgroundBehavior;
#if UNITY_EDITOR
            originalEditorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync(GameplayPath, LoadSceneMode.Additive);
            Require<IsometricFollowCamera>(GameplayPath).SkipIntroduction(includeFutureRuns: true);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator RestoreFixture()
        {
            try
            {
                Scene gameplay = SceneManager.GetSceneByPath(GameplayPath);
                Find<GameClock>(GameplayPath)?.Resume();
                if (gameplay.IsValid() && gameplay.isLoaded)
                    yield return SceneManager.UnloadSceneAsync(gameplay);

                Scene menu = SceneManager.GetSceneByPath(MainMenuPath);
                if (menu.IsValid() && menu.isLoaded)
                {
                    // A Single-mode transition can leave the menu as the only loaded scene.
                    if (SceneManager.sceneCount == 1)
                        SceneManager.CreateScene("StageSevenTestCleanup");
                    yield return SceneManager.UnloadSceneAsync(menu);
                }
            }
            finally
            {
                if (hadHighScore)
                    PlayerPrefs.SetInt(RunRecord.HighScoreKey, originalHighScore);
                else if (PlayerPrefs.HasKey(RunRecord.HighScoreKey))
                    PlayerPrefs.DeleteKey(RunRecord.HighScoreKey);
                PlayerPrefs.Save();

                if (keyboard != null && keyboard.added)
                    InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = originalBackground;
#if UNITY_EDITOR
                InputSystem.settings.editorInputBehaviorInPlayMode = originalEditorInput;
#endif
                Time.timeScale = originalTimeScale;
                AudioListener.pause = originalAudioPause;
            }
        }

        [UnityTest]
        public IEnumerator EscapePausesGameplayAndResumesTheSameRun()
        {
            var clock = Require<GameClock>(GameplayPath);
            var player = Require<PlayerStats>(GameplayPath);
            var flow = Require<GameplayFlow>(GameplayPath);
            Assert.That(clock.IsPaused, Is.False);
            Assert.That(flow.IsShowingResults, Is.False);

            QueueKeys(Key.Escape);
            yield return Until(() => clock.IsPaused, "Escape should pause the gameplay clock.");
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(AudioListener.pause, Is.True);
            Assert.That(FindButton(flow, "Devam Et").IsInteractable(), Is.True);
            Assert.That(Array.Exists(flow.GetComponentsInChildren<Transform>(), child => child.name == "GameOver"), Is.False,
                "The hidden results panel must also hide its frame.");
            double elapsed = clock.ElapsedTime;
            var resources = player.Current;
            Vector3 position = player.transform.position;
            QueueKeys(Key.W, Key.Space);
            yield return new WaitForSecondsRealtime(.15f);
            Assert.That(clock.ElapsedTime, Is.EqualTo(elapsed));
            Assert.That(player.Current.WeightKg, Is.EqualTo(resources.WeightKg));
            Assert.That(player.Current.Hunger, Is.EqualTo(resources.Hunger));
            Assert.That(player.Current.Energy, Is.EqualTo(resources.Energy));
            Assert.That(player.transform.position, Is.EqualTo(position));
            Assert.That(player.GetComponent<PlayerDodge>().IsDodging, Is.False);

            QueueKeys(Key.Escape, Key.W, Key.Space);
            yield return Until(() => !clock.IsPaused && clock.ElapsedTime > elapsed,
                "A fresh Escape press should resume the existing run.");
            yield return new WaitForSecondsRealtime(.1f);
            Assert.That(Vector3.ProjectOnPlane(player.transform.position - position, Vector3.up).sqrMagnitude,
                Is.LessThan(.0001f), "A movement key held across resume must be released first.");
            Assert.That(player.GetComponent<PlayerDodge>().IsDodging, Is.False);
            QueueKeys();
            Assert.That(Time.timeScale, Is.EqualTo(originalTimeScale));
            Assert.That(AudioListener.pause, Is.EqualTo(originalAudioPause));
            Assert.That(flow.IsShowingResults, Is.False);
        }

        [UnityTest]
        public IEnumerator DeathCapturesRunResultAndHighScoreThenRetryAndReturnToMenu()
        {
            using var sound = new SoundCapture();
            PlayerPrefs.SetInt(RunRecord.HighScoreKey, 0);
            var clock = Require<GameClock>(GameplayPath);
            var player = Require<PlayerStats>(GameplayPath);
            var foodDirector = Require<FoodSpawnDirector>(GameplayPath);
            var enemyDirector = Require<LokmaciDirector>(GameplayPath);
            var flow = Require<GameplayFlow>(GameplayPath);
            yield return Until(() => foodDirector.ActiveFoods.Count > 0, "Waiting for the first food.");
            var firstPanel = Require<AIDiagnosticsPanel>(GameplayPath).transform.Find("AI Telemetry");
            QueueKeys(Key.F3);
            yield return Until(() => firstPanel.gameObject.activeSelf, "F3 should show the Gameplay AI panel.");
            QueueKeys();

            FoodInstance food = foodDirector.ActiveFoods[0];
            PlacePlayer(player, food.Position);
            Assert.That(foodDirector.TryCollect(food), Is.True);
            Assert.That(player.ApplyResourceDelta(weightKg: 30d), Is.True);
            double peak = player.Current.WeightKg;
            Assert.That(player.ApplyResourceDelta(weightKg: -10d), Is.True);
            long trainingBefore = enemyDirector.Policy.TrainingCount;
            enemyDirector.Policy.Update(0, AttackActions.A1, 10d, null);
            long trainingAfter = enemyDirector.Policy.TrainingCount;
            Assert.That(trainingAfter, Is.EqualTo(trainingBefore + 1));
            Assert.That(clock.RunElapsedTime, Is.Positive);

            Assert.That(player.TryTakeDamage(PlayerStats.MaximumHealth), Is.True);
            yield return Until(() => flow.IsShowingResults, "Waiting for the terminal result screen.");
            RunResult result = flow.Result;
            Assert.That(result.Score, Is.EqualTo(food.Definition.Points));
            Assert.That(result.ElapsedSeconds, Is.EqualTo(clock.RunElapsedTime).Within(.001d));
            Assert.That(result.PeakWeightKg, Is.EqualTo(peak).Within(.001d));
            Assert.That(result.FoodCount, Is.EqualTo(1));
            Assert.That(result.TrainingCount, Is.EqualTo(trainingAfter));
            Assert.That(result.TrainingGained, Is.EqualTo(1));
            Assert.That(result.HighScore, Is.EqualTo(result.Score));
            Assert.That(RunRecord.HighScore, Is.EqualTo(result.Score));

            var audio = UnityEngine.Object.FindObjectsByType<AudioDirector>(FindObjectsSortMode.None).Single();
            var music = audio.GetComponents<AudioSource>().Single(source => source.loop);
            Assert.That(UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None),
                Has.Length.EqualTo(1), "Gameplay audio listener");
            var arenaClip = music.clip;
            float arenaGain = music.volume;
            FindButton(flow, "Tekrar Oyna").onClick.Invoke();
            Assert.That(sound.Cues, Does.Contain(SoundCue.Results));
            yield return Until(() => Find<PlayerStats>(GameplayPath)?.Current.IsAlive == true &&
                                     Find<GameplayFlow>(GameplayPath)?.IsShowingResults == false,
                "Retry should start a fresh Gameplay run.");
            Assert.That(UnityEngine.Object.FindObjectsByType<AudioDirector>(FindObjectsSortMode.None).Single(), Is.SameAs(audio));
            Assert.That(music.isPlaying, Is.True);
            Require<IsometricFollowCamera>(GameplayPath).SkipIntroduction(includeFutureRuns: true);
            flow = Require<GameplayFlow>(GameplayPath);
            player = Require<PlayerStats>(GameplayPath);
            Assert.That(Require<AIDiagnosticsPanel>(GameplayPath).transform.Find("AI Telemetry").gameObject.activeSelf, Is.False);
            Assert.That(player.GetComponentsInChildren<ChefPlayerAnimation>(), Has.Length.EqualTo(1));
            Assert.That(player.GetComponentsInChildren<Animator>(), Has.Length.EqualTo(1));
            Assert.That(UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None),
                Has.Length.EqualTo(1), "Retry audio listener");
            Assert.That(audio.GetComponents<AudioSource>().Single(source => source.loop), Is.SameAs(music));
            clock = Require<GameClock>(GameplayPath);
            Assert.That(clock.IsPaused, Is.False);
            Assert.That(player.Current.Health, Is.EqualTo(PlayerStats.MaximumHealth));
            Assert.That(player.Current.WeightKg, Is.EqualTo(60d).Within(.01d));
            Assert.That(Require<FoodSpawnDirector>(GameplayPath).RunScore, Is.Zero);
            Assert.That(Require<LokmaciDirector>(GameplayPath).Policy.TrainingCount, Is.EqualTo(trainingAfter));
            Assert.That(RunRecord.HighScore, Is.EqualTo(result.Score));

            Assert.That(flow.TogglePause(), Is.True);
            yield return null;
            FindButton(flow, "Devam Et").onClick.Invoke();
            Assert.That(sound.Cues, Does.Contain(SoundCue.MenuClick));
            Assert.That(clock.IsPaused, Is.False);
            yield return null;
            Assert.That(flow.TogglePause(), Is.True);
            yield return null;
            FindButton(flow, "Ana Menüye Dön").onClick.Invoke();
            yield return Until(() => SceneManager.GetSceneByPath(MainMenuPath).isLoaded &&
                                     !SceneManager.GetSceneByPath(GameplayPath).isLoaded,
                "Returning to the menu should replace Gameplay.");
            Assert.That(Find<AIDiagnosticsPanel>(MainMenuPath), Is.Null);
            Assert.That(UnityEngine.Object.FindObjectsByType<AudioDirector>(FindObjectsSortMode.None).Single(), Is.SameAs(audio));
            Assert.That(audio.GetComponents<AudioSource>().Single(source => source.loop), Is.SameAs(music));
            Assert.That(UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None),
                Has.Length.EqualTo(1), "MainMenu audio listener");
            Assert.That(music.clip, Is.SameAs(arenaClip));
            Assert.That(music.isPlaying, Is.True);
            Assert.That(music.volume, Is.GreaterThanOrEqualTo(0f).And.LessThanOrEqualTo(arenaGain));
            Assert.That(Time.timeScale, Is.EqualTo(originalTimeScale));
            Assert.That(AudioListener.pause, Is.EqualTo(originalAudioPause));
        }

        private void QueueKeys(params Key[] keys) =>
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        private static void PlacePlayer(PlayerStats player, Vector3 position)
        {
            var controller = player.GetComponent<CharacterController>();
            controller.enabled = false;
            player.transform.position = position;
            controller.enabled = true;
            Physics.SyncTransforms();
        }

        private static T Require<T>(string path) where T : Component
        {
            T component = Find<T>(path);
            Assert.That(component, Is.Not.Null, $"{typeof(T).Name} should be wired in {path}.");
            return component;
        }

        private static Button FindButton(GameplayFlow flow, string name)
        {
            foreach (Button button in flow.GetComponentsInChildren<Button>())
            {
                if (button.name == name)
                    return button;
            }

            Assert.Fail($"An active '{name}' button is required.");
            return null;
        }

        private static T Find<T>(string path) where T : Component
        {
            Scene scene = SceneManager.GetSceneByPath(path);
            if (!scene.IsValid() || !scene.isLoaded)
                return null;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T component = root.GetComponentInChildren<T>();
                if (component != null)
                    return component;
            }
            return null;
        }

        private static IEnumerator Until(Func<bool> condition, string description)
        {
            double deadline = Time.realtimeSinceStartupAsDouble + 8d;
            while (!condition() && Time.realtimeSinceStartupAsDouble < deadline)
                yield return null;

            Assert.That(condition(), Is.True, description);
        }
    }
}
