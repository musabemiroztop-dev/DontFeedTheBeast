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

        [SerializeField] private PlayerStats player;
        [SerializeField] private GameClock clock;
        [SerializeField] private GameplayHud hud;
        [SerializeField] private FoodDefinition[] catalog;
        [SerializeField] private Vector3[] spawnPoints;
        [SerializeField] private GameObject expiryMarker;
        [SerializeField, Min(1)] private int activeLimit = 7;

        private readonly List<FoodInstance> active = new();
        private int nextPoint;
        private int nextFood;
        private int runGeneration;
        private double nextSpawnAt;
        private bool fillAtStart;
        private bool collecting;

        public IReadOnlyList<FoodDefinition> Catalog => catalog;
        public IReadOnlyList<FoodInstance> ActiveFoods => active;
        public int ActiveLimit => activeLimit;
        public int RunScore { get; private set; }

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
                    RunScore = (int)System.Math.Min(int.MaxValue, (long)RunScore + item.Points);
                    hud.SetScore(RunScore);
                }

                return true;
            }
            finally
            {
                collecting = false;
            }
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
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                int index = nextPoint;
                nextPoint = (nextPoint + 1) % spawnPoints.Length;
                Vector3 point = transform.TransformPoint(spawnPoints[index]);

                if (active.Exists(food => food.SpawnIndex == index) || !IsClearGround(point))
                    continue;

                FoodDefinition definition = catalog[nextFood];
                nextFood = (nextFood + 1) % catalog.Length;
                GameObject view = Instantiate(definition.Model, point, Quaternion.identity, transform);
                view.name = definition.DisplayName;
                GameObject marker = Instantiate(expiryMarker, view.transform);
                marker.SetActive(false);
                active.Add(new FoodInstance(definition, view, marker, index, now, WarningDuration));
                return true;
            }

            return false;
        }

        private static bool IsClearGround(Vector3 point)
        {
            const int layers = Physics.DefaultRaycastLayers;
            return Physics.Raycast(point + Vector3.up * 0.95f, Vector3.down, out RaycastHit floor,
                       1.2f, layers, QueryTriggerInteraction.Ignore) &&
                   floor.normal.y >= 0.9f && Mathf.Abs(floor.point.y - point.y) <= 0.15f &&
                   !Physics.CheckCapsule(point + Vector3.up * 0.6f, point + Vector3.up * 1.25f,
                       0.52f, layers, QueryTriggerInteraction.Ignore);
        }

        private void ResetForRun()
        {
            runGeneration++;
            ClearFoods();
            RunScore = 0;
            hud.SetScore(RunScore);
            nextPoint = 0;
            nextFood = 0;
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
