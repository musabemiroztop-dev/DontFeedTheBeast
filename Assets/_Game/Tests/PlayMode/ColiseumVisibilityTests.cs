using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed class ColiseumVisibilityTests
    {
        private const string GameplayPath = "Assets/_Game/Scenes/Gameplay.unity";
        private static readonly int CheerClock = Shader.PropertyToID("_CheerClock");
        private Scene scene;

        [UnityTearDown]
        public IEnumerator Unload()
        {
            if (scene.IsValid() && scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator PanoramaAndEveryArenaEdgeKeepTerracesAndCrowdVisible()
        {
            yield return SceneManager.LoadSceneAsync(GameplayPath, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(GameplayPath);
            IsometricFollowCamera follow = Find<IsometricFollowCamera>();
            PlayerStats player = Find<PlayerStats>();
            Camera camera = follow.GetComponent<Camera>();
            var stands = Find<ColiseumCrowdMotion>().GetComponentsInChildren<Renderer>();
            Renderer[] terraces = stands.Where(renderer => renderer.name == "Terraces").ToArray();
            Renderer[] spectators = stands.Where(renderer => renderer.name == "Crowd").ToArray();

            Assert.That(terraces, Has.Length.EqualTo(12));
            Assert.That(spectators, Has.Length.EqualTo(12));
            Assert.That(follow.IsIntroductionPlaying, Is.True);
            Assert.That(stands.All(renderer => renderer.enabled && !renderer.forceRenderingOff), Is.True);

            follow.SkipIntroduction();
            yield return null;
            Assert.That(camera.transform.eulerAngles.x, Is.EqualTo(50f).Within(.1f));
            Assert.That(Vector3.Distance(camera.transform.position, player.transform.position + Vector3.up * 1.05f),
                Is.EqualTo(17f).Within(.1f));
            Assert.That(camera.projectionMatrix.m12, Is.EqualTo(0f).Within(.001f));
            float followHeight = camera.transform.position.y;

            CharacterController controller = player.GetComponent<CharacterController>();
            Renderer[] chef = player.transform.Find("Replaceable Player Visual/Chef Prototype")
                .GetComponentsInChildren<Renderer>();
            Vector2[] locations =
            {
                new(-19.2f, 0f), new(19.2f, 0f), new(0f, -16.2f), new(0f, 16.2f),
                new(-19.2f, -16.2f), new(-19.2f, 16.2f), new(19.2f, -16.2f), new(19.2f, 16.2f),
                new(1.8f, 16.2f)
            };
            foreach (double weight in new[] { 60d, 80d, 320d, 2000d })
            {
                Assert.That(player.ApplyResourceDelta(weightKg: weight - player.Current.WeightKg), Is.True);
                foreach (Vector2 location in locations)
                {
                    controller.enabled = false;
                    player.transform.position = new Vector3(location.x, .045f, location.y);
                    controller.enabled = true;
                    follow.SnapToTarget();
                    yield return null;

                    string sample = $"{location} at {weight} kg";
                    Assert.That(stands.All(renderer => renderer.enabled && !renderer.forceRenderingOff), Is.True, sample);
                    Assert.That(camera.transform.eulerAngles.x, Is.EqualTo(50f).Within(.1f), sample);
                    Assert.That(camera.transform.eulerAngles.y, Is.EqualTo(45f).Within(.1f), sample);
                    Assert.That(camera.transform.position.y, Is.EqualTo(followHeight).Within(.15f), sample);
                    foreach (float x in new[] { 0f, 1f })
                    foreach (float y in new[] { 0f, 1f })
                    {
                        Vector3 near = camera.ViewportToWorldPoint(new Vector3(x, y, camera.nearClipPlane));
                        Assert.That(Mathf.Abs(near.x), Is.LessThan(22.7f), sample);
                        Assert.That(Mathf.Abs(near.z), Is.LessThan(19.7f), sample);
                    }
                    Vector3 feet = player.transform.position;
                    float headHeight = chef.Max(renderer => renderer.bounds.max.y);
                    foreach (Vector3 point in new[] { feet, new Vector3(feet.x, headHeight, feet.z) })
                    {
                        Vector3 screen = camera.WorldToViewportPoint(point);
                        Assert.That(screen.x, Is.InRange(.12f, .88f), sample);
                        Assert.That(screen.y, Is.InRange(.15f, .92f), sample);
                        Assert.That(screen.z, Is.GreaterThan(camera.nearClipPlane), sample);
                    }
                }
            }
        }

        [UnityTest]
        public IEnumerator CrowdMeshHasIndependentPhasesAndMotionClockStopsOnPause()
        {
            yield return SceneManager.LoadSceneAsync(GameplayPath, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(GameplayPath);
            Find<IsometricFollowCamera>().SkipIntroduction();
            var clock = Find<GameClock>();
            var crowd = Find<ColiseumCrowdMotion>();
            MeshRenderer renderer = null;
            foreach (MeshRenderer candidate in crowd.GetComponentsInChildren<MeshRenderer>())
            {
                if (candidate.sharedMaterial.shader.name == "DFTB/Coliseum Crowd")
                {
                    renderer = candidate;
                    break;
                }
            }

            Assert.That(renderer, Is.Not.Null);
            Mesh mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
            var motion = new List<Vector4>();
            mesh.GetUVs(1, motion);
            Assert.That(motion.Count, Is.EqualTo(mesh.vertexCount));
            Assert.That(motion.Exists(value => value.w == 0f), Is.True, "The feet are anchored.");
            Assert.That(motion.Exists(value => value.z == 0f), Is.True, "Some spectators remain at rest.");
            var phases = new HashSet<float>();
            var speeds = new HashSet<float>();
            foreach (Vector4 sample in motion)
            {
                phases.Add(sample.x);
                speeds.Add(sample.y);
            }
            Assert.That(phases.Count, Is.GreaterThan(20));
            Assert.That(speeds.Count, Is.GreaterThan(10));

            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            float before = block.GetFloat(CheerClock);
            yield return new WaitForSecondsRealtime(.1f);
            renderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat(CheerClock), Is.GreaterThan(before));
            clock.Pause();
            float paused = block.GetFloat(CheerClock);
            yield return new WaitForSecondsRealtime(.1f);
            renderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat(CheerClock), Is.EqualTo(paused));
            clock.Resume();
        }

        private T Find<T>() where T : Component
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T found = root.GetComponentInChildren<T>();
                if (found != null)
                    return found;
            }

            Assert.Fail(typeof(T).Name + " was not found in Gameplay.");
            return null;
        }
    }
}
