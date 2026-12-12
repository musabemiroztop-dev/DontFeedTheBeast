using System;
using DontFeedTheBeast.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DontFeedTheBeast.Audio
{
    public enum SoundCue
    {
        Walk, Sprint, Eat, Dodge, ShoulderBash, BellySlam, Shockwave, ChefHit, ChefDeath,
        ProjectileThrow, ProjectileImpact, BombWarning, BombBurst, DashWarning, DashRush,
        DashImpact, LokmaciHit, LokmaciDeath, MenuClick, Results
    }

    [DisallowMultipleComponent]
    public sealed class AudioDirector : MonoBehaviour
    {
        private static AudioDirector instance;
        private AudioClip[] clips;
        private AudioSource gameplay;
        private AudioSource steps;
        private AudioSource warning;
        private AudioSource interfaceAudio;
        private AudioSource music;
        private int? musicSceneHandle;
        private const string GameplayScenePath = "Assets/_Game/Scenes/Gameplay.unity";
        private const string MusicResource = "Stage8D/FestivalArena";
        private const string MainMenuScenePath = "Assets/_Game/Scenes/MainMenu.unity";
        private const float GameplayMusicGain = .24f;
        private const float MenuMusicGain = .105f;
        private float musicGain;
        private float stepDistance;
        private float stepCooldown;
        private bool stepping;

        internal static event Action<SoundCue> Played;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SceneManager.sceneLoaded -= OnMusicSceneLoaded;
            instance = null;
            Played = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterMusicScenes() => SceneManager.sceneLoaded += OnMusicSceneLoaded;

        private static void OnMusicSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.path == GameplayScenePath)
                Get().StartMusic(scene, GameplayMusicGain);
            else if (scene.path == MainMenuScenePath)
                Get().StartMusic(scene, MenuMusicGain);
        }

        private static AudioDirector Get()
        {
            if (!instance)
            {
                var root = new GameObject("Game Audio");
                instance = root.AddComponent<AudioDirector>();
            }

            return instance;
        }

        private void Awake()
        {
            if (instance && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            gameplay = CreateSource(false, 96);
            steps = CreateSource(false, 160);
            warning = CreateSource(false, 72);
            interfaceAudio = CreateSource(true, 64);
            music = CreateSource(false, 128);
            music.loop = true;
            ApplyMusicVolume(AudioPreferences.Music);
            var cues = (SoundCue[])Enum.GetValues(typeof(SoundCue));
            clips = new AudioClip[cues.Length];
            foreach (SoundCue cue in cues)
                clips[(int)cue] = Resources.Load<AudioClip>("Stage8C/" + cue);
            ApplyEffectsVolume(AudioPreferences.Effects);
            AudioPreferences.EffectsChanged += ApplyEffectsVolume;
            AudioPreferences.MusicChanged += ApplyMusicVolume;
            SceneManager.activeSceneChanged += OnSceneChanged;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private AudioSource CreateSource(bool ignorePause, int priority)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.ignoreListenerPause = ignorePause;
            source.priority = priority;
            return source;
        }

        private void OnDestroy()
        {
            if (instance != this)
                return;
            AudioPreferences.EffectsChanged -= ApplyEffectsVolume;
            AudioPreferences.MusicChanged -= ApplyMusicVolume;
            SceneManager.activeSceneChanged -= OnSceneChanged;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            instance = null;
        }

        private void StartMusic(Scene scene, float gain)
        {
            if (musicSceneHandle == scene.handle)
                return;

            music.Stop();
            if (!music.clip)
                music.clip = Resources.Load<AudioClip>(MusicResource);
            if (!music.clip)
                return;

            // Unloading the previous run must not stop a newly loaded run.
            musicSceneHandle = scene.handle;
            musicGain = gain;
            ApplyMusicVolume(AudioPreferences.Music);
            music.Play();
        }

        private void OnSceneUnloaded(Scene scene)
        {
            if (musicSceneHandle != scene.handle)
                return;

            music.Stop();
            musicSceneHandle = null;
        }

        private void ApplyMusicVolume(float gain) => music.volume = musicGain * gain;

        private void ApplyEffectsVolume(float gain)
        {
            gameplay.volume = .76f * gain;
            steps.volume = warning.volume = interfaceAudio.volume = gain;
        }

        private void OnSceneChanged(Scene before, Scene after)
        {
            gameplay.Stop();
            warning.Stop();
            EndSteps();
        }

        public static void Play(SoundCue cue, AudioClip fallback = null)
        {
            bool unpaused = cue is SoundCue.MenuClick or SoundCue.Results or SoundCue.ChefDeath;
            if (!unpaused && AudioListener.pause)
                return;
            AudioDirector director = Get();
            var source = cue is SoundCue.BombWarning or SoundCue.DashWarning
                ? director.warning : unpaused ? director.interfaceAudio : director.gameplay;
            director.PlayOn(source, cue, fallback);
        }

        public static void EndWarning()
        {
            if (instance)
                instance.warning.Stop();
        }

        public static void TrackSteps(bool moving, bool sprinting, float distance, float delta)
        {
            if (!moving || AudioListener.pause)
            {
                if (instance && instance.stepping)
                    instance.EndSteps();
                return;
            }

            AudioDirector director = Get();
            director.stepDistance += distance;
            director.stepCooldown -= delta;
            if (director.stepping &&
                (director.stepCooldown > 0f || director.stepDistance < (sprinting ? .95f : .69f)))
                return;

            director.stepping = true;
            director.stepDistance = 0f;
            director.stepCooldown = sprinting ? .19f : .28f;
            director.PlayOn(director.steps, sprinting ? SoundCue.Sprint : SoundCue.Walk);
        }

        private void EndSteps()
        {
            steps.Stop();
            stepping = false;
            stepDistance = stepCooldown = 0f;
        }

        private void PlayOn(AudioSource output, SoundCue cue, AudioClip fallback = null)
        {
            AudioClip clip = clips[(int)cue] ? clips[(int)cue] : fallback;
            if (!clip || output.volume <= 0f || AudioListener.volume <= 0f)
                return;
            output.PlayOneShot(clip);
            Played?.Invoke(cue);
        }
    }
}
