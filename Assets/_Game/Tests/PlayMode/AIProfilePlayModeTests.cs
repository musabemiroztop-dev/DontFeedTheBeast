using System.Collections;
using System.Linq;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed class AIProfilePlayModeTests
    {
        private const string Gameplay = "Assets/_Game/Scenes/Gameplay.unity";
        private Scene scene;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return SceneManager.LoadSceneAsync(Gameplay, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(Gameplay);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (scene.IsValid() && scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator DirectorLoadsPretrainedPersonalAndPersistsUpdatesAcrossRuns()
        {
            var cameraFollow = Find<IsometricFollowCamera>();
            cameraFollow.SkipIntroduction(includeFutureRuns: true);

            var director = Find<LokmaciDirector>();
            director.enabled = false;
            AIProfileId originalSelectedProfile = AIProfileSession.SelectedProfile;
            try
            {
                AIProfileSession.SelectProfile(AIProfileId.PretrainedPersonal);
                director.enabled = true;
            }
            finally
            {
                AIProfileSession.SelectProfile(originalSelectedProfile);
            }

            AIProfileSummary baseSummary = AIProfileSession.GetSummary(AIProfileId.PretrainedBase);
            Assert.That(baseSummary.TrainingCount, Is.GreaterThan(0));
            Assert.That(director.ActiveProfile, Is.EqualTo(AIProfileId.PretrainedPersonal));
            Assert.That(director.Policy.TrainingCount, Is.EqualTo(baseSummary.TrainingCount));

            director.Policy.Update(0, AttackActions.A1, 10d, null);
            director.SaveProfile();

            long savedCount = AIProfileSession.GetSummary(AIProfileId.PretrainedPersonal).TrainingCount;
            Assert.That(savedCount, Is.EqualTo(baseSummary.TrainingCount + 1));

            // Base remains untouched
            Assert.That(AIProfileSession.GetSummary(AIProfileId.PretrainedBase).TrainingCount, Is.EqualTo(baseSummary.TrainingCount));
            yield return null;
        }

        private T Find<T>() where T : Component => scene.GetRootGameObjects()
            .Select(root => root.GetComponentInChildren<T>(true)).First(component => component != null);
    }
}
