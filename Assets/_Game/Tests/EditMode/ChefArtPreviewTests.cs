using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DontFeedTheBeast.Tests
{
    public sealed class ChefArtPreviewTests
    {
        private const string ModelPath = "Assets/_Game/Art/Characters/Chef/Chef.fbx";

        [Test]
        public void ChefPrefabDeformsContinuouslyAndKeepsTheFootHeight()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Game/Prefabs/Characters/ChefPreview.prefab");
            Assert.That(prefab, Is.Not.Null);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            var mesh = new Mesh();
            try
            {
                var visual = instance.GetComponent("ChefWeightVisual");
                Assert.That(visual, Is.Not.Null);
                var setWeight = visual.GetType().GetMethod("SetWeight");
                var body = instance.GetComponentsInChildren<SkinnedMeshRenderer>().Single(renderer =>
                    renderer.name == "Chef Uniform");
                var boots = instance.GetComponentsInChildren<SkinnedMeshRenderer>().Single(renderer =>
                    renderer.name == "Chef Trousers & Boots");
                var gain = body.sharedMesh.GetBlendShapeIndex("WeightGain");
                var loss = body.sharedMesh.GetBlendShapeIndex("WeightLoss");
                float previous = float.NegativeInfinity;
                float? ground = null;
                foreach (float kg in new[] { 20f, 39.99f, 40f, 60f, 79.99f, 80f, 120f, 220f, 320f, 500f, 1000f, 2000f })
                {
                    setWeight.Invoke(visual, new object[] { kg });
                    float signedMorph = body.GetBlendShapeWeight(gain) - body.GetBlendShapeWeight(loss);
                    Assert.That(signedMorph, Is.GreaterThan(previous), $"{kg} kg");
                    if (kg == 40f || kg == 80f)
                        Assert.That(signedMorph - previous, Is.LessThan(.05f));
                    previous = signedMorph;

                    boots.BakeMesh(mesh);
                    float sole = mesh.vertices.Min(vertex => boots.transform.TransformPoint(vertex).y);
                    ground ??= sole;
                    Assert.That(sole, Is.EqualTo(ground.Value).Within(.001f), $"{kg} kg");
                }
            }
            finally
            {
                Object.DestroyImmediate(mesh);
                Object.DestroyImmediate(instance);
            }
        }
        [Test]
        public void ChefModelImportsASharedRigWithMorphTargetsAndTwoClips()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            Assert.That(model, Is.Not.Null, "Chef FBX is missing from the project.");
            var skinned = model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Assert.That(skinned.Length, Is.GreaterThanOrEqualTo(3));
            Assert.That(skinned.All(renderer => renderer.bones.Length > 0), Is.True);
            Assert.That(skinned.SelectMany(renderer =>
                Enumerable.Range(0, renderer.sharedMesh.blendShapeCount)
                    .Select(renderer.sharedMesh.GetBlendShapeName)),
                Does.Contain("WeightGain").And.Contain("WeightLoss").And.Contain("WeightSway"));
            var clips = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<AnimationClip>()
                .Where(clip => !clip.name.StartsWith("__preview__")).ToArray();
            string clipNames = string.Join(", ", clips.Select(clip => clip.name));
            Assert.That(clips.Any(clip => clip.name.EndsWith("Idle")), Is.True, clipNames);
            Assert.That(clips.Any(clip => clip.name.EndsWith("Walk")), Is.True, clipNames);
            foreach (var clip in clips)
            {
                var curves = AnimationUtility.GetCurveBindings(clip).Select(binding => binding.propertyName);
                Assert.That(curves, Does.Not.Contain("blendShape.WeightGain").And.Not.Contain("blendShape.WeightLoss")
                    .And.Not.Contain("blendShape.WeightSway"),
                    clip.name);
            }
        }
    }
}
