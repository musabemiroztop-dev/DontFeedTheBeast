using System.Linq;
using DontFeedTheBeast.Enemy;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace DontFeedTheBeast.Tests
{
    public sealed class LokmaciPrefabTests
    {
        [Test]
        public void PrefabHasVisibleModelAudioDistinctWarningsAndDisabledDashTrigger()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Enemies/Lokmaci.prefab");
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.GetComponent<LokmaciEnemy>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<CharacterController>().radius, Is.GreaterThan(0f));
            Assert.That(prefab.GetComponent<AudioSource>(), Is.Not.Null);
            Assert.That(prefab.transform.Find("Lokmacı Model").gameObject.activeSelf, Is.False);
            var visual = prefab.GetComponentsInChildren<LokmaciAnimation>().Single();
            var animator = visual.GetComponent<Animator>();
            Assert.That(animator.applyRootMotion, Is.False);
            Assert.That(visual.GetComponentsInChildren<Collider>(true), Is.Empty);
            var skin = visual.GetComponentsInChildren<SkinnedMeshRenderer>().Single();
            Assert.That(skin.bones.Length, Is.GreaterThan(1));
            Assert.That(skin.sharedMesh.vertexCount, Is.GreaterThan(1000));
            Assert.That(skin.sharedMaterials.All(material => material.shader.name == "Universal Render Pipeline/Lit"), Is.True);
            var controller = (AnimatorController)animator.runtimeAnimatorController;
            var states = controller.layers[0].stateMachine;
            Assert.That(states.defaultState.name, Is.EqualTo("Idle"));
            Assert.That(states.states.Select(child => child.state.name), Is.EquivalentTo(
                new[] { "Idle", "Walk", "Throw", "Bomb", "ChargeReady", "Charge", "Hit", "Death" }));
            Assert.That(states.states.All(child => child.state.motion is AnimationClip clip
                && clip.length > 0f && clip.events.Length == 0), Is.True);
            foreach (string warning in new[] { "A1 Aim Warning", "A2 Blast Warning", "A3 Charge Warning" })
            {
                var child = prefab.transform.Find(warning);
                Assert.That(child, Is.Not.Null, warning);
                Assert.That(child.gameObject.activeSelf, Is.False, warning);
                Assert.That(child.GetComponentsInChildren<Renderer>(true).Any(), Is.True, warning);
            }
            BoxCollider hitbox = prefab.transform.Find("A3 Active Hitbox").GetComponent<BoxCollider>();
            Assert.That(hitbox.isTrigger, Is.True);
            Assert.That(hitbox.enabled, Is.False);
            Assert.That(hitbox.size.z, Is.GreaterThan(0f));
        }
    }
}
