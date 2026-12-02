#nullable enable
using System;
using System.IO;
using UnityEngine;

namespace DontFeedTheBeast.AI
{
    public static class AIProfileSession
    {
        public const string PretrainedBaseResourcePath = "AI/pretrained_base";
        internal static string? TestStorageDirectory { get; private set; }
        private static AIProfileId selectedProfile = AIProfileId.UntrainedPersonal;

        public static AIProfileId SelectedProfile
        {
            get => selectedProfile;
            set
            {
                if (value == AIProfileId.PretrainedBase)
                    throw new ArgumentException("Gameplay sessions must use UntrainedPersonal or PretrainedPersonal.", nameof(value));
                selectedProfile = value;
            }
        }

        public static string DefaultStorageDirectory =>
            TestStorageDirectory ?? Path.Combine(Application.persistentDataPath, "AIProfiles");

        public static void SelectProfile(AIProfileId profileId) => SelectedProfile = profileId;

        public static QProfileRepository CreateRepository(string? storageDirectoryOverride = null)
        {
            string dir = string.IsNullOrWhiteSpace(storageDirectoryOverride)
                ? DefaultStorageDirectory
                : storageDirectoryOverride!;
            return new QProfileRepository(dir, LoadPretrainedBaseJson);
        }

        public static AIProfileLoadResult LoadIntoPolicy(
            AIProfileId profileId,
            QLearningPolicy policy,
            string? storageDirectoryOverride = null)
        {
            QProfileRepository repo = CreateRepository(storageDirectoryOverride);
            AIProfileLoadResult result = repo.Load(profileId, policy);
            if (!string.IsNullOrEmpty(result.WarningMessage))
                Debug.LogWarning($"[AIProfileSession] {result.WarningMessage}");
            return result;
        }

        public static void SaveFromPolicy(
            AIProfileId profileId,
            QLearningPolicy policy,
            string? storageDirectoryOverride = null)
        {
            if (profileId == AIProfileId.PretrainedBase)
            {
                Debug.LogWarning("[AIProfileSession] Ignored save attempt targeting read-only pretrained_base.");
                return;
            }

            QProfileRepository repo = CreateRepository(storageDirectoryOverride);
            repo.Save(profileId, policy);
        }

        public static void ResetPersonalProfile(
            AIProfileId profileId,
            QLearningPolicy? policy = null,
            string? storageDirectoryOverride = null)
        {
            QProfileRepository repo = CreateRepository(storageDirectoryOverride);
            repo.ResetProfile(profileId, policy);
        }

        public static AIProfileSummary GetSummary(
            AIProfileId profileId,
            string? storageDirectoryOverride = null)
        {
            QProfileRepository repo = CreateRepository(storageDirectoryOverride);
            return repo.GetSummary(profileId);
        }

        public static void SetTestStorageDirectory(string directoryPath) =>
            TestStorageDirectory = Path.GetFullPath(directoryPath);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetTestStorageDirectory() => TestStorageDirectory = null;

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        private static void RegisterPlayModeCleanup()
        {
            UnityEditor.EditorApplication.playModeStateChanged -= ClearTestStorageAfterPlay;
            UnityEditor.EditorApplication.playModeStateChanged += ClearTestStorageAfterPlay;
        }

        private static void ClearTestStorageAfterPlay(UnityEditor.PlayModeStateChange state)
        {
            // Retain the override until Unity has finished unloading PlayMode objects.
            if (state == UnityEditor.PlayModeStateChange.EnteredEditMode)
                ResetTestStorageDirectory();
        }
#endif

        private static string? LoadPretrainedBaseJson()
        {
            TextAsset? asset = Resources.Load<TextAsset>(PretrainedBaseResourcePath);
            return asset != null ? asset.text : null;
        }
    }
}
