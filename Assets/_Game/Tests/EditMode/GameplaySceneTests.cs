using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DontFeedTheBeast.Tests
{
    public sealed class GameplaySceneTests
    {
        private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";

        [Test]
        public void MainMenuStartsTheBuildAndGameplayIsTheSecondEnabledScene()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath), Is.Not.Null);
            var enabled = System.Array.FindAll(EditorBuildSettings.scenes, scene => scene.enabled);
            Assert.That(enabled.Length, Is.GreaterThanOrEqualTo(2));
            Assert.That(enabled[0].path, Is.EqualTo("Assets/_Game/Scenes/MainMenu.unity"));
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(enabled[0].path), Is.Not.Null);
            Assert.That(enabled[1].path, Is.EqualTo(ScenePath));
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

        [TestCase("shoulderBash", 6f, 1.2f, 1, 1.85f, 2.5f, 0f)]
        [TestCase("bellySlam", 24f, 5f, 3, 2.45f, 0f, 0.8f)]
        [TestCase("shockwave", 36f, 9f, 2, 3.65f, 5f, 0f)]
        public void PlayerPrefabSerializesEachAttackWithOriginalDefaults(string attack, float energy,
            float cooldown, int damage, float range, float knockback, float stun)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab");
            using var abilities = new SerializedObject(prefab.GetComponent("PlayerAbilities"));
            SerializedProperty settings = abilities.FindProperty(attack);
            Assert.That(settings, Is.Not.Null);
            Assert.That(settings.FindPropertyRelative("energyCost").floatValue, Is.EqualTo(energy));
            Assert.That(settings.FindPropertyRelative("cooldownSeconds").floatValue, Is.EqualTo(cooldown));
            Assert.That(settings.FindPropertyRelative("damage").intValue, Is.EqualTo(damage));
            Assert.That(settings.FindPropertyRelative("range").floatValue, Is.EqualTo(range));
            Assert.That(settings.FindPropertyRelative("knockback").floatValue, Is.EqualTo(knockback));
            Assert.That(settings.FindPropertyRelative("stunSeconds").floatValue, Is.EqualTo(stun));
        }

        [Test]
        public void GameplayAbilitiesInheritPlayerPrefabAndReferenceSceneClock()
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedHere = !scene.isLoaded;
            if (openedHere)
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);

            try
            {
                GameObject[] roots = scene.GetRootGameObjects();
                var player = System.Array.Find(roots, root => root.GetComponent("PlayerAbilities") != null);
                var clockRoot = System.Array.Find(roots, root => root.GetComponent("GameClock") != null);
                Assert.That(player, Is.Not.Null);
                Assert.That(clockRoot, Is.Not.Null);

                Component abilities = player.GetComponent("PlayerAbilities");
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab");
                Assert.That(PrefabUtility.GetCorrespondingObjectFromSource(abilities),
                    Is.EqualTo(prefab.GetComponent("PlayerAbilities")));

                using var serialized = new SerializedObject(abilities);
                Assert.That(serialized.FindProperty("gameClock").objectReferenceValue,
                    Is.EqualTo(clockRoot.GetComponent("GameClock")));
                Assert.That(serialized.FindProperty("inputActions").objectReferenceValue, Is.Not.Null);
            }
            finally
            {
                if (openedHere)
                    EditorSceneManager.CloseScene(scene, true);
            }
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
