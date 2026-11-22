using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DontFeedTheBeast.Tests
{
    public sealed class GameplaySceneTests
    {
        private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";

        [Test]
        public void GameplayIsTheFirstEnabledBuildScene()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath), Is.Not.Null);
            Assert.That(System.Array.Find(EditorBuildSettings.scenes, scene => scene.enabled)?.path,
                Is.EqualTo(ScenePath));
        }

        [Test]
        public void PlayerPrefabHasACharacterController()
        {
            var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab");
            Assert.That(player, Is.Not.Null);
            Assert.That(player.GetComponent<CharacterController>(), Is.Not.Null);
        }

        [Test]
        public void PlayerPrefabIncludesDodge()
        {
            var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab");
            Assert.That(player, Is.Not.Null);
            Assert.That(player.GetComponent("PlayerDodge"), Is.Not.Null);
        }

        [Test]
        public void PlayerPrefabReferencesTheSharedStatsBalanceAsset()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab");
            var stats = prefab.GetComponent("PlayerStats");
            Assert.That(stats, Is.Not.Null);
            using var serialized = new SerializedObject(stats);
            var configuredBalance = serialized.FindProperty("balance").objectReferenceValue;
            var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(
                "Assets/_Game/Config/PlayerStatsBalance.asset");
            Assert.That(asset, Is.Not.Null);
            Assert.That(configuredBalance, Is.EqualTo(asset));
        }
    }
}
