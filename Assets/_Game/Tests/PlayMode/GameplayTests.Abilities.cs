using System.Collections;
using System.Linq;
using DontFeedTheBeast.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed partial class GameplayTests
    {
        private PlayerAbilities Abilities => player.GetComponent<PlayerAbilities>();
        private AbilityTestTarget FindTrainingTarget() => scene.GetRootGameObjects()
            .Select(root => root.GetComponentInChildren<AbilityTestTarget>(includeInactive: true))
            .First(target => target != null);

        private AbilityTestTarget ActivateTrainingTarget()
        {
            var target = FindTrainingTarget();
            target.gameObject.SetActive(true);
            return target;
        }

        [UnityTest]
        public IEnumerator NormalGameplayKeepsTheTrainingTargetInactive()
        {
            var target = FindTrainingTarget();
            Assert.That(target.gameObject.activeInHierarchy, Is.False);
            Assert.That(target.GetComponentsInChildren<Renderer>(true).Any(renderer => renderer.gameObject.activeInHierarchy), Is.False);
            Assert.That(target.GetComponentsInChildren<Collider>(true).Any(collider => collider.gameObject.activeInHierarchy), Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator GameplayChefGrowsWithinLightBandAndBeyond320WithoutScalingController()
        {
            var controller = player.GetComponent<CharacterController>();
            float radius = controller.radius;
            float height = controller.height;
            Vector3 center = controller.center;
            var visual = player.GetComponentInChildren<ChefWeightVisual>();
            Assert.That(visual, Is.Not.Null);
            var shirt = visual.GetComponentsInChildren<SkinnedMeshRenderer>()
                .Single(renderer => renderer.name == "Chef Uniform");
            int loss = shirt.sharedMesh.GetBlendShapeIndex("WeightLoss");
            int gain = shirt.sharedMesh.GetBlendShapeIndex("WeightGain");
            int bulk = shirt.sharedMesh.GetBlendShapeIndex("WeightBulk");
            float previousMorph = float.NegativeInfinity;
            foreach (double weight in new[] { 16d, 26d, 36d, 60d, 80d, 120d, 220d, 320d, 500d, 1000d, 2000d })
            {
                SetWeight(weight);
                float morph = shirt.GetBlendShapeWeight(gain) + shirt.GetBlendShapeWeight(bulk)
                    - shirt.GetBlendShapeWeight(loss);
                Assert.That(morph, Is.GreaterThan(previousMorph), $"{weight} kg");
                previousMorph = morph;
            }
            yield return null;
            Assert.That(visual.GetComponentsInChildren<Collider>(), Is.Empty);
            Assert.That(controller.radius, Is.EqualTo(radius));
            Assert.That(controller.height, Is.EqualTo(height));
            Assert.That(controller.center, Is.EqualTo(center));
            Assert.That(player.localScale, Is.EqualTo(Vector3.one));
        }

        [UnityTest]
        public IEnumerator SceneStartsWithBellyUnlockedAndERequiresEightyKg()
        {
            stats.ResetForRun();
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).IsUnlocked, Is.True);
            Assert.That(Abilities.GetStatus(PlayerAttack.Shockwave).IsUnlocked, Is.False);
            Assert.That(Abilities.GetStatus(PlayerAttack.Shockwave).UnlockWeightKg, Is.EqualTo(80d));

            SetWeight(80d);
            Assert.That(Abilities.GetStatus(PlayerAttack.Shockwave).IsUnlocked, Is.True);
            SetWeight(77d);
            Assert.That(Abilities.GetStatus(PlayerAttack.Shockwave).IsUnlocked, Is.True);
            SetWeight(76.99d);
            SetWeight(79.99d);
            Assert.That(Abilities.GetStatus(PlayerAttack.Shockwave).IsUnlocked, Is.False);
            SetWeight(80d);
            Assert.That(Abilities.GetStatus(PlayerAttack.Shockwave).IsUnlocked, Is.True);

            SetWeight(37d);
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).IsUnlocked, Is.True);
            SetWeight(36.99d);
            SetWeight(39.99d);
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).IsUnlocked, Is.False);
            SetWeight(40d);
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).IsUnlocked, Is.True);
            yield return null;
        }

        [UnityTest]
        public IEnumerator LeftClickHitsOnceAtLowWeightAndHoldingDoesNotRepeat()
        {
            stats.ResetForRun();
            SetWeight(16d);
            AbilityTestTarget target = ActivateTrainingTarget();
            PutTargetInDirection(target, player.forward, 1.55f);

            var mouse = InputSystem.AddDevice<Mouse>();
            float previousCaptureDeltaTime = Time.captureDeltaTime;
            // Keep per-frame displacement above the target controller's minimum motion in fast batch runs.
            Time.captureDeltaTime = 1f / 60f;
            try
            {
                Vector3 originalPosition = target.transform.position;
                double before = stats.Current.Energy;
                int originalHealth = target.Health;
                InputState.Change(mouse, new MouseState { buttons = 1 });
                Assert.That(target.Health, Is.EqualTo(originalHealth - 1));
                Assert.That(stats.Current.Energy, Is.EqualTo(before - 6d));
                Assert.That(Abilities.GetStatus(PlayerAttack.ShoulderBash).CooldownRemaining,
                    Is.EqualTo(1.2f).Within(0.001f));
                Assert.That(Abilities.TryUse(PlayerAttack.ShoulderBash), Is.False);
                Assert.That(stats.Current.Energy, Is.EqualTo(before - 6d));
                yield return new WaitForSeconds(0.22f);
                Assert.That(Vector3.Dot(target.transform.position - originalPosition, player.forward),
                    Is.GreaterThan(0.08f));
                yield return new WaitForSeconds(1.15f);
                Assert.That(target.Health, Is.EqualTo(originalHealth - 1));
                Assert.That(Abilities.GetStatus(PlayerAttack.ShoulderBash).CooldownRemaining, Is.Zero);
            }
            finally
            {
                Time.captureDeltaTime = previousCaptureDeltaTime;
                InputSystem.RemoveDevice(mouse);
            }
        }

        [UnityTest]
        public IEnumerator AttackDeduplicatesSeveralCollidersOnTheSameTarget()
        {
            stats.ResetForRun();
            AbilityTestTarget target = ActivateTrainingTarget();
            PutTargetInDirection(target, player.forward, 1.4f);
            var duplicate = new GameObject("Second hurt collider");
            duplicate.transform.SetParent(target.transform, false);
            duplicate.transform.localPosition = Vector3.up * 0.7f;
            duplicate.AddComponent<SphereCollider>().radius = 0.2f;
            Physics.SyncTransforms();

            int health = target.Health;
            Assert.That(Abilities.TryUse(PlayerAttack.BellySlam), Is.True);
            Assert.That(target.Health, Is.EqualTo(health - 3));
            yield return null;
        }

        [UnityTest]
        public IEnumerator QStunsAheadAndEHitsAndPushesBehind()
        {
            stats.ResetForRun();
            AbilityTestTarget target = ActivateTrainingTarget();
            PutTargetInDirection(target, player.forward, 1.6f);
            Vector3 start = target.transform.position;
            int health = target.Health;
            double before = stats.Current.Energy;
            SetKeys(Key.Q);
            Assert.That(target.Health, Is.EqualTo(health - 3));
            Assert.That(target.IsStunned, Is.True);
            Assert.That(stats.Current.Energy, Is.EqualTo(before - 24d));
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).CooldownRemaining, Is.EqualTo(5f));

            SetKeys();
            yield return new WaitForSeconds(0.15f);
            Assert.That(Vector3.Distance(start, target.transform.position), Is.LessThan(0.02f));
            yield return new WaitForSeconds(0.72f);
            Assert.That(target.IsStunned, Is.False);

            SetWeight(80d);
            Vector3 direction = -player.forward;
            PutTargetInDirection(target, direction, 1.8f);
            start = target.transform.position;
            before = stats.Current.Energy;
            SetKeys(Key.E);
            Assert.That(target.Health, Is.EqualTo(health - 5));
            Assert.That(stats.Current.Energy, Is.EqualTo(before - 36d));
            Assert.That(Abilities.GetStatus(PlayerAttack.Shockwave).CooldownRemaining, Is.EqualTo(9f));
            SetKeys();
            yield return new WaitForSeconds(0.23f);
            Assert.That(Vector3.Dot(target.transform.position - start, direction), Is.GreaterThan(0.25f));
        }

        [UnityTest]
        public IEnumerator LockedAndUnaffordableAttacksCostNothingAndPauseDiscardsInput()
        {
            stats.ResetForRun();
            double before = stats.Current.Energy;
            Assert.That(Abilities.TryUse(PlayerAttack.Shockwave), Is.False);
            Assert.That(stats.Current.Energy, Is.EqualTo(before));
            stats.ApplyResourceDelta(energy: -98d);
            before = stats.Current.Energy;
            Assert.That(Abilities.TryUse(PlayerAttack.ShoulderBash), Is.False);
            Assert.That(stats.Current.Energy, Is.EqualTo(before));
            Assert.That(Abilities.GetStatus(PlayerAttack.ShoulderBash).CooldownRemaining, Is.Zero);
            stats.ApplyResourceDelta(energy: 98d);
            Assert.That(Abilities.TryUse(PlayerAttack.ShoulderBash), Is.True);
            float remaining = Abilities.GetStatus(PlayerAttack.ShoulderBash).CooldownRemaining;
            clock.Pause();
            try
            {
                double elapsed = clock.RunElapsedTime;
                before = stats.Current.Energy;
                SetKeys(Key.Q, Key.Space);
                yield return new WaitForSecondsRealtime(0.15f);
                Assert.That(clock.RunElapsedTime, Is.EqualTo(elapsed));
                Assert.That(stats.Current.Energy, Is.EqualTo(before));
                Assert.That(Abilities.GetStatus(PlayerAttack.ShoulderBash).CooldownRemaining, Is.EqualTo(remaining));
            }
            finally
            {
                clock.Resume();
            }
            yield return null;
            yield return null;
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).CooldownRemaining, Is.Zero);
            Assert.That(dodge.CooldownRemaining, Is.Zero);
            SetKeys();
        }

        [UnityTest]
        public IEnumerator ResumeCannotChargeAnAttackBeforeSimulationAdvances()
        {
            stats.ResetForRun();
            AbilityTestTarget target = ActivateTrainingTarget();
            PutTargetInDirection(target, player.forward, 1.5f);
            clock.Pause();
            yield return null;
            yield return null;

            int health = target.Health;
            double energy = stats.Current.Energy;
            clock.Resume();
            Assert.That(clock.DeltaTime, Is.Zero);
            Assert.That(Abilities.GetStatus(PlayerAttack.ShoulderBash).CanUse, Is.False);
            Assert.That(Abilities.TryUse(PlayerAttack.ShoulderBash), Is.False);
            Assert.That(Abilities.GetStatus(PlayerAttack.ShoulderBash).CooldownRemaining, Is.Zero);
            Assert.That(stats.Current.Energy, Is.EqualTo(energy));
            Assert.That(target.Health, Is.EqualTo(health));

            yield return null;
            Assert.That(Abilities.TryUse(PlayerAttack.ShoulderBash), Is.True);
            Assert.That(target.Health, Is.EqualTo(health - 1));
        }

        [UnityTest]
        public IEnumerator ResetClearsAttackAndDodgeCooldownsAndDeathRejectsAttacks()
        {
            stats.ResetForRun();
            SetWeight(100d);
            Assert.That(Abilities.TryUse(PlayerAttack.Shockwave), Is.True);
            SetKeys(Key.Space);
            yield return null;
            yield return null;
            Assert.That(dodge.CooldownRemaining, Is.Positive);
            stats.ResetForRun();
            Assert.That(Abilities.GetStatus(PlayerAttack.Shockwave).CooldownRemaining, Is.Zero);
            Assert.That(Abilities.GetStatus(PlayerAttack.Shockwave).IsUnlocked, Is.False);
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).IsUnlocked, Is.True);
            Assert.That(dodge.CooldownRemaining, Is.Zero);
            Assert.That(clock.RunElapsedTime, Is.Zero);

            Assert.That(stats.TryTakeDamage(PlayerStats.MaximumHealth), Is.True);
            Assert.That(stats.Current.IsAlive, Is.False);
            double before = stats.Current.Energy;
            Assert.That(Abilities.TryUse(PlayerAttack.ShoulderBash), Is.False);
            Assert.That(stats.Current.Energy, Is.EqualTo(before));
            double survived = clock.RunElapsedTime;
            yield return null;
            double simulationTime = clock.ElapsedTime;
            yield return new WaitForSecondsRealtime(0.12f);
            Assert.That(clock.IsPaused, Is.True);
            Assert.That(clock.ElapsedTime, Is.EqualTo(simulationTime));
            Assert.That(clock.RunElapsedTime, Is.EqualTo(survived));
        }

        [UnityTest]
        public IEnumerator SolidBarrierProtectsTargetFromAttack()
        {
            stats.ResetForRun();
            AbilityTestTarget target = ActivateTrainingTarget();
            PutTargetInDirection(target, player.forward, 1.65f);
            var barrier = new GameObject("Attack obstruction");
            barrier.transform.SetParent(target.transform.parent);
            barrier.transform.SetPositionAndRotation(player.position + player.forward * 0.85f + Vector3.up * 0.9f,
                player.rotation);
            barrier.AddComponent<BoxCollider>().size = new Vector3(1.4f, 1.8f, 0.12f);
            Physics.SyncTransforms();

            int health = target.Health;
            Assert.That(Abilities.TryUse(PlayerAttack.BellySlam), Is.True);
            Assert.That(target.Health, Is.EqualTo(health));
            yield return null;
        }

        [UnityTest]
        public IEnumerator InsufficientEnergyDoesNotStartCooldownHitTargetOrPublishEffect()
        {
            stats.ResetForRun();
            AbilityTestTarget target = ActivateTrainingTarget();
            PutTargetInDirection(target, player.forward, 1.6f);
            stats.ApplyResourceDelta(energy: -99d);
            int health = target.Health;
            int effects = 0;
            Abilities.AttackUsed += (_, _, _, _) => effects++;

            Assert.That(Abilities.TryUse(PlayerAttack.BellySlam), Is.False);
            Assert.That(stats.Current.Energy, Is.EqualTo(1d));
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).CooldownRemaining, Is.Zero);
            Assert.That(target.Health, Is.EqualTo(health));
            Assert.That(target.IsStunned, Is.False);
            Assert.That(effects, Is.Zero);
            Assert.That(player.Find("Ability Pulse"), Is.Null);
            yield return null;
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator SerializedTuningDrivesCostCooldownDamageRangeKnockbackAndStun()
        {
            stats.ResetForRun();
            using var serialized = new UnityEditor.SerializedObject(Abilities);
            Assert.That(serialized.FindProperty("gameClock").objectReferenceValue, Is.EqualTo(clock));
            Assert.That(serialized.FindProperty("inputActions").objectReferenceValue, Is.Not.Null);
            UnityEditor.SerializedProperty settings = serialized.FindProperty("bellySlam");
            Assert.That(settings, Is.Not.Null);
            settings.FindPropertyRelative("energyCost").floatValue = 9f;
            settings.FindPropertyRelative("cooldownSeconds").floatValue = 2f;
            settings.FindPropertyRelative("damage").intValue = 4;
            settings.FindPropertyRelative("range").floatValue = 1.2f;
            settings.FindPropertyRelative("knockback").floatValue = 3f;
            settings.FindPropertyRelative("stunSeconds").floatValue = 0.4f;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            AbilityTestTarget target = ActivateTrainingTarget();
            PutTargetInDirection(target, player.forward, 2f);
            int health = target.Health;
            Assert.That(Abilities.TryUse(PlayerAttack.BellySlam), Is.True);
            Assert.That(target.Health, Is.EqualTo(health));
            Assert.That(stats.Current.Energy, Is.EqualTo(91d));
            AbilityStatus status = Abilities.GetStatus(PlayerAttack.BellySlam);
            Assert.That(status.EnergyCost, Is.EqualTo(9f));
            Assert.That(status.CooldownRemaining, Is.EqualTo(2f));

            stats.ResetForRun();
            PutTargetInDirection(target, player.forward, 1.45f);
            Vector3 before = target.transform.position;
            float effectRange = 0f;
            Abilities.AttackUsed += (_, _, _, radius) => effectRange = radius;
            bool? nestedUse = null;
            void TryAgain(PlayerResourceSnapshot resources)
            {
                stats.ResourcesChanged -= TryAgain;
                nestedUse = Abilities.TryUse(PlayerAttack.BellySlam);
            }
            stats.ResourcesChanged += TryAgain;
            Assert.That(Abilities.TryUse(PlayerAttack.BellySlam), Is.True);
            Assert.That(nestedUse, Is.False);
            Assert.That(stats.Current.Energy, Is.EqualTo(91d));
            Assert.That(target.Health, Is.EqualTo(health - 4));
            Assert.That(target.IsStunned, Is.True);
            Assert.That(effectRange, Is.EqualTo(1.2f));
            float previousCaptureDeltaTime = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 60f;
            try
            {
                yield return new WaitForSeconds(0.17f);
                Assert.That(Vector3.Dot(target.transform.position - before, player.forward), Is.GreaterThan(0.08f));
                Assert.That(target.IsStunned, Is.True);
                yield return new WaitForSeconds(0.28f);
                Assert.That(target.IsStunned, Is.False);
            }
            finally
            {
                Time.captureDeltaTime = previousCaptureDeltaTime;
            }
        }
#endif

        [UnityTest]
        public IEnumerator PausedInputEventDeliveredAfterResumeIsDiscarded()
        {
            stats.ResetForRun();
            clock.Pause();
            try
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Q, Key.Space));
            }
            finally
            {
                clock.Resume();
            }
            InputSystem.Update();
            Assert.That(keyboard.qKey.isPressed, Is.True);
            yield return null;
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).CooldownRemaining, Is.Zero);
            Assert.That(dodge.CooldownRemaining, Is.Zero);
            Assert.That(stats.Current.Energy, Is.EqualTo(100d));

            SetKeys();
            yield return null;
            SetKeys(Key.Q);
            Assert.That(Abilities.GetStatus(PlayerAttack.BellySlam).CooldownRemaining, Is.Positive);
            SetKeys();
        }

        private void SetWeight(double weight) => stats.ApplyResourceDelta(weightKg: weight - stats.Current.WeightKg);

        private void PutTargetInDirection(AbilityTestTarget target, Vector3 direction, float distance)
        {
            var controller = target.GetComponent<CharacterController>();
            controller.enabled = false;
            Vector3 position = player.position + direction * distance;
            position.y = 0.04f;
            target.transform.position = position;
            controller.enabled = true;
            Physics.SyncTransforms();
        }
    }
}
