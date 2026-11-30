using System;
using System.IO;
using DontFeedTheBeast.AI;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(DontFeedTheBeast.Tests.PlayModeAIProfileIsolation))]

namespace DontFeedTheBeast.Tests
{
    [Preserve]
    public sealed class PlayModeAIProfileIsolation : ITestRunCallback
    {
        public void RunStarted(ITest testsToRun)
        {
            if (Application.isPlaying)
                UseFreshDirectory();
        }

        public void TestStarted(ITest test)
        {
            if (Application.isPlaying && !test.IsSuite)
                UseFreshDirectory();
        }

        // Keep the temporary route active through scene teardown, cancellation and runner exit.
        public void TestFinished(ITestResult result) { }
        public void RunFinished(ITestResult testResults) { }

        internal static void UseFreshDirectory() =>
            AIProfileSession.SetTestStorageDirectory(
                Path.Combine(Path.GetTempPath(), "dftb-playmode-ai", Guid.NewGuid().ToString("N")));
    }
}
