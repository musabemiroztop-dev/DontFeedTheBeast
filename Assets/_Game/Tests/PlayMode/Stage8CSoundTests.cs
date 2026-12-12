using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DontFeedTheBeast.Audio;
using DontFeedTheBeast.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace DontFeedTheBeast.Tests
{
    internal sealed class SoundCapture : IDisposable
    {
        private static readonly EventInfo Notification = typeof(AudioDirector).GetEvent("Played",
            BindingFlags.Static | BindingFlags.NonPublic);

        private readonly bool hadMaster = PlayerPrefs.HasKey(AudioPreferences.MasterKey);
        private readonly bool hadEffects = PlayerPrefs.HasKey(AudioPreferences.EffectsKey);
        private readonly float master = AudioPreferences.Master;
        private readonly float effects = AudioPreferences.Effects;
        private readonly Action<SoundCue> record;
        public List<SoundCue> Cues { get; } = new();

        public SoundCapture()
        {
            AudioPreferences.Master = 1f;
            AudioPreferences.Effects = 1f;
            record = Cues.Add;
            Notification.GetAddMethod(true).Invoke(null, new object[] { record });
        }

        public void Dispose()
        {
            Notification.GetRemoveMethod(true).Invoke(null, new object[] { record });
            AudioPreferences.Master = master;
            AudioPreferences.Effects = effects;
            if (!hadMaster)
                PlayerPrefs.DeleteKey(AudioPreferences.MasterKey);
            if (!hadEffects)
                PlayerPrefs.DeleteKey(AudioPreferences.EffectsKey);
            PlayerPrefs.Save();
        }
    }

    public sealed class Stage8CSoundTests
    {
        [UnityTest]
        public IEnumerator PauseMuteAndMovementUseDedicatedSoundChannels()
        {
            using var sound = new SoundCapture();
            bool oldPause = AudioListener.pause;
            try
            {
                AudioListener.pause = false;
                var cues = (SoundCue[])Enum.GetValues(typeof(SoundCue));
                Assert.That(cues, Has.Length.EqualTo(20));
                foreach (SoundCue cue in cues)
                {
                    var clip = Resources.Load<AudioClip>("Stage8C/" + cue);
                    Assert.That(clip, Is.Not.Null, cue.ToString());
                    Assert.That(clip.channels, Is.EqualTo(1), cue.ToString());
                }
                AudioDirector.TrackSteps(false, false, 0f, 0f);
                AudioDirector.TrackSteps(true, false, .1f, .016f);
                for (int frame = 0; frame < 10; frame++)
                    AudioDirector.TrackSteps(true, false, .01f, .016f);
                AudioDirector.TrackSteps(false, false, 0f, .016f);
                AudioDirector.TrackSteps(true, true, .1f, .016f);
                AudioDirector.TrackSteps(false, false, 0f, .016f);
                CollectionAssert.AreEqual(new[] { SoundCue.Walk, SoundCue.Sprint }, sound.Cues);

                AudioListener.pause = true;
                AudioDirector.Play(SoundCue.BellySlam);
                AudioDirector.Play(SoundCue.MenuClick);
                AudioDirector.Play(SoundCue.Results);
                AudioPreferences.Effects = 0f;
                AudioDirector.Play(SoundCue.MenuClick);
                AudioPreferences.Effects = 1f;
                AudioPreferences.Master = 0f;
                AudioDirector.Play(SoundCue.Results);
                AudioPreferences.Master = 1f;
                AudioListener.pause = false;
                AudioDirector.Play(SoundCue.Shockwave);
                CollectionAssert.AreEqual(new[] { SoundCue.Walk, SoundCue.Sprint, SoundCue.MenuClick,
                    SoundCue.Results, SoundCue.Shockwave }, sound.Cues);

                yield return null;
                var directors = Object.FindObjectsByType<AudioDirector>(FindObjectsSortMode.None);
                Assert.That(directors, Has.Length.EqualTo(1));
                var sources = directors[0].GetComponents<AudioSource>();
                Assert.That(Array.FindAll(sources, source => !source.loop), Has.Length.EqualTo(4));
                Assert.That(Array.FindAll(sources, source => source.ignoreListenerPause), Has.Length.EqualTo(1));
            }
            finally
            {
                AudioListener.pause = oldPause;
                AudioDirector.TrackSteps(false, false, 0f, 0f);
            }
        }
    }
}
