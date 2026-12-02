using System.Collections;
using DontFeedTheBeast.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed partial class GameplayTests
    {
        [UnityTest]
        public IEnumerator ResourceResetStartsAtTheGddValuesAndHeavyPlayerStillMoves()
        {
            stats.ApplyResourceDelta(weightKg: 100d, hunger: 15d, energy: -10d);
            stats.ResetForRun();
            Assert.That(stats.Current.WeightKg, Is.EqualTo(60d));
            Assert.That(stats.Current.Hunger, Is.EqualTo(20d));
            Assert.That(stats.Current.Energy, Is.EqualTo(100d));
            Assert.That(stats.Current.Health, Is.EqualTo(5));

            stats.ApplyResourceDelta(weightKg: 940d);
            SetKeys(Key.D);
            yield return new WaitForSeconds(0.23f);
            Vector3 start = player.position;
            double time = clock.ElapsedTime;
            yield return new WaitForSeconds(0.3f);
            double speed = Horizontal(player.position - start).magnitude / (clock.ElapsedTime - time);
            Assert.That(speed, Is.EqualTo(3.028d).Within(0.13d));
        }

        [UnityTest]
        public IEnumerator ResourceRatesFollowActualWalkingSprintingAndRestingAtTheWall()
        {
            stats.ApplyResourceDelta(energy: -45d);
            SetKeys(Key.D);
            yield return new WaitForSeconds(0.26f);
            PlayerResourceSnapshot before = stats.Current;
            double startTime = clock.ElapsedTime;
            yield return new WaitForSeconds(0.4f);
            double elapsed = clock.ElapsedTime - startTime;
            Assert.That((before.WeightKg - stats.Current.WeightKg) / elapsed, Is.EqualTo(0.08d).Within(0.009d));
            Assert.That((stats.Current.Energy - before.Energy) / elapsed, Is.EqualTo(4d).Within(0.2d));
            Assert.That((stats.Current.Hunger - before.Hunger) / elapsed, Is.EqualTo(0.5d).Within(0.02d));

            SetKeys(Key.D, Key.LeftShift);
            yield return null;
            before = stats.Current;
            startTime = clock.ElapsedTime;
            yield return new WaitForSeconds(0.42f);
            elapsed = clock.ElapsedTime - startTime;
            Assert.That((before.WeightKg - stats.Current.WeightKg) / elapsed, Is.EqualTo(0.50d).Within(0.04d));
            Assert.That((before.Energy - stats.Current.Energy) / elapsed, Is.EqualTo(9d).Within(0.5d));
            Assert.That((stats.Current.Hunger - before.Hunger) / elapsed, Is.EqualTo(0.8d).Within(0.04d));

            SetKeys();
            yield return new WaitForSeconds(0.4f);
            PlacePlayer(new Vector3(18.6f, 0.035f, 0f));
            SetKeys(Key.W, Key.D, Key.LeftShift);
            yield return new WaitForSeconds(0.5f);
            before = stats.Current;
            startTime = clock.ElapsedTime;
            Vector3 wallPosition = player.position;
            yield return new WaitForSeconds(0.35f);
            elapsed = clock.ElapsedTime - startTime;
            Assert.That(Horizontal(player.position - wallPosition).magnitude, Is.LessThan(0.02f));
            Assert.That(stats.Current.WeightKg, Is.EqualTo(before.WeightKg).Within(0.003d));
            Assert.That((stats.Current.Energy - before.Energy) / elapsed, Is.EqualTo(7d).Within(0.35d));
        }

        [UnityTest]
        public IEnumerator SprintExhaustionAllowsWalkingAndRecoveryUntilAFreshShiftPress()
        {
            stats.ApplyResourceDelta(energy: -99d);
            SetKeys(Key.D, Key.LeftShift);
            double lowestEnergy = stats.Current.Energy;
            double sprintStart = clock.ElapsedTime;
            while (clock.ElapsedTime - sprintStart < 0.22d)
            {
                yield return null;
                lowestEnergy = System.Math.Min(lowestEnergy, stats.Current.Energy);
            }
            yield return new WaitForSeconds(0.32f);
            Assert.That(lowestEnergy, Is.Zero);
            PlayerResourceSnapshot walking = stats.Current;
            Vector3 start = player.position;
            double time = clock.ElapsedTime;
            yield return new WaitForSeconds(0.28f);
            double speed = Horizontal(player.position - start).magnitude / (clock.ElapsedTime - time);
            Assert.That(speed, Is.EqualTo(5.89d).Within(0.2d));
            Assert.That(stats.Current.Energy, Is.GreaterThan(walking.Energy));

            SetKeys();
            yield return new WaitForSeconds(0.42f);
            SetKeys(Key.A, Key.LeftShift);
            yield return new WaitForSeconds(0.26f);
            start = player.position;
            time = clock.ElapsedTime;
            yield return new WaitForSeconds(0.17f);
            speed = Horizontal(player.position - start).magnitude / (clock.ElapsedTime - time);
            Assert.That(speed, Is.EqualTo(7.36d).Within(0.28d));
        }

        [UnityTest]
        public IEnumerator ResetClearsMomentumFromThePreviousRun()
        {
            Vector3 start = player.position;
            SetKeys(Key.D, Key.LeftShift);
            yield return new WaitForSeconds(0.25f);
            Vector3 position = player.position;
            Assert.That(Horizontal(position - start).magnitude, Is.GreaterThan(0.5f));
            SetKeys();
            stats.ResetForRun();

            yield return new WaitForSeconds(0.15f);
            Assert.That(Horizontal(player.position - position).magnitude, Is.LessThan(0.03f));
        }

        [UnityTest]
        public IEnumerator DodgeChargesOnceAndOnlyWhenAccepted()
        {
            int starts = 0;
            double energyAtStart = double.NaN;
            dodge.DodgeStarted += (_, _) =>
            {
                starts++;
                energyAtStart = stats.Current.Energy;
            };
            stats.ApplyResourceDelta(energy: -90d);
            SetKeys(Key.Space);
            yield return null;
            Assert.That(starts, Is.Zero);
            Assert.That(stats.Current.Energy, Is.GreaterThanOrEqualTo(10d));

            SetKeys();
            yield return null;
            stats.ApplyResourceDelta(energy: 18d - stats.Current.Energy);
            SetKeys(Key.Space);
            yield return null;
            Assert.That(starts, Is.EqualTo(1));
            Assert.That(energyAtStart, Is.Zero);
            Assert.That(stats.Current.Energy, Is.Zero);

            SetKeys();
            yield return new WaitForSeconds(0.28f);
            stats.ApplyResourceDelta(energy: 25d);
            double beforeRejected = stats.Current.Energy;
            SetKeys(Key.Space);
            yield return new WaitForSeconds(0.10f);
            Assert.That(starts, Is.EqualTo(1));
            Assert.That(stats.Current.Energy, Is.GreaterThanOrEqualTo(beforeRejected));
        }

        [UnityTest]
        public IEnumerator PauseFreezesResourcesStarvationAndCombatProtectionUntilResume()
        {
            float previousScale = Time.timeScale;
            try
            {
                Time.timeScale = 4f;
                stats.ApplyResourceDelta(hunger: 100d);
                double starvationStart = clock.ElapsedTime;
                yield return new WaitUntil(() => clock.ElapsedTime - starvationStart >= 11.2d);
                Assert.That(stats.Current.Health, Is.EqualTo(5));
                Assert.That(stats.TryTakeDamage(1), Is.True);
                Assert.That(stats.TryTakeDamage(1), Is.False);
                stats.ApplyResourceDelta(energy: -45d);
                clock.Pause();

                PlayerResourceSnapshot frozen = stats.Current;
                double protection = stats.CombatProtectionRemaining;
                Vector3 position = player.position;
                SetKeys(Key.D, Key.LeftShift, Key.Space);
                Assert.That(stats.TryTakeDamage(1), Is.False);
                Assert.That(stats.ApplyResourceDelta(hunger: -25d), Is.False);
                yield return new WaitForSecondsRealtime(0.32f);
                Assert.That(stats.Current.WeightKg, Is.EqualTo(frozen.WeightKg));
                Assert.That(stats.Current.Hunger, Is.EqualTo(frozen.Hunger));
                Assert.That(stats.Current.Energy, Is.EqualTo(frozen.Energy));
                Assert.That(stats.Current.Health, Is.EqualTo(frozen.Health));
                Assert.That(stats.CombatProtectionRemaining, Is.EqualTo(protection));
                Assert.That(player.position, Is.EqualTo(position));

                SetKeys();
                yield return null;
                clock.Resume();
                SetKeys(Key.D);
                yield return new WaitUntil(() => clock.ElapsedTime - starvationStart >= 11.65d);
                Assert.That(stats.Current.Health, Is.EqualTo(4));
                Assert.That(stats.CombatProtectionRemaining, Is.LessThan(protection));
                Assert.That(stats.Current.WeightKg, Is.LessThan(frozen.WeightKg));
                Assert.That(stats.Current.Energy, Is.GreaterThan(frozen.Energy));
                yield return new WaitUntil(() => clock.ElapsedTime - starvationStart >= 12.10d);
                Assert.That(stats.Current.Health, Is.EqualTo(3));
            }
            finally
            {
                clock.Resume();
                Time.timeScale = previousScale;
            }
        }

        [UnityTest]
        public IEnumerator DeathNotifiesOnceAndFreezesResourcesUntilAnExplicitReset()
        {
            SetKeys(Key.Space);
            yield return null;
            Assert.That(dodge.IsDodging, Is.True);

            int deaths = 0;
            int changes = 0;
            PlayerResourceSnapshot last = default;
            stats.Died += () => deaths++;
            stats.ResourcesChanged += snapshot =>
            {
                changes++;
                last = snapshot;
            };
            Assert.That(stats.TryTakeDamage(5), Is.True);
            Assert.That(stats.TryTakeDamage(1), Is.False);
            Assert.That(stats.ApplyResourceDelta(weightKg: 50d), Is.False);
            Assert.That(last.Health, Is.Zero);
            Assert.That(deaths, Is.EqualTo(1));
            Assert.That(dodge.IsDodging, Is.False);
            Assert.That(dodge.CooldownRemaining, Is.Zero);

            SetKeys(Key.W, Key.Space, Key.LeftShift);
            Vector3 position = player.position;
            yield return new WaitForSecondsRealtime(0.32f);
            Assert.That(player.position, Is.EqualTo(position));
            Assert.That(changes, Is.EqualTo(1));
            Assert.That(deaths, Is.EqualTo(1));

            stats.ResetForRun();
            Assert.That(last.Health, Is.EqualTo(5));
            Assert.That(changes, Is.EqualTo(2));
            Assert.That(stats.CombatProtectionRemaining, Is.Zero);
            Assert.That(deaths, Is.EqualTo(1));
            SetKeys();
            yield return null;
            Vector3 resetPosition = player.position;
            yield return new WaitForSeconds(0.15f);
            Assert.That(Horizontal(player.position - resetPosition).magnitude, Is.LessThan(0.02f));
        }
    }
}
