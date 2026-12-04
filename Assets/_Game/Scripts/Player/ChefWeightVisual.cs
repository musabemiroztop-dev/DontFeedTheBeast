using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [DisallowMultipleComponent]
    public sealed class ChefWeightVisual : MonoBehaviour
    {
        private const float NeutralWeightKg = 60f;
        private static readonly double NeutralSize = WeightVisualCurve.Evaluate(NeutralWeightKg);

        [SerializeField, Min(10f)] private float weightKg = NeutralWeightKg;

        private SkinnedMeshRenderer[] renderers;

        public float WeightKg => weightKg;

        private void OnEnable()
        {
            renderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            ApplyWeight(renderers);
        }

        private void OnValidate()
        {
            if (isActiveAndEnabled)
                ApplyWeight(GetComponentsInChildren<SkinnedMeshRenderer>(true));
        }

        public void SetWeight(float kilograms)
        {
            weightKg = float.IsNaN(kilograms) ? NeutralWeightKg : Mathf.Max(10f, kilograms);
            renderers ??= GetComponentsInChildren<SkinnedMeshRenderer>(true);
            ApplyWeight(renderers);
        }

        private void ApplyWeight(SkinnedMeshRenderer[] targets)
        {
            double size = WeightVisualCurve.Evaluate(weightKg);
            float gain = Mathf.Clamp01((float)((size - NeutralSize) / (1d - NeutralSize)));
            float loss = Mathf.Clamp01((float)((NeutralSize - size) / NeutralSize));

            foreach (var target in targets)
            {
                var mesh = target.sharedMesh;
                if (mesh == null)
                    continue;

                ApplyShape(target, mesh.GetBlendShapeIndex("WeightGain"), gain);
                ApplyShape(target, mesh.GetBlendShapeIndex("WeightLoss"), loss);
            }
        }

        private static void ApplyShape(SkinnedMeshRenderer target, int index, float fraction)
        {
            if (index >= 0)
                target.SetBlendShapeWeight(index, fraction * 100f);
        }
    }
}
