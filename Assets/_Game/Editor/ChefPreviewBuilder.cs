using System;
using System.IO;
using System.Linq;
using DontFeedTheBeast.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace DontFeedTheBeast.Editor
{
    public static class ChefPreviewBuilder
    {
        private const string ArtFolder = "Assets/_Game/Art/Characters/Chef";
        private const string ModelPath = ArtFolder + "/Chef.fbx";
        private const string MaterialPath = ArtFolder + "/ChefMaterials.asset";
        private const string ControllerPath = ArtFolder + "/ChefPreview.controller";
        private const string PrefabPath = "Assets/_Game/Prefabs/Characters/ChefPreview.prefab";
        private const string ScenePath = "Assets/_Game/Scenes/Tests/ChefArtPreview.unity";

        private static readonly (string Name, string Color, float Smoothness, float Metallic)[] Palette =
        {
            ("Chef Jacket", "#C32B32", .22f, 0), ("Chef Linen", "#F5E9DA", .21f, 0),
            ("Chef Linen Trim", "#DFD1BE", .23f, 0), ("Chef Gold", "#EEB044", .63f, .48f),
            ("Chef Skin", "#EFA27A", .45f, 0), ("Chef Warm Skin", "#E87D59", .42f, 0),
            ("Chef Ear", "#BE5748", .34f, 0), ("Chef Hair", "#2C1718", .43f, 0),
            ("Chef Hair Light", "#4B2420", .43f, 0), ("Chef Mouth", "#531E22", .36f, 0),
            ("Chef Tongue", "#D67162", .36f, 0), ("Chef Eye", "#FFFAEA", .65f, 0),
            ("Chef Iris", "#7C482E", .66f, 0), ("Chef Pupil", "#201717", .67f, 0),
            ("Chef Pants", "#29232A", .17f, 0), ("Chef Leather", "#392827", .32f, 0),
            ("Chef Sole", "#251C24", .40f, 0), ("Review Floor", "#B8A18A", .24f, 0),
        };

        public static void Build()
        {
            var modelImporter = AssetImporter.GetAtPath(ModelPath) as ModelImporter;
            if (modelImporter == null)
                throw new InvalidOperationException($"Missing FBX at {ModelPath}");

            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            AssetDatabase.Refresh();
            var materials = CreateMaterials();
            ConfigureModel(modelImporter, materials);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var controller = BuildController();
            var preview = CreatePreviewScene(model, controller, materials);
            Debug.Log($"Chef preview ready at {ScenePath}. Height: {Measure(preview).size.y:F3} m.");
            foreach (var renderer in preview.GetComponentsInChildren<SkinnedMeshRenderer>())
                Debug.Log($"Chef renderer {renderer.name}: bounds={renderer.bounds.size:F3}, scale={renderer.transform.lossyScale:F3}");
            foreach (var clip in ModelClips())
            {
                var curve = AnimationUtility.GetCurveBindings(clip).FirstOrDefault(binding =>
                    binding.path.EndsWith("Thigh.L", StringComparison.Ordinal) &&
                    binding.propertyName.Contains("LocalRotation.x"));
                if (curve.path == null)
                    continue;
                var keys = AnimationUtility.GetEditorCurve(clip, curve);
                Debug.Log($"Chef clip {clip.name} {curve.path}: {keys.Evaluate(0):F4}, {keys.Evaluate(.33f):F4}");
            }
        }

        public static void Capture()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var preview = Object.FindFirstObjectByType<ChefWeightVisual>();
            var camera = Object.FindFirstObjectByType<Camera>();
            var clips = ModelClips();
            var animator = preview.GetComponent<Animator>();
            var thigh = animator.GetComponentsInChildren<Transform>().Single(bone => bone.name == "Thigh.L");
            Debug.Log($"Chef pose path: {AnimationUtility.CalculateTransformPath(thigh, animator.transform)}, avatar={animator.avatar != null && animator.avatar.isValid}, culling={animator.cullingMode}");
            animator.Rebind();
            animator.Update(0f);
            foreach (var renderer in preview.GetComponentsInChildren<SkinnedMeshRenderer>())
                renderer.forceMatrixRecalculationPerRender = true;
            var evidence = "Docs/ReviewEvidence/Stage8Chef/Revision4";
            Directory.CreateDirectory(evidence);
            foreach (float kg in new[] { 20f, 40f, 60f, 80f, 120f, 220f, 320f, 500f, 1000f, 2000f })
            {
                preview.SetWeight(kg);
                Bounds bounds = Measure(preview.gameObject);
                Debug.Log($"Chef {kg:F0} kg bounds {bounds.size:F3}, lowest point {bounds.min.y:F3}");
            }

            preview.SetWeight(60f);
            WriteCameraFrame(camera, Path.Combine(evidence, "unity-isometric.png"));
            foreach (string name in new[] { "Idle", "Walk" })
            {
                FindClip(clips, name);
                foreach (int index in new[] { 0, 1, 2, 3 })
                {
                    preview.SetWeight(60f);
                    animator.Play(name, 0, index / 4f);
                    animator.Update(0f);
                    Debug.Log($"Chef {name} frame {index}: {thigh.localRotation.eulerAngles:F3}");
                    WriteCameraFrame(camera, Path.Combine(evidence, $"unity-{name.ToLowerInvariant()}-{index}.png"));
                }
            }
        }

        public static void CaptureRevision5GameplayFraming()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var preview = Object.FindFirstObjectByType<ChefWeightVisual>();
            var camera = Object.FindFirstObjectByType<Camera>();
            var animator = preview.GetComponent<Animator>();
            animator.Rebind();
            animator.Play("Idle", 0, 0f);
            animator.Update(0f);
            foreach (var renderer in preview.GetComponentsInChildren<SkinnedMeshRenderer>())
                renderer.forceMatrixRecalculationPerRender = true;

            // Match the centered Gameplay camera. Arena bounds, HUD and the opening orbit
            // are outside this isolated preview.
            camera.orthographic = false;
            camera.fieldOfView = 54f;
            camera.nearClipPlane = .15f;
            camera.farClipPlane = 100f;
            var rotation = Quaternion.Euler(50f, 45f, 0f);
            const float distance = 17f;
            var pivot = preview.transform.position + Vector3.up * 1.05f;
            camera.transform.SetPositionAndRotation(pivot - rotation * Vector3.forward * distance, rotation);
            preview.transform.Rotate(0f, 180f, 0f);
            camera.ResetProjectionMatrix();

            const string output = "Docs/ReviewEvidence/Stage8Chef/Revision5";
            Directory.CreateDirectory(output);
            preview.SetWeight(60f);
            WriteCameraFrame(camera, Path.Combine(output, "unity-game-view.png"), 1600, 900);
            preview.SetWeight(2000f);
            WriteCameraFrame(camera, Path.Combine(output, "unity-heavy-framing.png"), 1600, 900);
        }

        public static void CaptureRevision5FActions()
        {
            string output = Environment.GetEnvironmentVariable("DFTB_CHEF_ACTION_FRAMES");
            if (string.IsNullOrWhiteSpace(output))
                throw new InvalidOperationException("Set DFTB_CHEF_ACTION_FRAMES to an output directory.");
            EditorSceneManager.OpenScene(ScenePath);
            var preview = Object.FindFirstObjectByType<ChefWeightVisual>();
            var camera = Object.FindFirstObjectByType<Camera>();
            var animator = preview.GetComponent<Animator>();
            animator.Rebind();
            foreach (var renderer in preview.GetComponentsInChildren<SkinnedMeshRenderer>())
                renderer.forceMatrixRecalculationPerRender = true;
            foreach (string state in new[] { "Idle", "Walk", "Sprint", "Dodge", "ShoulderBash",
                         "BellySlam", "Shockwave", "Hit", "Death", "Eat" })
            {
                var directory = Path.Combine(output, state);
                Directory.CreateDirectory(directory);
                foreach (float weight in new[] { 60f, 2000f })
                {
                    preview.SetWeight(weight);
                    for (int frame = 0; frame < 12; frame++)
                    {
                        animator.Play(state, 0, frame / 12f);
                        animator.Update(0f);
                        WriteCameraFrame(camera, Path.Combine(directory, $"{weight:F0}-{frame:D2}.png"), 440, 400);
                    }
                }
            }
        }

        private static Material[] CreateMaterials()
        {
            var existing = AssetDatabase.LoadAllAssetsAtPath(MaterialPath).OfType<Material>().ToArray();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            var result = new Material[Palette.Length];
            for (int i = 0; i < Palette.Length; i++)
            {
                var (name, html, smoothness, metallic) = Palette[i];
                ColorUtility.TryParseHtmlString(html, out Color color);
                var saved = i == 0 ? AssetDatabase.LoadAssetAtPath<Material>(MaterialPath) :
                    existing.SingleOrDefault(item => item.name == name);
                var material = saved ?? new Material(shader) { name = name };
                material.SetColor("_BaseColor", color);
                material.SetFloat("_Smoothness", smoothness);
                material.SetFloat("_Metallic", metallic);
                // The cloth front panel is visible in open poses and during weight changes.
                if (name == "Chef Linen")
                    material.SetFloat("_Cull", (float)CullMode.Off);
                if (saved != null)
                    EditorUtility.SetDirty(material);
                else if (i == 0)
                    AssetDatabase.CreateAsset(material, MaterialPath);
                else
                    AssetDatabase.AddObjectToAsset(material, MaterialPath);
                result[i] = material;
            }
            AssetDatabase.SaveAssets();
            return result;
        }

        private static void ConfigureModel(ModelImporter importer, Material[] materials)
        {
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = true;
            importer.importBlendShapes = true;
            // The FBX declares meter units in its header and retains unit-scale nodes.
            importer.useFileScale = true;
            importer.globalScale = 1f;
            importer.animationCompression = ModelImporterAnimationCompression.Off;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.materialLocation = ModelImporterMaterialLocation.InPrefab;
            for (int i = 0; i < Palette.Length; i++)
            {
                string name = Palette[i].Name;
                if (name != "Review Floor")
                    importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), name), materials[i]);
            }
            importer.SaveAndReimport();

            var clips = importer.defaultClipAnimations;
            foreach (var clip in clips)
                clip.loopTime = true;
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
        }

        private static AnimationClip[] ModelClips() => AssetDatabase.LoadAllAssetsAtPath(ModelPath)
                .OfType<AnimationClip>().Where(clip => !clip.name.StartsWith("__preview__")).ToArray();

        private static AnimationClip FindClip(AnimationClip[] clips, string name) =>
            clips.Single(clip => clip.name.EndsWith(name, StringComparison.Ordinal));

        private static AnimatorController BuildController()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller != null)
                return controller;

            var clips = ModelClips();
            controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("Walk", AnimatorControllerParameterType.Bool);
            var machine = controller.layers[0].stateMachine;
            var idle = machine.AddState("Idle");
            var walk = machine.AddState("Walk");
            idle.motion = FindClip(clips, "Idle");
            walk.motion = FindClip(clips, "Walk");
            machine.defaultState = idle;
            AddTransition(idle, walk, AnimatorConditionMode.If);
            AddTransition(walk, idle, AnimatorConditionMode.IfNot);
            AssetDatabase.SaveAssets();
            return controller;
        }

        private static void AddTransition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode)
        {
            var transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = .16f;
            transition.AddCondition(mode, 0f, "Walk");
        }

        private static GameObject CreatePreviewScene(GameObject model, AnimatorController controller, Material[] materials)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            instance.name = "Chef Preview";
            var animator = instance.GetComponent<Animator>() ?? instance.AddComponent<Animator>();
            animator.avatar = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Avatar>().FirstOrDefault();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            instance.AddComponent<ChefWeightVisual>();

            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
            {
                var prefab = PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
                Object.DestroyImmediate(instance);
                instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            }
            else
            {
                Object.DestroyImmediate(instance);
                var contents = PrefabUtility.LoadPrefabContents(PrefabPath);
                try
                {
                    var previewAnimator = contents.GetComponent<Animator>();
                    previewAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    PrefabUtility.SaveAsPrefabAsset(contents, PrefabPath);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(contents);
                }
                if (File.Exists(ScenePath))
                {
                    EditorSceneManager.OpenScene(ScenePath);
                    var existingCamera = Object.FindFirstObjectByType<Camera>();
                    PositionCamera(existingCamera);
                    EditorSceneManager.SaveScene(existingCamera.gameObject.scene);
                    return Object.FindFirstObjectByType<ChefWeightVisual>().gameObject;
                }

                instance = (GameObject)PrefabUtility.InstantiatePrefab(
                    AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            }

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Review Floor";
            floor.transform.localScale = Vector3.one * 4f;
            floor.GetComponent<Renderer>().sharedMaterial = materials.Single(material => material.name == "Review Floor");
            Object.DestroyImmediate(floor.GetComponent<Collider>());

            var camera = new GameObject("Isometric Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 1.65f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.23f, .26f, .30f);
            PositionCamera(camera);

            AddLight("Warm Key", new Vector3(-3f, 5f, -4f), new Color(1f, .87f, .75f), 2.0f, true);
            AddLight("Cool Fill", new Vector3(4f, 2f, -2f), new Color(.77f, .87f, 1f), .7f, false);
            AddLight("Rim", new Vector3(0f, 5f, 4f), new Color(1f, .91f, .81f), 1.05f, false);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.45f, .46f, .50f);
            if (!File.Exists(ScenePath))
                EditorSceneManager.SaveScene(scene, ScenePath);
            return instance;
        }

        private static void PositionCamera(Camera camera)
        {
            camera.transform.position = new Vector3(3.25f, 3.8f, 6.1f);
            camera.transform.LookAt(new Vector3(0f, 1.21f, 0f));
        }

        private static void AddLight(string name, Vector3 position, Color color, float intensity, bool shadows)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.position = position;
            light.transform.LookAt(Vector3.up);
            light.color = color;
            light.intensity = intensity;
            light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        }

        private static Bounds Measure(GameObject character)
        {
            var baked = new Mesh();
            var bounds = new Bounds();
            bool first = true;
            foreach (var renderer in character.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                renderer.BakeMesh(baked);
                foreach (var vertex in baked.vertices)
                {
                    Vector3 position = renderer.transform.TransformPoint(vertex);
                    if (first)
                    {
                        bounds = new Bounds(position, Vector3.zero);
                        first = false;
                    }
                    else
                        bounds.Encapsulate(position);
                }
            }

            Object.DestroyImmediate(baked);
            return bounds;
        }

        private static void WriteCameraFrame(Camera camera, string path, int width = 1080, int height = 900)
        {
            var target = new RenderTexture(width, height, 24);
            var frame = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            var active = RenderTexture.active;
            try
            {
                var request = new UniversalRenderPipeline.SingleCameraRequest { destination = target };
                if (!RenderPipeline.SupportsRenderRequest(camera, request))
                    throw new InvalidOperationException("URP single-camera request unavailable.");
                RenderPipeline.SubmitRenderRequest(camera, request);
                RenderTexture.active = target;
                frame.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                frame.Apply();
                File.WriteAllBytes(path, frame.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = active;
                Object.DestroyImmediate(frame);
                Object.DestroyImmediate(target);
            }
        }
    }
}
