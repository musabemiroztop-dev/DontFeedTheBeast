using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.UI;
using DontFeedTheBeast.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace DontFeedTheBeast.Tests
{
    public sealed partial class AIProfilePlayModeTests
    {
        private const string LearningEvidenceVariable = "DFTB_STAGE6_LEARNING_EVIDENCE";
        private const string Stage9AEvidenceVariable = "DFTB_STAGE9A_EVIDENCE";
        private static readonly Vector3 TrainingSpawn = new(6f, .05f, -9f);

        [UnityTest, Timeout(120000)]
        public IEnumerator Stage9AMatchedGameplayProfilesLearnFromRealResults()
        {
            string directory = Environment.GetEnvironmentVariable(Stage9AEvidenceVariable);
            if (string.IsNullOrWhiteSpace(directory))
                Assert.Ignore("Set DFTB_STAGE9A_EVIDENCE to collect the matched Gameplay comparison.");
            Assert.That(Path.IsPathRooted(directory), Is.True);

            Find<IsometricFollowCamera>().SkipIntroduction(includeFutureRuns: true);
            var director = Find<LokmaciDirector>();
            director.enabled = false;
            var prefab = ((GameObject)typeof(LokmaciDirector)
                .GetField("prefab", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(director))
                .GetComponent<LokmaciEnemy>();
            var player = Find<PlayerStats>();
            var clock = Find<GameClock>();
            var zero = new QLearningPolicy();
            var trained = new QLearningPolicy();
            AIProfileSession.LoadIntoPolicy(AIProfileId.UntrainedPersonal, zero);
            AIProfileSession.LoadIntoPolicy(AIProfileId.PretrainedPersonal, trained);
            Assert.That(zero.TrainingCount, Is.Zero);
            Assert.That(trained.TrainingCount, Is.Positive);

            var keyboard = InputSystem.AddDevice<Keyboard>();
            float previousScale = Time.timeScale;
            float previousMax = Time.maximumDeltaTime;
            int previousFrameRate = Application.targetFrameRate;
            var previousBackground = InputSystem.settings.backgroundBehavior;
#if UNITY_EDITOR
            var previousEditorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
#endif
            var rows = new List<string> { "group,episode,attack_id,state,action,outcome,reward,q_before,q_after,visits,training,move_m" };
            try
            {
                Time.timeScale = 6f;
                Time.maximumDeltaTime = .07f;
                Application.targetFrameRate = 60;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
                InputSystem.settings.editorInputBehaviorInPlayMode =
                    InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
                yield return RecordGameplayAttacks("untrained", 24, 10949, zero, prefab, player, clock, keyboard, rows);
                yield return RecordGameplayAttacks("pretrained", 24, 10949, trained, prefab, player, clock, keyboard, rows);
                Directory.CreateDirectory(directory);
                File.WriteAllLines(Path.Combine(directory, "stage9a-attacks.csv"), rows);
                Assert.That(rows.Count, Is.EqualTo(49));
                var outcomes = rows.Skip(1).Select(row => row.Split(',')).ToArray();
                Assert.That(outcomes.Select(row => row[4]).Distinct().Count(), Is.EqualTo(3));
                Assert.That(outcomes.Select(row => row[5]), Does.Contain(nameof(AttackOutcome.Hit)).And.Contain(nameof(AttackOutcome.Missed)));
            }
            finally
            {
                Time.maximumDeltaTime = previousMax;
                Time.timeScale = previousScale;
                Application.targetFrameRate = previousFrameRate;
                InputSystem.settings.backgroundBehavior = previousBackground;
#if UNITY_EDITOR
                InputSystem.settings.editorInputBehaviorInPlayMode = previousEditorInput;
#endif
                if (keyboard.added)
                    InputSystem.RemoveDevice(keyboard);
            }
        }

        [UnityTest, Timeout(45000)]
        public IEnumerator Stage9AF3ReportsRealDecisionAndLearningAcrossPauseAndProfileChange()
        {
            Find<IsometricFollowCamera>().SkipIntroduction(includeFutureRuns: true);
            var director = Find<LokmaciDirector>();
            var clock = Find<GameClock>();
            var panel = Find<AIDiagnosticsPanel>();
            var plate = panel.transform.Find("AI Telemetry");
            var label = plate.Find("AI Değerleri").GetComponent<UnityEngine.UI.Text>();
            Assert.That(plate.gameObject.activeSelf, Is.False);
            var originalProfile = AIProfileSession.SelectedProfile;
            var previousBackground = InputSystem.settings.backgroundBehavior;
#if UNITY_EDITOR
            var previousEditorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
#endif
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                yield return null;
                Find<IsometricFollowCamera>().SkipIntroduction(includeFutureRuns: true);
                keyboard.MakeCurrent();
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F3));
                yield return WaitForPanel(() => plate.gameObject.activeSelf, "Initial F3 should open the panel.");
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
                long before = director.Policy.TrainingCount;
                float spawnDeadline = Time.realtimeSinceStartup + 15f;
                yield return new WaitUntil(() => director.Active || Time.realtimeSinceStartup >= spawnDeadline);
                Assert.That(director.Active, Is.Not.Null);
                var player = Find<PlayerStats>();
                var motor = player.GetComponent<CharacterController>();
                motor.enabled = false;
                player.transform.position = director.Active.transform.position + new Vector3(3f, .01f, 0f);
                motor.enabled = true;
                Physics.SyncTransforms();

                yield return WaitForPanel(() => label.text.Contains("Exploration") || label.text.Contains("Exploitation"),
                    "The panel should show a live attack decision.", 8f);
                string directory = Environment.GetEnvironmentVariable(Stage9AEvidenceVariable);
                CaptureStage9APanel(directory, "f3-decision.png", panel.GetComponentInParent<Canvas>(), Find<Camera>());
                yield return WaitForPanel(() => label.text.Contains("→") && director.Active.LastResolution.HasValue,
                    "The panel should show the Q change after the attack.", 8f);
                var result = director.Active.LastResolution.Value;
                var culture = CultureInfo.GetCultureInfo("tr-TR");
                Assert.That(label.text, Does.Contain($"Seçim  ·  {result.Attempt.Action}"));
                Assert.That(label.text, Does.Contain(result.Reward.Value.ToString("+0.##;-0.##;0", culture)));
                Assert.That(label.text, Does.Contain($"{result.QBefore.ToString("0.000", culture)} → {result.QAfter.ToString("0.000", culture)}"));
                Assert.That(director.Policy.TrainingCount, Is.EqualTo(before + 1));
                clock.Pause();
                string liveRow = label.text.Split('\n').First(line => line.StartsWith("Durum  ·  #", StringComparison.Ordinal));
                int liveState = int.Parse(liveRow.Split('#')[1].Split(' ')[0], CultureInfo.InvariantCulture);
                foreach (var action in new[] { AttackActions.A1, AttackActions.A2, AttackActions.A3 })
                    Assert.That(label.text, Does.Contain($"{action} {director.Policy.GetValue(liveState, action).ToString("0.000", culture)}"));
                CaptureStage9APanel(directory, "f3-learning.png", panel.GetComponentInParent<Canvas>(), Find<Camera>());

                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F3));
                yield return WaitForPanel(() => !plate.gameObject.activeSelf, "F3 should close the panel while paused.");
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F3));
                yield return WaitForPanel(() => plate.gameObject.activeSelf, "F3 should reopen the panel while paused.");
                Assert.That(clock.IsPaused, Is.True);
                Assert.That(director.Policy.TrainingCount, Is.EqualTo(before + 1));
                clock.Resume();
                Assert.That(director.SetProfile(AIProfileId.PretrainedPersonal), Is.True);
                yield return WaitForPanel(() => label.text.Contains("Ön eğitimli kişisel") && label.text.Contains("Son sonuç  ·  —"),
                    "Switching profiles should refresh the label and clear the previous attack.");
                Assert.That(label.text, Does.Contain($"Öğrenme  {director.Policy.TrainingCount}"));
            }
            finally
            {
                clock.Resume();
                AIProfileSession.SelectProfile(originalProfile);
                InputSystem.settings.backgroundBehavior = previousBackground;
#if UNITY_EDITOR
                InputSystem.settings.editorInputBehaviorInPlayMode = previousEditorInput;
#endif
                InputSystem.RemoveDevice(keyboard);
            }
        }

        private static IEnumerator WaitForPanel(Func<bool> condition, string message, float seconds = 3f)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!condition() && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(condition(), Is.True, message);
        }

        private static void CaptureStage9APanel(string directory, string file, Canvas canvas, Camera camera)
        {
            if (string.IsNullOrWhiteSpace(directory))
                return;
            Directory.CreateDirectory(directory);
            var target = RenderTexture.GetTemporary(1280, 720, 24);
            var texture = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var oldMode = canvas.renderMode;
            var oldCamera = canvas.worldCamera;
            var oldPlane = canvas.planeDistance;
            var oldActive = RenderTexture.active;
            var oldTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = target;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = camera.nearClipPlane + .2f;
                Canvas.ForceUpdateCanvases();
                RenderPipeline.SubmitRenderRequest(camera,
                    new UniversalRenderPipeline.SingleCameraRequest { destination = target });
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                File.WriteAllBytes(Path.Combine(directory, file), texture.EncodeToPNG());
            }
            finally
            {
                canvas.renderMode = oldMode;
                canvas.worldCamera = oldCamera;
                canvas.planeDistance = oldPlane;
                camera.targetTexture = oldTarget;
                RenderTexture.active = oldActive;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(texture);
                Canvas.ForceUpdateCanvases();
            }
        }

        [UnityTest, Timeout(240000)]
        public IEnumerator EvidenceFromRealGameplayAttacksOnSeparateRoutes()
        {
            string directory = Environment.GetEnvironmentVariable(LearningEvidenceVariable);
            if (string.IsNullOrWhiteSpace(directory))
                Assert.Ignore("Set DFTB_STAGE6_LEARNING_EVIDENCE to run the isolated headless experiment.");
            Assert.That(Path.IsPathRooted(directory), Is.True);
            string tracePath = Path.Combine(directory, "attacks.csv");
            string candidatePath = Path.Combine(directory, "pretrained_candidate.json");
            Assert.That(File.Exists(tracePath) || File.Exists(candidatePath), Is.False,
                "Use a fresh evidence directory.");

            Find<IsometricFollowCamera>().SkipIntroduction(includeFutureRuns: true);
            var director = Find<LokmaciDirector>();
            director.enabled = false;
            var prefab = ((GameObject)typeof(LokmaciDirector)
                .GetField("prefab", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(director))
                .GetComponent<LokmaciEnemy>();
            var player = Find<PlayerStats>();
            var clock = Find<GameClock>();
            var keyboard = InputSystem.AddDevice<Keyboard>();
            float previousScale = Time.timeScale;
            float previousMax = Time.maximumDeltaTime;
            int previousFrameRate = Application.targetFrameRate;
            var previousBackground = InputSystem.settings.backgroundBehavior;
#if UNITY_EDITOR
            var previousEditorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
#endif
            Directory.CreateDirectory(directory);
            var rows = new List<string> { "group,episode,attack_id,state,action,outcome,reward,q_before,q_after,visits,training,move_m" };
            var trained = new QLearningPolicy();
            try
            {
                Time.timeScale = 6f;
                Time.maximumDeltaTime = .07f;
                Application.targetFrameRate = 60;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
                InputSystem.settings.editorInputBehaviorInPlayMode =
                    InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
                yield return RecordGameplayAttacks("train", 108, 10513, trained, prefab, player, clock, keyboard, rows);
                var snapshot = QProfileSnapshot.FromPolicy(AIProfileId.PretrainedBase, trained);
                var heldOutCandidate = new QLearningPolicy();
                snapshot.ApplyTo(heldOutCandidate);
                yield return RecordGameplayAttacks("heldout-zero", 36, 10949, new QLearningPolicy(), prefab, player, clock, keyboard, rows);
                yield return RecordGameplayAttacks("heldout-trained", 36, 10949, heldOutCandidate, prefab, player, clock, keyboard, rows);
                File.WriteAllLines(tracePath, rows);
                Assert.That(rows.Count, Is.EqualTo(181));
                Assert.That(rows.Skip(1).Take(108).Select(row => row.Split(',')[4]).Distinct().Count(), Is.EqualTo(3));
                Assert.That(rows.Skip(1).Count(row => float.Parse(row.Split(',')[11], CultureInfo.InvariantCulture) > .2f),
                    Is.GreaterThan(30), "Scripted gameplay input must move the player in the experiment.");
                File.WriteAllText(candidatePath, QProfileJsonSerializer.Serialize(snapshot));
            }
            finally
            {
                Time.maximumDeltaTime = previousMax;
                Time.timeScale = previousScale;
                Application.targetFrameRate = previousFrameRate;
                InputSystem.settings.backgroundBehavior = previousBackground;
#if UNITY_EDITOR
                InputSystem.settings.editorInputBehaviorInPlayMode = previousEditorInput;
#endif
                if (keyboard.added)
                    InputSystem.RemoveDevice(keyboard);
            }
        }

        private IEnumerator RecordGameplayAttacks(string group, int episodes, int seed,
            QLearningPolicy policy, LokmaciEnemy prefab, PlayerStats player, GameClock clock,
            Keyboard keyboard, List<string> rows)
        {
            var choiceRandom = new Random(seed);
            var routeRandom = new Random(seed ^ 0x7364);
            var history = new DodgeReactionHistory();
            var motor = player.GetComponent<CharacterController>();
            var seen = new HashSet<AttackID>();
            for (int index = 0; index < episodes; index++)
            {
                player.ResetForRun();
                player.ApplyResourceDelta(weightKg: index % 2 == 0 ? 0d : 32d);
                InputState.Change(keyboard, new KeyboardState(), InputUpdateType.Dynamic);
                float distance = (group == "train" ? 3.2f : 3.6f) + (float)routeRandom.NextDouble() * 3f;
                motor.enabled = false;
                player.transform.position = TrainingSpawn + new Vector3(distance, .01f, (index % 3 - 1) * .35f);
                motor.enabled = true;
                Physics.SyncTransforms();
                var enemy = Object.Instantiate(prefab, TrainingSpawn, Quaternion.identity);
                SceneManager.MoveGameObjectToScene(enemy.gameObject, scene);
                enemy.Initialize(player, clock, Rect.MinMaxRect(-19, -16, 19, 16), policy, choiceRandom, history);

                try
                {
                    yield return Until(() => enemy.CurrentAttack.HasValue);
                    var attempt = enemy.CurrentAttack.Value;
                    long count = policy.TrainingCount;
                    long visits = policy.GetVisitCount(attempt.State, attempt.Action);
                    double q = policy.GetValue(attempt.State, attempt.Action);
                    Vector3 before = player.transform.position;
                    float warning = attempt.Action switch
                    {
                        AttackActions.A1 => LokmaciTuning.ProjectileWarning,
                        AttackActions.A2 => LokmaciTuning.BombWarning,
                        _ => LokmaciTuning.DashWarning
                    };

                    int route = index % 6;
                    if (route != 0 && route != 3)
                    {
                        float fraction = route <= 2 ? .25f : .67f;
                        if (group != "train")
                            fraction += .08f;
                        yield return new WaitForSeconds(warning * fraction);
                        var keys = route % 2 == 0
                            ? new KeyboardState(Key.W, Key.A)
                            : new KeyboardState(Key.S, Key.D, Key.Space);
                        InputState.Change(keyboard, keys, InputUpdateType.Dynamic);
                    }

                    yield return Until(() => enemy.LastResolution.HasValue);
                    var resolved = enemy.LastResolution.Value;
                    Assert.That(resolved.Attempt.ID, Is.EqualTo(attempt.ID));
                    Assert.That(seen.Add(attempt.ID), Is.True);
                    Assert.That(resolved.Reward, Is.Not.Null);
                    Assert.That(policy.TrainingCount, Is.EqualTo(count + 1));
                    Assert.That(policy.GetVisitCount(attempt.State, attempt.Action), Is.EqualTo(visits + 1));
                    Assert.That(resolved.QBefore, Is.EqualTo(q));
                    Assert.That(resolved.QAfter, Is.EqualTo(policy.GetValue(attempt.State, attempt.Action)));
                    float movement = Vector3.Distance(before, player.transform.position);
                    rows.Add(FormattableString.Invariant(
                        $"{group},{index},{attempt.ID},{attempt.State},{attempt.Action},{resolved.Outcome},{resolved.Reward:R},{q:R},{policy.GetValue(attempt.State, attempt.Action):R},{visits + 1},{policy.TrainingCount},{movement:R}"));
                }
                finally
                {
                    enemy.gameObject.SetActive(false);
                    Object.Destroy(enemy.gameObject);
                }
            }
        }
    }
}
