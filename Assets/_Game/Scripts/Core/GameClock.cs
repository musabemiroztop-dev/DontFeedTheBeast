using System;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

namespace DontFeedTheBeast.Core
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class GameClock : MonoBehaviour
    {
        private static GameClock pauseOwner;
        private static double lastResumeInputTime = double.NegativeInfinity;
        private float previousTimeScale;
        private double runStartedAt;
        private double? runEndedAt;

        public double ElapsedTime { get; private set; }
        public double RunElapsedTime => (runEndedAt ?? ElapsedTime) - runStartedAt;
        public bool IsPaused => pauseOwner != null;
        public float DeltaTime => !IsPaused && Time.timeScale > 0f ? Time.deltaTime : 0f;

        internal event Action Paused;

        internal void MarkRunStart()
        {
            runStartedAt = ElapsedTime;
            runEndedAt = null;
        }

        internal void MarkRunEnd() => runEndedAt = ElapsedTime;

        // An input event can be sampled during pause and delivered after resume.
        internal static bool AcceptsInput(double inputTime) =>
            pauseOwner == null && Time.timeScale > 0f && inputTime > lastResumeInputTime;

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
            Paused?.Invoke();
        }

        public void Resume()
        {
            if (pauseOwner != this)
                return;

            lastResumeInputTime = InputState.currentTime;
            Time.timeScale = previousTimeScale;
            pauseOwner = null;
        }

        private void OnDisable()
        {
            Resume();
        }
    }
}
