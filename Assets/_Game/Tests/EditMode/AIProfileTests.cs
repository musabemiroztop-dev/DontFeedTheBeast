using System;
using System.IO;
using DontFeedTheBeast.AI;
using NUnit.Framework;

namespace DontFeedTheBeast.Tests
{
    public sealed class AIProfileTests
    {
        private string tempDir = string.Empty;
        private string pretrainedBaseJson = string.Empty;

        [SetUp]
        public void SetUp()
        {
            tempDir = Path.Combine(Path.GetTempPath(), "dftb-ai-profile-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            QLearningPolicy basePolicy = AIProfileEvaluation.TrainBasePolicy(attackEpisodes: 180, seed: 602026);
            QProfileSnapshot baseSnapshot = QProfileSnapshot.FromPolicy(AIProfileId.PretrainedBase, basePolicy);
            pretrainedBaseJson = QProfileJsonSerializer.Serialize(baseSnapshot);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }

        [Test]
        public void MissingFilesInitializeUntrainedToZeroAndPretrainedFromBase()
        {
            var repo = new QProfileRepository(tempDir, pretrainedBaseJson);

            var untrained = new QLearningPolicy();
            untrained.Update(0, AttackActions.A1, 10, null);
            AIProfileLoadResult untrainedResult = repo.Load(AIProfileId.UntrainedPersonal, untrained);

            Assert.That(untrainedResult.UsedFallback, Is.True);
            Assert.That(untrainedResult.WarningMessage, Is.Null);
            Assert.That(untrained.TrainingCount, Is.Zero);
            Assert.That(untrained.GetValue(0, AttackActions.A1), Is.Zero);

            var pretrained = new QLearningPolicy();
            AIProfileLoadResult pretrainedResult = repo.Load(AIProfileId.PretrainedPersonal, pretrained);

            Assert.That(pretrainedResult.UsedFallback, Is.True);
            Assert.That(pretrainedResult.WarningMessage, Is.Null);
            Assert.That(pretrained.TrainingCount, Is.EqualTo(180));
        }

        [TestCase("")]
        [TestCase("{not valid json")]
        [TestCase("{\"schemaVersion\":99,\"modelVersion\":\"54x3-v1\",\"profileId\":\"untrained_personal\",\"trainingCount\":1,\"epsilon\":0.5,\"qValues\":[],\"visitCounts\":[]}")]
        [TestCase("{\"schemaVersion\":1,\"modelVersion\":\"54x3-v1\",\"profileId\":\"untrained_personal\",\"trainingCount\":-5,\"epsilon\":0.5,\"qValues\":[0],\"visitCounts\":[0]}")]
        public void CorruptOrInvalidFilesFallBackSafelyWithWarning(string corruptContent)
        {
            var repo = new QProfileRepository(tempDir, pretrainedBaseJson);
            File.WriteAllText(repo.GetProfilePath(AIProfileId.UntrainedPersonal), corruptContent);
            File.WriteAllText(repo.GetProfilePath(AIProfileId.PretrainedPersonal), corruptContent);

            var untrained = new QLearningPolicy();
            AIProfileLoadResult untrainedLoad = repo.Load(AIProfileId.UntrainedPersonal, untrained);
            Assert.That(untrainedLoad.UsedFallback, Is.True);
            Assert.That(untrainedLoad.WarningMessage, Is.Not.Null.And.Not.Empty);
            Assert.That(untrained.TrainingCount, Is.Zero);

            var pretrained = new QLearningPolicy();
            AIProfileLoadResult pretrainedLoad = repo.Load(AIProfileId.PretrainedPersonal, pretrained);
            Assert.That(pretrainedLoad.UsedFallback, Is.True);
            Assert.That(pretrainedLoad.WarningMessage, Is.Not.Null.And.Not.Empty);
            Assert.That(pretrained.TrainingCount, Is.EqualTo(180));
        }

        [Test]
        public void DimensionMismatchAndNonFiniteValuesAreRejected()
        {
            string badLengthJson = "{\"schemaVersion\":1,\"modelVersion\":\"54x3-v1\",\"profileId\":\"untrained_personal\",\"trainingCount\":2,\"epsilon\":0.5,\"qValues\":[1.0,2.0],\"visitCounts\":[1,1]}";
            Assert.That(QProfileJsonSerializer.TryDeserialize(badLengthJson, out _, out string lenError), Is.False);
            Assert.That(lenError, Does.Contain("length mismatch"));

            var baseSnapshot = new QProfileSnapshot { ProfileId = "untrained_personal", TrainingCount = 1, Epsilon = 0.5 };
            baseSnapshot.QValues[10] = double.NaN;
            Assert.That(QProfileJsonSerializer.TryValidate(baseSnapshot, out string nanError), Is.False);
            Assert.That(nanError, Does.Contain("NaN"));

            baseSnapshot.QValues[10] = double.PositiveInfinity;
            Assert.That(QProfileJsonSerializer.TryValidate(baseSnapshot, out string infError), Is.False);
            Assert.That(infError, Does.Contain("NaN or Infinity"));
        }

        [Test]
        public void ValidBackupRecoversWhenPrimaryFileBecomesCorrupt()
        {
            var repo = new QProfileRepository(tempDir, pretrainedBaseJson);
            var policy = new QLearningPolicy();
            policy.Update(5, AttackActions.A2, 10, null);
            repo.Save(AIProfileId.UntrainedPersonal, policy);

            policy.Update(7, AttackActions.A3, 10, null);
            repo.Save(AIProfileId.UntrainedPersonal, policy);

            // Corrupt primary file; backup (.bak) still holds trainingCount == 1
            File.WriteAllText(repo.GetProfilePath(AIProfileId.UntrainedPersonal), "{corrupt!!!");

            var recovered = new QLearningPolicy();
            AIProfileLoadResult result = repo.Load(AIProfileId.UntrainedPersonal, recovered);

            Assert.That(result.LoadedFromBackup, Is.True);
            Assert.That(result.WarningMessage, Is.Not.Null.And.Not.Empty);
            Assert.That(recovered.TrainingCount, Is.EqualTo(1));
            Assert.That(recovered.GetValue(5, AttackActions.A2), Is.EqualTo(1.5));
        }

        [Test]
        public void PretrainedBaseIsReadOnlyAndCannotBeOverwrittenOrReset()
        {
            string originalBase = pretrainedBaseJson;
            var repo = new QProfileRepository(tempDir, () => originalBase);

            var policy = new QLearningPolicy();
            policy.Update(0, AttackActions.A1, 10, null);

            Assert.Throws<InvalidOperationException>(() => repo.Save(AIProfileId.PretrainedBase, policy));
            Assert.Throws<InvalidOperationException>(() => repo.ResetProfile(AIProfileId.PretrainedBase, policy));

            var loadedBase = new QLearningPolicy();
            AIProfileLoadResult result = repo.Load(AIProfileId.PretrainedBase, loadedBase);
            Assert.That(result.LoadedFromFile, Is.True);
            Assert.That(loadedBase.TrainingCount, Is.EqualTo(180));
        }

        [Test]
        public void PersonalProfilesAreIsolatedAndResettingOneDoesNotAffectOthers()
        {
            var repo = new QProfileRepository(tempDir, pretrainedBaseJson);

            var untrained = new QLearningPolicy();
            repo.Load(AIProfileId.UntrainedPersonal, untrained);
            untrained.Update(12, AttackActions.A1, 10, null);
            untrained.Update(12, AttackActions.A1, 10, null);
            repo.Save(AIProfileId.UntrainedPersonal, untrained);

            var pretrained = new QLearningPolicy();
            repo.Load(AIProfileId.PretrainedPersonal, pretrained);
            pretrained.Update(20, AttackActions.A3, 10, null);
            repo.Save(AIProfileId.PretrainedPersonal, pretrained);

            Assert.That(repo.GetSummary(AIProfileId.UntrainedPersonal).TrainingCount, Is.EqualTo(2));
            Assert.That(repo.GetSummary(AIProfileId.PretrainedPersonal).TrainingCount, Is.EqualTo(181));
            Assert.That(repo.GetSummary(AIProfileId.PretrainedBase).TrainingCount, Is.EqualTo(180));

            repo.ResetProfile(AIProfileId.PretrainedPersonal, pretrained);
            Assert.That(pretrained.TrainingCount, Is.EqualTo(180));
            Assert.That(repo.GetSummary(AIProfileId.UntrainedPersonal).TrainingCount, Is.EqualTo(2));
            Assert.That(repo.GetSummary(AIProfileId.PretrainedBase).TrainingCount, Is.EqualTo(180));

            repo.ResetProfile(AIProfileId.UntrainedPersonal, untrained);
            Assert.That(untrained.TrainingCount, Is.Zero);
            Assert.That(repo.GetSummary(AIProfileId.PretrainedBase).TrainingCount, Is.EqualTo(180));
        }

        [Test]
        public void SaveAndReloadPreservesStateAndContinuesLearning()
        {
            var repo = new QProfileRepository(tempDir, pretrainedBaseJson);
            var firstSession = new QLearningPolicy();
            repo.Load(AIProfileId.PretrainedPersonal, firstSession);
            firstSession.Update(4, AttackActions.A2, 10, null);
            double expectedQ = firstSession.GetValue(4, AttackActions.A2);
            long expectedVisits = firstSession.GetVisitCount(4, AttackActions.A2);
            long expectedCount = firstSession.TrainingCount;
            double expectedEpsilon = firstSession.Epsilon;
            repo.Save(AIProfileId.PretrainedPersonal, firstSession);

            var secondSession = new QLearningPolicy();
            AIProfileLoadResult load = repo.Load(AIProfileId.PretrainedPersonal, secondSession);
            Assert.That(load.LoadedFromFile, Is.True);
            Assert.That(secondSession.TrainingCount, Is.EqualTo(expectedCount));
            Assert.That(secondSession.Epsilon, Is.EqualTo(expectedEpsilon).Within(1e-12));
            Assert.That(secondSession.GetValue(4, AttackActions.A2), Is.EqualTo(expectedQ).Within(1e-12));
            Assert.That(secondSession.GetVisitCount(4, AttackActions.A2), Is.EqualTo(expectedVisits));

            secondSession.Update(4, AttackActions.A2, 10, null);
            Assert.That(secondSession.TrainingCount, Is.EqualTo(expectedCount + 1));
            Assert.That(secondSession.GetVisitCount(4, AttackActions.A2), Is.EqualTo(expectedVisits + 1));
        }

        [Test]
        public void IndependentEvaluationDemonstratesPretrainedLearningBenefitAndValidDistribution()
        {
            QLearningPolicy basePolicy = AIProfileEvaluation.TrainBasePolicy(attackEpisodes: 1500, seed: 602026);
            QProfileSnapshot baseSnapshot = QProfileSnapshot.FromPolicy(AIProfileId.PretrainedBase, basePolicy);
            string baseJson = QProfileJsonSerializer.Serialize(baseSnapshot);

            var repo = new QProfileRepository(tempDir, baseJson);
            var untrained = new QLearningPolicy();
            var pretrained = new QLearningPolicy();
            repo.Load(AIProfileId.UntrainedPersonal, untrained);
            repo.Load(AIProfileId.PretrainedPersonal, pretrained);

            AIComparisonResult comparison = AIProfileEvaluation.EvaluateComparison(
                untrained, pretrained, attackEpisodes: 300, seed: 918273);

            Assert.That(comparison.Untrained.FinalTrainingCount, Is.EqualTo(300));
            Assert.That(comparison.Pretrained.FinalTrainingCount, Is.EqualTo(1500 + 300));
            Assert.That(comparison.Pretrained.UniqueStatesVisited, Is.GreaterThanOrEqualTo(20));
            Assert.That(comparison.Pretrained.A1Selections, Is.GreaterThan(0));
            Assert.That(comparison.Pretrained.A2Selections, Is.GreaterThan(0));
            Assert.That(comparison.Pretrained.A3Selections, Is.GreaterThan(0));
            Assert.That(comparison.Pretrained.AverageReward, Is.GreaterThan(comparison.Untrained.AverageReward));
            Assert.That(repo.GetSummary(AIProfileId.PretrainedBase).TrainingCount, Is.EqualTo(1500));
        }
    }
}
