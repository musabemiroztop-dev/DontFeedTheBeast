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
                Assert.That(config.FindProperty("spawnPoints").arraySize, Is.GreaterThan(7));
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
