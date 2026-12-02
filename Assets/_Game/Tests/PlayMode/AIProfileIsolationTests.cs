using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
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

        [UnityTest]
        public IEnumerator DirectorEnabledOnDefaultPathKeepsUsingItAfterTestPathChanges()
        {
            if (!UsesDedicatedAuditProfile())
                Assert.Ignore("This regression writes to the default profile path of the dedicated audit project.");

            string testDirectory = GetIsolatedDirectory();
            try
            {
                ResetTestStorageDirectory();
                string normalDirectory = Path.Combine(Application.persistentDataPath, "AIProfiles");
                Assert.That(AIProfileSession.DefaultStorageDirectory, Is.EqualTo(normalDirectory));
                var normalRepository = AIProfileSession.CreateRepository();
                yield return SceneManager.LoadSceneAsync(Gameplay, LoadSceneMode.Additive);
                scene = SceneManager.GetSceneByPath(Gameplay);
                var director = FindDirector(scene);
                var profile = director.ActiveProfile;
                long updatedCount = director.Policy.TrainingCount + 1;
                director.Policy.Update(0, AttackActions.A1, 10d, null);

                AIProfileSession.SetTestStorageDirectory(testDirectory);
                director.SaveProfile();
                Assert.That(normalRepository.GetSummary(profile).HasPersonalSave, Is.True);
                Assert.That(normalRepository.GetSummary(profile).TrainingCount, Is.EqualTo(updatedCount));
                Assert.That(AIProfileSession.GetSummary(profile).HasPersonalSave, Is.False);

                director.SetProfile(profile);
                Assert.That(director.Policy.TrainingCount, Is.EqualTo(updatedCount));
            }
            finally
            {
                AIProfileSession.SetTestStorageDirectory(testDirectory);
            }
        }

        [UnityTest]
        public IEnumerator DirectorKeepsTestPathUntilReenabledAndThenCapturesNewPath()
        {
            string firstDirectory = GetIsolatedDirectory();
            var firstRepository = AIProfileSession.CreateRepository();
            yield return SceneManager.LoadSceneAsync(Gameplay, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(Gameplay);
            var director = FindDirector(scene);
            var profile = director.ActiveProfile;
            long firstCount = director.Policy.TrainingCount + 1;
            director.Policy.Update(0, AttackActions.A1, 10d, null);

            try
            {
                PlayModeAIProfileIsolation.UseFreshDirectory();
                string secondDirectory = GetIsolatedDirectory();
                Assert.That(secondDirectory, Is.Not.EqualTo(firstDirectory));
                var secondRepository = AIProfileSession.CreateRepository();
                director.SaveProfile();
                Assert.That(firstRepository.GetSummary(profile).TrainingCount, Is.EqualTo(firstCount));
                Assert.That(secondRepository.GetSummary(profile).HasPersonalSave, Is.False);
                director.SetProfile(profile);
                Assert.That(director.Policy.TrainingCount, Is.EqualTo(firstCount));

                var secondPolicy = new QLearningPolicy();
                secondRepository.Save(profile, secondPolicy);
                director.enabled = false;
                director.enabled = true;
                Assert.That(director.Policy.TrainingCount, Is.Zero);

                director.Policy.Update(0, AttackActions.A1, 10d, null);
                director.Policy.Update(0, AttackActions.A1, 10d, null);
                AIProfileSession.SetTestStorageDirectory(firstDirectory);
                director.SaveProfile();
                Assert.That(secondRepository.GetSummary(profile).TrainingCount, Is.EqualTo(2));
                Assert.That(firstRepository.GetSummary(profile).TrainingCount, Is.EqualTo(firstCount));

                if (UsesDedicatedAuditProfile())
                {
                    ResetTestStorageDirectory();
                    director.Policy.Update(0, AttackActions.A1, 10d, null);
                    director.SaveProfile();
                    Assert.That(secondRepository.GetSummary(profile).TrainingCount, Is.EqualTo(3));
                }
            }
            finally
            {
                AIProfileSession.SetTestStorageDirectory(firstDirectory);
            }
        }

        private static bool UsesDedicatedAuditProfile() =>
            Application.companyName == "DFTB_Audit_Only" &&
            Application.productName == "DFTB_AI06_PathPinning" &&
            Path.GetFileName(Application.persistentDataPath) == "DFTB_AI06_PathPinning";

        // Exercise the normal-path branch without exposing a reset API to gameplay code.
        private static void ResetTestStorageDirectory() =>
            typeof(AIProfileSession).GetMethod("ResetTestStorageDirectory", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, null);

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
