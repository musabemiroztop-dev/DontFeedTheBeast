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
        private static readonly object WriteGate = new object();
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
                if (TryReadSnapshot(mainPath, profileId, out QProfileSnapshot? mainSnapshot, out mainError))
                {
                    mainSnapshot!.ApplyTo(targetPolicy);
                    return new AIProfileLoadResult(profileId, true, false, false,
                        targetPolicy.TrainingCount, targetPolicy.Epsilon, null);
                }
            }

            if (File.Exists(backupPath))
            {
                if (TryReadSnapshot(backupPath, profileId, out QProfileSnapshot? backupSnapshot, out string backupError))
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

            string targetPath = GetProfilePath(profileId);
            string backupPath = GetBackupPath(profileId);
            QProfileSnapshot snapshot = QProfileSnapshot.FromPolicy(profileId, policy);
            byte[] content = Encoding.UTF8.GetBytes(QProfileJsonSerializer.Serialize(snapshot));
            lock (WriteGate)
            {
                Directory.CreateDirectory(storageDirectory);
                using FileStream writer = OpenWriterLock(targetPath);
                string tempPath = $"{targetPath}.{Guid.NewGuid():N}.tmp";
                try
                {
                    using (var temp = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        temp.Write(content, 0, content.Length);
                        temp.Flush(flushToDisk: true);
                    }

                    if (!TryDeserializeSnapshot(ReadProfileText(tempPath), profileId, out _, out string verifyError))
                        throw new InvalidDataException($"Saved profile verification failed: {verifyError}");

                    if (File.Exists(targetPath))
                    {
                        // Read errors abort the save. A readable foreign or corrupt primary can be
                        // replaced, but must not displace the last good backup.
                        bool rotateBackup = TryDeserializeSnapshot(ReadProfileText(targetPath), profileId,
                            out _, out _);
                        File.Replace(tempPath, targetPath, rotateBackup ? backupPath : null);
                    }
                    else
                    {
                        File.Move(tempPath, targetPath);
                    }

                    CleanAbandonedStagingFiles(targetPath);
                }
                finally
                {
                    DeleteStagingFileBestEffort(tempPath);
                }
            }
        }

        public void ResetProfile(AIProfileId profileId, QLearningPolicy? targetPolicy = null)
        {
            if (profileId == AIProfileId.PretrainedBase)
                throw new InvalidOperationException("pretrained_base is read-only and cannot be reset.");

            string targetPath = GetProfilePath(profileId);
            string backupPath = GetBackupPath(profileId);
            lock (WriteGate)
            {
                if (Directory.Exists(storageDirectory))
                {
                    using FileStream writer = OpenWriterLock(targetPath);
                    File.Delete(backupPath);
                    File.Delete(targetPath);
                    CleanAbandonedStagingFiles(targetPath);
                }
            }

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
            return TryDeserializeSnapshot(raw, AIProfileId.PretrainedBase, out snapshot, out error);
        }

        private static bool TryReadSnapshot(string path, AIProfileId expectedProfile,
            out QProfileSnapshot? snapshot, out string error)
        {
            snapshot = null;
            try
            {
                return TryDeserializeSnapshot(ReadProfileText(path), expectedProfile, out snapshot, out error);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                error = ex.Message;
                return false;
            }
        }

        private static bool TryDeserializeSnapshot(string? json, AIProfileId expectedProfile,
            out QProfileSnapshot? snapshot, out string error)
        {
            if (!QProfileJsonSerializer.TryDeserialize(json, out snapshot, out error))
                return false;

            string expectedId = QProfileSnapshot.GetProfileFileKey(expectedProfile);
            if (string.Equals(snapshot!.ProfileId, expectedId, StringComparison.Ordinal))
                return true;

            error = $"Unexpected profileId '{snapshot.ProfileId}' (expected '{expectedId}').";
            snapshot = null;
            return false;
        }

        private static string ReadProfileText(string path)
        {
            // A reader can finish reading the snapshot it opened while a writer publishes the next one.
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        private static FileStream OpenWriterLock(string targetPath) =>
            // Keep the lock file in place so a second process always opens the same file.
            new FileStream(targetPath + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);

        private static void CleanAbandonedStagingFiles(string targetPath)
        {
            try
            {
                string prefix = Path.GetFileName(targetPath) + ".";
                foreach (string path in Directory.EnumerateFiles(Path.GetDirectoryName(targetPath)!,
                             prefix + "*.tmp"))
                {
                    string name = Path.GetFileName(path);
                    if (name.Length == prefix.Length + 32 + 4 &&
                        name.StartsWith(prefix, StringComparison.Ordinal) &&
                        name.EndsWith(".tmp", StringComparison.Ordinal) &&
                        Guid.TryParseExact(name.Substring(prefix.Length, 32), "N", out _))
                        DeleteStagingFileBestEffort(path);
                }

                DeleteStagingFileBestEffort(targetPath + ".tmp");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Cleanup is safe to retry on the next write and cannot undo a published snapshot.
            }
        }

        private static void DeleteStagingFileBestEffort(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // A failed cleanup must not hide the outcome of the save itself.
            }
        }
    }
}
