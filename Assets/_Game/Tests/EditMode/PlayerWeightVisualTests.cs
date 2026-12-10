using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DontFeedTheBeast.Tests
{
    public sealed class PlayerWeightVisualTests
    {
        [Test]
        public void IncreasesWithinEveryWeightBandAndBeyondTheLargestSample()
        {
            double[] weights = { 10d, 16d, 26d, 36d, 60d, 80d, 120d, 220d, 320d, 500d, 1000d, 2000d };
            for (int index = 1; index < weights.Length; index++)
            {
                double previous = Evaluate(weights[index - 1]);
                double current = Evaluate(weights[index]);
                Assert.That(current - previous, Is.GreaterThan(0.015d),
                    $"The silhouette should visibly grow between {weights[index - 1]} and {weights[index]} kg.");
            }
        }

        [TestCase(40d)]
        [TestCase(80d)]
        [TestCase(320d)]
        public void FormThresholdsHaveNoSizeJump(double threshold)
        {
            double before = Evaluate(threshold - 0.01d);
            double after = Evaluate(threshold + 0.01d);
            Assert.That(after - before, Is.InRange(0.000001d, 0.001d));
        }

        [Test]
        public void GrowthTapersAtHighWeightAndStaysBounded()
        {
            double earlyGain = Evaluate(90d) - Evaluate(40d);
            double lateGain = Evaluate(1050d) - Evaluate(1000d);
            Assert.That(lateGain, Is.GreaterThan(0d).And.LessThan(earlyGain));
            Assert.That(Evaluate(1000000d), Is.GreaterThan(Evaluate(2000d)).And.LessThan(1d));
        }

        [Test]
        public void PlayerPrefabKeepsVisualAndCollisionOnSeparateObjects()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab");
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.transform.Find("Replaceable Player Visual").gameObject.activeSelf, Is.False);
            var visual = prefab.transform.Find("Chef");
            Assert.That(visual, Is.Not.Null);
            Assert.That(visual.GetComponent("ChefWeightVisual"), Is.Not.Null);
            Assert.That(prefab.GetComponentsInChildren<Animator>(), Has.Length.EqualTo(1));
            Assert.That(visual.GetComponentsInChildren<Collider>(true), Is.Empty);
            Assert.That(prefab.GetComponent<CharacterController>(), Is.Not.Null);
        }

        private static double Evaluate(double weight)
        {
            // Keep this test assembly independent of runtime assembly references.
            var curve = Type.GetType("DontFeedTheBeast.Player.WeightVisualCurve, DontFeedTheBeast.Gameplay");
            Assert.That(curve, Is.Not.Null, "The visual growth curve is missing.");
            MethodInfo evaluate = curve.GetMethod("Evaluate", BindingFlags.Public | BindingFlags.Static);
            Assert.That(evaluate, Is.Not.Null);
            return (double)evaluate.Invoke(null, new object[] { weight });
        }
    }
}
