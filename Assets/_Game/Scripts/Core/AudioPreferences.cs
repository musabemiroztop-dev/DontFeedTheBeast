using System;
using UnityEngine;

namespace DontFeedTheBeast.Core
{
    public static class AudioPreferences
    {
        public const string MasterKey = "DFTB.Audio.Master";
        public const string MusicKey = "DFTB.Audio.Music";
        public const string EffectsKey = "DFTB.Audio.Effects";

        public static float Master { get => Read(MasterKey); set => Write(MasterKey, value); }
        public static float Music { get => Read(MusicKey); set => Write(MusicKey, value); }
        public static float Effects { get => Read(EffectsKey); set => Write(EffectsKey, value); }
        internal static event Action<float> EffectsChanged;
        internal static event Action<float> MusicChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyMaster() => AudioListener.volume = Master;

        private static float Read(string key) => Mathf.Clamp01(PlayerPrefs.GetFloat(key, 1f));

        private static void Write(string key, float value)
        {
            PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
            PlayerPrefs.Save();
            if (key == MasterKey)
                ApplyMaster();
            else if (key == EffectsKey)
                EffectsChanged?.Invoke(Effects);
            else if (key == MusicKey)
                MusicChanged?.Invoke(Music);
        }
    }
}
