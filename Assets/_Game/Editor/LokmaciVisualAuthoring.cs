using System;
using System.Linq;
using DontFeedTheBeast.Enemy;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

internal static class LokmaciVisualAuthoring
{
    private const string Folder = "Assets/_Game/Art/Characters/Lokmaci";
    private const string Model = Folder + "/Lokmaci.fbx";
    private const string Controller = Folder + "/Lokmaci.controller";
    private const string Visual = Folder + "/LokmaciVisual.prefab";
    private const string Enemy = "Assets/_Game/Prefabs/Enemies/Lokmaci.prefab";
    private static readonly string[] States =
        { "Idle", "Walk", "Throw", "Bomb", "ChargeReady", "Charge", "Hit", "Death" };
    private static readonly (string Name, string Color)[] Palette =
    {
        ("Plum", "743D93"), ("Violet", "9856A9"), ("Teal", "439E9C"), ("Ear", "E07984"),
        ("Cream", "FFCC91"), ("Ivory", "FFF0C9"), ("Ink", "2F1937"), ("Iris", "C36124"),
        ("Orange", "F48123"), ("Fire", "FFAC37"), ("Leather", "78402C"),
        ("Gold", "E49A37"), ("GoldLight", "FFD476"), ("Red", "A72842")
    };

    [MenuItem("DFTB/Import Lokmaci Visual")]
    public static void Build()
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(Model);
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation = true;
        importer.animationCompression = ModelImporterAnimationCompression.Off;
        importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        importer.SaveAndReimport();

        var clips = importer.defaultClipAnimations;
        string ClipName(string name) => name.Split('|').Last();
        foreach (var clip in clips)
        {
            clip.name = ClipName(clip.name);
            clip.loopTime = clip.name is "Idle" or "Walk" or "Charge";
        }
        importer.clipAnimations = clips;
        BindMaterials(importer);
        importer.SaveAndReimport();

        var animatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller)
            ?? AnimatorController.CreateAnimatorControllerAtPath(Controller);
        var machine = animatorController.layers[0].stateMachine;
        var imported = AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>().ToArray();
        foreach (string name in States)
        {
            var clip = imported.Single(animation => animation.name == name);
            var state = machine.states.Select(entry => entry.state).FirstOrDefault(item => item.name == name)
                ?? machine.AddState(name, new Vector3(280, 40 + 65 * Array.IndexOf(States, name)));
            state.motion = clip;
            if (name == "Idle")
                machine.defaultState = state;
        }
        EditorUtility.SetDirty(animatorController);

        var visual = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Model));
        try
        {
            visual.name = "Lokmaci Art";
            var animator = visual.GetComponent<Animator>();
            animator.runtimeAnimatorController = animatorController;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            visual.AddComponent<LokmaciAnimation>();
            PrefabUtility.SaveAsPrefabAsset(visual, Visual);
        }
        finally
        {
            Object.DestroyImmediate(visual);
        }

        var enemy = PrefabUtility.LoadPrefabContents(Enemy);
        try
        {
            enemy.transform.Find("Lokmacı Model").gameObject.SetActive(false);
            if (!enemy.GetComponentInChildren<LokmaciAnimation>())
            {
                var mounted = (GameObject)PrefabUtility.InstantiatePrefab(
                    AssetDatabase.LoadAssetAtPath<GameObject>(Visual), enemy.transform);
                mounted.transform.localPosition = Vector3.down * enemy.GetComponent<CharacterController>().skinWidth;
                mounted.transform.localRotation = Quaternion.identity;
            }
            PrefabUtility.SaveAsPrefabAsset(enemy, Enemy);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(enemy);
        }
        AssetDatabase.SaveAssets();
    }

    private static void BindMaterials(ModelImporter importer)
    {
        const string path = Folder + "/LokmaciPalette.mat";
        var existing = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>().ToArray();
        var main = existing.FirstOrDefault();
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        foreach (var (name, hex) in Palette)
        {
            var material = existing.FirstOrDefault(item => item.name == name);
            if (!material)
            {
                material = new Material(shader) { name = name };
                if (!main)
                {
                    AssetDatabase.CreateAsset(material, path);
                    main = material;
                }
                else
                    AssetDatabase.AddObjectToAsset(material, path);
            }
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", name is "Gold" or "GoldLight" ? .4f : .25f);
            EditorUtility.SetDirty(material);
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), name), material);
        }
        AssetDatabase.SaveAssets();
    }
}
