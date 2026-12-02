using System.Collections;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using DontFeedTheBeast.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed class GameplayHudTests
    {
        private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";
        private Scene scene;
        private GameplayHud hud;
        private PlayerStats stats;
        private PlayerAbilities abilities;
        private GameClock clock;
        private float previousMaximumDeltaTime;

        [UnitySetUp]
        public IEnumerator LoadGameplay()
        {
            previousMaximumDeltaTime = Time.maximumDeltaTime;
            Time.maximumDeltaTime = 0.05f;
            yield return SceneManager.LoadSceneAsync(ScenePath, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByPath(ScenePath);
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                hud ??= root.GetComponentInChildren<GameplayHud>();
                stats ??= root.GetComponentInChildren<PlayerStats>();
                abilities ??= root.GetComponentInChildren<PlayerAbilities>();
                clock ??= root.GetComponentInChildren<GameClock>();
            }

            Assert.That(hud, Is.Not.Null);
            Assert.That(stats, Is.Not.Null);
            Assert.That(abilities, Is.Not.Null);
            Assert.That(clock, Is.Not.Null);
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                root.GetComponent<DontFeedTheBeast.World.IsometricFollowCamera>()?.SkipIntroduction(includeFutureRuns: true);
                if (root.TryGetComponent(out FoodSpawnDirector food))
                    food.enabled = false;
            }
            stats.ResetForRun();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator UnloadGameplay()
        {
            if (scene.IsValid() && scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(scene);
            Time.maximumDeltaTime = previousMaximumDeltaTime;
            hud = null;
            stats = null;
            abilities = null;
            clock = null;
        }

        [UnityTest]
        public IEnumerator HudShowsLiveValuesAndFiveHeartSlots()
        {
            Assert.That(ReadLabel("WeightValue"), Is.EqualTo("60,0 kg"));
            Assert.That(ReadLabel("HungerValue"), Is.EqualTo("%20"));
            Assert.That(ReadLabel("EnergyValue"), Is.EqualTo("%100"));
            Assert.That(ReadLabel("ScoreValue"), Is.EqualTo("0"));
            Assert.That(ReadLabel("TimeValue"), Is.EqualTo("00:00"));
            Assert.That(Find("Hearts").childCount, Is.EqualTo(5));
            Assert.That(Find("Heart5Fill").gameObject.activeSelf, Is.True);
            Canvas.ForceUpdateCanvases();
            Assert.That(Find("Heart5Fill").GetComponent<CanvasRenderer>().GetMesh().vertexCount, Is.Positive);
            Assert.That(Find("EnergyFill").GetComponent<CanvasRenderer>().GetMesh().vertexCount, Is.Positive);

            stats.ApplyResourceDelta(weightKg: -0.1d);
            yield return null;
            Assert.That(ReadLabel("WeightValue"), Is.EqualTo("59,9 kg"));

            stats.ApplyResourceDelta(weightKg: -19.9d, hunger: 34, energy: -65);
            Assert.That(stats.TryTakeDamage(2), Is.True);
            hud.SetScore(12480);
            yield return null;

            Assert.That(ReadLabel("WeightValue"), Is.EqualTo("40,0 kg"));
            Assert.That(ReadLabel("HungerValue"), Is.EqualTo("%54"));
            Assert.That(ReadLabel("EnergyValue"), Is.EqualTo("%35"));
            Assert.That(ReadLabel("ScoreValue"), Is.EqualTo("12.480"));
            Assert.That(Find("Heart3Fill").gameObject.activeSelf, Is.True);
            Assert.That(Find("Heart4Fill").gameObject.activeSelf, Is.False);
            Assert.That(Find("Heart5Fill").gameObject.activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator HudReadsAbilityEligibilityAndDurationFromGameplay()
        {
            StringAssert.Contains("80 kg", ReadLabel("ShockwaveStatus"));
            Assert.That(ReadLabel("BellySlamStatus"), Does.StartWith("Hazır"));
            stats.ApplyResourceDelta(weightKg: 21, energy: -100);
            yield return null;
            Assert.That(ReadLabel("ShockwaveStatus"), Does.StartWith("Enerji"));
            Assert.That(ReadLabel("DodgeStatus"), Does.StartWith("Enerji"));
            stats.ApplyResourceDelta(weightKg: -5);
            yield return null;
            StringAssert.Contains("80 kg", ReadLabel("ShockwaveStatus"));

            stats.ApplyResourceDelta(energy: 100);
            Assert.That(abilities.TryUse(PlayerAttack.ShoulderBash), Is.True);
            yield return null;
            Assert.That(ReadLabel("ShoulderBashStatus"), Does.StartWith("Bekleme"));

            yield return new WaitUntil(() => clock.RunElapsedTime >= 1.05d);
            clock.Pause();
            yield return null;
            string frozen = ReadLabel("TimeValue");
            Assert.That(frozen, Is.EqualTo("00:01"));
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(ReadLabel("TimeValue"), Is.EqualTo(frozen));
            clock.Resume();
        }

        [UnityTest]
        public IEnumerator HudDoesNotRoundWeightAndEnergyUpToUnmetAbilityRequirements()
        {
            stats.ApplyResourceDelta(weightKg: -24d);
            stats.ApplyResourceDelta(weightKg: 39.99d - stats.Current.WeightKg);
            yield return null;
            Assert.That(ReadLabel("WeightValue"), Is.EqualTo("39,9 kg"));
            Assert.That(ReadLabel("BellySlamStatus"), Does.StartWith("Kilitli"));

            stats.ApplyResourceDelta(weightKg: 79.99d - stats.Current.WeightKg);
            yield return null;
            Assert.That(ReadLabel("WeightValue"), Is.EqualTo("79,9 kg"));
            Assert.That(ReadLabel("ShockwaveStatus"), Does.StartWith("Kilitli"));

            // At most 0.35 energy recovers during the 0.05-second frame cap.
            stats.ApplyResourceDelta(energy: 5.55d - stats.Current.Energy);
            yield return null;
            Assert.That(ReadLabel("EnergyValue"), Is.EqualTo("%5"));
            Assert.That(ReadLabel("ShoulderBashStatus"), Does.StartWith("Enerji"));
        }

        private Transform Find(string name)
        {
            foreach (Transform child in hud.GetComponentsInChildren<Transform>(includeInactive: true))
            {
                if (child.name == name)
                    return child;
            }

            Assert.Fail($"HUD element '{name}' is missing.");
            return null;
        }

        private string ReadLabel(string name)
        {
            var label = Find(name).GetComponent<UnityEngine.UI.Text>();
            Assert.That(label, Is.Not.Null);
            return label.text;
        }
    }
}
