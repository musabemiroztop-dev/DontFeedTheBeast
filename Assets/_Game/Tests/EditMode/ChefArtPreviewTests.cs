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
        public void ChefUniformBoundsRemainContinuousAtVisualAndAbilityCheckpoints()
        {
            const string prefabPath = "Assets/_Game/Prefabs/Characters/ChefPreview.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Assert.That(prefab, Is.Not.Null);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            var baked = new Mesh();
            try
            {
                var visual = instance.GetComponent("ChefWeightVisual");
                Assert.That(visual, Is.Not.Null);
                var setWeight = visual.GetType().GetMethod("SetWeight");
                var uniform = instance.GetComponentsInChildren<SkinnedMeshRenderer>()
                    .Single(renderer => renderer.name == "Chef Uniform");
                var renderers = instance.GetComponentsInChildren<SkinnedMeshRenderer>();
                float previousWidth = 0f;
                float? standingHeight = null;
                foreach (float kg in new[] { 10f, 20f, 40f, 60f, 80f, 120f, 220f, 320f, 500f, 1000f, 2000f, 2200f, 5000f, 1000000f })
                {
                    setWeight.Invoke(visual, new object[] { kg - .01f });
                    uniform.BakeMesh(baked);
                    baked.RecalculateBounds();
                    Vector3 before = baked.bounds.size;
                    setWeight.Invoke(visual, new object[] { kg });
                    uniform.BakeMesh(baked);
                    baked.RecalculateBounds();
                    Vector3 atCheckpoint = baked.bounds.size;
                    Assert.That((before - atCheckpoint).magnitude, Is.LessThan(.001f), $"{kg} kg");
                    Assert.That(float.IsFinite(atCheckpoint.x), Is.True, $"{kg} kg width");
                    Assert.That(atCheckpoint.x, Is.GreaterThan(previousWidth), $"{kg} kg width");
                    previousWidth = atCheckpoint.x;

                    float bottom = float.PositiveInfinity, top = float.NegativeInfinity;
                    foreach (var renderer in renderers)
                    {
                        renderer.BakeMesh(baked);
                        foreach (Vector3 vertex in baked.vertices)
                        {
                            float height = renderer.transform.TransformPoint(vertex).y;
                            bottom = Mathf.Min(bottom, height);
                            top = Mathf.Max(top, height);
                        }
                    }
                    standingHeight ??= top - bottom;
                    Assert.That(top - bottom, Is.EqualTo(standingHeight.Value).Within(.001f), $"{kg} kg standing height");
                }
            }
            finally
            {
                Object.DestroyImmediate(baked);
                Object.DestroyImmediate(instance);
            }
        }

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
                var bulk = body.sharedMesh.GetBlendShapeIndex("WeightBulk");
                Assert.That(bulk, Is.GreaterThanOrEqualTo(0));
                float previous = float.NegativeInfinity;
                float? ground = null;
                Bounds torsoAt500 = default;
                float thighAt500 = 0f;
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

                    if (kg == 500f || kg == 2000f)
                    {
                        var thigh = mesh.vertices.Select(vertex => boots.transform.TransformPoint(vertex))
                            .Where(vertex => vertex.x > 0f && vertex.y is > .44f and < .65f).ToArray();
                        Assert.That(thigh, Is.Not.Empty);
                        float thighWidth = thigh.Max(vertex => vertex.x) - thigh.Min(vertex => vertex.x);
                        body.BakeMesh(mesh);
                        // The imported mesh's local Z is vertical in Unity.
                        // Compare the actual torso width and depth in the prefab's world axes.
                        var bodyPoints = mesh.vertices.Select(body.transform.TransformPoint).ToArray();
                        var torsoBounds = new Bounds(bodyPoints[0], Vector3.zero);
                        foreach (Vector3 point in bodyPoints)
                            torsoBounds.Encapsulate(point);
                        if (kg == 500f)
                        {
                            torsoAt500 = torsoBounds;
                            thighAt500 = thighWidth;
                        }
                        else
                        {
                            Assert.That(torsoBounds.size.x, Is.GreaterThan(torsoAt500.size.x * 1.20f));
                            Assert.That(torsoBounds.size.z, Is.GreaterThan(torsoAt500.size.z * 1.20f));
                            Assert.That(thighWidth, Is.GreaterThan(thighAt500 * 1.12f));
                        }
                    }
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
            var uniform = skinned.Single(renderer => renderer.name == "Chef Uniform");
            Assert.That(uniform.sharedMesh.GetBlendShapeIndex("ApronStrideClearance"), Is.GreaterThanOrEqualTo(0));
            Assert.That(skinned.SelectMany(renderer =>
                Enumerable.Range(0, renderer.sharedMesh.blendShapeCount)
                    .Select(renderer.sharedMesh.GetBlendShapeName)),
                Does.Contain("WeightGain").And.Contain("WeightLoss").And.Contain("WeightSway")
                    .And.Contain("WeightBulk"));
            var clips = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<AnimationClip>()
                .Where(clip => !clip.name.StartsWith("__preview__")).ToArray();
            string clipNames = string.Join(", ", clips.Select(clip => clip.name));
            Assert.That(clips.Any(clip => clip.name.EndsWith("Idle")), Is.True, clipNames);
            Assert.That(clips.Any(clip => clip.name.EndsWith("Walk")), Is.True, clipNames);
            foreach (var clip in clips)
            {
                var curves = AnimationUtility.GetCurveBindings(clip).Select(binding => binding.propertyName);
                Assert.That(curves, Does.Not.Contain("blendShape.WeightGain").And.Not.Contain("blendShape.WeightLoss")
                    .And.Not.Contain("blendShape.WeightSway").And.Not.Contain("blendShape.WeightBulk"),
                    clip.name);
            }
        }
    }
}
