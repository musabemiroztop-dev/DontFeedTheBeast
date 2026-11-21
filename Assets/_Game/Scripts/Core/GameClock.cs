using UnityEngine;

namespace DontFeedTheBeast.Core
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class GameClock : MonoBehaviour
    {
        private static GameClock pauseOwner;
        private float previousTimeScale;

        public double ElapsedTime { get; private set; }
        public bool IsPaused => pauseOwner != null;
        public float DeltaTime => !IsPaused && Time.timeScale > 0f ? Time.deltaTime : 0f;

        private void Update()
        {
            ElapsedTime += DeltaTime;
        }

        public void Pause()
        {
            if (!isActiveAndEnabled || IsPaused)
                return;

            previousTimeScale = Time.timeScale;
            pauseOwner = this;
            Time.timeScale = 0f;
        }

        public void Resume()
        {
            if (pauseOwner != this)
                return;

            Time.timeScale = previousTimeScale;
            pauseOwner = null;
        }

        private void OnDisable()
        {
            Resume();
        }
    }
}
