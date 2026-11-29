#nullable enable
using System;
using System.IO;
using System.Text;

namespace DontFeedTheBeast.AI
{
    public readonly struct AIProfileLoadResult
    {
        public AIProfileId ProfileId { get; }
        public bool LoadedFromFile { get; }
        public bool LoadedFromBackup { get; }
        public bool UsedFallback { get; }
        public long TrainingCount { get; }
        public double Epsilon { get; }
        public string? WarningMessage { get; }

        public AIProfileLoadResult(AIProfileId profileId, bool loadedFromFile, bool loadedFromBackup,
            bool usedFallback, long trainingCount, double epsilon, string? warningMessage)
        {
            ProfileId = profileId;
            LoadedFromFile = loadedFromFile;
            LoadedFromBackup = loadedFromBackup;
            UsedFallback = usedFallback;
            TrainingCount = trainingCount;
            Epsilon = epsilon;
            WarningMessage = warningMessage;
        }
    }

    public readonly struct AIProfileSummary
    {
        public AIProfileId ProfileId { get; }
        public long TrainingCount { get; }
        public double Epsilon { get; }
        public bool HasPersonalSave { get; }
        public bool IsReadOnly { get; }
        public string? WarningMessage { get; }

        public AIProfileSummary(AIProfileId profileId, long trainingCount, double epsilon,
            bool hasPersonalSave, bool isReadOnly, string? warningMessage)
        {
            ProfileId = profileId;
            TrainingCount = trainingCount;
            Epsilon = epsilon;
            HasPersonalSave = hasPersonalSave;
            IsReadOnly = isReadOnly;
            WarningMessage = warningMessage;
        }
    }

    public sealed class QProfileRepository
    {
        private readonly string storageDirectory;
        private readonly Func<string?> pretrainedBaseJsonProvider;

        public string StorageDirectory => storageDirectory;

        public QProfileRepository(string storageDirectory, string? pretrainedBaseJson = null)
            : this(storageDirectory, () => pretrainedBaseJson)
        {
        }

        public QProfileRepository(string storageDirectory, Func<string?> pretrainedBaseJsonProvider)
        {
            if (string.IsNullOrWhiteSpace(storageDirectory))
                throw new ArgumentException("Storage directory cannot be empty.", nameof(storageDirectory));

            this.storageDirectory = Path.GetFullPath(storageDirectory);
            this.pretrainedBaseJsonProvider = pretrainedBaseJsonProvider ?? throw new ArgumentNullException(nameof(pretrainedBaseJsonProvider));
        }

        public string GetProfilePath(AIProfileId profileId)
        {
            string key = QProfileSnapshot.GetProfileFileKey(profileId);
            return Path.Combine(storageDirectory, key + ".json");
        }

        public string GetBackupPath(AIProfileId profileId) => GetProfilePath(profileId) + ".bak";

        public AIProfileLoadResult Load(AIProfileId profileId, QLearningPolicy targetPolicy)
        {
            if (targetPolicy == null)
                throw new ArgumentNullException(nameof(targetPolicy));

            if (profileId == AIProfileId.PretrainedBase)
                return LoadPretrainedBase(targetPolicy);

            string mainPath = GetProfilePath(profileId);
            string backupPath = GetBackupPath(profileId);
            string? mainError = null;

            if (File.Exists(mainPath))
            {
                if (TryReadSnapshot(mainPath, out QProfileSnapshot? mainSnapshot, out mainError))
                {
                    mainSnapshot!.ApplyTo(targetPolicy);
                    return new AIProfileLoadResult(profileId, true, false, false,
                        targetPolicy.TrainingCount, targetPolicy.Epsilon, null);
                }
            }

            if (File.Exists(backupPath))
            {
                if (TryReadSnapshot(backupPath, out QProfileSnapshot? backupSnapshot, out string backupError))
                {
                    backupSnapshot!.ApplyTo(targetPolicy);
                    string warning = $"Primary profile '{QProfileSnapshot.GetProfileFileKey(profileId)}' was invalid ({mainError ?? "missing"}); recovered from backup.";
                    return new AIProfileLoadResult(profileId, true, true, false,
                        targetPolicy.TrainingCount, targetPolicy.Epsilon, warning);
                }

                mainError = $"{mainError ?? "missing"}; backup also invalid ({backupError})";
            }

            bool hadCorruptFile = File.Exists(mainPath) || File.Exists(backupPath);
            if (profileId == AIProfileId.PretrainedPersonal)
            {
                if (TryLoadPretrainedBaseSnapshot(out QProfileSnapshot? baseSnapshot, out string baseError))
                {
                    baseSnapshot!.CloneFor(AIProfileId.PretrainedPersonal).ApplyTo(targetPolicy);
                    string? warning = hadCorruptFile
                        ? $"Profile '{QProfileSnapshot.GetProfileFileKey(profileId)}' could not be loaded ({mainError}); fell back to pretrained_base."
                        : null;
                    return new AIProfileLoadResult(profileId, false, false, true,
                        targetPolicy.TrainingCount, targetPolicy.Epsilon, warning);
                }

                targetPolicy.Reset();
                string fallbackWarning = hadCorruptFile
                    ? $"Profile '{QProfileSnapshot.GetProfileFileKey(profileId)}' could not be loaded ({mainError}) and pretrained_base was unavailable ({baseError}); reset to zero."
                    : $"pretrained_base unavailable ({baseError}); initialized pretrained_personal to zero.";
                return new AIProfileLoadResult(profileId, false, false, true,
                    targetPolicy.TrainingCount, targetPolicy.Epsilon, fallbackWarning);
            }

            targetPolicy.Reset();
            string? untrainedWarning = hadCorruptFile
                ? $"Profile '{QProfileSnapshot.GetProfileFileKey(profileId)}' was corrupted ({mainError}); fell back to fresh zero policy."
                : null;
            return new AIProfileLoadResult(profileId, false, false, true,
                targetPolicy.TrainingCount, targetPolicy.Epsilon, untrainedWarning);
        }

        public void Save(AIProfileId profileId, QLearningPolicy policy)
        {
            if (policy == null)
                throw new ArgumentNullException(nameof(policy));
            if (profileId == AIProfileId.PretrainedBase)
                throw new InvalidOperationException("pretrained_base is read-only and cannot be overwritten.");

            Directory.CreateDirectory(storageDirectory);
            string targetPath = GetProfilePath(profileId);
            string backupPath = GetBackupPath(profileId);
            string tempPath = targetPath + ".tmp";

            QProfileSnapshot snapshot = QProfileSnapshot.FromPolicy(profileId, policy);
            string json = QProfileJsonSerializer.Serialize(snapshot);

            File.WriteAllText(tempPath, json, new UTF8Encoding(false));

            if (!TryReadSnapshot(tempPath, out _, out string verifyError))
            {
                TryDeleteFile(tempPath);
                throw new InvalidDataException($"Saved profile verification failed: {verifyError}");
            }

            if (File.Exists(targetPath))
            {
                if (TryReadSnapshot(targetPath, out _, out _))
                {
                    File.Copy(targetPath, backupPath, overwrite: true);
                }
                File.Delete(targetPath);
            }

            File.Move(tempPath, targetPath);
        }

        public void ResetProfile(AIProfileId profileId, QLearningPolicy? targetPolicy = null)
        {
            if (profileId == AIProfileId.PretrainedBase)
                throw new InvalidOperationException("pretrained_base is read-only and cannot be reset.");

            string targetPath = GetProfilePath(profileId);
            string backupPath = GetBackupPath(profileId);
            TryDeleteFile(targetPath);
            TryDeleteFile(backupPath);
            TryDeleteFile(targetPath + ".tmp");

            if (targetPolicy != null)
            {
                if (profileId == AIProfileId.PretrainedPersonal &&
                    TryLoadPretrainedBaseSnapshot(out QProfileSnapshot? baseSnapshot, out _))
                {
                    baseSnapshot!.CloneFor(AIProfileId.PretrainedPersonal).ApplyTo(targetPolicy);
                }
                else
                {
                    targetPolicy.Reset();
                }
            }
        }

        public AIProfileSummary GetSummary(AIProfileId profileId)
        {
            var probe = new QLearningPolicy();
            AIProfileLoadResult result = Load(profileId, probe);
            bool hasSave = profileId != AIProfileId.PretrainedBase && File.Exists(GetProfilePath(profileId));
            return new AIProfileSummary(
                profileId,
                result.TrainingCount,
                result.Epsilon,
                hasSave,
                profileId == AIProfileId.PretrainedBase,
                result.WarningMessage);
        }

        private AIProfileLoadResult LoadPretrainedBase(QLearningPolicy targetPolicy)
        {
            if (TryLoadPretrainedBaseSnapshot(out QProfileSnapshot? baseSnapshot, out string error))
            {
                baseSnapshot!.ApplyTo(targetPolicy);
                return new AIProfileLoadResult(AIProfileId.PretrainedBase, true, false, false,
                    targetPolicy.TrainingCount, targetPolicy.Epsilon, null);
            }

            targetPolicy.Reset();
            return new AIProfileLoadResult(AIProfileId.PretrainedBase, false, false, true,
                targetPolicy.TrainingCount, targetPolicy.Epsilon,
                $"pretrained_base could not be loaded ({error}); fell back to zero policy.");
        }

        private bool TryLoadPretrainedBaseSnapshot(out QProfileSnapshot? snapshot, out string error)
        {
            string? raw = pretrainedBaseJsonProvider();
            return QProfileJsonSerializer.TryDeserialize(raw, out snapshot, out error);
        }

        private static bool TryReadSnapshot(string path, out QProfileSnapshot? snapshot, out string error)
        {
            snapshot = null;
            try
            {
                string content = File.ReadAllText(path, Encoding.UTF8);
                return QProfileJsonSerializer.TryDeserialize(content, out snapshot, out error);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                error = ex.Message;
                return false;
            }
        }

        private static void TryDeleteFile(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
