using System.Collections.Generic;
using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [DisallowMultipleComponent]
    public sealed class ChefWeightVisual : MonoBehaviour
    {
        private const float NeutralWeightKg = 60f;
        private const float RestSoleClearance = .007f;
        private const float IdleHipBob = .007f;
        private static readonly double NeutralSize = WeightVisualCurve.Evaluate(NeutralWeightKg);

        [SerializeField, Min(10f)] private float weightKg = NeutralWeightKg;

        private SkinnedMeshRenderer[] renderers;
        private (SkinnedMeshRenderer Renderer, int Index)[] swayTargets;
        private SkinnedMeshRenderer apronRenderer;
        private int apronShape = -1;
        private Animator animator;
        private Transform rigRoot;
        private Transform leftUpperArm, leftForearm, rightUpperArm, rightForearm;
        private Quaternion leftArmPose, rightArmPose;
        private bool hasLocomotionArmPose;
        private Vector3 rigRestPosition;
        private float weightGain;
        private float weightBulk;

        public float WeightKg => weightKg;

        private void OnEnable()
        {
            renderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            animator = GetComponent<Animator>();
            rigRoot = transform.Find("ChefRig");
            if (rigRoot)
                rigRestPosition = rigRoot.localPosition;
            foreach (var bone in GetComponentsInChildren<Transform>(true))
            {
                switch (bone.name)
                {
                    case "UpperArm.L": leftUpperArm = bone; break;
                    case "Forearm.L": leftForearm = bone; break;
                    case "UpperArm.R": rightUpperArm = bone; break;
                    case "Forearm.R": rightForearm = bone; break;
                }
            }
            var targets = new List<(SkinnedMeshRenderer, int)>();
            foreach (var renderer in renderers)
            {
                int corrective = renderer.sharedMesh ? renderer.sharedMesh.GetBlendShapeIndex("ApronStrideClearance") : -1;
                if (corrective >= 0)
                {
                    apronRenderer = renderer;
                    apronShape = corrective;
                }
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

            var current = animator.GetCurrentAnimatorStateInfo(0);
            float pulse = SwayPulse(current);
            float clearance = SoleClearance(current);
            float armClearance = ArmClearance(current);
            if (animator.IsInTransition(0))
            {
                float blend = animator.GetAnimatorTransitionInfo(0).normalizedTime;
                var next = animator.GetNextAnimatorStateInfo(0);
                pulse = Mathf.Lerp(pulse, SwayPulse(next), blend);
                clearance = Mathf.Lerp(clearance, SoleClearance(next), blend);
                armClearance = Mathf.Lerp(armClearance, ArmClearance(next), blend);
            }

            ApplySway(Mathf.Clamp01(weightGain * weightGain * (1f + .18f * weightBulk) * pulse));
            if (apronRenderer)
                ApplyShape(apronRenderer, apronShape, armClearance * (1f - Mathf.InverseLerp(60f, 140f, weightKg)));
            if (rigRoot)
                rigRoot.localPosition = rigRestPosition - Vector3.up * clearance;
            if (armClearance > 0f && animator.isActiveAndEnabled && animator.speed > 0f
                && leftUpperArm && rightUpperArm)
            {
                if (Time.timeScale == 0f && hasLocomotionArmPose)
                {
                    // Animator can resample its uncorrected bones during pause.
                    leftUpperArm.localRotation = leftArmPose;
                    rightUpperArm.localRotation = rightArmPose;
                }
                else if (Time.deltaTime > 0f)
                {
                    float amount = armClearance * Mathf.Lerp(.23f, .47f, weightBulk);
                    OpenArm(leftUpperArm, leftForearm, amount);
                    OpenArm(rightUpperArm, rightForearm, amount);
                    leftArmPose = leftUpperArm.localRotation;
                    rightArmPose = rightUpperArm.localRotation;
                    hasLocomotionArmPose = true;
                }
            }
            else
            {
                hasLocomotionArmPose = false;
            }
        }

        private static float ArmClearance(AnimatorStateInfo state) =>
            state.IsName("Walk") || state.IsName("Sprint") ? 1f : 0f;

        private void OpenArm(Transform upper, Transform elbow, float amount)
        {
            if (!upper || !elbow)
                return;
            Vector3 outward = transform.right * Mathf.Sign(Vector3.Dot(upper.position - transform.position, transform.right));
            Vector3 authored = (elbow.position - upper.position).normalized;
            Vector3 adjusted = (authored + outward * amount).normalized;
            upper.rotation = Quaternion.FromToRotation(authored, adjusted) * upper.rotation;
        }

        private void OnDisable()
        {
            ApplySway(0f);
            if (apronRenderer)
                ApplyShape(apronRenderer, apronShape, 0f);
            hasLocomotionArmPose = false;
            if (rigRoot)
                rigRoot.localPosition = rigRestPosition;
        }

        private static float SoleClearance(AnimatorStateInfo state)
        {
            // The in-place Walk keeps the support ankle at rest height. Idle keys add a vertical hip bob.
            if (state.IsName("Idle"))
                return RestSoleClearance + IdleHipBob * Mathf.Sin(Mathf.Repeat(state.normalizedTime, 1f) * Mathf.PI * 2f);

            return RestSoleClearance;
        }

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
            // A separate visual target keeps the limbs and torso growing after the broad first morph.
            float excess = Mathf.Max(0f, weightKg - NeutralWeightKg);
            weightBulk = Mathf.Pow(1f - 630f / (630f + excess), 1.35f);

            foreach (var target in targets)
            {
                var mesh = target.sharedMesh;
                if (mesh == null)
                    continue;

                ApplyShape(target, mesh.GetBlendShapeIndex("WeightGain"), weightGain);
                ApplyShape(target, mesh.GetBlendShapeIndex("WeightLoss"), loss);
                ApplyShape(target, mesh.GetBlendShapeIndex("WeightBulk"), weightBulk);
            }
        }

        private static void ApplyShape(SkinnedMeshRenderer target, int index, float fraction)
        {
            if (index >= 0)
                target.SetBlendShapeWeight(index, fraction * 100f);
        }
    }
}
