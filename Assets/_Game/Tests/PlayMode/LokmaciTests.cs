using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using DontFeedTheBeast.AI;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.World;
using DontFeedTheBeast.Audio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace DontFeedTheBeast.Tests
{
    public sealed class LokmaciTests
    {
        private const string Gameplay = "Assets/_Game/Scenes/Gameplay.unity";
        private Scene scene;
        private PlayerStats player;
        private GameClock clock;
        private IsometricFollowCamera cameraFollow;
        private LokmaciDirector director;
        private LokmaciEnemy prefab;
        private Keyboard keyboard;
        private InputSettings.BackgroundBehavior originalBackgroundBehavior;
        private float originalMaximumDeltaTime;
#if UNITY_EDITOR
        private InputSettings.EditorInputBehaviorInPlayMode originalEditorInputBehavior;
#endif

        [UnitySetUp]
        public IEnumerator LoadGameplay()
        {
            originalMaximumDeltaTime = Time.maximumDeltaTime;
            originalBackgroundBehavior = InputSystem.settings.backgroundBehavior;
            Time.maximumDeltaTime = .05f;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            originalEditorInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync(Gameplay, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(Gameplay);
            player = Find<PlayerStats>();
            clock = Find<GameClock>();
            cameraFollow = Find<IsometricFollowCamera>();
            director = Find<LokmaciDirector>();
            prefab = ((GameObject)Field("prefab").GetValue(director)).GetComponent<LokmaciEnemy>();
            director.enabled = false;
            cameraFollow.SkipIntroduction(includeFutureRuns: true);
            PlacePlayer(new Vector3(10.5f, .06f, -9f));
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator UnloadGameplay()
        {
            if (clock != null)
                clock.Resume();
            if (scene.IsValid() && scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(scene);
            if (keyboard != null && keyboard.added)
                InputSystem.RemoveDevice(keyboard);
            Time.maximumDeltaTime = originalMaximumDeltaTime;
            InputSystem.settings.backgroundBehavior = originalBackgroundBehavior;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = originalEditorInputBehavior;
#endif
        }

        [UnityTest]
        public IEnumerator PolicySelectsA1AndMovingProjectileDamagesOnce() =>
            VerifyHit(AttackActions.A1, "A1 Aim Warning");

        [UnityTest]
        public IEnumerator PolicySelectsA2AndBombDamagesOnlyAfterItsWarning() =>
            VerifyHit(AttackActions.A2, "A2 Blast Warning");

        [UnityTest]
        public IEnumerator PolicySelectsA3AndItsActiveHitboxDamagesOnce() =>
            VerifyHit(AttackActions.A3, "A3 Charge Warning");

        [UnityTest]
        public IEnumerator DashWarningCoversTheSweptHitboxAndStopsAtCoverAddedDuringWindup()
        {
            int health = player.Current.Health;
            LokmaciEnemy enemy = Spawn(AttackActions.A3);
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for dash warning");
            Assert.That(enemy.CurrentAttack.Value.Action, Is.EqualTo(AttackActions.A3));

            Transform warning = enemy.transform.Find("A3 Charge Warning");
            var hitbox = enemy.transform.Find("A3 Active Hitbox").GetComponent<BoxCollider>();
            Vector3 boxCenter = hitbox.transform.TransformPoint(hitbox.center);
            float leadingOffset = boxCenter.x - enemy.transform.position.x + hitbox.size.z * .5f;
            MeshRenderer[] stripes = warning.GetComponentsInChildren<MeshRenderer>();
            Assert.That(stripes.Min(stripe => stripe.bounds.min.x),
                Is.EqualTo(boxCenter.x - hitbox.size.z * .5f).Within(.015f));
            Assert.That(stripes.Max(stripe => stripe.bounds.max.x),
                Is.EqualTo(boxCenter.x + hitbox.size.z * .5f + LokmaciTuning.DashRange).Within(.015f));

            var cover = new GameObject("Dash cover");
            SceneManager.MoveGameObjectToScene(cover, scene);
            cover.transform.position = new Vector3(9.25f, .65f, -9f);
            cover.AddComponent<BoxCollider>().size = new Vector3(.08f, 1.3f, 2.2f);
            Physics.SyncTransforms();

            yield return Until(() => enemy.LastResolution.HasValue, "waiting for the dash to stop at cover");
            Assert.That(enemy.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.Missed));
            Assert.That(player.Current.Health, Is.EqualTo(health));
            Assert.That(enemy.transform.position.x + leadingOffset,
                Is.LessThanOrEqualTo(cover.GetComponent<BoxCollider>().bounds.min.x + .015f));
        }

        [UnityTest]
        public IEnumerator PolicyMasksDashWhenCoverClipsTheEdgeOfItsHitbox()
        {
            var cover = new GameObject("Dash lateral cover");
            SceneManager.MoveGameObjectToScene(cover, scene);
            cover.transform.position = new Vector3(8.6f, .65f, -8.39f);
            cover.AddComponent<BoxCollider>().size = new Vector3(.10f, 1.3f, .10f);
            Physics.SyncTransforms();

            LokmaciEnemy enemy = Spawn(AttackActions.A3);
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for a valid non-dash attack");
            Assert.That(enemy.CurrentAttack.Value.Action, Is.Not.EqualTo(AttackActions.A3));
        }

        [UnityTest]
        public IEnumerator DashSweepsBetweenFrameEndpointsAndHitsOutsideTheBodyPath()
        {
            int health = player.Current.Health;
            LokmaciEnemy enemy = Spawn(AttackActions.A3);
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for dash warning");
            Assert.That(enemy.CurrentAttack.Value.Action, Is.EqualTo(AttackActions.A3));
            PlacePlayer(new Vector3(8.5f, .06f, -7.93f));

            // Drive one deliberately long attack step without depending on runner frame rate.
            var dash = enemy.GetComponent<DashAttack>();
            Type action = typeof(DashAttack).GetInterface("IAttackAction");
            action.GetMethod("Launch").Invoke(dash, null);
            var outcome = (AttackOutcome?)action.GetMethod("Step").Invoke(dash, new object[] { .333f });
            Assert.That(outcome, Is.EqualTo(AttackOutcome.Hit));
            Assert.That(player.Current.Health, Is.EqualTo(health - 1));
        }

        private IEnumerator VerifyHit(AttackActions action, string warningName)
        {
            using var sound = new SoundCapture();
            LokmaciEnemy enemy = Spawn(action);
            long count = enemy.TrainingCount;
            int health = player.Current.Health;
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for the policy to choose");
            AttackAttempt attempt = enemy.CurrentAttack.Value;
            Assert.That(attempt.Action, Is.EqualTo(action));
            Assert.That(enemy.transform.Find(warningName).gameObject.activeInHierarchy, Is.True);
            double startedAt = clock.ElapsedTime;
            var animator = VisualAnimator(enemy);
            string pose = action switch
            {
                AttackActions.A1 => "Throw",
                AttackActions.A2 => "Bomb",
                _ => "ChargeReady"
            };
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName(pose), pose);

            if (action == AttackActions.A1)
            {
                Assert.That(sound.Cues.Contains(SoundCue.ProjectileThrow), Is.False);
                Transform shot = enemy.transform.Find("A1 Food Projectile");
                yield return Until(() => shot.gameObject.activeInHierarchy, "waiting for the projectile");
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Throw"), Is.True);
                Assert.That(sound.Cues, Does.Contain(SoundCue.ProjectileThrow));
                Capture("a1-throw");
                Vector3 initial = shot.position;
                yield return Until(() => Vector3.Distance(initial, shot.position) > .15f, "checking projectile motion");
            }
            if (action == AttackActions.A2)
            {
                Assert.That(sound.Cues, Does.Contain(SoundCue.BombWarning));
                yield return new WaitForSeconds(.9f);
                Assert.That(enemy.CurrentAttack.HasValue, Is.True);
                Assert.That(player.Current.Health, Is.EqualTo(health));
                Assert.That(sound.Cues.Contains(SoundCue.BombBurst), Is.False);
                Capture("a2-bomb");
            }
            if (action == AttackActions.A3)
            {
                Assert.That(sound.Cues, Does.Contain(SoundCue.DashWarning));
                Assert.That(sound.Cues.Contains(SoundCue.DashRush), Is.False);
                var dash = enemy.GetComponent<DashAttack>();
                Assert.That(dash.HitboxActive, Is.False);
                Vector3 before = enemy.transform.position;
                yield return Until(() => dash.HitboxActive, "waiting for the active dash hitbox");
                Assert.That(enemy.transform.position.x, Is.GreaterThan(before.x));
                yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Charge"), "charge pose");
                Assert.That(sound.Cues, Does.Contain(SoundCue.DashRush));
                Capture("a3-charge");
            }

            yield return Until(() => enemy.LastResolution.HasValue, "waiting for the attack result");
            Assert.That(enemy.LastResolution.Value.Attempt.ID, Is.EqualTo(attempt.ID));
            var cues = action switch
            {
                AttackActions.A1 => new[] { SoundCue.ProjectileThrow, SoundCue.ProjectileImpact },
                AttackActions.A2 => new[] { SoundCue.BombWarning, SoundCue.BombBurst },
                _ => new[] { SoundCue.DashWarning, SoundCue.DashRush, SoundCue.DashImpact }
            };
            CollectionAssert.AreEqual(cues, sound.Cues.Where(cue => cues.Contains(cue)));
            Assert.That(enemy.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.Hit));
            if (action == AttackActions.A2)
                Assert.That(clock.ElapsedTime - startedAt, Is.InRange(1.55d, 1.75d));
            Assert.That(player.Current.Health, Is.EqualTo(health - 1));
            Assert.That(enemy.TrainingCount, Is.EqualTo(count + 1));
            Assert.That(enemy.GetComponent<DashAttack>().HitboxActive, Is.False);
            yield return new WaitForSeconds(.2f);
            Assert.That(enemy.TrainingCount, Is.EqualTo(count + 1));
            Assert.That(player.Current.Health, Is.EqualTo(health - 1));
        }

        [UnityTest]
        public IEnumerator DodgeMovesOffProjectileLineAndHeavyPlayerWalksOutOfBomb()
        {
            LokmaciEnemy enemy = Spawn(AttackActions.A1);
            int health = player.Current.Health;
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for projectile warning");
            Vector3 origin = player.transform.position;
            SetKeys(Key.W, Key.Space);
            yield return new WaitForSeconds(.26f);
            SetKeys();
            yield return Until(() => enemy.LastResolution.HasValue, "waiting for projectile miss");
            Assert.That(Mathf.Abs(player.transform.position.z - origin.z), Is.GreaterThan(.8f));
            Assert.That(enemy.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.Missed));
            Assert.That(player.Current.Health, Is.EqualTo(health));
            Object.Destroy(enemy.gameObject);
            yield return null;

            PlacePlayer(origin);
            Assert.That(player.ApplyResourceDelta(weightKg: 2000d - player.Current.WeightKg), Is.True);
            enemy = Spawn(AttackActions.A2);
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for heavy player's bomb warning");
            SetKeys(Key.W);
            yield return Until(() => enemy.LastResolution.HasValue, "waiting for bomb miss");
            SetKeys();
            Assert.That(Vector3.Distance(player.transform.position, origin), Is.GreaterThan(LokmaciTuning.BombRadius));
            Assert.That(enemy.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.Missed));
            Assert.That(player.Current.Health, Is.EqualTo(health));
        }

        [UnityTest]
        public IEnumerator CombatProtectionProducesNeutralResolution()
        {
            LokmaciEnemy enemy = Spawn(AttackActions.A2);
            long count = enemy.TrainingCount;
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for bomb");
            yield return new WaitForSeconds(1.15f);
            Assert.That(player.TryTakeDamage(1), Is.True);
            int health = player.Current.Health;
            yield return Until(() => enemy.LastResolution.HasValue, "waiting for protected contact");
            Assert.That(enemy.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.Invulnerable));
            Assert.That(enemy.LastResolution.Value.Reward, Is.Zero);
            Assert.That(enemy.TrainingCount, Is.EqualTo(count + 1));
            Assert.That(player.Current.Health, Is.EqualTo(health));
        }

        [UnityTest]
        public IEnumerator PauseFreezesWindupAndRunResetCancelsWithoutLearning()
        {
            LokmaciEnemy enemy = Spawn(AttackActions.A2);
            long count = enemy.TrainingCount;
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for bomb");
            AttackID id = enemy.CurrentAttack.Value.ID;
            var animator = VisualAnimator(enemy);
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Bomb"), "bomb pose");
            double pausedAt = clock.ElapsedTime;
            clock.Pause();
            float poseTime = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
            yield return new WaitForSecondsRealtime(.18f);
            Assert.That(clock.ElapsedTime, Is.EqualTo(pausedAt));
            Assert.That(enemy.CurrentAttack.Value.ID, Is.EqualTo(id));
            Assert.That(enemy.transform.Find("A2 Blast Warning").gameObject.activeInHierarchy, Is.True);
            Assert.That(enemy.LastResolution, Is.Null);
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, Is.EqualTo(poseTime).Within(.01f));

            player.ResetForRun();
            Assert.That(enemy.CurrentAttack, Is.Null);
            Assert.That(enemy.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.TechnicalCancel));
            Assert.That(enemy.LastResolution.Value.Attempt.ID, Is.EqualTo(id));
            Assert.That(enemy.TrainingCount, Is.EqualTo(count));
            Assert.That(enemy.transform.Find("A2 Blast Warning").gameObject.activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator BellySlamInterruptsDashBeforeItsHitboxActivates()
        {
            LokmaciEnemy enemy = Spawn(AttackActions.A3);
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for dash warning");
            PlacePlayer(enemy.transform.position + Vector3.right * 1.65f);
            player.transform.rotation = Quaternion.LookRotation(Vector3.left);
            int health = enemy.Health;
            SetKeys(Key.Q);
            yield return Until(() => enemy.LastResolution.HasValue, "waiting for interruption");
            SetKeys();
            Assert.That(enemy.Health, Is.LessThan(health));
            Assert.That(enemy.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.Interrupted));
            Assert.That(enemy.LastResolution.Value.Reward, Is.EqualTo(-4d));
            Assert.That(enemy.GetComponent<DashAttack>().HitboxActive, Is.False);
        }

        [UnityTest]
        public IEnumerator DirectorSpawnsOneVisibleEnemyAndRespawnClockFreezes()
        {
            using var sound = new SoundCapture();
            director.transform.position = new Vector3(6.1f, .05f, -9f);
            Field("initialDelay").SetValue(director, .12f);
            Field("respawnDelay").SetValue(director, .35f);
            director.enabled = true;
            yield return Until(() => director.Active != null, "waiting for first spawn");
            LokmaciEnemy original = director.Active;
            cameraFollow.SnapToTarget();
            Camera cam = cameraFollow.GetComponent<Camera>();
            Vector3 projected = cam.WorldToViewportPoint(original.transform.position + Vector3.up);
            Assert.That(projected.x, Is.InRange(.04f, .96f));
            Assert.That(projected.y, Is.InRange(.04f, .96f));
            Assert.That(projected.z, Is.Positive);
            var animator = VisualAnimator(original);
            Assert.That(animator.GetComponentInChildren<SkinnedMeshRenderer>().enabled, Is.True);
            Assert.That(original.GetComponentsInChildren<Animator>(), Has.Length.EqualTo(1));
            yield return Until(() => original.CurrentAttack.HasValue, "waiting for enemy attack before defeat");
            long count = original.TrainingCount;
            var food = Find<FoodSpawnDirector>();
            int score = food.RunScore;
            original.ReceiveHit(new AttackHit(50, Vector3.zero, 0));
            Assert.That(director.Active, Is.Null);
            Assert.That(sound.Cues, Does.Contain(SoundCue.LokmaciDeath));
            Assert.That(food.RunScore, Is.EqualTo(score + 20));
            original.ReceiveHit(new AttackHit(50, Vector3.zero, 0));
            Assert.That(food.RunScore, Is.EqualTo(score + 20));
            Assert.That(original.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.TechnicalCancel));
            Assert.That(original.TrainingCount, Is.EqualTo(count));
            Assert.That(animator.transform.parent, Is.EqualTo(director.transform));
            Assert.That(animator.GetComponentsInChildren<Collider>(), Is.Empty);
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Death"), "death pose");

            clock.Pause();
            yield return new WaitForSecondsRealtime(.45f);
            Assert.That(director.Active, Is.Null);
            clock.Resume();
            yield return Until(() => director.Active != null, "waiting for respawn");
            Assert.That(director.Active, Is.Not.SameAs(original));
            Assert.That(director.GetComponentsInChildren<LokmaciEnemy>().Length, Is.EqualTo(1));
            Assert.That(director.GetComponentsInChildren<Animator>(), Has.Length.EqualTo(1));
            player.ResetForRun();
            Assert.That(director.Active, Is.Null);
            Assert.That(director.GetComponentsInChildren<Animator>(), Is.Empty);
        }

        [UnityTest]
        public IEnumerator ImportedModelWalksAndPlaysHitFromGameplayDamage()
        {
            using var sound = new SoundCapture();
            PlacePlayer(new Vector3(13f, .06f, -9f));
            var enemy = Spawn(AttackActions.A1);
            var animator = VisualAnimator(enemy);
            Vector3 start = enemy.transform.position;
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"), "walk pose");
            Assert.That(Vector3.Distance(start, enemy.transform.position), Is.GreaterThan(.001f));
            enemy.ReceiveHit(new AttackHit(1, Vector3.zero, .2f));
            Assert.That(sound.Cues, Does.Contain(SoundCue.LokmaciHit));
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Hit"), "hit pose");
            yield return Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") ||
                                    animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"), "locomotion after hit");
        }

        [UnityTest]
        public IEnumerator PlayerDeathCancelsPendingAttackWithoutReward()
        {
            LokmaciEnemy enemy = Spawn(AttackActions.A2);
            long count = enemy.TrainingCount;
            yield return Until(() => enemy.CurrentAttack.HasValue, "waiting for bomb");
            Assert.That(player.TryTakeDamage(100), Is.True);
            yield return Until(() => enemy.LastResolution.HasValue, "waiting for death cancellation");
            Assert.That(enemy.LastResolution.Value.Outcome, Is.EqualTo(AttackOutcome.TechnicalCancel));
            Assert.That(enemy.TrainingCount, Is.EqualTo(count));
        }

        private LokmaciEnemy Spawn(AttackActions preferred)
        {
            var policy = new QLearningPolicy();
            for (int state = 0; state < StateEncoder.StateCount; state++)
                policy.Update(state, preferred, 10, null);
            var enemy = Object.Instantiate(prefab, new Vector3(6f, .05f, -9f), Quaternion.identity);
            SceneManager.MoveGameObjectToScene(enemy.gameObject, scene);
            enemy.Initialize(player, clock, Rect.MinMaxRect(-19, -16, 19, 16),
                policy, new ExploitRandom(), new DodgeReactionHistory());
            return enemy;
        }

        private void PlacePlayer(Vector3 position)
        {
            var collider = player.GetComponent<CharacterController>();
            collider.enabled = false;
            player.transform.position = position;
            collider.enabled = true;
            Physics.SyncTransforms();
        }

        private T Find<T>() where T : Component => scene.GetRootGameObjects()
            .Select(root => root.GetComponentInChildren<T>()).First(component => component != null);

        private static Animator VisualAnimator(LokmaciEnemy enemy) =>
            enemy.GetComponentInChildren<LokmaciAnimation>().GetComponent<Animator>();

        private void Capture(string name)
        {
            string output = Environment.GetEnvironmentVariable("DFTB_LOKMACI_IMAGES");
            if (string.IsNullOrEmpty(output))
                return;

            Directory.CreateDirectory(output);
            var camera = cameraFollow.GetComponent<Camera>();
            var target = RenderTexture.GetTemporary(960, 540, 24);
            var texture = new Texture2D(960, 540, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            try
            {
                RenderPipeline.SubmitRenderRequest(camera,
                    new UniversalRenderPipeline.SingleCameraRequest { destination = target });
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
                File.WriteAllBytes(Path.Combine(output, name + ".png"), texture.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(texture);
            }
        }

        private void SetKeys(params Key[] keys) =>
            InputState.Change(keyboard, new KeyboardState(keys), InputUpdateType.Dynamic);

        private static FieldInfo Field(string name) => typeof(LokmaciDirector)
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);

        private static IEnumerator Until(Func<bool> predicate, string reason)
        {
            double deadline = Time.realtimeSinceStartupAsDouble + 6d;
            while (!predicate())
            {
                Assert.That(Time.realtimeSinceStartupAsDouble, Is.LessThan(deadline), reason);
                yield return null;
            }
        }

        private sealed class ExploitRandom : Random
        {
            public override double NextDouble() => .999;
            public override int Next(int maxValue) => 0;
        }
    }
}
