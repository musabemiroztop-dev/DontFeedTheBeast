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
    }
}
