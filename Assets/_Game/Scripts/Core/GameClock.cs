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
        private static GameClock introductionOwner;
        private static double lastResumeInputTime = double.NegativeInfinity;
        private static float previousTimeScale;
        private double runStartedAt;
        private double? runEndedAt;

        public double ElapsedTime { get; private set; }
        public double RunElapsedTime => (runEndedAt ?? ElapsedTime) - runStartedAt;
        public bool IsPaused => pauseOwner != null;
        public bool IsIntroducing => introductionOwner == this;
        public float DeltaTime => !IsSimulationHeld && Time.timeScale > 0f ? Time.deltaTime : 0f;

        private static bool IsSimulationHeld => pauseOwner != null || introductionOwner != null;

        internal event Action Paused;

        internal void MarkRunStart()
        {
            runStartedAt = ElapsedTime;
            runEndedAt = null;
        }

        internal void MarkRunEnd() => runEndedAt = ElapsedTime;

        // A queued input event can be sampled during a hold and delivered after it ends.
        internal static bool AcceptsInput(double inputTime) =>
            !IsSimulationHeld && Time.timeScale > 0f && inputTime > lastResumeInputTime;

        private void Update()
        {
            ElapsedTime += DeltaTime;
        }

        public void Pause()
        {
            if (!isActiveAndEnabled || IsPaused)
                return;

            HoldSimulation();
            pauseOwner = this;
            Paused?.Invoke();
        }

        public void Resume()
        {
            if (pauseOwner != this)
                return;

            pauseOwner = null;
            RestoreSimulationIfReady();
        }

        internal bool BeginIntroduction()
        {
            if (!isActiveAndEnabled || introductionOwner != null)
                return false;

            HoldSimulation();
            introductionOwner = this;
            return true;
        }

        internal void EndIntroduction()
        {
            if (introductionOwner != this)
                return;

            introductionOwner = null;
            RestoreSimulationIfReady();
        }

        private static void HoldSimulation()
        {
            if (!IsSimulationHeld)
                previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }

        private static void RestoreSimulationIfReady()
        {
            if (IsSimulationHeld)
                return;

            lastResumeInputTime = InputState.currentTime;
            Time.timeScale = previousTimeScale;
        }

        private void OnDisable()
        {
            EndIntroduction();
            Resume();
        }
    }
}
