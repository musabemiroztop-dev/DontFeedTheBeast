using System.Collections.Generic;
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
        private (SkinnedMeshRenderer Renderer, int Index)[] swayTargets;
        private Animator animator;
        private float weightGain;

        public float WeightKg => weightKg;

        private void OnEnable()
        {
            renderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            animator = GetComponent<Animator>();
            var targets = new List<(SkinnedMeshRenderer, int)>();
            foreach (var renderer in renderers)
            {
                int index = renderer.sharedMesh != null ? renderer.sharedMesh.GetBlendShapeIndex("WeightSway") : -1;
                if (index >= 0)
                    targets.Add((renderer, index));
            }

            swayTargets = targets.ToArray();
            ApplyWeight(renderers);
        }

        private void LateUpdate()
        {
            if (!animator || !animator.isInitialized || swayTargets.Length == 0)
                return;

            float pulse = SwayPulse(animator.GetCurrentAnimatorStateInfo(0));
            if (animator.IsInTransition(0))
            {
                float blend = animator.GetAnimatorTransitionInfo(0).normalizedTime;
                pulse = Mathf.Lerp(pulse, SwayPulse(animator.GetNextAnimatorStateInfo(0)), blend);
            }

            ApplySway(weightGain * weightGain * pulse);
        }

        private void OnDisable() => ApplySway(0f);

        private static float SwayPulse(AnimatorStateInfo state)
        {
            bool walking = state.IsName("Walk");
            float phase = Mathf.Repeat(state.normalizedTime, 1f);
            float frequency = walking ? 2f : 1f;
            float amplitude = walking ? .82f : .28f;
            return amplitude * (.5f - .5f * Mathf.Cos(phase * frequency * Mathf.PI * 2f));
        }

        private void ApplySway(float fraction)
        {
            if (swayTargets == null)
                return;

            foreach (var target in swayTargets)
            {
                if (target.Renderer)
                    ApplyShape(target.Renderer, target.Index, fraction);
            }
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
            weightGain = Mathf.Clamp01((float)((size - NeutralSize) / (1d - NeutralSize)));
            float loss = Mathf.Clamp01((float)((NeutralSize - size) / NeutralSize));

            foreach (var target in targets)
            {
                var mesh = target.sharedMesh;
                if (mesh == null)
                    continue;

                ApplyShape(target, mesh.GetBlendShapeIndex("WeightGain"), weightGain);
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
