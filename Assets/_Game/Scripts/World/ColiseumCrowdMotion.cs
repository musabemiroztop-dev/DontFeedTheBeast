using DontFeedTheBeast.Core;
using UnityEngine;

namespace DontFeedTheBeast.World
{
    [DisallowMultipleComponent]
    public sealed class ColiseumCrowdMotion : MonoBehaviour
    {
        private static readonly int CheerClock = Shader.PropertyToID("_CheerClock");

        [SerializeField] private Renderer[] renderers;
        private MaterialPropertyBlock properties;
        private GameClock gameClock;
        private float elapsed;

        public void Configure(Renderer[] crowdRenderers) => renderers = crowdRenderers;

        private void Start()
        {
            properties = new MaterialPropertyBlock();
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                if (root.TryGetComponent(out gameClock))
                    break;
            }
        }

        private void LateUpdate()
        {
            if (renderers == null || gameClock != null && gameClock.IsPaused)
                return;

            float delta = gameClock != null && gameClock.IsIntroducing ? Time.unscaledDeltaTime : Time.deltaTime;
            if (delta <= 0f)
                return;

            elapsed += delta;
            foreach (Renderer renderer in renderers)
            {
                renderer.GetPropertyBlock(properties);
                properties.SetFloat(CheerClock, elapsed);
                renderer.SetPropertyBlock(properties);
            }
        }
    }
}
