using System.Collections;
using System.Linq;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace DontFeedTheBeast.Tests
{
    public sealed class StageThreeFoodTests
    {
        private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";
        private Scene scene;
        private FoodSpawnDirector director;
        private PlayerStats stats;
        private GameClock clock;
        private GameplayHud hud;
        private float previousCaptureDelta;
        private GameObject blocker;

        [UnitySetUp]
        public IEnumerator OpenScene()
        {
            previousCaptureDelta = Time.captureDeltaTime;
            yield return SceneManager.LoadSceneAsync(ScenePath, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(ScenePath);
            var roots = scene.GetRootGameObjects();
            roots.Select(root => root.GetComponent<LokmaciDirector>()).Single(item => item != null).enabled = false;
            director = roots.Select(root => root.GetComponent<FoodSpawnDirector>()).Single(item => item != null);
            stats = roots.Select(root => root.GetComponent<PlayerStats>()).Single(item => item != null);
            clock = roots.Select(root => root.GetComponent<GameClock>()).Single(item => item != null);
            hud = roots.Select(root => root.GetComponent<GameplayHud>()).Single(item => item != null);
            roots.Select(root => root.GetComponent<DontFeedTheBeast.World.IsometricFollowCamera>())
                .Single(item => item != null).SkipIntroduction(includeFutureRuns: true);
            director.SetSpawnSeed(7013);
            stats.ResetForRun();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator CloseScene()
        {
            Time.captureDeltaTime = previousCaptureDelta;
            if (clock != null)
                clock.Resume();
            if (blocker != null)
                Object.Destroy(blocker);
            if (scene.IsValid() && scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator SevenFoodsSpawnOnClearFloorAtSeparatedPositions()
        {
            Assert.That(director.ActiveFoods.Count, Is.EqualTo(7));
            Assert.That(director.ActiveFoods.Select(food => food.Definition.Id).Distinct().Count(), Is.EqualTo(7));
            Assert.That(director.ActiveFoods.Where(food => food.Definition.Rarity == FoodRarity.Common)
                    .Select(food => food.Definition.Id), Is.EquivalentTo(new[] { "bread", "salad" }));
            Assert.That(director.ActiveFoods.Where(food => food.Definition.Rarity == FoodRarity.Uncommon)
                    .Select(food => food.Definition.Id), Is.EquivalentTo(new[] { "lentil-soup", "hamburger", "pizza" }));
            Assert.That(director.ActiveFoods.Where(food => food.Definition.Rarity == FoodRarity.Rare)
                    .Select(food => food.Definition.Id), Is.EquivalentTo(new[] { "adana", "iskender" }));
            for (int i = 0; i < director.ActiveFoods.Count; i++)
            {
                Vector3 p = director.ActiveFoods[i].Position;
                Assert.That(Mathf.Abs(p.x), Is.LessThan(19.36f));
                Assert.That(Mathf.Abs(p.z), Is.LessThan(16.36f));
                Assert.That(HorizontalDistance(p, stats.transform.position), Is.GreaterThanOrEqualTo(2f));
                Assert.That(Physics.Raycast(p + Vector3.up, Vector3.down, out var hit, 1.1f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore), Is.True);
                Assert.That(hit.collider.name, Is.EqualTo("Limestone Foundation"));
                Assert.That(hit.point.y, Is.EqualTo(p.y).Within(0.01));
                Assert.That(Physics.CheckCapsule(p + Vector3.up * .72f, p + Vector3.up * 1.30f, .65f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore), Is.False);
                for (int j = 0; j < i; j++)
                    Assert.That(HorizontalDistance(p, director.ActiveFoods[j].Position),
                        Is.GreaterThanOrEqualTo(2.2f));
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator RepeatingTheSeedReproducesLayoutUntilAnObstacleBlocksACandidate()
        {
            Vector3[] firstLayout = director.ActiveFoods.Select(food => food.Position).ToArray();
            director.SetSpawnSeed(7013);
            stats.ResetForRun();
            yield return null;
            Assert.That(director.ActiveFoods.Select(food => food.Position), Is.EqualTo(firstLayout));

            Vector3 blocked = firstLayout[0];
            blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.transform.position = blocked + Vector3.up * .65f;
            blocker.transform.localScale = Vector3.one * 1.3f;
            Physics.SyncTransforms();
            director.SetSpawnSeed(7013);
            stats.ResetForRun();
            yield return null;

            Assert.That(director.ActiveFoods.Count, Is.EqualTo(director.ActiveLimit));
            Assert.That(director.ActiveFoods.Any(food => food.Position == blocked), Is.False);

            Vector3[] blockedLayout = director.ActiveFoods.Select(food => food.Position).ToArray();
            stats.ResetForRun();
            yield return null;
            Assert.That(director.ActiveFoods.Select(food => food.Position), Is.Not.EqualTo(blockedLayout));
        }

        [UnityTest]
        public IEnumerator ContactAwardsResourcesAndHudScoreOnceAndResetClearsTheRun()
        {
            FoodInstance food = director.ActiveFoods.Single(item => item.Definition.Id == "salad");
            Assert.That(director.TryCollect(food), Is.False, "Food is out of reach from spawn.");
            stats.ApplyResourceDelta(hunger: 32, energy: -48);
            var before = stats.Current;
            stats.transform.position = food.Position;
            Physics.SyncTransforms();
            yield return null;

            Assert.That(director.ActiveFoods.Contains(food), Is.False);
            Assert.That(director.RunScore, Is.EqualTo(food.Definition.Points));
            Assert.That(stats.Current.WeightKg, Is.EqualTo(before.WeightKg + food.Definition.WeightGain).Within(.03));
            Assert.That(stats.Current.Hunger, Is.EqualTo(before.Hunger - food.Definition.HungerRelief).Within(.3));
            Assert.That(stats.Current.Energy, Is.EqualTo(before.Energy + food.Definition.EnergyDelta).Within(.75));
            Assert.That(director.TryCollect(food), Is.False);
            Assert.That(director.RunScore, Is.EqualTo(food.Definition.Points));
            yield return null; // GameplayHud reads the score in LateUpdate.
            Assert.That(hud.GetComponentsInChildren<Text>().Single(item => item.name == "ScoreValue").text,
                Is.EqualTo("20"));

            stats.transform.position = Vector3.zero;
            Physics.SyncTransforms();
            stats.ResetForRun();
            Assert.That(director.ActiveFoods, Is.Empty);
            Assert.That(director.RunScore, Is.Zero);
            yield return null;
            Assert.That(director.ActiveFoods.Count, Is.EqualTo(7));
            Assert.That(hud.GetComponentsInChildren<Text>().Single(item => item.name == "ScoreValue").text,
                Is.EqualTo("0"));
        }

        [UnityTest]
        public IEnumerator BonusUsesTheRunScoreAndCannotBeAwardedWhilePaused()
        {
            Assert.That(director.TryAwardPoints(20), Is.True);
            yield return null;
            Assert.That(director.RunScore, Is.EqualTo(20));
            Assert.That(hud.GetComponentsInChildren<Text>().Single(item => item.name == "ScoreValue").text,
                Is.EqualTo("20"));

            clock.Pause();
            Assert.That(director.TryAwardPoints(20), Is.False);
            Assert.That(director.RunScore, Is.EqualTo(20));
            clock.Resume();

            stats.ResetForRun();
            Assert.That(director.RunScore, Is.Zero);
            yield return null;
            Assert.That(hud.GetComponentsInChildren<Text>().Single(item => item.name == "ScoreValue").text,
                Is.EqualTo("0"));
        }

        [UnityTest]
        public IEnumerator WarningAndDespawnUseOnlyUnpausedGameTime()
        {
            Time.captureDeltaTime = 0.1f;
            FoodInstance food = director.ActiveFoods.Single(item => item.Definition.Id == "iskender");
            Assert.That(food.WarningVisible, Is.False);
            for (int frame = 0; frame < 250 && !food.WarningVisible; frame++)
                yield return null;

            Assert.That(food.WarningVisible, Is.True);
            clock.Pause();
            double frozen = clock.ElapsedTime;
            yield return new WaitForSecondsRealtime(.2f);
            Assert.That(clock.ElapsedTime, Is.EqualTo(frozen));
            Assert.That(director.ActiveFoods.Contains(food), Is.True);
            Assert.That(food.WarningVisible, Is.True);
            clock.Resume();

            for (int frame = 0; frame < 65 && director.ActiveFoods.Contains(food); frame++)
                yield return null;

            Assert.That(director.ActiveFoods.Contains(food), Is.False);
            Assert.That(food.Lifetime.IsCollected, Is.False);
            Assert.That(director.RunScore, Is.Zero);
            Assert.That(director.ActiveFoods.Count, Is.LessThanOrEqualTo(director.ActiveLimit));
        }

        private static float HorizontalDistance(Vector3 first, Vector3 second) =>
            Vector2.Distance(new Vector2(first.x, first.z), new Vector2(second.x, second.z));
    }
}
