#if UNITY_EDITOR
using System;
using UnityEngine;

namespace DontFeedTheBeast.Tests
{
    [DefaultExecutionOrder(1000)]
    internal sealed class ChefGameplayGaitFrameSampler : MonoBehaviour
    {
        public Action Sample { private get; set; }

        private void LateUpdate() => Sample?.Invoke();
    }
}
#endif
