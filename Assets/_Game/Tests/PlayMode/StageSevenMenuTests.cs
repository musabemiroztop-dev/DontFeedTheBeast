using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.UI;
using DontFeedTheBeast.Audio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace DontFeedTheBeast.Tests
{
    public sealed class StageSevenMenuTests
    {
        private const string MenuPath = "Assets/_Game/Scenes/MainMenu.unity";
        private const string GameplayPath = "Assets/_Game/Scenes/Gameplay.unity";
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly string[] AudioKeys =
        {
            AudioPreferences.MasterKey, AudioPreferences.MusicKey, AudioPreferences.EffectsKey
        };

        private Scene menuScene;
        private Scene gameplayScene;
        private AIProfileId originalProfile;
        private (string key, bool exists, float value)[] originalAudio;
        private float originalMasterVolume;
        private float originalTimeScale;

        [UnitySetUp]
        public IEnumerator OpenMenu()
        {
            originalProfile = AIProfileSession.SelectedProfile;
            originalAudio = AudioKeys.Select(key => (key, PlayerPrefs.HasKey(key), PlayerPrefs.GetFloat(key))).ToArray();
            originalMasterVolume = AudioListener.volume;
            originalTimeScale = Time.timeScale;
            PlayModeAIProfileIsolation.UseFreshDirectory();
            AIProfileSession.SelectProfile(AIProfileId.UntrainedPersonal);

            yield return SceneManager.LoadSceneAsync(MenuPath, LoadSceneMode.Additive);
            menuScene = SceneManager.GetSceneByPath(MenuPath);
            Assert.That(menuScene.isLoaded, Is.True);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator RestoreSettingsAndUnloadOwnedScenes()
        {
            try
            {
                yield return UnloadOwnedScene(gameplayScene);
                yield return UnloadOwnedScene(menuScene);
            }
            finally
            {
                AIProfileSession.SelectProfile(originalProfile);
                foreach (var entry in originalAudio)
                {
                    if (entry.exists)
                        PlayerPrefs.SetFloat(entry.key, entry.value);
                    else
                        PlayerPrefs.DeleteKey(entry.key);
                }
                PlayerPrefs.Save();
                AudioListener.volume = originalMasterVolume;
                Time.timeScale = originalTimeScale;
                menuScene = default;
                gameplayScene = default;
            }
        }

        [UnityTest]
        public IEnumerator BuildStartsWithMainMenuAndGameplayIsEnabled()
        {
            Assert.That(SceneUtility.GetScenePathByBuildIndex(0), Is.EqualTo(MenuPath));
            Assert.That(SceneUtility.GetBuildIndexByScenePath(GameplayPath), Is.GreaterThan(0));
            Assert.That(FindInScene<MainMenuScreen>(menuScene).IsLaunching, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator SavedTrainingCountsAppearForEachProfileIndependently()
        {
            QProfileRepository repo = AIProfileSession.CreateRepository();
            SaveTrainingCount(repo, AIProfileId.UntrainedPersonal, 7);
            SaveTrainingCount(repo, AIProfileId.PretrainedPersonal, 13);
            var menu = FindInScene<MainMenuScreen>(menuScene);
            menu.RefreshProfileSummaries();

            AssertTrainingCount("UntrainedTrainingCount", 7);
            AssertTrainingCount("PretrainedTrainingCount", 13);
            Click("PretrainedProfile");
            Assert.That(AIProfileSession.SelectedProfile, Is.EqualTo(AIProfileId.PretrainedPersonal));
            Click("UntrainedProfile");
            Assert.That(AIProfileSession.SelectedProfile, Is.EqualTo(AIProfileId.UntrainedPersonal));
            AssertTrainingCount("UntrainedTrainingCount", 7);
            AssertTrainingCount("PretrainedTrainingCount", 13);
            yield break;
        }

        [UnityTest]
        public IEnumerator UntrainedMenuSelectionStartsFreshAndOnlyLoadsGameplayOnce()
        {
            Click("PretrainedProfile");
            yield return LaunchGameplay("UntrainedProfile", AIProfileId.UntrainedPersonal, expectedTraining: 0);
        }

        [UnityTest]
        public IEnumerator PretrainedMenuSelectionStartsGameplayFromThePackagedPolicy()
        {
            long baseTraining = AIProfileSession.GetSummary(AIProfileId.PretrainedBase).TrainingCount;
            Assert.That(baseTraining, Is.Positive);
            AssertTrainingCount("PretrainedTrainingCount", baseTraining);
            yield return LaunchGameplay("PretrainedProfile", AIProfileId.PretrainedPersonal, baseTraining);
        }

        [UnityTest]
        public IEnumerator SettingsSlidersSaveTheirVolumesAndPreferencesClampOutOfRangeValues()
        {
            Click("SettingsButton");
            Assert.That(FindMenuObject<RectTransform>("SettingsPanel").gameObject.activeInHierarchy, Is.True);

            float master = SetVolume("MasterVolume", AudioPreferences.MasterKey, .34f);
            SetVolume("MusicVolume", AudioPreferences.MusicKey, .52f);
            SetVolume("EffectsVolume", AudioPreferences.EffectsKey, .67f);
            Assert.That(AudioListener.volume, Is.EqualTo(master).Within(1e-5f));

            AudioPreferences.Master = 2f;
            AudioPreferences.Music = -1f;
            AudioPreferences.Effects = 1.8f;
            Assert.That(PlayerPrefs.GetFloat(AudioPreferences.MasterKey), Is.EqualTo(1f));
            Assert.That(PlayerPrefs.GetFloat(AudioPreferences.MusicKey), Is.Zero);
            Assert.That(PlayerPrefs.GetFloat(AudioPreferences.EffectsKey), Is.EqualTo(1f));
            Assert.That(AudioListener.volume, Is.EqualTo(1f));

            Click("SettingsBackButton");
            Assert.That(FindMenuObject<RectTransform>("SettingsPanel").gameObject.activeInHierarchy, Is.False);

            yield return UnloadOwnedScene(menuScene);
            yield return SceneManager.LoadSceneAsync(MenuPath, LoadSceneMode.Additive);
            menuScene = SceneManager.GetSceneByPath(MenuPath);
            yield return null;
            Click("SettingsButton");
            Assert.That(FindMenuObject<Slider>("MasterVolume").value, Is.EqualTo(1f));
            Assert.That(FindMenuObject<Slider>("MusicVolume").value, Is.Zero);
            Assert.That(FindMenuObject<Slider>("EffectsVolume").value, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator ControlsPanelListsGameplayKeysAndCanReturnToTheMenu()
        {
            using var sound = new SoundCapture();
            Click("ControlsButton");
            Assert.That(sound.Cues, Does.Contain(SoundCue.MenuClick));
            var panel = FindMenuObject<RectTransform>("ControlsPanel").gameObject;
            Assert.That(panel.activeInHierarchy, Is.True);
            string[] labels = panel.GetComponentsInChildren<Text>()
                .Select(label => Regex.Replace(label.text, @"\s+", "")).ToArray();
            foreach (string key in new[] { "WASD", "Shift", "Space", "SolTık", "Q", "E" })
                Assert.That(labels.Contains(key, StringComparer.OrdinalIgnoreCase), Is.True, key);
            Assert.That(labels.Any(label => string.Equals(label, "Esc", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(label, "Escape", StringComparison.OrdinalIgnoreCase)), Is.True, "Esc");

            Click("ControlsBackButton");
            Assert.That(panel.activeInHierarchy, Is.False);
            Assert.That(FindInScene<MainMenuScreen>(menuScene).IsLaunching, Is.False);
            yield break;
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator QuitButtonIsSafeWhenTheMenuRunsInsideTheEditor()
        {
            Click("QuitButton");
            yield return null;
            Assert.That(Application.isPlaying, Is.True);
            Assert.That(menuScene.isLoaded, Is.True);
            Assert.That(FindMenuObject<Text>("MenuStatus").text, Does.Contain("Windows"));
            Assert.That(FindInScene<MainMenuScreen>(menuScene).IsLaunching, Is.False);
        }
#endif

        private IEnumerator LaunchGameplay(string profileButton, AIProfileId expectedProfile, long expectedTraining)
        {
            Click(profileButton);
            var menu = FindInScene<MainMenuScreen>(menuScene);
            Assert.That(menu.SelectedProfile, Is.EqualTo(expectedProfile));

            int sceneLoads = 0;
            void OnSceneLoaded(Scene scene, LoadSceneMode mode)
            {
                if (scene.path != GameplayPath)
                    return;
                gameplayScene = scene;
                sceneLoads++;
            }

            SceneManager.sceneLoaded += OnSceneLoaded;
            try
            {
                Button play = FindMenuObject<Button>("PlayButton");
                play.onClick.Invoke();
                Assert.That(menu.IsLaunching, Is.True);
                play.onClick.Invoke();

                double timeout = Time.realtimeSinceStartupAsDouble + 15d;
                while (sceneLoads == 0 && Time.realtimeSinceStartupAsDouble < timeout)
                    yield return null;
                Assert.That(gameplayScene.isLoaded, Is.True);
                yield return null;
                Assert.That(sceneLoads, Is.EqualTo(1));
                Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(gameplayScene));
                Assert.That(menuScene.isLoaded, Is.False);
                Assert.That(AIProfileSession.SelectedProfile, Is.EqualTo(expectedProfile));
                var director = FindInScene<LokmaciDirector>(gameplayScene);
                Assert.That(director.ActiveProfile, Is.EqualTo(expectedProfile));
                Assert.That(director.Policy.TrainingCount, Is.EqualTo(expectedTraining));
                var player = FindInScene<PlayerStats>(gameplayScene);
                var chef = player.GetComponentsInChildren<ChefPlayerAnimation>().Single();
                Assert.That(chef.GetComponent<Animator>().isInitialized, Is.True);
                Assert.That(player.GetComponentsInChildren<Animator>(), Has.Length.EqualTo(1));
                Assert.That(chef.GetComponent<ChefWeightVisual>().WeightKg, Is.EqualTo(60f).Within(.5f));
            }
            finally
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        }

        private static IEnumerator UnloadOwnedScene(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded)
                yield break;
            if (SceneManager.sceneCount == 1)
                SceneManager.CreateScene("StageSevenMenuTestCleanup");
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static void SaveTrainingCount(QProfileRepository repo, AIProfileId profile, int trainingCount)
        {
            var policy = new QLearningPolicy();
            for (int i = 0; i < trainingCount; i++)
                policy.Update(0, AttackActions.A1, 10d, null);
            repo.Save(profile, policy);
        }

        private void AssertTrainingCount(string labelName, long trainingCount)
        {
            string count = Regex.Escape(trainingCount.ToString("N0", Turkish));
            Assert.That(FindMenuObject<Text>(labelName).text, Does.Match($@"(?<![\d.]){count} güncelleme"));
        }

        private float SetVolume(string sliderName, string key, float desired)
        {
            Slider slider = FindMenuObject<Slider>(sliderName);
            Assert.That(slider.minValue, Is.Zero);
            Assert.That(slider.maxValue, Is.EqualTo(1f));
            if (Mathf.Approximately(slider.value, desired) ||
                Mathf.Approximately(PlayerPrefs.GetFloat(key), desired))
                desired += .1f;
            slider.value = desired;
            Assert.That(PlayerPrefs.GetFloat(key), Is.EqualTo(desired).Within(1e-5f));
            return desired;
        }

        private void Click(string name) => FindMenuObject<Button>(name).onClick.Invoke();

        private T FindMenuObject<T>(string name) where T : Component =>
            menuScene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true))
                .Single(component => component.name == name);

        private static T FindInScene<T>(Scene scene) where T : Component =>
            scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).Single();
    }
}
