using System;
using System.Collections.Generic;
using System.IO;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Player;
using UnityEngine;
using Random = System.Random;

namespace DontFeedTheBeast.Enemy
{
    [DisallowMultipleComponent]
    public sealed class LokmaciDirector : MonoBehaviour
    {
        private const int DefeatPoints = 20;
        [SerializeField] private GameObject prefab;
        [SerializeField] private PlayerStats player;
        [SerializeField] private GameClock clock;
        [SerializeField] private BoxCollider westWall, eastWall, southWall, northWall;
        [SerializeField, Min(0f)] private float initialDelay = 8f;
        [SerializeField, Min(0f)] private float respawnDelay = 5f;
        [SerializeField] private bool persistProfile = true;
        [SerializeField] private bool useSessionProfile = true;

        private readonly QLearningPolicy policy = new QLearningPolicy();
        private readonly DodgeReactionHistory reactions = new DodgeReactionHistory();
        private readonly Random random = new Random();
        private double spawnAt;
        private LokmaciAnimation deathVisual;
        private double deathVisualEndsAt;
        private string profileStorageDirectory;
        private AIProfileId activeProfile = AIProfileId.UntrainedPersonal;
        private readonly Queue<AttackResolution> history = new(5);

        public LokmaciEnemy Active { get; private set; }
        public AIProfileId ActiveProfile => activeProfile;
        public QLearningPolicy Policy => policy;
        internal AttackDecision? LastDecision { get; private set; }
        internal int HitCount { get; private set; }
        internal int MissCount { get; private set; }
        internal IReadOnlyCollection<AttackResolution> RecentAttacks => history;

        public bool SetProfile(AIProfileId profileId)
        {
            if (profileId == AIProfileId.PretrainedBase)
                profileId = AIProfileId.PretrainedPersonal;
            if (profileId != AIProfileId.UntrainedPersonal && profileId != AIProfileId.PretrainedPersonal)
                throw new ArgumentOutOfRangeException(nameof(profileId));
            if (activeProfile == profileId)
                return true;
            if (!TrySaveProfile())
                return false;

            var loaded = new QLearningPolicy();
            if (persistProfile && profileStorageDirectory != null)
                AIProfileSession.LoadIntoPolicy(profileId, loaded, profileStorageDirectory);
            Active?.CancelAttack();
            reactions.Clear();
            QProfileSnapshot.FromPolicy(profileId, loaded).ApplyTo(policy);
            activeProfile = profileId;
            ResetTrace();
            if (useSessionProfile)
                AIProfileSession.SelectProfile(profileId);
            return true;
        }

        public void SaveProfile() => TrySaveProfile();

        public bool TrySaveProfile()
        {
            if (!persistProfile || profileStorageDirectory == null)
                return true;
            try
            {
                AIProfileSession.SaveFromPolicy(activeProfile, policy, profileStorageDirectory);
                return true;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"[LokmaciDirector] AI profile save failed: {exception.Message}", this);
                return false;
            }
        }

        private void OnEnable()
        {
            ResetTrace();
            if (persistProfile)
            {
                // Keep reads and writes on the path selected for this activation.
                profileStorageDirectory = Path.GetFullPath(AIProfileSession.DefaultStorageDirectory);
                if (useSessionProfile)
                    activeProfile = AIProfileSession.SelectedProfile;
                AIProfileSession.LoadIntoPolicy(activeProfile, policy, profileStorageDirectory);
            }

            player.RunReset += ResetRun;
            player.Died += OnPlayerDied;
            spawnAt = clock.ElapsedTime + initialDelay;
        }

        private void OnDisable()
        {
            player.RunReset -= ResetRun;
            player.Died -= OnPlayerDied;
            RemoveActive();
            RemoveDeathVisual();
            SaveProfile();
        }

        private void Update()
        {
            if (deathVisual != null && clock.ElapsedTime >= deathVisualEndsAt)
                RemoveDeathVisual();
            if (clock.DeltaTime <= 0f || !player.Current.IsAlive || Active != null || clock.ElapsedTime < spawnAt)
                return;

            var bounds = Rect.MinMaxRect(westWall.bounds.max.x + .55f, southWall.bounds.max.z + .55f,
                eastWall.bounds.min.x - .55f, northWall.bounds.min.z - .55f);
            Vector3 start = transform.position;
            if ((start - player.transform.position).sqrMagnitude < 16f)
                start = new Vector3(2f * bounds.center.x - start.x, start.y, 2f * bounds.center.y - start.z);

            RemoveDeathVisual();
            Active = Instantiate(prefab, start, Quaternion.identity, transform).GetComponent<LokmaciEnemy>();
            Active.Initialize(player, clock, bounds, policy, random, reactions);
            Active.Defeated += OnDefeated;
            Active.AttackResolved += OnAttackResolved;
            Active.AttackSelected += OnAttackSelected;
        }

        private void OnPlayerDied()
        {
            // A lethal contact resolves the attack and its terminal update before checkpointing.
            if (Active != null && Active.IsApplyingDamage)
                return;

            Active?.CancelAttack();
            SaveProfile();
        }

        private void OnAttackResolved(AttackResolution resolution)
        {
            if (history.Count == 5)
                history.Dequeue();
            history.Enqueue(resolution);
            if (resolution.Outcome == AttackOutcome.Hit)
                HitCount++;
            if (resolution.Outcome == AttackOutcome.Missed)
                MissCount++;
            if (resolution.Outcome == AttackOutcome.Hit && !player.Current.IsAlive)
                SaveProfile();
        }

        private void OnAttackSelected(AttackDecision decision) => LastDecision = decision;

        private void ResetTrace()
        {
            LastDecision = null;
            history.Clear();
            HitCount = MissCount = 0;
        }

        private void OnDefeated()
        {
            if (Active == null)
                return;
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                var foodDirector = root.GetComponentInChildren<FoodSpawnDirector>();
                if (foodDirector == null)
                    continue;
                foodDirector.TryAwardPoints(DefeatPoints);
                break;
            }
            spawnAt = clock.ElapsedTime + respawnDelay;
            deathVisual = Active.Presentation;
            if (deathVisual != null)
            {
                deathVisual.transform.SetParent(transform, true);
                deathVisualEndsAt = clock.ElapsedTime + LokmaciAnimation.DeathSeconds;
            }
            RemoveActive();
            SaveProfile();
        }

        private void ResetRun()
        {
            RemoveActive();
            ResetTrace();
            RemoveDeathVisual();
            reactions.Clear();
            spawnAt = clock.ElapsedTime + initialDelay;
            SaveProfile();
        }

        private void RemoveActive()
        {
            if (Active == null)
                return;
            LokmaciEnemy previous = Active;
            Active = null;
            previous.Defeated -= OnDefeated;
            previous.AttackResolved -= OnAttackResolved;
            previous.AttackSelected -= OnAttackSelected;
            previous.gameObject.SetActive(false);
            Destroy(previous.gameObject);
        }

        private void RemoveDeathVisual()
        {
            if (deathVisual == null)
                return;
            deathVisual.gameObject.SetActive(false);
            Destroy(deathVisual.gameObject);
            deathVisual = null;
        }
    }
}
