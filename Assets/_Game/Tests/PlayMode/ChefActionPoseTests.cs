#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace DontFeedTheBeast.Tests
{
    public sealed class ChefActionPoseTests
    {
        private const string PrefabPath = "Assets/_Game/Prefabs/Characters/ChefPreview.prefab";

        [UnityTest]
        public IEnumerator ImportedApronCorrectionFadesWithPoseAndWeight()
        {
            var chef = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            try
            {
                var visual = chef.GetComponent<ChefWeightVisual>();
                var animator = chef.GetComponent<Animator>();
                var apron = chef.GetComponentsInChildren<SkinnedMeshRenderer>()
                    .Single(renderer => renderer.name == "Chef Uniform");
                int shape = apron.sharedMesh.GetBlendShapeIndex("ApronStrideClearance");
                Assert.That(shape, Is.GreaterThanOrEqualTo(0));
                yield return null;
                visual.SetWeight(60f);
                Assert.That(apron.GetBlendShapeWeight(shape), Is.Zero);
                animator.SetBool("Walk", true);
                animator.Play("Base Layer.Walk", 0, .35f);
                yield return null;
                Assert.That(apron.GetBlendShapeWeight(shape), Is.EqualTo(100f).Within(.01f));
                visual.SetWeight(100f);
                yield return null;
                Assert.That(apron.GetBlendShapeWeight(shape), Is.EqualTo(50f).Within(.01f));
                visual.SetWeight(500f);
                yield return null;
                Assert.That(apron.GetBlendShapeWeight(shape), Is.Zero);
            }
            finally
            {
                Object.Destroy(chef);
            }
        }

        [UnityTest]
        public IEnumerator SamplesEverySavedActionOnTheImportedChef()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.That(prefab, Is.Not.Null);
            var chef = Object.Instantiate(prefab);
            var animator = chef.GetComponent<Animator>();
            var visual = chef.GetComponent<ChefWeightVisual>();
            var boots = chef.GetComponentsInChildren<SkinnedMeshRenderer>()
                .Single(renderer => renderer.name == "Chef Trousers & Boots");
            var mesh = new Mesh();
            var vertices = new List<Vector3>();
            var groundViolations = new List<string>();
            var expected = new[]
            {
                "Idle", "Walk", ChefPlayerAnimation.Sprint, ChefPlayerAnimation.Dodge,
                ChefPlayerAnimation.ShoulderBash, ChefPlayerAnimation.BellySlam, ChefPlayerAnimation.Shockwave,
                ChefPlayerAnimation.Hit, ChefPlayerAnimation.Death, ChefPlayerAnimation.Eat
            };
            try
            {
                Assert.That(animator.applyRootMotion, Is.False);
                yield return null;
                string evidence = Environment.GetEnvironmentVariable("DFTB_CHEF_POSE_OUTPUT");
                using var capture = string.IsNullOrEmpty(evidence) ? null :
                    new ChefPoseCapture(Path.Combine(evidence, "actions.chefpose"), chef);
                foreach (string state in expected)
                {
                    int hash = Animator.StringToHash("Base Layer." + state);
                    Assert.That(animator.HasState(0, hash), Is.True, state);
                    foreach (float kg in new[] { 60f, 500f, 1000f, 2000f })
                    {
                        visual.SetWeight(kg);
                        animator.speed = 0f;
                        for (int sample = 0; sample <= 12; sample++)
                        {
                            float normalizedTime = sample / 12f;
                            animator.Play(hash, 0, normalizedTime);
                            animator.Update(0f);
                            yield return null;
                            var current = animator.GetCurrentAnimatorStateInfo(0);
                            Assert.That(current.fullPathHash, Is.EqualTo(hash), state);
                            var clip = animator.GetCurrentAnimatorClipInfo(0).Single().clip;
                            Assert.That(float.IsFinite(clip.length) && clip.length > 0f, Is.True, state);
                            capture?.Record(state, kg, normalizedTime * clip.length, 0f);
                            boots.BakeMesh(mesh);
                            mesh.GetVertices(vertices);
                            float clearance = vertices.Min(vertex => boots.transform.TransformPoint(vertex).y);
                            if (clearance < -.01f)
                                groundViolations.Add($"{state} {kg} kg at {normalizedTime:F2}: {clearance * 1000f:F1} mm");
                        }
                    }
                }
                Assert.That(groundViolations, Is.Empty, string.Join("\n", groundViolations));
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                Object.Destroy(chef);
                Object.Destroy(mesh);
            }
        }

        [UnityTest]
        public IEnumerator LocomotionArmClearanceKeepsThePoseStableWhilePaused()
        {
            var chef = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            var animator = chef.GetComponent<Animator>();
            var shoulder = chef.GetComponentsInChildren<Transform>()
                .Single(bone => bone.name == "UpperArm.L");
            float previousTimeScale = Time.timeScale;
            try
            {
                Time.timeScale = 1f;
                chef.GetComponent<ChefWeightVisual>().SetWeight(2000f);
                yield return null;
                animator.SetBool("Walk", true);
                animator.Play("Base Layer.Walk", 0, .3f);
                yield return null;
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"), Is.True);

                Time.timeScale = 0f;
                yield return null;
                Quaternion paused = shoulder.rotation;
                for (int frame = 0; frame < 4; frame++)
                    yield return null;
                Assert.That(Quaternion.Angle(paused, shoulder.rotation), Is.LessThan(.1f));
            }
            finally
            {
                Time.timeScale = previousTimeScale;
                Object.Destroy(chef);
            }
        }

        [UnityTest]
        public IEnumerator GameplayEventsDriveActionsAndDeathHasPriority()
        {
            const string path = "Assets/_Game/Scenes/Gameplay.unity";
            PlayModeAIProfileIsolation.UseFreshDirectory();
            yield return SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive);
            var scene = SceneManager.GetSceneByPath(path);
            T Find<T>() where T : Component => scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<T>()).Single();
            var clock = Find<GameClock>();
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var originalBackground = InputSystem.settings.backgroundBehavior;
            var originalInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            try
            {
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode =
                    InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                Find<IsometricFollowCamera>().SkipIntroduction(includeFutureRuns: true);
                Find<LokmaciDirector>().enabled = false;
                var player = Find<PlayerStats>();
                var food = Find<FoodSpawnDirector>();
                var chef = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath),
                    player.transform, false);
                var driver = chef.AddComponent<ChefPlayerAnimation>();
                driver.Bind(player, food);
                var animator = chef.GetComponent<Animator>();
                yield return null;

                Assert.That(player.ApplyResourceDelta(weightKg: 120d - player.Current.WeightKg), Is.True);
                Assert.That(chef.GetComponent<ChefWeightVisual>().WeightKg, Is.EqualTo(120f).Within(.01f));
                var abilities = player.GetComponent<PlayerAbilities>();
                var actions = new[] { (PlayerAttack.ShoulderBash, ChefPlayerAnimation.ShoulderBash),
                    (PlayerAttack.BellySlam, ChefPlayerAnimation.BellySlam),
                    (PlayerAttack.Shockwave, ChefPlayerAnimation.Shockwave) };
                foreach (var (attack, state) in actions)
                {
                    Assert.That(abilities.TryUse(attack), Is.True, attack.ToString());
                    yield return null;
                    Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName(state), Is.True, state);
                }
                Assert.That(player.TryTakeDamage(1), Is.True);
                yield return null;
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName(ChefPlayerAnimation.Shockwave), Is.True);

                player.ResetForRun();
                yield return null;
                InputState.Change(keyboard, new KeyboardState(Key.Space), InputUpdateType.Dynamic);
                yield return null;
                InputState.Change(keyboard, new KeyboardState(), InputUpdateType.Dynamic);
                yield return null;
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName(ChefPlayerAnimation.Dodge), Is.True);

                // A reset clears combat protection as well as the animation state.
                player.ResetForRun();
                yield return null;
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), Is.True);
                Assert.That(player.TryTakeDamage(PlayerStats.MaximumHealth), Is.True);
                yield return null;
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName(ChefPlayerAnimation.Death), Is.True);
                Assert.That(animator.updateMode, Is.EqualTo(AnimatorUpdateMode.UnscaledTime));
                float phase = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
                yield return new WaitForSecondsRealtime(.2f);
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, Is.GreaterThan(phase));
            }
            finally
            {
                clock.Resume();
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = originalBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = originalInput;
                SceneManager.UnloadSceneAsync(scene);
            }
        }
    }
}
#endif
