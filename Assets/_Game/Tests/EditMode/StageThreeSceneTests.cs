using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DontFeedTheBeast.Tests
{
    public sealed class StageThreeSceneTests
    {
        private const string Foods = "Assets/_Game/Config/Foods/";
        private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";

        [TestCase("bread", "Ekmek", 10, 1.8f, 11, 0, 32)]
        [TestCase("salad", "Salata", 20, 0.4f, 22, 3, 32)]
        [TestCase("lentil-soup", "Mercimek Çorbası", 40, 1.2f, 26, 2, 30)]
        [TestCase("hamburger", "Hamburger", 65, 5.5f, 27, 0, 28)]
        [TestCase("pizza", "Pizza", 75, 7f, 31, -2, 30)]
        [TestCase("adana", "Adana Kebap", 75, 5f, 32, 6, 24)]
        [TestCase("iskender", "İskender Kebap", 95, 7f, 38, 3, 24)]
        public void FoodAssetContainsThePublishedGddValues(string id, string label, int score, float weight,
            int hunger, int energy, int lifetime)
        {
            var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(Foods + id + ".asset");
            Assert.That(asset, Is.Not.Null);
            using var config = new SerializedObject(asset);
            Assert.That(config.FindProperty("id").stringValue, Is.EqualTo(id));
            Assert.That(config.FindProperty("displayName").stringValue, Is.EqualTo(label));
            Assert.That(config.FindProperty("points").intValue, Is.EqualTo(score));
            Assert.That(config.FindProperty("weightGain").floatValue, Is.EqualTo(weight));
            Assert.That(config.FindProperty("hungerRelief").floatValue, Is.EqualTo(hunger));
            Assert.That(config.FindProperty("energyDelta").floatValue, Is.EqualTo(energy));
            Assert.That(config.FindProperty("lifetime").floatValue, Is.EqualTo(lifetime));
            var prefab = config.FindProperty("model").objectReferenceValue as GameObject;
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.GetComponentsInChildren<MeshRenderer>().Length, Is.GreaterThan(2));
            Assert.That(prefab.GetComponentsInChildren<Collider>(), Is.Empty);
        }

        [Test]
        public void ExpandedArenaBindsRandomSpawningToTheActualWallsAndFloor()
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool opened = !scene.isLoaded;
            if (opened)
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                GameObject[] roots = scene.GetRootGameObjects();
                Transform arena = roots.Single(root => root.name == "Arena").transform;
                Transform walls = arena.Find("Boundary Walls");
                Physics.SyncTransforms();
                var west = walls.Find("West Wall/Wall Body").GetComponent<BoxCollider>();
                var east = walls.Find("East Wall/Wall Body").GetComponent<BoxCollider>();
                var south = walls.Find("South Wall/Wall Body").GetComponent<BoxCollider>();
                var north = walls.Find("North Wall/Wall Body").GetComponent<BoxCollider>();
                var floor = arena.Find("Floor/Limestone Foundation").GetComponent<BoxCollider>();
                Assert.That(east.bounds.min.x - west.bounds.max.x, Is.EqualTo(40f).Within(0.01f));
                Assert.That(north.bounds.min.z - south.bounds.max.z, Is.EqualTo(34f).Within(0.01f));
                Assert.That(floor.bounds.max.y, Is.EqualTo(0f).Within(0.01f));
                Assert.That(floor.bounds.min.x, Is.LessThan(west.bounds.max.x));
                Assert.That(floor.bounds.max.x, Is.GreaterThan(east.bounds.min.x));
                Assert.That(floor.bounds.min.z, Is.LessThan(south.bounds.max.z));
                Assert.That(floor.bounds.max.z, Is.GreaterThan(north.bounds.min.z));

                Component director = roots.Single(root => root.name == "Festival Food Spawns").GetComponent("FoodSpawnDirector");
                using var settings = new SerializedObject(director);
                Assert.That(settings.FindProperty("spawnPoints"), Is.Null);
                Assert.That(settings.FindProperty("playableFloor").objectReferenceValue, Is.SameAs(floor));
                Assert.That(settings.FindProperty("westWall").objectReferenceValue, Is.SameAs(west));
                Assert.That(settings.FindProperty("eastWall").objectReferenceValue, Is.SameAs(east));
                Assert.That(settings.FindProperty("southWall").objectReferenceValue, Is.SameAs(south));
                Assert.That(settings.FindProperty("northWall").objectReferenceValue, Is.SameAs(north));
            }
            finally
            {
                if (opened)
                    EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void GameplayBindsStadiumAndFoodToItsOriginalSystems()
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool opened = !scene.isLoaded;
            if (opened)
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                GameObject[] roots = scene.GetRootGameObjects();
                GameObject stadium = roots.Single(root => root.name == "FestivalColiseum");
                Assert.That(stadium.transform.childCount, Is.GreaterThanOrEqualTo(4));
                Assert.That(stadium.GetComponentsInChildren<Collider>(), Is.Empty,
                    "The decoration must not change traversable space.");

                var director = roots.Single(root => root.name == "Festival Food Spawns")
                    .GetComponent("FoodSpawnDirector");
                Assert.That(director, Is.Not.Null);
                using var config = new SerializedObject(director);
                SerializedProperty catalog = config.FindProperty("catalog");
                Assert.That(catalog.arraySize, Is.EqualTo(7));
                Assert.That(Enumerable.Range(0, catalog.arraySize)
                    .Select(i => catalog.GetArrayElementAtIndex(i).objectReferenceValue)
                    .Where(item => item != null).Distinct().Count(), Is.EqualTo(7));
                Assert.That(config.FindProperty("activeLimit").intValue, Is.EqualTo(7));
                foreach (string name in new[] { "player", "clock", "hud", "expiryMarker" })
                    Assert.That(config.FindProperty(name).objectReferenceValue, Is.Not.Null, name);
            }
            finally
            {
                if (opened)
                    EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
