using System.Collections;
using System.Collections.Generic;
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
        public IEnumerator PanoramaKeepsFullBowlAndGameplayCullsLocallyAtSouthwestCorner()
        {
            yield return SceneManager.LoadSceneAsync(GameplayPath, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(GameplayPath);
            ColiseumVisibility visibility = Find<ColiseumVisibility>();
            IsometricFollowCamera follow = Find<IsometricFollowCamera>();
            PlayerStats player = Find<PlayerStats>();

            Assert.That(visibility, Is.Not.Null);
            Assert.That(visibility.SectionCount, Is.GreaterThanOrEqualTo(12));
            Assert.That(follow.IsIntroductionPlaying, Is.True);
            Assert.That(visibility.HiddenSectionCount, Is.Zero);

            follow.SkipIntroduction();
            yield return null;
            Assert.That(visibility.HiddenSectionCount, Is.Zero, "The center follow view has no foreground terrace.");

            CharacterController controller = player.GetComponent<CharacterController>();
            controller.enabled = false;
            player.transform.position = new Vector3(-19.2f, .045f, -16.2f);
            controller.enabled = true;
            Camera camera = follow.GetComponent<Camera>();
            foreach (double weight in new[] { 60d, 80d, 320d, 2000d })
            {
                Assert.That(player.ApplyResourceDelta(weightKg: weight - player.Current.WeightKg), Is.True);
                follow.SnapToTarget();
                yield return null;

                Assert.That(visibility.HiddenSectionCount, Is.InRange(1, visibility.SectionCount - 1));
                Vector3 screen = camera.WorldToViewportPoint(player.transform.position + Vector3.up);
                Assert.That(screen.x, Is.InRange(0f, 1f), $"Viewport x at {weight} kg.");
                Assert.That(screen.y, Is.InRange(0f, 1f), $"Viewport y at {weight} kg.");
                Assert.That(screen.z, Is.Positive);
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
