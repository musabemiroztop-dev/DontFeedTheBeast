using UnityEngine;

namespace DontFeedTheBeast.World
{
    [DisallowMultipleComponent]
    public sealed class ColiseumCrowdMotion : MonoBehaviour
    {
        [SerializeField] private Transform[] sections;

        private Vector3[] restingPositions;

        public void Configure(Transform[] crowdSections) => sections = crowdSections;

        private void Awake()
        {
            if (sections == null)
                return;

            restingPositions = new Vector3[sections.Length];
            for (int i = 0; i < sections.Length; i++)
                restingPositions[i] = sections[i].localPosition;
        }

        private void LateUpdate()
        {
            if (restingPositions == null)
                return;

            double time = Time.timeAsDouble;
            for (int i = 0; i < sections.Length; i++)
            {
                double wave = System.Math.Sin(time * (2.1d + i % 3 * 0.31d) + i * 2.4d);
                float lift = Mathf.Max(0f, (float)wave) * (0.065f + i % 3 * 0.019f);
                sections[i].localPosition = restingPositions[i] + Vector3.up * lift;
            }
        }
    }
}
