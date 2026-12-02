using System.Collections;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed partial class AIProfilePlayModeTests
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

        [UnityTest]
        public IEnumerator LethalAttackPersistsItsTerminalUpdateBeforeTheSceneCloses()
        {
            Find<IsometricFollowCamera>().SkipIntroduction(includeFutureRuns: true);
            yield return null;
            var player = Find<PlayerStats>();
            var director = Find<LokmaciDirector>();
            long initialTraining = director.Policy.TrainingCount;
            int deaths = 0;
            player.Died += () => deaths++;
            Assert.That(player.TryTakeDamage(4), Is.True);
            yield return Until(() => !player.Current.IsAlive);

            var resolution = director.Active.LastResolution.Value;
            Assert.That(resolution.Outcome, Is.EqualTo(AttackOutcome.Hit));
            var attempt = resolution.Attempt;
            var disk = new QLearningPolicy();
            Assert.That(AIProfileSession.LoadIntoPolicy(director.ActiveProfile, disk).LoadedFromFile, Is.True);
            Assert.That(disk.TrainingCount, Is.EqualTo(director.Policy.TrainingCount));
            Assert.That(disk.TrainingCount, Is.GreaterThan(initialTraining));
            Assert.That(disk.GetValue(attempt.State, attempt.Action), Is.EqualTo(director.Policy.GetValue(attempt.State, attempt.Action)));
            Assert.That(disk.GetVisitCount(attempt.State, attempt.Action), Is.EqualTo(director.Policy.GetVisitCount(attempt.State, attempt.Action)));
            Assert.That(deaths, Is.EqualTo(1));
            long finalCount = disk.TrainingCount;
            yield return null;
            Assert.That(director.Policy.TrainingCount, Is.EqualTo(finalCount));
        }

        [UnityTest]
        public IEnumerator SwitchingDuringAnAttackSavesTheOldProfileAndCancelsItsPendingAttempt()
        {
            Find<IsometricFollowCamera>().SkipIntroduction(includeFutureRuns: true);
            var director = Find<LokmaciDirector>();
            var originalSelection = AIProfileSession.SelectedProfile;
            try
            {
                director.SetProfile(AIProfileId.UntrainedPersonal);
                director.Policy.Update(0, AttackActions.A1, 10d, null);
                long originalCount = director.Policy.TrainingCount;
                yield return Until(() => director.Active != null && director.Active.CurrentAttack.HasValue);
                var enemy = director.Active;
                var attempt = enemy.CurrentAttack.Value;

                director.SetProfile(AIProfileId.PretrainedPersonal);
                var old = AIProfileSession.GetSummary(AIProfileId.UntrainedPersonal);
                var baseProfile = AIProfileSession.GetSummary(AIProfileId.PretrainedBase);
                Assert.That(old.HasPersonalSave, Is.True);
                Assert.That(old.TrainingCount, Is.EqualTo(originalCount));
                Assert.That(enemy.CurrentAttack, Is.Null);
                Assert.That(enemy.LastResolution.Value.Attempt.ID, Is.EqualTo(attempt.ID));
                Assert.That(enemy.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.TechnicalCancel));
                Assert.That(director.Policy.TrainingCount, Is.EqualTo(baseProfile.TrainingCount));

                director.Policy.Update(0, AttackActions.A2, 10d, null);
                director.SetProfile(AIProfileId.UntrainedPersonal);
                Assert.That(director.Policy.TrainingCount, Is.EqualTo(originalCount));
                Assert.That(director.Policy.GetVisitCount(0, AttackActions.A1), Is.EqualTo(1));
                Assert.That(AIProfileSession.GetSummary(AIProfileId.PretrainedPersonal).TrainingCount,
                    Is.EqualTo(baseProfile.TrainingCount + 1));
                Assert.That(AIProfileSession.SelectedProfile, Is.EqualTo(AIProfileId.UntrainedPersonal));
            }
            finally
            {
                AIProfileSession.SelectProfile(originalSelection);
            }
        }

        [UnityTest]
        public IEnumerator AFailedCheckpointLeavesTheCurrentProfileAndPolicyIntact()
        {
            var director = Find<LokmaciDirector>();
            var current = director.ActiveProfile;
            var other = current == AIProfileId.UntrainedPersonal ? AIProfileId.PretrainedPersonal : AIProfileId.UntrainedPersonal;
            long before = director.Policy.TrainingCount;
            director.Policy.Update(0, AttackActions.A1, 10d, null);
            string blocked = AIProfileSession.CreateRepository().GetProfilePath(current);
            Directory.CreateDirectory(blocked);
            try
            {
                LogAssert.Expect(LogType.Warning, new Regex(@"\[LokmaciDirector\] AI profile save failed:"));
                Assert.That(director.SetProfile(other), Is.False);
                Assert.That(director.ActiveProfile, Is.EqualTo(current));
                Assert.That(director.Policy.TrainingCount, Is.EqualTo(before + 1));
            }
            finally
            {
                Directory.Delete(blocked);
            }
            yield return null;
        }

        private static IEnumerator Until(System.Func<bool> predicate)
        {
            double deadline = Time.timeAsDouble + 25d;
            while (!predicate() && Time.timeAsDouble < deadline)
                yield return null;
            Assert.That(predicate(), Is.True, "Expected Gameplay attack or death within 25 simulation seconds.");
        }

        private T Find<T>() where T : Component => scene.GetRootGameObjects()
            .Select(root => root.GetComponentInChildren<T>(true)).First(component => component != null);
    }
}
