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
        private static int activeIntroductions;
        private static double lastResumeInputTime = double.NegativeInfinity;
        private static float previousTimeScale;
        private int clockPlaySession = -1;
        private double runStartedAt;
        private double? runEndedAt;

        internal static int PlaySession { get; private set; }
        public double ElapsedTime { get; private set; }
        public double RunElapsedTime => (runEndedAt ?? ElapsedTime) - runStartedAt;
        public bool IsPaused => pauseOwner != null;
        public bool IsIntroducing { get; private set; }
        public float DeltaTime => !IsSimulationHeld && Time.timeScale > 0f ? Time.deltaTime : 0f;

        private static bool IsSimulationHeld => pauseOwner != null || activeIntroductions > 0;

        internal event Action Paused;
        internal event Action Resumed;
        internal event Action RunStarted;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void BeginPlaySession()
        {
            if (IsSimulationHeld)
                Time.timeScale = previousTimeScale;

            PlaySession++;
            pauseOwner = null;
            activeIntroductions = 0;
            lastResumeInputTime = double.NegativeInfinity;
        }

        private void OnEnable()
        {
            if (clockPlaySession == PlaySession)
                return;

            clockPlaySession = PlaySession;
            IsIntroducing = false;
            ElapsedTime = 0d;
            runStartedAt = 0d;
            runEndedAt = null;
        }

        internal void MarkRunStart()
        {
            runStartedAt = ElapsedTime;
            runEndedAt = null;
            RunStarted?.Invoke();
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
            Resumed?.Invoke();
        }

        internal bool BeginIntroduction()
        {
            if (!isActiveAndEnabled)
                return false;
            if (IsIntroducing)
                return true;

            HoldSimulation();
            IsIntroducing = true;
            activeIntroductions++;
            return true;
        }

        internal void EndIntroduction()
        {
            if (clockPlaySession != PlaySession || !IsIntroducing)
                return;

            IsIntroducing = false;
            activeIntroductions--;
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
