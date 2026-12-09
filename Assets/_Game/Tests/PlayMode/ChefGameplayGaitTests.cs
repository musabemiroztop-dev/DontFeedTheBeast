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
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace DontFeedTheBeast.Tests
{
    public sealed class ChefGameplayGaitTests
    {
        private const string GameplayPath = "Assets/_Game/Scenes/Gameplay.unity";
        private const string PrefabPath = "Assets/_Game/Prefabs/Characters/ChefPreview.prefab";
        private const float ContactHeight = .025f;

        private static readonly (string Name, float Duration, Key[] Keys)[] Phases =
        {
            ("idle", .35f, Array.Empty<Key>()),
            ("walk", 1.65f, new[] { Key.W }),
            ("speed_change", .9f, new[] { Key.W }),
            ("turn", 1.2f, new[] { Key.A }),
            ("stop", .8f, Array.Empty<Key>())
        };

        private static readonly (string Name, float Duration, Key[] Keys)[] MatchedPhases =
        {
            ("idle", .35f, Array.Empty<Key>()),
            ("walk", 1.65f, new[] { Key.W }),
            ("speed_change", .9f, new[] { Key.W }),
            ("turn_right", .55f, new[] { Key.D }),
            ("turn_left", .6f, new[] { Key.W }),
            ("stop", .8f, Array.Empty<Key>())
        };

        private static readonly (string Name, float Duration, Key[] Keys)[] PivotPhases =
        {
            ("idle", .35f, Array.Empty<Key>()),
            ("walk", 1.65f, new[] { Key.W }),
            ("speed_change", .9f, new[] { Key.W }),
            ("turn_right", .55f, new[] { Key.D }),
            ("turn_left", .6f, new[] { Key.W }),
            ("reverse_back", .45f, new[] { Key.S }),
            ("reverse_forward", .48f, new[] { Key.W }),
            ("quick_right", .17f, new[] { Key.D }),
            ("quick_left", .3f, new[] { Key.A }),
            ("quick_right_again", .3f, new[] { Key.D }),
            ("stop", .8f, Array.Empty<Key>()),
            ("sprint", .42f, new[] { Key.D, Key.LeftShift }),
            ("sprint_stop", .8f, Array.Empty<Key>())
        };

        [UnityTest]
        public IEnumerator RecordsTheImportedChefOverRealGameplayMovement()
        {
            string evidence = Environment.GetEnvironmentVariable("DFTB_CHEF_GAIT_OUTPUT");
            string poseOutput = Environment.GetEnvironmentVariable("DFTB_CHEF_POSE_OUTPUT");
            string variant = Environment.GetEnvironmentVariable("DFTB_CHEF_GAIT_VARIANT") ?? "baseline";
            Assert.That(variant, Is.EqualTo("baseline").Or.EqualTo("cadence_probe")
                .Or.EqualTo("matched_baseline").Or.EqualTo("settle_ik")
                .Or.EqualTo("pivot_baseline").Or.EqualTo("pivot_ik"));
            bool pivotRoute = variant is "pivot_baseline" or "pivot_ik";
            bool matched = pivotRoute || variant is "matched_baseline" or "settle_ik";
            bool capture = !string.IsNullOrEmpty(evidence) &&
                           Environment.GetEnvironmentVariable("DFTB_CHEF_GAIT_RENDER") != "0" &&
                           SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            bool film = capture && matched && Environment.GetEnvironmentVariable("DFTB_CHEF_GAIT_FILM") == "1";
            capture &= SystemInfo.supportsAsyncGPUReadback;
            film &= capture;
            if (!string.IsNullOrEmpty(evidence))
                Directory.CreateDirectory(evidence);
            var originalBackground = InputSystem.settings.backgroundBehavior;
            var originalInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            Scene scene = default;
            var baked = new Mesh();
            var vertices = new List<Vector3>();
            var images = new List<(string Path, byte[] Pixels)>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.That(prefab, Is.Not.Null);
            PlayModeAIProfileIsolation.UseFreshDirectory();
            using var csv = string.IsNullOrEmpty(evidence) ? null :
                new StreamWriter(Path.Combine(evidence, variant + "-frames.csv"));
            using var diagnosis = csv != null && Environment.GetEnvironmentVariable("DFTB_CHEF_GAIT_DIAG") == "1"
                ? new StreamWriter(Path.Combine(evidence, "diagnostics.csv")) : null;
            bool traceAll = Environment.GetEnvironmentVariable("DFTB_CHEF_GAIT_DIAG_ALL") == "1";
            diagnosis?.WriteLine("kg,repeat,phase,frame,real_s,game_s,dt_s,root_x,root_y,root_z,velocity_x,velocity_y,velocity_z,yaw_deg,yaw_deg_s,foot,hip_x,hip_y,hip_z,target_x,target_y,target_z,target_distance_m,max_reach_m,margin_m,pivot_remaining_s,gait_estimated_remaining_s,sole_clearance_m,floor_hit,controller_grounded,planted,pivot,anim_state,anim_transition,hip_correction_x,hip_correction_y,hip_correction_z");
            csv?.WriteLine("variant,target_kg,actual_kg,phase,frame,real_time_s,game_time_s,unity_dt_s,game_dt_s,root_x,root_y,root_z,root_yaw_deg,root_speed_mps,anim_state,anim_phase,anim_transition,anim_speed,anim_root_delta_m,foot,ankle_x,ankle_y,ankle_z,sole_x,sole_y,sole_z,sole_clearance_m,controller_grounded,floor_hit,contact,repetition,clip_support,reach_limited,pivot_swing");
            try
            {
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode =
                    InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                int repeats = matched && !film ? 3 : 1;
                var pivotViolations = new List<string>();
                foreach (var trial in Enumerable.Range(1, repeats).SelectMany(repetition =>
                             new[] { 60, 500, 1000, 2000 }.Select(kg => (kg, repetition))))
                {
                    int kg = trial.kg;
                    yield return SceneManager.LoadSceneAsync(GameplayPath, LoadSceneMode.Additive);
                    scene = SceneManager.GetSceneByPath(GameplayPath);
                    var roots = scene.GetRootGameObjects();
                    T Find<T>() where T : Component => roots.SelectMany(root => root.GetComponentsInChildren<T>()).Single();
                    var follow = Find<IsometricFollowCamera>();
                    follow.SkipIntroduction(includeFutureRuns: true);
                    var camera = follow.GetComponent<Camera>();
                    var player = Find<PlayerStats>();
                    var controller = player.GetComponent<CharacterController>();
                    var movement = player.GetComponent<PlayerMovement>();
                    var clock = Find<GameClock>();
                    Find<LokmaciDirector>().enabled = false;
                    Find<FoodSpawnDirector>().enabled = false;
                    player.ApplyResourceDelta(weightKg: kg - player.Current.WeightKg);
                    controller.enabled = false;
                    player.transform.position = new Vector3(-5f, player.transform.position.y, -12f);
                    controller.enabled = true;
                    Physics.SyncTransforms();
                    if (player.TryGetComponent(out PlayerWeightVisual prototype))
                        prototype.enabled = false;
                    foreach (var renderer in player.GetComponentsInChildren<Renderer>())
                        renderer.enabled = false;
                    var chef = Object.Instantiate(prefab, player.transform, false);
                    chef.transform.localRotation = Quaternion.identity;
                    var animator = chef.GetComponent<Animator>();
                    var sampler = chef.AddComponent<ChefGameplayGaitFrameSampler>();
                    Assert.That(animator.applyRootMotion, Is.False);
                    var visual = chef.GetComponent<ChefWeightVisual>();
                    var boots = chef.GetComponentsInChildren<SkinnedMeshRenderer>()
                        .Single(renderer => renderer.name == "Chef Trousers & Boots");
                    var floor = roots.SelectMany(root => root.GetComponentsInChildren<Transform>())
                        .Single(node => node.name == "Floor");
                    var ground = floor.GetComponentsInChildren<Collider>().Where(collider => !collider.isTrigger).ToArray();
                    Assert.That(ground, Is.Not.Empty);
                    // Scene capsule skin width lifts the root above the arena floor.
                    // Apply a single mounting offset, then leave the visual free to move.
                    yield return new WaitForSeconds(.15f);
                    float floorHeight = ground.Max(collider => collider.bounds.max.y);
                    chef.transform.localPosition = Vector3.up * (floorHeight - player.transform.position.y);
                    visual.SetWeight(kg);
                    var footPlacement = variant is "settle_ik" or "pivot_baseline" or "pivot_ik"
                        ? chef.AddComponent<ChefFootPlacement>() : null;
                    if (footPlacement)
                        footPlacement.EnablePivotSteps = variant == "pivot_ik";
                    boots.BakeMesh(baked);
                    baked.GetVertices(vertices);
                    var rest = vertices.Select(point => chef.transform.InverseTransformPoint(
                        boots.transform.TransformPoint(point))).ToArray();
                    var feet = boots.bones.Where(bone => bone != null && bone.name.StartsWith("Foot.", StringComparison.Ordinal))
                        .OrderBy(bone => bone.name).ToArray();
                    Assert.That(feet.Length, Is.EqualTo(2));
                    var soleIndices = feet.Select(foot =>
                    {
                        bool leftSide = chef.transform.InverseTransformPoint(foot.position).x < 0f;
                        var side = Enumerable.Range(0, rest.Length).Where(index => (rest[index].x < 0f) == leftSide).ToArray();
                        float bottom = side.Min(index => rest[index].y);
                        return side.Where(index => rest[index].y <= bottom + .025f).ToArray();
                    }).ToArray();
                    var previous = player.transform.position;
                    float previousYaw = player.transform.eulerAngles.y;
                    float testedWalkSpeed = 0f, steadyWalkMinimum = float.PositiveInfinity;
                    float slowedSpeed = 0f, turnAngle = 0f;
                    var movingContacts = new int[2];
                    bool sawIdle = false, sawWalk = false;
                    int walk = Animator.StringToHash("Walk");
                    int sprint = Animator.StringToHash(ChefPlayerAnimation.Sprint);
                    bool hasSprint = animator.parameters.Any(parameter => parameter.nameHash == sprint);
                    using var poseCapture = trial.repetition != 1 || string.IsNullOrEmpty(poseOutput) ? null :
                        new ChefPoseCapture(Path.Combine(poseOutput, $"{variant}-{kg}.chefpose"), chef);
                    double nextPose = 0d;
                    double sampleAt = clock.ElapsedTime;
                    int filmFrame = 0;
                    foreach (var phase in pivotRoute ? PivotPhases : matched ? MatchedPhases : Phases)
                    {
                        movement.SetSpeedScale(phase.Name == "speed_change" ? .65f : 1f);
                        InputState.Change(keyboard, new KeyboardState(phase.Keys), InputUpdateType.Dynamic);
                        double start = clock.ElapsedTime;
                        double nextFilmFrame = start;
                        float initialYaw = player.transform.eulerAngles.y;
                        float phaseTurnAngle = 0f;
                        float highestSupport = 0f;
                        int supportSamples = 0;
                        int unsupportedPivotFrames = 0;
                        bool sprintObserved = false;
                        bool turns = phase.Name.StartsWith("turn", StringComparison.Ordinal) ||
                                     phase.Name == "quick_right";
                        bool reverses = phase.Name.StartsWith("reverse", StringComparison.Ordinal) ||
                                        phase.Name is "quick_left" or "quick_right_again";
                        sampler.Sample = SampleFrame;
                        double deadline = Time.realtimeSinceStartupAsDouble + phase.Duration + 5d;
                        while (clock.ElapsedTime - start < phase.Duration)
                        {
                            yield return null;
                            Assert.That(Time.realtimeSinceStartupAsDouble, Is.LessThan(deadline),
                                $"Gameplay clock stalled in {phase.Name} at {kg} kg.");
                            if (film && (kg is 60 or 2000) && (phase.Name is "walk" or "speed_change" or "turn_right" or "turn_left" or "stop" or "sprint" or "sprint_stop")
                                && clock.ElapsedTime >= nextFilmFrame)
                            {
                                Capture(camera, Path.Combine(evidence, $"{variant}-{kg}-film-{filmFrame++:D3}.png"), images);
                                nextFilmFrame += .1d;
                            }
                        }
                        sampler.Sample = null;
                        if (turns || reverses)
                        {
                            Assert.That(phaseTurnAngle, reverses ? Is.InRange(165f, 180.1f) : Is.InRange(85f, 95f),
                                $"{phase.Name} at {kg} kg");
                            turnAngle = Mathf.Max(turnAngle, phaseTurnAngle);
                            if (variant == "pivot_ik")
                            {
                                if (supportSamples <= 3)
                                    pivotViolations.Add($"{phase.Name} at {kg} kg, repeat {trial.repetition}: only {supportSamples} grounded support samples");
                                if (highestSupport > .03f)
                                    pivotViolations.Add($"{phase.Name} at {kg} kg, repeat {trial.repetition}: {highestSupport * 1000f:F1} mm");
                                if (unsupportedPivotFrames > 0)
                                    pivotViolations.Add($"{phase.Name} at {kg} kg, repeat {trial.repetition}: {unsupportedPivotFrames} pivot samples without a grounded opposite foot");
                            }
                        }
                        if (phase.Name == "sprint")
                            Assert.That(sprintObserved, Is.True, $"{kg} kg sprint input");
                        if (capture && trial.repetition == 1 && (phase.Name is "walk" or "sprint" or "sprint_stop" || turns || reverses))
                            Capture(camera, Path.Combine(evidence, $"{variant}-{kg}-{phase.Name}.png"), images);

                        void SampleFrame()
                        {
                            float dt = clock.DeltaTime;
                            if (dt <= 0f)
                                return;
                            var root = player.transform.position;
                            Vector3 velocity = (root - previous) / dt;
                            var planar = Vector3.ProjectOnPlane(root - previous, Vector3.up);
                            float yaw = player.transform.eulerAngles.y;
                            float yawRate = Mathf.DeltaAngle(previousYaw, yaw) / dt;
                            previousYaw = yaw;
                            float speed = planar.magnitude / dt;
                            previous = root;
                            var state = animator.GetCurrentAnimatorStateInfo(0);
                            bool running = state.shortNameHash == sprint;
                            bool walking = state.shortNameHash == walk || running;
                            float animationRate = animator.speed * state.speed * state.speedMultiplier;
                            animator.SetBool(walk, speed > .12f);
                            bool sprinting = player.LastActivity == PlayerActivity.Sprinting;
                            sprintObserved |= sprinting;
                            if (hasSprint)
                                animator.SetBool(sprint, sprinting);
                            // The probe tests a modest 35% cadence increase. It never changes
                            // the clip, prefab, production locomotion or the player's speed.
                            if (!footPlacement)
                                animator.speed = variant == "cadence_probe" && speed > .12f ? 1.35f : 1f;
                            visual.SetWeight((float)player.Current.WeightKg);
                            sawIdle |= state.IsName("Idle");
                            sawWalk |= walking;
                            if (phase.Name == "walk")
                            {
                                testedWalkSpeed = Mathf.Max(testedWalkSpeed, speed);
                                if (clock.ElapsedTime - start > .35f)
                                    steadyWalkMinimum = Mathf.Min(steadyWalkMinimum, speed);
                            }
                            if (clock.ElapsedTime - start > .4f && phase.Name == "speed_change")
                                slowedSpeed = Mathf.Max(slowedSpeed, speed);
                            if (turns || reverses)
                                phaseTurnAngle = Mathf.Max(phaseTurnAngle,
                                    Mathf.Abs(Mathf.DeltaAngle(initialYaw, player.transform.eulerAngles.y)));
                            bool tracing = diagnosis != null && footPlacement && (traceAll ||
                                ((kg == 1000 && phase.Name is "turn_right" or "turn_left" or "reverse_back") ||
                                 (kg == 2000 && phase.Name is "stop" or "sprint" or "sprint_stop")));
                            bool sampleGait = clock.ElapsedTime >= sampleAt;
                            if (sampleGait)
                                sampleAt = clock.ElapsedTime + 1d / 120d;
                            if (sampleGait || tracing)
                            {
                                RecordFeet();
                            }
                            if (poseCapture != null && clock.ElapsedTime >= nextPose)
                            {
                                poseCapture.Record(phase.Name, (float)player.Current.WeightKg,
                                    clock.ElapsedTime, floorHeight);
                                nextPose = clock.ElapsedTime + .075d;
                            }
                            void RecordFeet()
                            {
                                bool pivotInProgress = false;
                                bool groundedSupport = false;
                                double timestamp = Time.realtimeSinceStartupAsDouble;
                                boots.BakeMesh(baked);
                                baked.GetVertices(vertices);
                                for (int i = 0; i < feet.Length; i++)
                                {
                                    var sole = Vector3.zero;
                                    float lowest = float.PositiveInfinity;
                                    foreach (int index in soleIndices[i])
                                    {
                                        Vector3 point = boots.transform.TransformPoint(vertices[index]);
                                        sole += point;
                                        lowest = Mathf.Min(lowest, point.y);
                                    }
                                    sole /= soleIndices[i].Length;
                                    var ray = new Ray(sole + Vector3.up, Vector3.down);
                                    float clearance = float.NaN;
                                    bool floorHit = false;
                                    foreach (var collider in ground)
                                    {
                                        if (collider.Raycast(ray, out var hit, 2f) && hit.normal.y > .9f)
                                        {
                                            floorHit = true;
                                            clearance = float.IsNaN(clearance)
                                                ? lowest - hit.point.y : Mathf.Min(clearance, lowest - hit.point.y);
                                        }
                                    }
                                    bool controllerGrounded = controller.isGrounded;
                                    bool contact = controllerGrounded && floorHit &&
                                                   Mathf.Abs(clearance) <= ContactHeight;
                                    var foot = feet[i].position;
                                    bool leftFoot = feet[i].name == "Foot.L";
                                    bool support = variant == "pivot_ik"
                                        ? footPlacement.HasProceduralSupport(leftFoot)
                                        : walking && (footPlacement
                                            ? footPlacement.HasProceduralSupport(leftFoot)
                                            : ChefFootPlacement.IsSupportPhase(state.normalizedTime, leftFoot));
                                    bool limited = footPlacement && (leftFoot ? footPlacement.LeftReachLimited : footPlacement.RightReachLimited);
                                    bool pivotSwing = footPlacement && footPlacement.IsPivotSwing(leftFoot);
                                    if (tracing)
                                    {
                                        var pose = footPlacement.ReadGaitDiagnostics(leftFoot);
                                        float distance = Vector3.Distance(pose.Hip, pose.Target);
                                        diagnosis.WriteLine(FormattableString.Invariant(
                                            $"{kg},{trial.repetition},{phase.Name},{Time.frameCount},{timestamp:F6},{clock.ElapsedTime:F6},{dt:F6},{root.x:F6},{root.y:F6},{root.z:F6},{velocity.x:F6},{velocity.y:F6},{velocity.z:F6},{yaw:F5},{yawRate:F4},{feet[i].name},{pose.Hip.x:F6},{pose.Hip.y:F6},{pose.Hip.z:F6},{pose.Target.x:F6},{pose.Target.y:F6},{pose.Target.z:F6},{distance:F6},{pose.Reach:F6},{pose.Reach - distance:F6},{pose.PivotSeconds:F6},{pose.SwingSeconds:F6},{clearance:F6},{(floorHit ? 1 : 0)},{(controllerGrounded ? 1 : 0)},{(support ? 1 : 0)},{(pivotSwing ? 1 : 0)},{(running ? "Sprint" : walking ? "Walk" : "Idle")},{(animator.IsInTransition(0) ? 1 : 0)},{pose.HipCorrection.x:F6},{pose.HipCorrection.y:F6},{pose.HipCorrection.z:F6}"));
                                    }
                                    if (!sampleGait)
                                        continue;
                                    if (walking && speed > .3f && contact)
                                        movingContacts[i]++;
                                    pivotInProgress |= pivotSwing;
                                    groundedSupport |= !pivotSwing && support && controllerGrounded && floorHit &&
                                                       Mathf.Abs(clearance) <= .03f;
                                    if (support && controllerGrounded && floorHit)
                                    {
                                        supportSamples++;
                                        highestSupport = Mathf.Max(highestSupport, clearance);
                                    }
                                    csv?.WriteLine(FormattableString.Invariant(
                                        $"{variant},{kg},{player.Current.WeightKg:F5},{phase.Name},{Time.frameCount},{timestamp:F6},{clock.ElapsedTime:F6},{Time.deltaTime:F6},{dt:F6},{root.x:F5},{root.y:F5},{root.z:F5},{player.transform.eulerAngles.y:F4},{speed:F5},{(running ? "Sprint" : walking ? "Walk" : "Idle")},{state.normalizedTime:F5},{(animator.IsInTransition(0) ? 1 : 0)},{animationRate:F5},{animator.deltaPosition.magnitude:F6},{feet[i].name},{foot.x:F5},{foot.y:F5},{foot.z:F5},{sole.x:F5},{sole.y:F5},{sole.z:F5},{clearance:F5},{(controllerGrounded ? 1 : 0)},{(floorHit ? 1 : 0)},{(contact ? 1 : 0)},{trial.repetition},{(support ? 1 : 0)},{(limited ? 1 : 0)},{(pivotSwing ? 1 : 0)}"));
                                }
                                if (pivotInProgress && !groundedSupport)
                                    unsupportedPivotFrames++;
                            }
                        }
                    }
                    Debug.Log($"Chef gait {variant} {kg} kg: walk={testedWalkSpeed:F3}, slowed={slowedSpeed:F3} m/s, turn={turnAngle:F1}°, moving contacts={movingContacts[0]}/{movingContacts[1]}");
                    Assert.That(testedWalkSpeed, Is.GreaterThan(2f));
                    Assert.That(steadyWalkMinimum / testedWalkSpeed, Is.GreaterThan(.93f),
                        "The steady walk must stay clear of arena collisions.");
                    Assert.That(slowedSpeed / testedWalkSpeed, Is.InRange(.59f, .71f));
                    Assert.That(sawIdle && sawWalk, Is.True);
                    Assert.That(movingContacts.Min(), Is.GreaterThan(2));
                    Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), Is.True);
                    yield return SceneManager.UnloadSceneAsync(scene);
                }
                if (capture)
                {
                    AsyncGPUReadback.WaitAllRequests();
                    foreach (var (path, pixels) in images)
                        File.WriteAllBytes(path, ImageConversion.EncodeArrayToPNG(pixels,
                            UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm, CaptureWidth, CaptureHeight));
                }
                Assert.That(pivotViolations, Is.Empty, string.Join("\n", pivotViolations));
            }
            finally
            {
                if (scene.IsValid() && scene.isLoaded)
                    SceneManager.UnloadSceneAsync(scene);
                Object.Destroy(baked);
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = originalBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = originalInput;
            }
        }

        private const int CaptureWidth = 640;
        private const int CaptureHeight = 360;

        private static void Capture(Camera camera, string path, List<(string Path, byte[] Pixels)> images)
        {
            var target = RenderTexture.GetTemporary(CaptureWidth, CaptureHeight, 24, RenderTextureFormat.ARGB32);
            try
            {
                var request = new UniversalRenderPipeline.SingleCameraRequest { destination = target };
                RenderPipeline.SubmitRenderRequest(camera, request);
                AsyncGPUReadback.Request(target, 0, TextureFormat.RGBA32, requestResult =>
                {
                    try
                    {
                        if (!requestResult.hasError)
                            images.Add((path, requestResult.GetData<byte>().ToArray()));
                    }
                    finally
                    {
                        RenderTexture.ReleaseTemporary(target);
                    }
                });
            }
            catch
            {
                RenderTexture.ReleaseTemporary(target);
                throw;
            }
        }
    }
}
#endif
