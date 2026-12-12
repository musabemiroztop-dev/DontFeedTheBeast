using DontFeedTheBeast.Audio;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Food;
using DontFeedTheBeast.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DontFeedTheBeast.UI
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-90)]
    public sealed class GameplayFlow : MonoBehaviour
    {
        [SerializeField] private GameClock clock;
        [SerializeField] private PlayerStats player;
        [SerializeField] private FoodSpawnDirector food;
        [SerializeField] private LokmaciDirector enemy;

        private enum Screen { Playing, Paused, Ending, Results, Loading }
        private Screen screen;
        private RunStatistics statistics;
        private long initialTraining;
        private InputAction escape;
        private RunOverlay overlay;
        private int actionFrame = -1;
        private bool audioHeld;
        private bool previousAudioPause;

        public bool IsShowingResults => screen == Screen.Results;
        public RunResult Result { get; private set; }

        private void Awake()
        {
            if (clock == null || player == null || food == null || enemy == null)
            {
                Debug.LogError("GameplayFlow requires GameClock, PlayerStats, FoodSpawnDirector and LokmaciDirector.", this);
                enabled = false;
                return;
            }

            overlay = new RunOverlay(transform, this);
            escape = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            player.ResourcesChanged += ObserveResources;
            player.Died += BeginResults;
            player.RunReset += ResetView;
            food.FoodCollected += RecordFood;
        }

        private void OnEnable() => escape?.Enable();
        private void OnDisable()
        {
            escape?.Disable();
            RestoreAudio();
        }

        private void Start() => StartTracking();

        private void OnDestroy()
        {
            escape?.Dispose();
            if (overlay == null)
                return;

            player.ResourcesChanged -= ObserveResources;
            player.Died -= BeginResults;
            player.RunReset -= ResetView;
            food.FoodCollected -= RecordFood;
        }

        private void Update()
        {
            if (escape != null && escape.WasPressedThisFrame())
                TogglePause();
        }

        private void LateUpdate()
        {
            if (screen != Screen.Ending)
                return;

            // A lethal attack publishes its terminal Q update in the same frame as Died.
            Result = statistics.Finish(food.RunScore, clock.RunElapsedTime, initialTraining,
                enemy.Policy.TrainingCount, RunRecord.HighScore);
            RunRecord.Register(Result.Score);
            clock.Pause();
            HoldAudio();
            screen = Screen.Results;
            overlay.ShowResults(Result, enemy.ActiveProfile);
            AudioDirector.Play(SoundCue.Results);
        }

        public bool TogglePause()
        {
            if (screen == Screen.Paused)
                return Resume();
            if (screen != Screen.Playing || !player.Current.IsAlive || !ConsumeAction())
                return false;

            clock.Pause();
            HoldAudio();
            screen = Screen.Paused;
            overlay.ShowPause();
            return true;
        }

        public bool Resume()
        {
            if (screen != Screen.Paused || !ConsumeAction())
                return false;

            screen = Screen.Playing;
            overlay.Hide();
            clock.Resume();
            RestoreAudio();
            return true;
        }

        public bool Restart() => Leave(gameObject.scene.name);
        public bool ReturnToMenu() => Leave("MainMenu");

        private bool Leave(string sceneName)
        {
            if ((screen != Screen.Paused && screen != Screen.Results) || !ConsumeAction())
                return false;

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
                return false;

            if (!enemy.TrySaveProfile())
            {
                overlay.ShowSaveError();
                return false;
            }

            screen = Screen.Loading;
            overlay.LockActions();
            SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            return true;
        }

        private bool ConsumeAction()
        {
            if (actionFrame == Time.frameCount)
                return false;

            actionFrame = Time.frameCount;
            return true;
        }

        private void ObserveResources(PlayerResourceSnapshot snapshot) => statistics?.ObserveWeight(snapshot.WeightKg);
        private void RecordFood() => statistics?.RecordFood();
        private void BeginResults()
        {
            if (screen == Screen.Playing || screen == Screen.Paused)
                screen = Screen.Ending;
        }

        private void StartTracking()
        {
            initialTraining = enemy.Policy.TrainingCount;
            statistics = new RunStatistics(player.Current.WeightKg);
        }

        private void ResetView()
        {
            if (screen == Screen.Loading)
                return;

            if (screen != Screen.Playing)
            {
                clock.Resume();
                RestoreAudio();
            }
            screen = Screen.Playing;
            Result = default;
            StartTracking();
            overlay.Hide();
        }

        private void HoldAudio()
        {
            if (audioHeld)
                return;
            audioHeld = true;
            previousAudioPause = AudioListener.pause;
            AudioListener.pause = true;
        }

        private void RestoreAudio()
        {
            if (!audioHeld)
                return;
            audioHeld = false;
            AudioListener.pause = previousAudioPause;
        }
    }
}
