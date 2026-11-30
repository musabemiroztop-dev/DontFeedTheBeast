using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Enemy;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed class AIProfileIsolationTests
    {
        private const string Gameplay = "Assets/_Game/Scenes/Gameplay.unity";

        private Scene scene;

        [UnityTearDown]
        public IEnumerator UnloadGameplayIfNeeded()
        {
            if (scene.IsValid() && scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator GameplayLoadsAndSavesOnlyInTheTestDirectoryIncludingUnload()
        {
            string testDirectory = GetIsolatedDirectory();
            string modelHash = PackagedModelHash();
            var repository = AIProfileSession.CreateRepository();
            Assert.That(repository.GetSummary(AIProfileId.UntrainedPersonal).HasPersonalSave, Is.False);
            Assert.That(repository.GetSummary(AIProfileId.PretrainedPersonal).HasPersonalSave, Is.False);

            yield return SceneManager.LoadSceneAsync(Gameplay, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(Gameplay);
            var director = FindDirector(scene);
            var profile = director.ActiveProfile;
            long count = director.Policy.TrainingCount;
            director.Policy.Update(0, AttackActions.A1, 10d, null);
            yield return SceneManager.UnloadSceneAsync(scene);

            var reloaded = new QLearningPolicy();
            var result = repository.Load(profile, reloaded);
            Assert.That(result.LoadedFromFile, Is.True);
            Assert.That(reloaded.TrainingCount, Is.EqualTo(count + 1));
            Assert.That(File.Exists(Path.Combine(testDirectory, QProfileSnapshot.GetProfileFileKey(profile) + ".json")),
                Is.True);
            Assert.That(PackagedModelHash(), Is.EqualTo(modelHash));
        }

        [UnityTest]
        public IEnumerator AbandonedTestSceneSavesIntoItsOwnDirectoryOnLateUnload()
        {
            string originalDirectory = GetIsolatedDirectory();
            var originalRepository = AIProfileSession.CreateRepository();
            yield return SceneManager.LoadSceneAsync(Gameplay, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(Gameplay);
            var director = FindDirector(scene);
            var profile = director.ActiveProfile;
            long count = director.Policy.TrainingCount;

            Assert.Throws<InvalidOperationException>(() =>
            {
                director.Policy.Update(0, AttackActions.A1, 10d, null);
                throw new InvalidOperationException("Simulated test interruption before scene unload.");
            });

            PlayModeAIProfileIsolation.UseFreshDirectory();
            Assert.That(GetIsolatedDirectory(), Is.Not.EqualTo(originalDirectory));
            var nextRepository = AIProfileSession.CreateRepository();
            yield return SceneManager.UnloadSceneAsync(scene);

            var previousSave = originalRepository.GetSummary(profile);
            Assert.That(previousSave.HasPersonalSave, Is.True);
            Assert.That(previousSave.TrainingCount, Is.EqualTo(count + 1));
            Assert.That(nextRepository.GetSummary(profile).HasPersonalSave, Is.False);
        }

        private static string GetIsolatedDirectory()
        {
            string directory = AIProfileSession.DefaultStorageDirectory;
            string normalDirectory = Path.Combine(Application.persistentDataPath, "AIProfiles");
            Assert.That(Path.GetFullPath(directory), Is.Not.EqualTo(Path.GetFullPath(normalDirectory)).IgnoreCase,
                "The PlayMode runner must redirect profiles before any Gameplay scene is loaded.");
            return directory;
        }

        private static LokmaciDirector FindDirector(Scene scene) => scene.GetRootGameObjects()
            .Select(root => root.GetComponentInChildren<LokmaciDirector>(true)).First(director => director != null);

        private static string PackagedModelHash()
        {
            using var sha256 = SHA256.Create();
            var model = Resources.Load<TextAsset>(AIProfileSession.PretrainedBaseResourcePath);
            return BitConverter.ToString(sha256.ComputeHash(model.bytes)).Replace("-", "");
        }
    }
}
