using System.IO;
using System.Linq;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Enemy;
using DontFeedTheBeast.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

internal static class LokmaciAuthoring
{
    private const string Folder = "Assets/_Game/Prefabs/Enemies";
    private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";

    [MenuItem("DFTB/Author Lokmaci")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets/_Game/Prefabs", "Enemies");

        var plum = Tint("Plum", new Color(.26f, .08f, .42f));
        var lilac = Tint("Lilac", new Color(.54f, .23f, .72f));
        var cream = Tint("Cream", new Color(1f, .91f, .63f));
        var dark = Tint("Dark", new Color(.09f, .035f, .14f));
        var mint = Tint("Mint", new Color(.20f, .94f, .72f));
        var gold = Tint("Signal Gold", new Color(1f, .62f, .04f), unlit: true);
        var pink = Tint("Signal Coral", new Color(1f, .14f, .38f), unlit: true);
        var aqua = Tint("Signal Aqua", new Color(.10f, .96f, 1f), unlit: true);

        var root = new GameObject("Lokmaci");
        var enemy = root.AddComponent<LokmaciEnemy>();
        var motor = root.GetComponent<CharacterController>();
        motor.center = new Vector3(0f, .8f, 0f);
        motor.height = 1.6f;
        motor.radius = .45f;
        motor.stepOffset = .18f;
        motor.minMoveDistance = 0f;
        var source = root.GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = .45f;
        source.volume = .27f;

        Transform body = Group(root.transform, "Lokmacı Model");
        Shape(body, "Body", PrimitiveType.Sphere, new Vector3(0, .88f, 0), new Vector3(1.43f, 1.56f, 1.18f), plum);
        Shape(body, "Apron", PrimitiveType.Sphere, new Vector3(0, .65f, .37f), new Vector3(1.06f, .84f, .66f), lilac);
        Shape(body, "Mouth", PrimitiveType.Sphere, new Vector3(0, .89f, .59f), new Vector3(.76f, .29f, .15f), dark);
        Shape(body, "Badge", PrimitiveType.Sphere, new Vector3(0, .48f, .67f), new Vector3(.23f, .20f, .08f), mint);
        foreach (float side in new[] { -1f, 1f })
        {
            Shape(body, "Eye", PrimitiveType.Sphere, new Vector3(.28f * side, 1.22f, .49f),
                new Vector3(.30f, .34f, .24f), cream);
            Shape(body, "Pupil", PrimitiveType.Sphere, new Vector3(.28f * side, 1.21f, .60f),
                new Vector3(.13f, .18f, .08f), dark);
            Shape(body, "Tooth", PrimitiveType.Cube, new Vector3(.21f * side, .96f, .665f),
                new Vector3(.12f, .13f, .08f), cream);
            Shape(body, "Arm", PrimitiveType.Sphere, new Vector3(.68f * side, .75f, 0),
                new Vector3(.53f, .65f, .58f), lilac);
            Shape(body, "Foot", PrimitiveType.Sphere, new Vector3(.40f * side, .15f, .12f),
                new Vector3(.52f, .27f, .62f), dark);
            var horn = Shape(body, "Horn", PrimitiveType.Sphere, new Vector3(.48f * side, 1.57f, -.18f),
                new Vector3(.30f, .65f, .32f), mint);
            horn.localRotation = Quaternion.Euler(0, 0, -28f * side);
        }
        Transform health = Group(root.transform, "Health");
        health.localPosition = new Vector3(0, 2.1f, 0);
        health.localRotation = Quaternion.Euler(50, 45, 0);
        Shape(health, "Backplate", PrimitiveType.Cube, Vector3.zero, new Vector3(1.06f, .14f, .06f), dark);
        Transform fill = Shape(health, "Fill", PrimitiveType.Cube, new Vector3(0, 0, -.04f),
            new Vector3(.98f, .085f, .025f), mint);

        Transform projectile = Group(root.transform, "A1 Food Projectile");
        Shape(projectile, "Bun", PrimitiveType.Sphere, Vector3.zero, new Vector3(.49f, .46f, .49f), gold);
        Shape(projectile, "Filling", PrimitiveType.Sphere, Vector3.zero, new Vector3(.50f, .13f, .50f), plum);
        Shape(projectile, "Trail", PrimitiveType.Sphere, new Vector3(0, 0, -.40f),
            new Vector3(.17f, .13f, .76f), gold);
        Transform projectileWarning = Lane(root.transform, "A1 Aim Warning", gold);
        Transform dashWarning = Lane(root.transform, "A3 Charge Warning", aqua);
        Transform bombWarning = Ring(root.transform, "A2 Blast Warning", pink, LokmaciTuning.BombRadius);
        foreach (float side in new[] { -1f, 1f })
        {
            var slash = Shape(bombWarning, "Warning Cross", PrimitiveType.Cube, Vector3.zero,
                new Vector3(.11f, .02f, 1.6f), pink);
            slash.localRotation = Quaternion.Euler(0, 45f * side, 0);
        }
        Transform bombBurst = Ring(root.transform, "A2 Burst", gold, LokmaciTuning.BombRadius);
        Shape(bombBurst, "Explosion", PrimitiveType.Sphere, new Vector3(0, .35f, 0),
            new Vector3(1.4f, .68f, 1.4f), gold);
        Shape(bombBurst, "Flash", PrimitiveType.Sphere, new Vector3(0, .53f, 0),
            new Vector3(.75f, .85f, .75f), cream);

        var hitboxRoot = Group(root.transform, "A3 Active Hitbox");
        hitboxRoot.localPosition = new Vector3(0, .67f, .9f);
        var hitbox = hitboxRoot.gameObject.AddComponent<BoxCollider>();
        hitbox.size = new Vector3(1.32f, 1.15f, 1.15f);
        hitbox.isTrigger = true;
        hitbox.enabled = false;

        Configure(root.GetComponent<DashAttack>(), ("hitbox", hitbox), ("warning", dashWarning));
        Configure(enemy, ("projectile", projectile), ("projectileWarning", projectileWarning),
            ("bombWarning", bombWarning), ("bombBurst", bombBurst), ("healthFill", fill),
            ("projectileSound", Cue("A1 Throw", 520, 170, .22f)),
            ("bombSound", Cue("A2 Pop", 160, 48, .38f)), ("dashSound", Cue("A3 Rush", 260, 75, .25f)));
        foreach (Transform effect in new[] { projectile, projectileWarning, dashWarning, bombWarning, bombBurst })
            effect.gameObject.SetActive(false);

        string prefabPath = Folder + "/Lokmaci.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        Integrate();
    }

    public static void Integrate()
    {
        string prefabPath = Folder + "/Lokmaci.prefab";
        AssetDatabase.ImportAsset(prefabPath, ImportAssetOptions.ForceSynchronousImport);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null || prefab.GetComponent<LokmaciEnemy>() == null)
            throw new System.InvalidOperationException("Lokmaci prefab is missing its enemy component.");
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var roots = scene.GetRootGameObjects();
        var target = roots.Select(item => item.GetComponent<PlayerStats>()).Single(item => item != null);
        var clock = roots.Select(item => item.GetComponent<GameClock>()).Single(item => item != null);
        var arena = roots.Single(item => item.name == "Arena");
        BoxCollider Wall(string name) => arena.transform
            .Find("Boundary Walls/" + name + " Wall/Wall Body").GetComponent<BoxCollider>();

        var spawner = roots.SingleOrDefault(item => item.name == "Lokmaci Director") ?? new GameObject("Lokmaci Director");
        spawner.transform.position = new Vector3(6.5f, .05f, 2f);
        var director = spawner.GetComponent<LokmaciDirector>() ?? spawner.AddComponent<LokmaciDirector>();
        Configure(director, ("prefab", prefab), ("player", target), ("clock", clock),
            ("westWall", Wall("West")), ("eastWall", Wall("East")), ("southWall", Wall("South")), ("northWall", Wall("North")));
        if (new SerializedObject(director).FindProperty("prefab").objectReferenceValue != prefab)
            throw new System.InvalidOperationException("Lokmaci prefab reference could not be assigned.");
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new System.InvalidOperationException("Gameplay scene failed to save.");
        AssetDatabase.SaveAssets();
    }

    private static void Configure(Object target, params (string name, Object value)[] properties)
    {
        var serialized = new SerializedObject(target);
        foreach (var (name, value) in properties)
            serialized.FindProperty(name).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Transform Group(Transform parent, string name)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    private static Transform Shape(Transform parent, string name, PrimitiveType primitive,
        Vector3 position, Vector3 scale, Material material)
    {
        var shape = GameObject.CreatePrimitive(primitive);
        shape.name = name;
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = position;
        shape.transform.localScale = scale;
        shape.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(shape.GetComponent<Collider>());
        return shape.transform;
    }

    private static Transform Lane(Transform parent, string name, Material material)
    {
        Transform lane = Group(parent, name);
        for (int index = 0; index < 6; index++)
        {
            Shape(lane, "Direction mark", PrimitiveType.Cube, new Vector3(0, 0, (index + .5f) / 6f),
                new Vector3(1f, .027f, .105f), material);
        }
        return lane;
    }

    private static Transform Ring(Transform parent, string name, Material material, float radius)
    {
        Transform ring = Group(parent, name);
        var line = ring.gameObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.widthMultiplier = .075f;
        line.sharedMaterial = material;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.positionCount = 48;
        for (int index = 0; index < line.positionCount; index++)
        {
            float angle = 2f * Mathf.PI * index / line.positionCount;
            line.SetPosition(index, radius * new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle)));
        }
        return ring;
    }

    private static Material Tint(string name, Color color, bool unlit = false)
    {
        string path = Folder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        if (!unlit)
            material.SetFloat("_Smoothness", .28f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static AudioClip Cue(string name, float startHz, float endHz, float seconds)
    {
        const int rate = 22050;
        int samples = Mathf.CeilToInt(rate * seconds);
        string path = Folder + "/" + name + ".wav";
        using (var writer = new BinaryWriter(File.Create(path)))
        {
            var ascii = System.Text.Encoding.ASCII;
            writer.Write(ascii.GetBytes("RIFF"));
            writer.Write(36 + 2 * samples);
            writer.Write(ascii.GetBytes("WAVEfmt "));
            writer.Write(16);
            writer.Write((ushort)1);
            writer.Write((ushort)1);
            writer.Write(rate);
            writer.Write(rate * 2);
            writer.Write((ushort)2);
            writer.Write((ushort)16);
            writer.Write(ascii.GetBytes("data"));
            writer.Write(2 * samples);
            float phase = 0f;
            for (int sample = 0; sample < samples; sample++)
            {
                float t = (float)sample / samples;
                phase += 2f * Mathf.PI * Mathf.Lerp(startHz, endHz, t) / rate;
                float envelope = Mathf.Min(1f, sample / 100f) * (1f - t) * (1f - t);
                float signal = Mathf.Sin(phase) + .23f * Mathf.Sin(phase * 2.7f);
                writer.Write((short)(signal * envelope * 11000f));
            }
        }
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }
}
