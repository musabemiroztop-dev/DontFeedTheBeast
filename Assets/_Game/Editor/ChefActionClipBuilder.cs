using System;
using System.Collections.Generic;
using System.Linq;
using DontFeedTheBeast.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace DontFeedTheBeast.Editor
{
    public static class ChefActionClipBuilder
    {
        private const string Folder = "Assets/_Game/Art/Characters/Chef";
        private const string ActionFolder = Folder + "/Actions";
        private const string ControllerPath = Folder + "/ChefPreview.controller";
        private const string ModelPath = Folder + "/Chef.fbx";

        private static readonly string[] BoneNames =
        {
            "Hips", "Spine", "Head",
            "UpperArm.L", "Forearm.L", "Hand.L",
            "UpperArm.R", "Forearm.R", "Hand.R",
            "Thigh.L", "Shin.L", "Foot.L", "Thigh.R", "Shin.R", "Foot.R"
        };

        private sealed class Pose
        {
            public readonly float Time;
            public readonly Vector3 HipOffset;
            private readonly (string Bone, float Pitch, float Yaw, float Roll)[] rotations;

            public Pose(float time, Vector3 hipOffset,
                (string Bone, float Pitch, float Yaw, float Roll)[] rotations)
            {
                Time = time;
                HipOffset = hipOffset;
                this.rotations = rotations;
            }

            public Quaternion Rotation(string bone)
            {
                foreach (var rotation in rotations)
                    if (rotation.Bone == bone)
                        return Quaternion.Euler(rotation.Pitch, rotation.Yaw, rotation.Roll);
                return Quaternion.identity;
            }
        }

        private static Pose Key(float time, float x, float y, float z,
            params (string Bone, float Pitch, float Yaw, float Roll)[] rotations) =>
            new(time, new Vector3(x, y, z), rotations);

        [MenuItem("Tools/Don't Feed The Beast/Build Chef Action Clips")]
        public static void Build()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (!model || !controller)
                throw new InvalidOperationException("The Chef FBX and Idle/Walk controller must be imported.");
            if (!AssetDatabase.IsValidFolder(ActionFolder))
                AssetDatabase.CreateFolder(Folder, "Actions");

            var transforms = model.GetComponentsInChildren<Transform>(true);
            var bones = BoneNames.ToDictionary(name => name,
                name => transforms.Single(transform => transform.name == name));
            var stateMachine = controller.layers[0].stateMachine;
            var idle = GetState(stateMachine, "Idle");
            var walk = GetState(stateMachine, "Walk");
            if (idle == null || walk == null)
                throw new InvalidOperationException("The controller has no authored Idle/Walk states.");
            if (!controller.parameters.Any(parameter => parameter.name == ChefPlayerAnimation.Sprint))
                controller.AddParameter(ChefPlayerAnimation.Sprint, AnimatorControllerParameterType.Bool);

            var sprint = AddClip(ChefPlayerAnimation.Sprint, model.transform, bones, stateMachine, true,
                RunKey(0f, 1f), RunPass(.14f, 1f), RunKey(.29f, -1f),
                RunPass(.43f, -1f), RunKey(.58f, 1f));

            BuildAction(ChefPlayerAnimation.Dodge,
                Key(0f, 0, -.06f, .02f, ("Hips", 9, 0, -2), ("Spine", 16, 0, 3),
                    ("Thigh.L", -22, 0, 1), ("Shin.L", 23, 0, 0), ("Thigh.R", 15, 0, 3),
                    ("UpperArm.L", 17, 0, -9), ("UpperArm.R", 24, 0, 7)),
                Key(.105f, 0, -.105f, .035f, ("Hips", 16, 2, 2), ("Spine", 19, -4, -4),
                    ("Head", -24, 0, 0), ("Thigh.L", -32, 0, 0), ("Shin.L", 42, 0, 0),
                    ("Thigh.R", -22, 0, 0), ("Shin.R", 34, 0, 0), ("Foot.L", -22, 0, 0),
                    ("UpperArm.L", 21, 10, -10), ("UpperArm.R", 15, -10, 8),
                    ("Forearm.L", -39, 0, 0), ("Forearm.R", -33, 0, 0)),
                Key(.22f, 0, -.035f, .012f, ("Spine", 9, 0, 1), ("Head", -7, 0, 0),
                    ("Thigh.L", -13, 0, 0), ("Shin.L", 16, 0, 0), ("Forearm.L", -15, 0, 0)),
                Key(.31f, 0, 0, 0));

            BuildAction(ChefPlayerAnimation.ShoulderBash,
                Key(0f, .025f, -.048f, .07f, ("Hips", 7, -11, 2), ("Spine", 21, -32, -10),
                    ("Head", -13, 22, 8), ("UpperArm.R", -25, -22, 24),
                    ("Forearm.R", -63, 25, 18), ("UpperArm.L", 15, 17, -17),
                    ("Thigh.R", -17, 0, 2), ("Shin.R", 23, 0, 0), ("Thigh.L", 8, 0, 0)),
                Key(.12f, .04f, -.068f, .13f, ("Hips", 12, -14, 3), ("Spine", 29, -41, -12),
                    ("Head", -23, 30, 6), ("UpperArm.R", -19, -16, 20),
                    ("Forearm.R", -56, 23, 19), ("UpperArm.L", 23, 5, -7),
                    ("Thigh.R", -22, 0, 0), ("Shin.R", 29, 0, 0), ("Thigh.L", 10, 0, 1)),
                Key(.25f, .025f, -.043f, .04f, ("Spine", 13, -20, -4), ("Head", -8, 17, 3),
                    ("UpperArm.R", -10, -11, 15), ("Forearm.R", -35, 18, 8)),
                Key(.51f, 0, 0, 0));

            BuildAction(ChefPlayerAnimation.BellySlam,
                Key(0f, 0, -.15f, .085f, ("Hips", -8, 0, 0), ("Spine", -19, 0, 0),
                    ("Head", 18, 0, 0), ("Thigh.L", -37, -4, 4), ("Thigh.R", -37, 4, -4),
                    ("Shin.L", 46, 0, 0), ("Shin.R", 46, 0, 0),
                    ("UpperArm.L", 28, -4, -29), ("UpperArm.R", 28, 4, 29)),
                Key(.135f, 0, -.185f, .055f, ("Hips", 2, 0, 0), ("Spine", 13, 0, 0),
                    ("Head", -6, 0, 0), ("Thigh.L", -43, -4, 5), ("Thigh.R", -43, 4, -5),
                    ("Shin.L", 53, 0, 0), ("Shin.R", 53, 0, 0),
                    ("UpperArm.L", -13, 0, -24), ("UpperArm.R", -13, 0, 24),
                    ("Forearm.L", -32, 0, 0), ("Forearm.R", -32, 0, 0)),
                Key(.29f, 0, -.075f, .01f, ("Hips", 0, 0, 0), ("Spine", -5, 0, 0),
                    ("Thigh.L", -19, 0, 2), ("Shin.L", 24, 0, 0),
                    ("Thigh.R", -19, 0, -2), ("Shin.R", 24, 0, 0)),
                Key(.58f, 0, 0, 0));

            BuildAction(ChefPlayerAnimation.Shockwave,
                Key(0f, 0, -.085f, 0, ("Hips", -5, 0, 0), ("Spine", -13, 0, 0),
                    ("Head", 7, 0, 0), ("UpperArm.L", -43, -9, -54),
                    ("UpperArm.R", -43, 9, 54), ("Forearm.L", -16, 0, -7),
                    ("Forearm.R", -16, 0, 7), ("Thigh.L", -19, 0, 5),
                    ("Thigh.R", -19, 0, -5), ("Shin.L", 22, 0, 0), ("Shin.R", 22, 0, 0)),
                Key(.14f, 0, -.11f, .015f, ("Spine", 17, 0, 0), ("Head", -14, 0, 0),
                    ("UpperArm.L", -22, -7, -62), ("UpperArm.R", -22, 7, 62),
                    ("Forearm.L", -19, 3, -12), ("Forearm.R", -19, -3, 12),
                    ("Thigh.L", -26, 0, 6), ("Thigh.R", -26, 0, -6),
                    ("Shin.L", 31, 0, 0), ("Shin.R", 31, 0, 0)),
                Key(.34f, 0, -.025f, 0, ("UpperArm.L", 3, -16, -37), ("UpperArm.R", 3, 16, 37),
                    ("Forearm.L", -16, 0, 0), ("Forearm.R", -16, 0, 0)),
                Key(.65f, 0, 0, 0));

            BuildAction(ChefPlayerAnimation.Hit,
                Key(0f, 0, 0, 0),
                Key(.095f, -.025f, -.045f, -.045f, ("Hips", -4, 3, -8), ("Spine", -17, 14, -9),
                    ("Head", -17, -10, 10), ("UpperArm.L", -24, 6, -23),
                    ("UpperArm.R", -29, -7, 17), ("Forearm.L", -41, 20, 10), ("Forearm.R", -34, -12, -8)),
                Key(.19f, .008f, -.025f, .005f, ("Spine", 6, -6, 7), ("Head", 7, 5, -5),
                    ("Forearm.L", -22, 0, 0), ("Forearm.R", -14, 0, 0)),
                Key(.35f, 0, 0, 0));

            AddClip(ChefPlayerAnimation.Death, model.transform, bones, stateMachine, false,
                Key(0f, 0, 0, 0),
                Key(.15f, -.02f, -.05f, -.04f, ("Hips", -4, 0, -5), ("Spine", -13, 10, -11),
                    ("Head", -15, -6, 7), ("UpperArm.L", -22, 8, -17), ("UpperArm.R", -22, -6, 14)),
                Key(.41f, -.04f, -.22f, -.075f, ("Hips", 4, -2, -7), ("Spine", 22, 12, -9),
                    ("Head", 28, -9, -11), ("Thigh.L", -49, 1, 8), ("Thigh.R", -43, -3, -11),
                    ("Shin.L", 64, 0, 0), ("Shin.R", 58, 0, 0),
                    ("UpperArm.L", -6, 0, -14), ("UpperArm.R", -5, 0, 19)),
                Key(.79f, -.055f, -.32f, -.085f, ("Hips", 8, -1, -8), ("Spine", 29, 14, -10),
                    ("Head", 39, -11, -19), ("Thigh.L", -56, 3, 8), ("Thigh.R", -50, -4, -11),
                    ("Shin.L", 73, 0, 1), ("Shin.R", 65, 0, -1),
                    ("Foot.L", -17, 0, 0), ("Foot.R", -15, 0, 0),
                    ("UpperArm.L", 2, 0, -7), ("UpperArm.R", 0, 0, 9)),
                Key(1.0f, -.055f, -.32f, -.085f, ("Hips", 8, -1, -8), ("Spine", 29, 14, -10),
                    ("Head", 39, -11, -19), ("Thigh.L", -56, 3, 8), ("Thigh.R", -50, -4, -11),
                    ("Shin.L", 73, 0, 1), ("Shin.R", 65, 0, -1),
                    ("Foot.L", -17, 0, 0), ("Foot.R", -15, 0, 0),
                    ("UpperArm.L", 2, 0, -7), ("UpperArm.R", 0, 0, 9)));

            BuildAction(ChefPlayerAnimation.Eat,
                Key(0f, 0, 0, 0),
                Key(.14f, 0, -.03f, .018f, ("Spine", 9, -11, -3), ("Head", 12, 12, -4),
                    ("UpperArm.R", -30, -26, 18), ("Forearm.R", -93, 0, 9), ("Hand.R", -10, 9, 0),
                    ("UpperArm.L", -13, 8, -12), ("Forearm.L", -30, -8, 0)),
                Key(.25f, 0, -.005f, .012f, ("Spine", 0, -7, -1), ("Head", -9, 8, -5),
                    ("UpperArm.R", -27, -22, 13), ("Forearm.R", -85, 0, 7), ("Hand.R", -8, 4, 0),
                    ("UpperArm.L", -7, 6, -10), ("Forearm.L", -20, 0, 0)),
                Key(.37f, 0, -.02f, 0, ("Head", 6, -6, 4), ("UpperArm.R", -15, -12, 8),
                    ("Forearm.R", -44, 0, 0)),
                Key(.52f, 0, 0, 0));

            AddConditions(idle, walk, false, .16f,
                (AnimatorConditionMode.If, "Walk"), (AnimatorConditionMode.IfNot, ChefPlayerAnimation.Sprint));
            AddConditions(idle, sprint, false, .13f, (AnimatorConditionMode.If, ChefPlayerAnimation.Sprint));
            AddConditions(walk, sprint, false, .15f, (AnimatorConditionMode.If, ChefPlayerAnimation.Sprint));
            AddConditions(sprint, walk, false, .15f,
                (AnimatorConditionMode.If, "Walk"), (AnimatorConditionMode.IfNot, ChefPlayerAnimation.Sprint));
            AddConditions(sprint, idle, false, .15f, (AnimatorConditionMode.IfNot, "Walk"));
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            Debug.Log("Chef action clips and Generic Animator states generated.");

            void BuildAction(string action, params Pose[] poses)
            {
                var state = AddClip(action, model.transform, bones, stateMachine, false, poses);
                AddConditions(state, sprint, true, .095f, (AnimatorConditionMode.If, ChefPlayerAnimation.Sprint));
                AddConditions(state, walk, true, .095f,
                    (AnimatorConditionMode.If, "Walk"), (AnimatorConditionMode.IfNot, ChefPlayerAnimation.Sprint));
                AddConditions(state, idle, true, .095f, (AnimatorConditionMode.IfNot, "Walk"));
            }
        }

        private static Pose RunKey(float time, float side) => Key(time, 0, .018f, .012f,
            ("Spine", 15, 9 * side, 4 * side), ("Head", -12, -5 * side, -3 * side),
            ("Hips", 6, -5 * side, -3 * side), ("UpperArm.L", 39 * side, 0, -12),
            ("UpperArm.R", -39 * side, 0, 12), ("Forearm.L", -75, 0, -5), ("Forearm.R", -75, 0, 5),
            ("Thigh.L", -37 * side, 0, 1), ("Thigh.R", 37 * side, 0, -1),
            ("Shin.L", side > 0f ? 22 : 56, 0, 0), ("Shin.R", side > 0f ? 56 : 22, 0, 0));

        private static Pose RunPass(float time, float side) => Key(time, 0, .07f, .015f,
            ("Spine", 12, -2 * side, 3 * side), ("Head", -9, 2 * side, -4 * side),
            ("Hips", 4, 4 * side, -3 * side), ("UpperArm.L", -5 * side, 0, -11),
            ("UpperArm.R", 5 * side, 0, 11), ("Forearm.L", -60, 0, -6), ("Forearm.R", -60, 0, 6),
            ("Thigh.L", 14 * side, 0, 1), ("Thigh.R", -14 * side, 0, -1),
            ("Shin.L", side > 0f ? 26 : 59, 0, 0), ("Shin.R", side > 0f ? 59 : 26, 0, 0));

        private static AnimatorState AddClip(string name, Transform root, IReadOnlyDictionary<string, Transform> bones,
            AnimatorStateMachine stateMachine, bool loop, params Pose[] poses)
        {
            string path = $"{ActionFolder}/{name}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (!clip)
            {
                clip = new AnimationClip { name = name };
                AssetDatabase.CreateAsset(clip, path);
            }
            clip.ClearCurves();
            clip.frameRate = 60f;
            foreach (var (boneName, bone) in bones)
            {
                string relative = AnimationUtility.CalculateTransformPath(bone, root);
                Quaternion orientation = Quaternion.Inverse(bone.parent.rotation) * root.rotation;
                AddCurves(clip, relative, "m_LocalRotation", 4, poses, (pose, index) =>
                    (orientation * pose.Rotation(boneName) * Quaternion.Inverse(orientation) * bone.localRotation)[index]);
                if (boneName == "Hips")
                    AddCurves(clip, relative, "m_LocalPosition", 3, poses, (pose, index) =>
                        (bone.localPosition + bone.parent.InverseTransformVector(root.TransformVector(pose.HipOffset)))[index]);
            }
            clip.EnsureQuaternionContinuity();
            if (!loop)
                GroundActionSoles(clip, root.gameObject, AnimationUtility.CalculateTransformPath(bones["Hips"], root));
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            var state = GetState(stateMachine, name) ?? stateMachine.AddState(name);
            state.motion = clip;
            return state;
        }

        private static void GroundActionSoles(AnimationClip clip, GameObject model, string hipPath)
        {
            // Derive only the vertical hip correction from the actual deformed
            // boots. Keep the player root, clip duration and authored rotations.
            GameObject instance = UnityEngine.Object.Instantiate(model);
            var baked = new Mesh();
            try
            {
                var hip = instance.transform.Find(hipPath);
                var boots = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                    .Single(renderer => renderer.name == "Chef Trousers & Boots");
                var visual = instance.AddComponent<ChefWeightVisual>();
                var weights = new[] { 60f, 500f, 1000f, 2000f };
                int frames = Mathf.CeilToInt(clip.length * clip.frameRate);
                var samples = new Vector3[frames + 1];
                float length = clip.length;
                for (int frame = 0; frame <= frames; frame++)
                {
                    float time = length * frame / frames;
                    clip.SampleAnimation(instance, time);
                    float minimum = 0f;
                    foreach (float weight in weights)
                    {
                        visual.SetWeight(weight);
                        boots.BakeMesh(baked);
                        foreach (Vector3 vertex in baked.vertices)
                            minimum = Mathf.Min(minimum, boots.transform.TransformPoint(vertex).y);
                    }
                    samples[frame] = hip.localPosition + hip.parent.InverseTransformVector(Vector3.up * -minimum);
                }
                for (int axis = 0; axis < 3; axis++)
                {
                    var keys = new Keyframe[samples.Length];
                    for (int frame = 0; frame < samples.Length; frame++)
                        keys[frame] = new Keyframe(length * frame / frames, samples[frame][axis]);
                    var curve = new AnimationCurve(keys);
                    for (int frame = 0; frame < keys.Length; frame++)
                    {
                        AnimationUtility.SetKeyLeftTangentMode(curve, frame, AnimationUtility.TangentMode.Linear);
                        AnimationUtility.SetKeyRightTangentMode(curve, frame, AnimationUtility.TangentMode.Linear);
                    }
                    var binding = EditorCurveBinding.FloatCurve(hipPath, typeof(Transform), $"m_LocalPosition.{"xyz"[axis]}");
                    AnimationUtility.SetEditorCurve(clip, binding, curve);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        private static void AddCurves(AnimationClip clip, string path, string property, int components,
            Pose[] poses, Func<Pose, int, float> sample)
        {
            const string axes = "xyzw";
            for (int component = 0; component < components; component++)
            {
                var curve = new AnimationCurve();
                foreach (var pose in poses)
                    curve.AddKey(pose.Time, sample(pose, component));
                for (int key = 0; key < curve.length; key++)
                {
                    AnimationUtility.SetKeyLeftTangentMode(curve, key, AnimationUtility.TangentMode.ClampedAuto);
                    AnimationUtility.SetKeyRightTangentMode(curve, key, AnimationUtility.TangentMode.ClampedAuto);
                }
                var binding = EditorCurveBinding.FloatCurve(path, typeof(Transform), $"{property}.{axes[component]}");
                AnimationUtility.SetEditorCurve(clip, binding, curve);
            }
        }

        private static AnimatorState GetState(AnimatorStateMachine machine, string name) =>
            machine.states.Select(entry => entry.state).FirstOrDefault(state => state.name == name);

        private static void AddConditions(AnimatorState from, AnimatorState to, bool exits, float blend,
            params (AnimatorConditionMode Mode, string Parameter)[] conditions)
        {
            var transition = from.transitions.FirstOrDefault(entry => entry.destinationState == to)
                ?? from.AddTransition(to);
            foreach (var condition in transition.conditions)
                transition.RemoveCondition(condition);
            foreach (var condition in conditions)
                transition.AddCondition(condition.Mode, 0f, condition.Parameter);
            transition.hasExitTime = exits;
            transition.exitTime = exits ? .97f : 0f;
            transition.hasFixedDuration = true;
            transition.duration = blend;
        }
    }
}
