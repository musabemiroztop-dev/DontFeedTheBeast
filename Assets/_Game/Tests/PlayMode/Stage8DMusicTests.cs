using System.Collections;
using System.Linq;
using DontFeedTheBeast.Audio;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed class Stage8DMusicTests
    {
        private const string Gameplay = "Assets/_Game/Scenes/Gameplay.unity";
        private const string MainMenu = "Assets/_Game/Scenes/MainMenu.unity";

        [UnityTest]
        public IEnumerator GameplayMusicLoopsPausesAndRestartsWithIndependentVolumes()
        {
            var keys = new[] { AudioPreferences.MasterKey, AudioPreferences.MusicKey, AudioPreferences.EffectsKey };
            var original = keys.Select(key => (Key: key, Present: PlayerPrefs.HasKey(key),
                Value: PlayerPrefs.GetFloat(key, 1f))).ToArray();
            bool wasPaused = AudioListener.pause;
            Scene scene = default;
            try
            {
                AudioListener.pause = false;
                AudioPreferences.Master = 1f;
                AudioPreferences.Music = 1f;
                AudioPreferences.Effects = 1f;
                yield return SceneManager.LoadSceneAsync(MainMenu, LoadSceneMode.Additive);
                scene = SceneManager.GetSceneByPath(MainMenu);
                var listeners = scene.GetRootGameObjects()
                    .SelectMany(root => root.GetComponentsInChildren<AudioListener>())
                    .Where(listener => listener.isActiveAndEnabled)
                    .ToArray();
                Assert.That(listeners, Has.Length.EqualTo(1), "MainMenu needs one active audio listener.");
                var director = Object.FindObjectsByType<AudioDirector>(FindObjectsSortMode.None).SingleOrDefault();
                Assert.That(director, Is.Not.Null, "MainMenu starts the shared audio director.");
                var sources = director.GetComponents<AudioSource>();
                var music = sources.SingleOrDefault(source => source.loop);
                Assert.That(music, Is.Not.Null, "The menu starts a dedicated looping source.");
                Assert.That(music.isPlaying, Is.True);
                float fullMenuGain = music.volume;
                AudioPreferences.Effects = 0f;
                var menuOutput = new float[1024];
                yield return Until(() =>
                {
                    AudioListener.GetOutputData(menuOutput, 0);
                    return menuOutput.Any(sample => Mathf.Abs(sample) > .003f);
                }, "main menu music reaches the audio listener with effects muted");
                AudioPreferences.Effects = 1f;
                AudioPreferences.Music = .5f;
                Assert.That(music.volume, Is.EqualTo(fullMenuGain * .5f).Within(.0001f));
                AudioPreferences.Master = 0f;
                Assert.That(AudioListener.volume, Is.Zero);
                Assert.That(music.isPlaying, Is.True);
                AudioPreferences.Master = 1f;
                AudioPreferences.Music = 1f;
                var menuClip = music.clip;
                yield return SceneManager.UnloadSceneAsync(scene);
                yield return SceneManager.LoadSceneAsync(Gameplay, LoadSceneMode.Additive);
                scene = SceneManager.GetSceneByPath(Gameplay);
                Assert.That(Object.FindObjectsByType<AudioDirector>(FindObjectsSortMode.None).Single(), Is.SameAs(director));
                Assert.That(music.clip, Is.SameAs(menuClip));
                Assert.That(sources.Count(source => !source.loop), Is.EqualTo(4));
                Assert.That(music.clip.length, Is.EqualTo(64f).Within(.05f));
                Assert.That(music.ignoreListenerPause, Is.False);
                Assert.That(music.isPlaying, Is.True);

                float fullMusicGain = music.volume;
                Assert.That(fullMusicGain, Is.InRange(.05f, .35f));
                Assert.That(fullMenuGain, Is.GreaterThan(0f).And.LessThan(fullMusicGain));
                AudioPreferences.Effects = 0f;
                Assert.That(music.volume, Is.EqualTo(fullMusicGain));
                Assert.That(sources.Where(source => source != music).All(source => source.volume == 0f));
                AudioPreferences.Effects = 1f;
                float[] effects = sources.Where(source => source != music).Select(source => source.volume).ToArray();
                AudioPreferences.Music = 0f;
                Assert.That(music.volume, Is.Zero);
                Assert.That(music.isPlaying, Is.True, "Mute keeps the loop position.");
                CollectionAssert.AreEqual(effects,
                    sources.Where(source => source != music).Select(source => source.volume).ToArray());
                AudioPreferences.Music = .5f;
                Assert.That(music.volume, Is.EqualTo(fullMusicGain / 2f).Within(.0001f));
                AudioPreferences.Master = 0f;
                Assert.That(AudioListener.volume, Is.Zero);
                Assert.That(music.volume, Is.EqualTo(fullMusicGain / 2f).Within(.0001f));
                AudioPreferences.Master = 1f;

                music.timeSamples = music.clip.samples - music.clip.frequency / 5;
                yield return Until(() => music.timeSamples < music.clip.frequency / 2, "loop wrapped");
                var flow = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<GameplayFlow>())
                    .Single();
                Assert.That(flow.TogglePause(), Is.True);
                Assert.That(AudioListener.pause, Is.True);
                yield return null;
                int held = music.timeSamples;
                yield return new WaitForSecondsRealtime(.15f);
                Assert.That(music.timeSamples, Is.EqualTo(held));
                Assert.That(flow.Resume(), Is.True);
                yield return Until(() => music.timeSamples != held, "resumed from pause position");

                yield return SceneManager.UnloadSceneAsync(scene);
                Assert.That(music.isPlaying, Is.False);
                Assert.That(PlayerPrefs.GetFloat(AudioPreferences.MusicKey), Is.EqualTo(.5f));
                yield return SceneManager.LoadSceneAsync(Gameplay, LoadSceneMode.Additive);
                scene = SceneManager.GetSceneByPath(Gameplay);
                Assert.That(Object.FindObjectsByType<AudioDirector>(FindObjectsSortMode.None).Single(), Is.SameAs(director));
                Assert.That(director.GetComponents<AudioSource>().Single(source => source.loop), Is.SameAs(music));
                Assert.That(music.isPlaying, Is.True);
                Assert.That(music.timeSamples, Is.LessThan(music.clip.frequency));
                Assert.That(music.volume, Is.EqualTo(fullMusicGain / 2f).Within(.0001f));
            }
            finally
            {
                if (scene.IsValid() && scene.isLoaded)
                    SceneManager.UnloadSceneAsync(scene);
                AudioListener.pause = wasPaused;
                AudioPreferences.Master = original[0].Value;
                AudioPreferences.Music = original[1].Value;
                AudioPreferences.Effects = original[2].Value;
                foreach (var pref in original)
                    if (!pref.Present)
                        PlayerPrefs.DeleteKey(pref.Key);
                PlayerPrefs.Save();
            }
        }

        private static IEnumerator Until(System.Func<bool> condition, string label)
        {
            double deadline = Time.realtimeSinceStartupAsDouble + 3d;
            while (!condition() && Time.realtimeSinceStartupAsDouble < deadline)
                yield return null;
            Assert.That(condition(), Is.True, label);
        }
    }
}
