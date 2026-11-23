using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

internal static class ArenaLayoutPolishAuthoring
{
    private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";
    private const string FloorAsset = "Assets/_Game/Art/Stage3/FestivalFloorInlay.asset";
    private const float HalfWidth = 20f;
    private const float HalfDepth = 17f;
    private static readonly Vector2[] FoodPoints =
    {
        new(-5.8f, 3.3f), new(6.5f, -4.3f), new(-9f, 4.2f), new(9.2f, 1.8f),
        new(-3.3f, 8.5f), new(3.5f, -8f), new(10f, 7.8f), new(-10.2f, -5.5f),
        new(14f, 3.6f), new(-14.6f, -3f), new(7f, 12.6f), new(-7.6f, -12.2f),
        new(-12f, 10f), new(14.2f, -9.8f), new(2.5f, -13f), new(-2.5f, 13f)
    };

    public static void Apply()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var roots = scene.GetRootGameObjects();
        Transform arena = roots.Single(root => root.name == "Arena").transform;
        Transform floor = arena.Find("Floor");
        Transform foundation = floor.Find("Limestone Foundation");
        foundation.localScale = new Vector3(41.6f, 0.6f, 35.6f);

        SyncBoundary(arena.Find("Boundary Walls"));
        Transform counters = arena.Find("Buffet Counters");
        TuneCounter(counters.Find("Paprika Counter"), 4.25f, 4.25f, "FestivalRed");
        TuneCounter(counters.Find("Mint Counter"), -10.2f, -8.3f, "Teal");
        TuneCounter(counters.Find("Honey Counter"), 10.4f, -6.4f, "Copper");

        foreach (Transform child in floor.Cast<Transform>().Where(child => child.name.StartsWith("Paver ", StringComparison.Ordinal)).ToArray())
            UnityEngine.Object.DestroyImmediate(child.gameObject);
        foundation.GetComponent<MeshRenderer>().sharedMaterial = Material("DarkStone");
        BuildFloor(floor);

        var director = roots.Single(root => root.name == "Festival Food Spawns").GetComponent("FoodSpawnDirector");
        using (var serialized = new SerializedObject(director))
        {
            SerializedProperty points = serialized.FindProperty("spawnPoints");
            points.arraySize = FoodPoints.Length;
            for (int i = 0; i < points.arraySize; i++)
                points.GetArrayElementAtIndex(i).vector3Value = new Vector3(FoodPoints[i].x, 0f, FoodPoints[i].y);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        ConfigureCamera(roots);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Gameplay scene failed to save.");
        AssetDatabase.SaveAssets();
    }

    private static void SyncBoundary(Transform walls)
    {
        MoveWall(walls.Find("East Wall"), HalfWidth + .35f, 0f, HalfDepth * 2f, false);
        MoveWall(walls.Find("West Wall"), -HalfWidth - .35f, 0f, HalfDepth * 2f, false);
        MoveWall(walls.Find("North Wall"), 0f, HalfDepth + .35f, HalfWidth * 2f + 1.4f, true);
        MoveWall(walls.Find("South Wall"), 0f, -HalfDepth - .35f, HalfWidth * 2f + 1.4f, true);
        foreach (Transform piece in walls)
        {
            if (piece.name != "Corner Cap" && piece.name != "Corner Pier")
                continue;
            var p = piece.localPosition;
            piece.localPosition = new Vector3(Mathf.Sign(p.x) * (HalfWidth + .35f), p.y,
                Mathf.Sign(p.z) * (HalfDepth + .35f));
        }
    }

    private static void MoveWall(Transform wall, float x, float z, float length, bool alongX)
    {
        wall.localPosition = new Vector3(x, 0f, z);
        foreach (Transform part in wall)
        {
            Vector3 scale = part.localScale;
            if (alongX)
                scale.x = length;
            else
                scale.z = length;
            part.localScale = scale;
            if (part.name == "Wall Cap")
                part.GetComponent<MeshRenderer>().sharedMaterial = Material("GoldGlow");
            if (part.name == "Wall Body")
                part.GetComponent<MeshRenderer>().sharedMaterial = Material("Teal");
        }
    }

    private static void TuneCounter(Transform counter, float x, float z, string accent)
    {
        counter.localPosition = new Vector3(x, 0f, z);
        RemovePrevious(counter, "Festival Counter Finishes");
        Transform finishes = new GameObject("Festival Counter Finishes").transform;
        finishes.SetParent(counter, false);
        counter.Find("Counter Body").GetComponent<MeshRenderer>().sharedMaterial = Material(accent);
        counter.Find("Countertop").GetComponent<MeshRenderer>().sharedMaterial = Material("CreamStone");
        AddCounterPart(finishes, "Front sign", PrimitiveType.Cube, new Vector3(0f, .72f, -.91f),
            new Vector3(1.52f, .42f, .085f), "DarkStone");
        AddCounterPart(finishes, "Sign panel", PrimitiveType.Cube, new Vector3(0f, .72f, -.96f),
            new Vector3(1.4f, .31f, .05f), accent);
        AddCounterPart(finishes, "Gold counter trim", PrimitiveType.Cube, new Vector3(0f, 1.08f, -.97f),
            new Vector3(3.18f, .09f, .06f), "GoldGlow");
        for (int side = -1; side <= 1; side += 2)
        {
            AddCounterPart(finishes, "Gilded corner", PrimitiveType.Cube, new Vector3(side * 1.4f, .63f, -.94f),
                new Vector3(.14f, .9f, .10f), "GoldGlow");
            AddCounterPart(finishes, "Service dome", PrimitiveType.Sphere, new Vector3(side * .86f, 1.38f, .08f),
                new Vector3(.68f, .43f, .65f), side == -1 ? accent : "Copper");
            AddCounterPart(finishes, "Dome handle", PrimitiveType.Sphere, new Vector3(side * .86f, 1.61f, .08f),
                new Vector3(.16f, .13f, .16f), "GoldGlow");
        }
        for (int stripe = -3; stripe <= 3; stripe++)
            AddCounterPart(finishes, "Striped valance", PrimitiveType.Cube, new Vector3(stripe * .4f, .96f, -.99f),
                new Vector3(.38f, .17f, .06f), stripe % 2 == 0 ? "CreamStone" : accent);
    }

    private static void AddCounterPart(Transform parent, string name, PrimitiveType kind, Vector3 position,
        Vector3 scale, string material)
    {
        GameObject part = GameObject.CreatePrimitive(kind);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
        part.GetComponent<MeshRenderer>().sharedMaterial = Material(material);
        part.isStatic = true;
    }

    private static void ConfigureCamera(GameObject[] roots)
    {
        var follow = roots.Single(root => root.name == "Isometric Camera");
        using var settings = new SerializedObject(follow.GetComponent("IsometricFollowCamera"));
        settings.FindProperty("gameClock").objectReferenceValue = roots.Single(root => root.name == "GameClock").GetComponent("GameClock");
        settings.FindProperty("distance").floatValue = 16.5f;
        settings.FindProperty("targetHeight").floatValue = 1.05f;
        settings.FindProperty("followHalfExtents").vector2Value = new Vector2(17f, 14.6f);
        settings.FindProperty("introductionDuration").floatValue = 2.75f;
        settings.FindProperty("introductionDistance").floatValue = 72f;
        settings.FindProperty("introductionPitch").floatValue = 57f;
        settings.FindProperty("introductionYawOffset").floatValue = -22f;
        settings.FindProperty("introductionPivotHeight").floatValue = 2.2f;
        settings.ApplyModifiedPropertiesWithoutUndo();
        var camera = follow.GetComponent<Camera>();
        camera.fieldOfView = 54f;
        camera.backgroundColor = new Color32(106, 150, 162, 255);
    }

    private static void BuildFloor(Transform floor)
    {
        RemovePrevious(floor, "Festival Mosaic");
        var palette = new[] { "CreamStone", "Stone", "TileRose", "Copper", "GoldGlow", "FestivalRed", "Teal", "DarkStone" };
        var pattern = new FloorPattern(palette.Length);
        pattern.RoundedPlaza(1, 7, 39.5f, 36.5f, 10.5f, -.14f, -.95f);
        for (int x = 0; x < 20; x++)
        for (int z = 0; z < 17; z++)
        {
            float left = -HalfWidth + x * 2f;
            float back = -HalfDepth + z * 2f;
            int variation = (x * 37 + z * 23 + x * z * 7) % 17;
            int color = x == 0 || z == 0 || x == 19 || z == 16 ? 2 : variation < 9 ? 0 : variation < 15 ? 1 : 2;
            pattern.Rectangle(color, left + .025f, back + .025f, left + 1.975f, back + 1.975f, .005f);
        }

        for (int side = -1; side <= 1; side += 2)
        {
            pattern.Rectangle(3, -18.6f, side * 15.75f - .14f, 18.6f, side * 15.75f + .14f, .01f);
            pattern.Rectangle(3, side * 18.45f - .14f, -15.5f, side * 18.45f + .14f, 15.5f, .01f);
        }

        pattern.Ring(2, Vector2.zero, 5.6f, 0f, .013f, 72);
        pattern.Ring(3, Vector2.zero, 5.43f, 5.25f, .016f, 72);
        pattern.Ring(0, Vector2.zero, 4.88f, 4.76f, .017f, 72);
        pattern.Ring(0, Vector2.zero, 2.56f, 0f, .019f, 60);
        pattern.Ring(5, Vector2.zero, 2.43f, 2.21f, .022f, 60);
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.PI / 6f;
            pattern.Quad(4, Polar(a, 2.95f), Polar(a + .09f, 3.75f),
                Polar(a, 4.55f), Polar(a - .09f, 3.75f), .019f);
        }
        pattern.Quad(5, new Vector2(-1.27f, -.82f), new Vector2(1.27f, -.82f),
            new Vector2(.92f, .57f), new Vector2(-.92f, .57f), .024f);
        pattern.Ring(5, new Vector2(-.65f, .65f), .53f, 0, .025f, 24);
        pattern.Ring(5, new Vector2(0f, .88f), .65f, 0, .025f, 24);
        pattern.Ring(5, new Vector2(.65f, .65f), .53f, 0, .025f, 24);
        pattern.Rectangle(4, -1.12f, -.54f, 1.12f, -.37f, .027f);
        foreach (Vector2 point in FoodPoints)
        {
            pattern.Ring(0, point, .81f, 0f, .030f, 18);
            pattern.Ring(3, point, .76f, .67f, .032f, 18);
            pattern.Ring(6, point, .64f, .55f, .033f, 18);
        }

        Mesh generated = pattern.Build();
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(FloorAsset);
        if (mesh == null)
        {
            mesh = generated;
            AssetDatabase.CreateAsset(mesh, FloorAsset);
        }
        else
        {
            EditorUtility.CopySerialized(generated, mesh);
            UnityEngine.Object.DestroyImmediate(generated);
            EditorUtility.SetDirty(mesh);
        }
        var mosaic = new GameObject("Festival Mosaic", typeof(MeshFilter), typeof(MeshRenderer));
        mosaic.transform.SetParent(floor, false);
        mosaic.GetComponent<MeshFilter>().sharedMesh = mesh;
        mosaic.GetComponent<MeshRenderer>().sharedMaterials = palette.Select(Material).ToArray();
        mosaic.isStatic = true;
    }

    private static void RemovePrevious(Transform parent, string name)
    {
        if (parent.Find(name) is Transform previous && previous != null)
            UnityEngine.Object.DestroyImmediate(previous.gameObject);
    }

    private static Material Material(string name) =>
        AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Art/Stage3/" + name + ".mat") ??
        throw new InvalidOperationException("Missing material: " + name);

    private static Vector2 Polar(float angle, float radius) =>
        new(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);

    private sealed class FloorPattern
    {
        private readonly List<Vector3> vertices = new();
        private readonly List<int>[] indices;

        public FloorPattern(int materialCount)
        {
            indices = Enumerable.Range(0, materialCount).Select(_ => new List<int>()).ToArray();
        }

        public void Rectangle(int material, float left, float back, float right, float front, float y) =>
            Quad(material, new(left, back), new(left, front), new(right, front), new(right, back), y);

        public void RoundedPlaza(int surface, int facing, float width, float depth, float radius,
            float top, float bottom)
        {
            var outline = new List<Vector2>(36);
            Vector2[] centers =
            {
                new(width - radius, depth - radius), new(-width + radius, depth - radius),
                new(-width + radius, -depth + radius), new(width - radius, -depth + radius)
            };
            for (int corner = 0; corner < centers.Length; corner++)
            {
                for (int step = 0; step <= 8; step++)
                {
                    float angle = (corner + step / 8f) * Mathf.PI * .5f;
                    outline.Add(centers[corner] + Polar(angle, radius));
                }
            }
            for (int i = 0; i < outline.Count; i++)
            {
                Vector2 a = outline[i];
                Vector2 b = outline[(i + 1) % outline.Count];
                Triangle(surface, Vector2.zero, a, b, top);
                Vector3 lowerA = new(a.x, bottom, a.y);
                Vector3 lowerB = new(b.x, bottom, b.y);
                Vector3 upperA = new(a.x, top, a.y);
                Vector3 upperB = new(b.x, top, b.y);
                AddTriangle(facing, lowerA, upperA, upperB);
                AddTriangle(facing, lowerA, upperB, lowerB);
            }
        }

        public void Ring(int material, Vector2 center, float outer, float inner, float y, int sides)
        {
            for (int i = 0; i < sides; i++)
            {
                float a = Mathf.PI * 2f * i / sides;
                float b = Mathf.PI * 2f * (i + 1) / sides;
                if (inner > 0f)
                    Quad(material, center + Polar(a, inner), center + Polar(a, outer),
                        center + Polar(b, outer), center + Polar(b, inner), y);
                else
                    Triangle(material, center, center + Polar(a, outer), center + Polar(b, outer), y);
            }
        }

        public void Quad(int material, Vector2 a, Vector2 b, Vector2 c, Vector2 d, float y)
        {
            Triangle(material, a, b, c, y);
            Triangle(material, a, c, d, y);
        }

        private void Triangle(int material, Vector2 a, Vector2 b, Vector2 c, float y)
        {
            var first = new Vector3(a.x, y, a.y);
            var second = new Vector3(b.x, y, b.y);
            var third = new Vector3(c.x, y, c.y);
            if (Vector3.Cross(second - first, third - first).y < 0f)
                (second, third) = (third, second);
            AddTriangle(material, first, second, third);
        }

        private void AddTriangle(int material, Vector3 first, Vector3 second, Vector3 third)
        {
            int start = vertices.Count;
            vertices.Add(first);
            vertices.Add(second);
            vertices.Add(third);
            indices[material].Add(start);
            indices[material].Add(start + 1);
            indices[material].Add(start + 2);
        }

        public Mesh Build()
        {
            var mesh = new Mesh { name = "Festival Floor Inlay", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(vertices);
            mesh.subMeshCount = indices.Length;
            for (int i = 0; i < indices.Length; i++)
                mesh.SetTriangles(indices[i], i, false);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
