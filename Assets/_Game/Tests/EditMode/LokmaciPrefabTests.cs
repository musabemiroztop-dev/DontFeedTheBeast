using System.Linq;
using DontFeedTheBeast.Enemy;
using NUnit.Framework;
using UnityEditor;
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
            Assert.That(prefab.transform.Find("Lokmacı Model").GetComponentsInChildren<MeshRenderer>().Length,
                Is.GreaterThan(10));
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
