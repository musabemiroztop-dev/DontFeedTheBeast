using System.Collections.Generic;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.UI;
using UnityEngine;

namespace DontFeedTheBeast.Food
{
    [DisallowMultipleComponent]
    public sealed class FoodSpawnDirector : MonoBehaviour
    {
        private const float WarningDuration = 4f;
        private const float PickupRadius = 1.05f;
        private const float RespawnDelay = 1.6f;
        private const float SpawnClearanceRadius = 0.65f;
        private const float MinimumPlayerDistance = 2f;
        private const float MinimumFoodDistance = 2.2f;

        [SerializeField] private PlayerStats player;
        [SerializeField] private GameClock clock;
        [SerializeField] private GameplayHud hud;
        [SerializeField] private FoodDefinition[] catalog;
        [SerializeField] private BoxCollider playableFloor;
        [SerializeField] private BoxCollider westWall;
        [SerializeField] private BoxCollider eastWall;
        [SerializeField] private BoxCollider southWall;
        [SerializeField] private BoxCollider northWall;
        [SerializeField] private GameObject expiryMarker;
        [SerializeField, Min(1)] private int activeLimit = 7;

        private readonly List<FoodInstance> active = new();
        private System.Random spawnRandom = new();
        private int nextOpeningFood;
        private int runGeneration;
        private double nextSpawnAt;
        private bool fillAtStart;
        private bool collecting;

        public IReadOnlyList<FoodDefinition> Catalog => catalog;
        public IReadOnlyList<FoodInstance> ActiveFoods => active;
        public int ActiveLimit => activeLimit;
        public int RunScore { get; private set; }
        public event System.Action FoodCollected;

        // Set before a run reset to replay a layout in a test or a seeded run.
        public void SetSpawnSeed(int seed) => spawnRandom = new System.Random(seed);

        private void OnEnable()
        {
            player.RunReset += ResetForRun;
            ResetForRun();
        }

        private void OnDisable()
        {
            player.RunReset -= ResetForRun;
            ClearFoods();
        }

        private void Update()
        {
            if (!player.Current.IsAlive || clock.IsPaused || clock.DeltaTime <= 0f)
                return;

            double now = clock.ElapsedTime;
            int generation = runGeneration;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                FoodInstance food = active[i];
                if (food.Lifetime.IsExpired(now))
                {
                    RemoveFood(i);
                }
                else if (CanReachPickup(food.Position))
                {
                    TryCollect(food);
                    if (generation != runGeneration || !isActiveAndEnabled)
                        return;
                }
                else
                {
                    bool warning = food.Lifetime.IsWarning(now);
                    if (warning != food.WarningVisible)
                        food.Warning.SetActive(warning);
                }
            }

            if (now < nextSpawnAt || active.Count >= activeLimit)
                return;

            int allowedSpawns = fillAtStart ? activeLimit - active.Count : 1;
            for (int i = 0; i < allowedSpawns; i++)
            {
                if (!TrySpawn(now))
                    break;
            }

            fillAtStart = false;
            nextSpawnAt = now + RespawnDelay;
        }

        // Collection is bound to this run and to actual player contact.
        public bool TryCollect(FoodInstance food)
        {
            int index = active.IndexOf(food);
            if (collecting || !isActiveAndEnabled || index < 0 || clock.IsPaused || Time.timeScale <= 0f ||
                !player.Current.IsAlive || !CanReachPickup(food.Position) ||
                !food.Lifetime.TryCollect(clock.ElapsedTime))
                return false;

            int generation = runGeneration;
            FoodDefinition item = food.Definition;
            collecting = true;
            try
            {
                RemoveFood(index);
                if (!player.ApplyResourceDelta(item.WeightGain, -item.HungerRelief, item.EnergyDelta))
                    return false;

                if (generation == runGeneration)
                {
                    AddPoints(item.Points);
                    FoodCollected?.Invoke();
                }

                return true;
            }
            finally
            {
                collecting = false;
            }
        }

        public bool TryAwardPoints(int points)
        {
            if (points <= 0 || !isActiveAndEnabled || clock.DeltaTime <= 0f || !player.Current.IsAlive)
                return false;

            AddPoints(points);
            return true;
        }

        private void AddPoints(int points)
        {
            RunScore = (int)System.Math.Min(int.MaxValue, (long)RunScore + points);
            hud.SetScore(RunScore);
        }

        private bool CanReachPickup(Vector3 position)
        {
            Vector3 feet = player.transform.position;
            Vector3 offset = position - feet;
            if (Mathf.Abs(offset.y) > 0.75f ||
                new Vector2(offset.x, offset.z).sqrMagnitude > PickupRadius * PickupRadius)
                return false;

            Vector3 chest = Vector3.up * 0.45f;
            return !Physics.Linecast(feet + chest, position + chest, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
        }

        private bool TrySpawn(double now)
        {
            if (playableFloor == null || westWall == null || eastWall == null ||
                southWall == null || northWall == null || catalog == null || catalog.Length == 0)
                return false;

            float floorHeight = playableFloor.bounds.max.y;
            if (!FoodSpawnSampler.TryFind(spawnRandom,
                    westWall.bounds.max.x + SpawnClearanceRadius, eastWall.bounds.min.x - SpawnClearanceRadius,
                    southWall.bounds.max.z + SpawnClearanceRadius, northWall.bounds.min.z - SpawnClearanceRadius,
                    candidate => IsSpawnLocationAvailable(new Vector3(candidate.X, floorHeight, candidate.Z)),
                    out var sample))
                return false;

            Vector3 point = new(sample.X, floorHeight, sample.Z);
            // Give each configured food one opening slot, then apply its rarity on replacements.
            FoodDefinition definition = nextOpeningFood < catalog.Length
                ? catalog[nextOpeningFood++]
                : FoodSpawnSampler.PickByRarity(spawnRandom, catalog, static food => food.Rarity);
            GameObject view = Instantiate(definition.Model, point, Quaternion.identity, transform);
            view.name = definition.DisplayName;
            GameObject marker = Instantiate(expiryMarker, view.transform);
            marker.SetActive(false);
            active.Add(new FoodInstance(definition, view, marker, now, WarningDuration));
            return true;
        }

        private bool IsSpawnLocationAvailable(Vector3 point)
        {
            if (IsTooClose(point, player.transform.position, MinimumPlayerDistance))
                return false;

            foreach (FoodInstance food in active)
                if (IsTooClose(point, food.Position, MinimumFoodDistance))
                    return false;

            return IsClearGround(point);
        }

        private static bool IsTooClose(Vector3 first, Vector3 second, float distance)
        {
            Vector2 offset = new(first.x - second.x, first.z - second.z);
            return offset.sqrMagnitude < distance * distance;
        }

        private bool IsClearGround(Vector3 point)
        {
            const int layers = Physics.DefaultRaycastLayers;
            return Physics.Raycast(point + Vector3.up * 0.95f, Vector3.down, out RaycastHit floor,
                       1.2f, layers, QueryTriggerInteraction.Ignore) &&
                   floor.collider == playableFloor && floor.normal.y >= 0.9f &&
                   !Physics.CheckCapsule(point + Vector3.up * 0.72f, point + Vector3.up * 1.30f,
                       SpawnClearanceRadius, layers, QueryTriggerInteraction.Ignore);
        }

        private void ResetForRun()
        {
            runGeneration++;
            ClearFoods();
            RunScore = 0;
            hud.SetScore(RunScore);
            nextOpeningFood = 0;
            nextSpawnAt = clock.ElapsedTime;
            fillAtStart = true;
        }

        private void ClearFoods()
        {
            for (int i = active.Count - 1; i >= 0; i--)
                RemoveFood(i);
        }

        private void RemoveFood(int index)
        {
            var view = active[index].View;
            active.RemoveAt(index);
            view.SetActive(false);
            Destroy(view);
        }
    }
}
