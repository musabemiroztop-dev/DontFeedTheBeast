#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed class ChefArtPreviewPlayTests
    {
        private GameObject listener;

        [SetUp]
        public void CreatePreviewListener()
        {
            // The first coroutine frame can arrive after music from the last scene.
            if (Object.FindFirstObjectByType<AudioListener>() == null)
                listener = new GameObject("Chef preview test listener", typeof(AudioListener));
        }

        [TearDown]
        public void DestroyPreviewListener()
        {
            if (listener != null)
                Object.Destroy(listener);
        }

        [UnityTest]
        public IEnumerator IsolatedScenePlaysIdleAndWalkOnTheImportedRig()
        {
            const string path = "Assets/_Game/Scenes/Tests/ChefArtPreview.unity";
            var scene = default(Scene);
            var bakedBoots = new Mesh();
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
                scene = SceneManager.GetSceneByPath(path);
                var animator = scene.GetRootGameObjects().SelectMany(root =>
                    root.GetComponentsInChildren<Animator>()).Single();
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), Is.True);
                var visual = animator.GetComponent("ChefWeightVisual");
                visual.GetType().GetMethod("SetWeight").Invoke(visual, new object[] { 220f });
                var torso = animator.GetComponentsInChildren<SkinnedMeshRenderer>().Single(renderer =>
                    renderer.name == "Chef Uniform");
                int gain = torso.sharedMesh.GetBlendShapeIndex("WeightGain");
                var thigh = animator.GetComponentsInChildren<Transform>().Single(child => child.name == "Thigh.L");
                animator.SetBool("Walk", true);
                float deadline = Time.realtimeSinceStartup + 5f;
                while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Walk") &&
                       Time.realtimeSinceStartup < deadline)
                    yield return null;

                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"), Is.True);
                Quaternion start = thigh.localRotation;
                float time = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
                deadline = Time.realtimeSinceStartup + 5f;
                while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < time + .19f &&
                       Time.realtimeSinceStartup < deadline)
                    yield return null;

                Assert.That(Quaternion.Angle(start, thigh.localRotation), Is.GreaterThan(1f));
                Assert.That(torso.GetBlendShapeWeight(gain), Is.GreaterThan(30f));

                int loss = torso.sharedMesh.GetBlendShapeIndex("WeightLoss");
                int sway = torso.sharedMesh.GetBlendShapeIndex("WeightSway");
                int bulk = torso.sharedMesh.GetBlendShapeIndex("WeightBulk");
                Assert.That(sway, Is.GreaterThanOrEqualTo(0));
                Assert.That(bulk, Is.GreaterThanOrEqualTo(0));
                var spine = animator.GetComponentsInChildren<Transform>().Single(child => child.name == "Spine");
                var boots = animator.GetComponentsInChildren<SkinnedMeshRenderer>().Single(renderer =>
                    renderer.name == "Chef Trousers & Boots");
                animator.speed = 0f;
                foreach (float kg in new[] { 20f, 60f, 220f, 500f, 2000f })
                {
                    visual.GetType().GetMethod("SetWeight").Invoke(visual, new object[] { kg });
                    float expected = torso.GetBlendShapeWeight(gain) - torso.GetBlendShapeWeight(loss);
                    float expectedBulk = torso.GetBlendShapeWeight(bulk);
                    foreach (string state in new[] { "Idle", "Walk" })
                    {
                        var bone = state == "Idle" ? spine : thigh;
                        animator.Play(state, 0, 0f);
                        animator.Update(0f);
                        Quaternion first = bone.localRotation;
                        animator.Play(state, 0, .25f);
                        animator.Update(0f);
                        yield return null;
                        Assert.That(Quaternion.Angle(first, bone.localRotation), Is.GreaterThan(.5f),
                            $"{state} at {kg} kg");
                        Assert.That(torso.GetBlendShapeWeight(gain) - torso.GetBlendShapeWeight(loss),
                            Is.EqualTo(expected).Within(.001f), $"{state} at {kg} kg");
                        Assert.That(torso.GetBlendShapeWeight(bulk), Is.EqualTo(expectedBulk).Within(.001f));
                        boots.BakeMesh(bakedBoots);
                        float sole = bakedBoots.vertices.Min(point => boots.transform.TransformPoint(point).y);
                        Assert.That(sole, Is.InRange(-.003f, .006f), $"{state}: support sole at {kg} kg");
                        if (kg <= 60f)
                            Assert.That(torso.GetBlendShapeWeight(sway), Is.Zero);
                        else
                            Assert.That(torso.GetBlendShapeWeight(sway), Is.GreaterThan(1f),
                                $"{state} at {kg} kg has secondary cloth movement");
                    }
                }
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                Object.Destroy(bakedBoots);
                if (scene.IsValid() && scene.isLoaded)
                    SceneManager.UnloadSceneAsync(scene);
            }
        }
    }
}
#endif
