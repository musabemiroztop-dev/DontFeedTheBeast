using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using UnityEngine;
using Random = System.Random;

namespace DontFeedTheBeast.Enemy
{
    [DisallowMultipleComponent]
    public sealed class LokmaciDirector : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private PlayerStats player;
        [SerializeField] private GameClock clock;
        [SerializeField] private BoxCollider westWall, eastWall, southWall, northWall;
        [SerializeField, Min(0f)] private float initialDelay = 8f;
        [SerializeField, Min(0f)] private float respawnDelay = 5f;

        private readonly QLearningPolicy policy = new QLearningPolicy();
        private readonly DodgeReactionHistory reactions = new DodgeReactionHistory();
        private readonly Random random = new Random();
        private double spawnAt;
        public LokmaciEnemy Active { get; private set; }

        private void OnEnable()
        {
            player.RunReset += ResetRun;
            spawnAt = clock.ElapsedTime + initialDelay;
        }

        private void OnDisable()
        {
            player.RunReset -= ResetRun;
            RemoveActive();
        }

        private void Update()
        {
            if (clock.DeltaTime <= 0f || !player.Current.IsAlive || Active != null || clock.ElapsedTime < spawnAt)
                return;

            var bounds = Rect.MinMaxRect(westWall.bounds.max.x + .55f, southWall.bounds.max.z + .55f,
                eastWall.bounds.min.x - .55f, northWall.bounds.min.z - .55f);
            Vector3 start = transform.position;
            if ((start - player.transform.position).sqrMagnitude < 16f)
                start = new Vector3(2f * bounds.center.x - start.x, start.y, 2f * bounds.center.y - start.z);

            Active = Instantiate(prefab, start, Quaternion.identity, transform).GetComponent<LokmaciEnemy>();
            Active.Initialize(player, clock, bounds, policy, random, reactions);
            Active.Defeated += OnDefeated;
        }

        private void OnDefeated()
        {
            spawnAt = clock.ElapsedTime + respawnDelay;
            RemoveActive();
        }

        private void ResetRun()
        {
            RemoveActive();
            reactions.Clear();
            spawnAt = clock.ElapsedTime + initialDelay;
        }

        private void RemoveActive()
        {
            if (Active == null)
                return;
            LokmaciEnemy previous = Active;
            Active = null;
            previous.Defeated -= OnDefeated;
            previous.gameObject.SetActive(false);
            Destroy(previous.gameObject);
        }
    }
}
