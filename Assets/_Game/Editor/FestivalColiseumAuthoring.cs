using System;
using System.Collections.Generic;
using System.Linq;
using DontFeedTheBeast.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public static class FestivalColiseumAuthoring
{
    private const string Prefab = "Assets/_Game/Prefabs/Stage3/FestivalColiseum.prefab";
    private const string Art = "Assets/_Game/Art/Stage3";
    private const string MeshDirectory = Art + "/Coliseum";
    private const int SegmentCount = 48;
    private const int SegmentsPerSector = 12;
    private const float TierDepth = 2.42f;
    private const float FirstRiser = 1.04f;
    private const float TierRise = 1.65f;
    private const float FirstTierOffset = 1.1f;

    private static readonly string[] Wardrobe = { "FestivalRed", "Violet", "Teal", "Cheese", "Lettuce", "Cream" };
    private static readonly string[] Skin = { "Crumb", "CreamStone", "Copper", "Bun" };

    [MenuItem("Tools/Don't Feed the Beast/Rebuild Festival Coliseum")]
    public static void Rebuild()
    {
        if (!AssetDatabase.IsValidFolder(MeshDirectory))
            AssetDatabase.CreateFolder(Art, "Coliseum");

        var track = new Track();
        var random = new System.Random(341);
        GameObject root = PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            for (int i = root.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(root.transform.GetChild(i).gameObject);

            var motion = root.GetComponent<ColiseumCrowdMotion>();
            if (motion == null)
                motion = root.AddComponent<ColiseumCrowdMotion>();
            var visibility = root.GetComponent<ColiseumVisibility>();
            if (visibility == null)
                visibility = root.AddComponent<ColiseumVisibility>();

            Material crowdSurface = GetCrowdSurface();
            var crowdRenderers = new List<Renderer>(12);
            var sections = new List<ColiseumVisibility.Section>(12);
            const int segmentsPerSection = 4;
            for (int sector = 0; sector < SegmentCount / SegmentsPerSector; sector++)
            {
                string id = (sector + 1).ToString("00");
                Transform sectorRoot = Child(root.transform, "Coliseum Sector " + id);
                var foundation = new Batch();
                for (int group = 0; group < SegmentsPerSector / segmentsPerSection; group++)
                {
                    var terraces = new Batch();
                    var crowd = new Batch();
                    int from = sector * SegmentsPerSector + group * segmentsPerSection;
                    for (int segment = from; segment < from + segmentsPerSection; segment++)
                    {
                        if (segment < 2 || segment >= SegmentCount - 2)
                            continue;

                        BuildSeating(foundation, terraces, crowd, track, segment, random);
                        BuildLandmark(terraces, track, segment);
                    }

                    char letter = (char)('A' + group);
                    string groupId = id + "_" + letter;
                    Transform groupRoot = Child(sectorRoot, "Tier Section " + letter);
                    MeshRenderer arch = terraces.Bake(groupRoot, "Terraces", "Terraces_" + groupId);
                    MeshRenderer audience = crowd.Bake(groupRoot, "Crowd", "Crowd_" + groupId, crowdSurface);
                    crowdRenderers.Add(audience);
                    sections.Add(new ColiseumVisibility.Section(arch, audience));
                }

                if (sector == 0)
                    MainGate(foundation);
                foundation.Bake(sectorRoot, "Architecture", "Architecture_" + id);
            }

            motion.Configure(crowdRenderers.ToArray());
            visibility.Configure(sections.ToArray(), new Vector2(20f, 17f));
            if (PrefabUtility.SaveAsPrefabAsset(root, Prefab) == null)
                throw new InvalidOperationException("Could not save the FestivalColiseum prefab.");
            AssetDatabase.SaveAssets();
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static Material GetCrowdSurface()
    {
        const string path = MeshDirectory + "/CrowdSurface.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null)
            return material;

        var shader = AssetDatabase.LoadAssetAtPath<Shader>(Art + "/ColiseumCrowd.shader");
        if (shader == null)
            throw new InvalidOperationException("The coliseum crowd shader is missing.");

        material = new Material(shader) { name = "CrowdSurface" };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void BuildLandmark(Batch terraces, Track track, int segment)
    {
        switch (segment)
        {
            case 7: Tower(terraces, track.Facing(7, 12.5f), 13.2f); break;
            case 12: SideScreen(terraces, track.Facing(12, 9.2f), 8.05f, true); break;
            case 17: SideScreen(terraces, track.Facing(17, 6.1f), 5.5f, false); break;
            case 40: SideScreen(terraces, track.Facing(40, 6.9f), 5.5f, true); break;
            case 43: Tower(terraces, track.Facing(43, 11.15f), 12.65f); break;
        }
    }

    private static void BuildSeating(Batch foundation, Batch stonework, Batch spectators, Track track, int segment,
        System.Random random)
    {
        int tiers = segment <= 17 || segment >= 41 ? 5 : 4;
        foundation.Band(track, segment, .03f, .98f, .06f, .89f, "Stone");
        foundation.Band(track, segment, -.11f, 1.06f, .89f, 1.05f, "CreamStone");
        foundation.Band(track, segment, .005f, .15f, .28f, .50f, segment % 3 == 0 ? "CreamStone" : "FestivalRed");

        for (int tier = 0; tier < tiers; tier++)
        {
            float offset = FirstTierOffset + tier * TierDepth;
            float height = FirstRiser + tier * TierRise;
            string face = (segment + tier * 2) % 5 == 0 ? "Copper" : "Stone";
            stonework.Band(track, segment, offset, offset + TierDepth + .035f, .04f, height, face);
            stonework.Band(track, segment, offset - .07f, offset + .35f, height - .22f, height + .04f, "CreamStone");
            stonework.Band(track, segment, offset + .35f, offset + TierDepth, height - .09f, height + .015f,
                (segment + tier) % 2 == 0 ? "TileRose" : "Copper");

            bool aisle = segment % 5 == 2;
            for (int row = 0; row < 2; row++)
            {
                float rowOffset = offset + (row == 0 ? .87f : 1.77f);
                float rowHeight = height + row * .20f;
                stonework.Band(track, segment, rowOffset + .15f, rowOffset + .50f,
                    height, rowHeight + .115f, aisle ? "Stone" : "DarkStone");
                if (!aisle)
                    PopulateRow(spectators, track, segment, rowOffset, rowHeight, row, tier >= 3, random);
            }

            if (aisle && tier + 1 < tiers)
            {
                Frame stair = track.Facing(segment + .5f, offset);
                for (int step = 0; step < 5; step++)
                    stair.Box(stonework, new Vector3(0f, height + .14f + step * .29f, -.25f - step * .41f),
                        new Vector3(1.23f, .30f, .51f), step % 2 == 0 ? "CreamStone" : "Stone");
            }
        }

        float crest = FirstRiser + (tiers - 1) * TierRise;
        float back = FirstTierOffset + tiers * TierDepth;
        stonework.Band(track, segment, back, back + 1.76f, .02f, crest + .58f, "Stone");
        stonework.Band(track, segment, back - .18f, back + 1.89f, crest + .51f, crest + .83f, "CreamStone");

        Frame gallery = track.Facing(segment + .5f, back + .62f);
        float width = (track.Edge(segment + 1, back + .62f) - track.Edge(segment, back + .62f)).magnitude;
        float spring = crest + 2.15f;
        float radius = Mathf.Min(width * .36f, 1.44f);
        gallery.Arch(stonework, x: 0f, floor: crest + .74f, spring, radius, .37f, .84f, 9);
        gallery.Box(stonework, new Vector3(0f, spring + radius + .45f, -.1f),
            new Vector3(width + .22f, .34f, 1.44f), "CreamStone");
        gallery.Box(stonework, new Vector3(0f, spring + radius + .68f, -.12f),
            new Vector3(width + .16f, .16f, 1.25f), "Copper");
        gallery.Box(stonework, new Vector3(0f, spring + radius + .93f, -.43f),
            new Vector3(width * .48f, .39f, .79f), "Stone");

        Frame facia = track.Facing(segment + .5f, back - .32f);
        if (segment % 3 == 0)
            Banner(stonework, facia, 0f, crest + 1.48f, 1.37f, 2.45f, segment % 2 == 0);
        else
            facia.Ellipsoid(stonework, new Vector3(0f, crest + .89f, .25f), new Vector3(.32f, .34f, .24f), "GoldGlow");
    }

    private static void PopulateRow(Batch crowd, Track track, int segment, float offset, float height,
        int row, bool distant, System.Random random)
    {
        float width = (track.Edge(segment + 1, offset) - track.Edge(segment, offset)).magnitude;
        int count = Mathf.Clamp(Mathf.FloorToInt(width / .81f), 3, 7);
        for (int i = 0; i < count; i++)
        {
            if (random.NextDouble() < .095d)
                continue;

            float fraction = (i + RandomBetween(random, .32f, .67f)) / count;
            float depthNoise = RandomBetween(random, -.11f, .11f);
            Frame person = track.Facing(segment + fraction, offset + depthNoise);
            float size = RandomBetween(random, .77f, 1.20f);
            float broad = size * RandomBetween(random, .81f, 1.19f);
            string shirt = Wardrobe[random.Next(Wardrobe.Length)];
            string skin = Skin[random.Next(Skin.Length)];
            int firstVertex = crowd.VertexCount;
            if (!distant)
                person.Box(crowd, new Vector3(0f, height + .20f * size, .02f),
                    new Vector3(.26f * broad, .35f * size, .28f * size), "DarkStone");
            person.Ellipsoid(crowd, new Vector3(0f, height + .58f * size, 0f),
                new Vector3(.46f * broad, .62f * size, .36f * size), shirt, distant);
            Vector3 head = new(0f, height + 1.01f * size, .035f);
            person.Ellipsoid(crowd, head, new Vector3(.34f, .38f, .33f) * size, skin, distant);
            if (!distant && random.NextDouble() < .29d)
            {
                person.Ellipsoid(crowd, head + new Vector3(0f, .11f, -.025f) * size,
                    new Vector3(.36f, .26f, .35f) * size, row == 0 ? "Grill" : shirt);
            }

            int gesture = random.Next(6);
            if (!distant || gesture < 2)
                Arm(crowd, person, height, size, broad, -1, gesture < 3, shirt, skin);
            if (!distant)
                Arm(crowd, person, height, size, broad, 1, gesture == 1 || gesture == 3, shirt, skin);

            float amplitude = random.NextDouble() < .24d ? 0f : RandomBetween(random, .30f, 1f);
            crowd.MarkSpectator(firstVertex, height, size, RandomBetween(random, 0f, 2f * Mathf.PI),
                RandomBetween(random, .83f, 2.7f), amplitude);
        }
    }

    private static void Arm(Batch people, Frame person, float height, float size, float broad,
        int side, bool raised, string sleeve, string skin)
    {
        Vector3 shoulder = new(side * .15f * broad, height + .69f * size, .01f);
        Vector3 hand = new(side * (raised ? .38f : .25f) * broad, height + (raised ? 1.17f : .47f) * size,
            .11f * size);
        Vector3 mid = Vector3.Lerp(shoulder, hand, .54f);
        person.Beam(people, shoulder, mid, .135f * size, .13f * size, sleeve);
        person.Beam(people, mid, hand, .096f * size, .103f * size, skin);
    }

    private static void MainGate(Batch batch)
    {
        var gate = new Frame(new Vector3(0f, 0f, 20.75f), Quaternion.LookRotation(Vector3.back));
        gate.Box(batch, new Vector3(0f, .24f, .75f), new Vector3(13.6f, .48f, 2.4f), "Stone");
        gate.Box(batch, new Vector3(0f, .09f, 1.9f), new Vector3(12.9f, .18f, .55f), "CreamStone");
        const float spring = 3.95f;
        const float radius = 3.10f;
        gate.ArchDoor(batch, spring, radius);
        gate.Arch(batch, 0f, .48f, spring, radius, .75f, 1.52f, 15);
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 5.27f;
            Pillar(batch, gate, x, 0f, 6.87f, 1.90f, 1.7f);
            gate.Box(batch, new Vector3(x, 3.17f, -.48f), new Vector3(3.20f, 6.40f, 1.15f), "Stone");
            gate.Box(batch, new Vector3(x, 3.33f, .57f), new Vector3(.91f, 4.95f, .34f), "FestivalRed");
            gate.Box(batch, new Vector3(x, 3.35f, .755f), new Vector3(.70f, 4.82f, .065f), "Violet");
            Banner(batch, gate, side * 6.51f, 5.15f, 1.40f, 3.18f, false);
            Basin(batch, gate, x, 7.17f, .32f);
        }

        gate.Box(batch, new Vector3(0f, 7.03f, -.27f), new Vector3(13.5f, .80f, 1.84f), "Stone");
        gate.Box(batch, new Vector3(0f, 7.41f, .02f), new Vector3(13.82f, .32f, 2.17f), "CreamStone");
        Crest(batch, gate, 0f, 6.25f, 1.24f, 1.22f);
        Screen(batch, gate, 9.63f, 10.70f, 4.55f, false);
        gate.Box(batch, new Vector3(0f, 12.16f, -.05f), new Vector3(11.34f, .30f, 1.02f), "Stone");
        Pennant(batch, gate, -4.05f, 12.22f, 1);
        Pennant(batch, gate, 4.05f, 12.22f, -1);
    }

    private static void Tower(Batch batch, Frame tower, float height)
    {
        tower.Box(batch, new Vector3(0f, height * .43f, -.65f),
            new Vector3(2.85f, height * .86f, 2.17f), "Stone");
        tower.Box(batch, new Vector3(0f, height * .49f, .47f), new Vector3(1.88f, height * .78f, .35f), "Copper");
        for (int i = 2; i < 5; i++)
            tower.Box(batch, new Vector3(0f, height * i / 5f, -.29f), new Vector3(3.03f, .22f, 2.45f), "CreamStone");

        tower.Box(batch, new Vector3(0f, height - 1.45f, -.43f), new Vector3(3.20f, .56f, 2.42f), "CreamStone");
        tower.Box(batch, new Vector3(0f, height - .68f, -.43f), new Vector3(2.64f, 1.08f, 2.03f), "Stone");
        for (int x = -1; x <= 1; x++)
            tower.Box(batch, new Vector3(x * .85f, height - .22f, .55f), new Vector3(.50f, .55f, .53f), "CreamStone");

        Banner(batch, tower, 0f, height - 3.1f, 1.75f, 3.60f, true);
        Basin(batch, tower, 0f, height - .07f, -.24f);
        Pennant(batch, tower, -.88f, height - .05f, 1);
    }

    private static void SideScreen(Batch batch, Frame frame, float y, bool pizza)
    {
        for (int side = -1; side <= 1; side += 2)
            Pillar(batch, frame, side * 2.75f, 0f, y + 1.04f, .57f, .71f);
        Screen(batch, frame, y, 6.75f, 2.76f, pizza);
    }

    private static void Screen(Batch batch, Frame frame, float y, float width, float height, bool pizza)
    {
        frame.Box(batch, new Vector3(0f, y, 0f), new Vector3(width + .48f, height + .34f, .83f), "DarkStone");
        frame.Polygon(batch, Chamfered(width, height, .18f, y), .43f, .19f, "Bun");
        frame.Polygon(batch, Chamfered(width - .43f, height - .44f, .19f, y), .55f, .13f, "FestivalRed");
        frame.Polygon(batch, Chamfered(width - .66f, height - .72f, .17f, y), .64f, .067f, "Screen");

        float s = height / 4f;
        if (pizza)
        {
            frame.Polygon(batch, new[] { new Vector2(-.78f * s, y + .71f * s),
                new Vector2(-.52f * s, y - .75f * s), new Vector2(.89f * s, y + .43f * s) }, .72f, .08f, "Cheese");
            frame.Beam(batch, new Vector3(-.82f * s, y + .74f * s, .78f),
                new Vector3(.93f * s, y + .46f * s, .78f), .21f * s, .15f, "Bun");
            frame.Ellipsoid(batch, new Vector3(-.30f * s, y + .24f * s, .81f),
                new Vector3(.27f * s, .27f * s, .12f), "Tomato");
            frame.Ellipsoid(batch, new Vector3(.25f * s, y + .18f * s, .81f),
                new Vector3(.27f * s, .27f * s, .12f), "Tomato");
            frame.Ellipsoid(batch, new Vector3(-.39f * s, y - .20f * s, .81f),
                new Vector3(.27f * s, .27f * s, .12f), "Tomato");
        }
        else
        {
            frame.Ellipsoid(batch, new Vector3(0f, y + .26f * s, .76f),
                new Vector3(2.25f * s, 1.05f * s, .18f), "Bun");
            frame.Box(batch, new Vector3(0f, y - .13f * s, .80f), new Vector3(2.16f * s, .18f * s, .13f), "Screen");
            frame.Box(batch, new Vector3(0f, y - .26f * s, .80f), new Vector3(2.24f * s, .13f * s, .13f), "Lettuce");
            frame.Box(batch, new Vector3(0f, y - .40f * s, .79f), new Vector3(2.05f * s, .15f * s, .13f), "Grill");
            frame.Ellipsoid(batch, new Vector3(0f, y - .60f * s, .78f),
                new Vector3(2.12f * s, .34f * s, .16f), "Cheese");
            for (int dot = 0; dot < 5; dot++)
                frame.Ellipsoid(batch, new Vector3((dot - 2) * .28f * s,
                    y + (.37f + dot % 2 * .15f) * s, .85f), new Vector3(.12f, .09f, .06f) * s, "Cream");
        }

        for (int x = -1; x <= 1; x += 2)
        {
            for (int ray = -1; ray <= 1; ray++)
                frame.Beam(batch, new Vector3(x * 1.43f * s, y + ray * .50f * s, .73f),
                    new Vector3(x * 1.90f * s, y + ray * .73f * s, .73f), .092f * s, .08f, "GoldGlow");
        }

        int lights = Mathf.FloorToInt(width / .64f) - 1;
        for (int i = 0; i < lights; i++)
        {
            float x = Mathf.Lerp(-width * .43f, width * .43f, i / (float)(lights - 1));
            frame.Ellipsoid(batch, new Vector3(x, y + height * .5f - .09f, .61f), new Vector3(.16f, .16f, .13f), "GoldGlow");
            frame.Ellipsoid(batch, new Vector3(x, y - height * .5f + .09f, .61f), new Vector3(.16f, .16f, .13f), "GoldGlow");
        }
    }

    private static Vector2[] Chamfered(float width, float height, float bevel, float y)
    {
        float w = width * .5f;
        float h = height * .5f;
        return new[] { new Vector2(-w + bevel, y - h), new Vector2(w - bevel, y - h),
            new Vector2(w, y - h + bevel), new Vector2(w, y + h - bevel),
            new Vector2(w - bevel, y + h), new Vector2(-w + bevel, y + h),
            new Vector2(-w, y + h - bevel), new Vector2(-w, y - h + bevel) };
    }

    private static void Pillar(Batch batch, Frame frame, float x, float bottom, float height, float width, float depth)
    {
        frame.Box(batch, new Vector3(x, bottom + height * .5f, .26f),
            new Vector3(width, height, depth), "Stone");
        frame.Box(batch, new Vector3(x, bottom + .26f, .29f),
            new Vector3(width + .40f, .52f, depth + .38f), "CreamStone");
        frame.Box(batch, new Vector3(x, bottom + height - .22f, .29f),
            new Vector3(width + .32f, .44f, depth + .35f), "CreamStone");
        frame.Box(batch, new Vector3(x, bottom + height * .49f, .26f + depth * .5f),
            new Vector3(width * .46f, height * .70f, .09f), "Copper");
    }

    private static void Banner(Batch batch, Frame frame, float x, float top, float width, float length, bool violet)
    {
        var curtain = new Frame(frame.World(new Vector3(x, 0f, 1.23f)), frame.Rotation);
        Vector2[] Cloth(float w, float h, float z) => new[] {
            new Vector2(-w * .5f, top), new Vector2(-w * .5f, top - h), new Vector2(0f, top - h + z),
            new Vector2(w * .5f, top - h), new Vector2(w * .5f, top) };
        curtain.Polygon(batch, Cloth(width, length, .28f), 0f, .065f, "Bun");
        curtain.Polygon(batch, Cloth(width - .12f, length - .15f, .28f), .045f, .06f, violet ? "Violet" : "FestivalRed");
        curtain.Beam(batch, new Vector3(-width * .58f, top + .075f, .035f),
            new Vector3(width * .58f, top + .075f, .035f), .115f, .11f, "GoldGlow");
        Crest(batch, curtain, 0f, top - length * .48f, .18f, width * .55f);
    }

    private static void Crest(Batch batch, Frame frame, float x, float y, float z, float size)
    {
        frame.Box(batch, new Vector3(x, y - .21f * size, z), new Vector3(.84f * size, .30f * size, .12f), "Cream");
        frame.Ellipsoid(batch, new Vector3(x - .31f * size, y + .09f * size, z),
            new Vector3(.62f * size, .55f * size, .17f), "Cream");
        frame.Ellipsoid(batch, new Vector3(x + .31f * size, y + .09f * size, z),
            new Vector3(.62f * size, .55f * size, .17f), "Cream");
        frame.Ellipsoid(batch, new Vector3(x, y + .22f * size, z + .01f),
            new Vector3(.74f * size, .69f * size, .18f), "Cream");
    }

    private static void Pennant(Batch batch, Frame frame, float x, float bottom, int side)
    {
        frame.Box(batch, new Vector3(x, bottom + .97f, .06f), new Vector3(.096f, 1.94f, .096f), "Bun");
        frame.Ellipsoid(batch, new Vector3(x, bottom + 1.96f, .06f), Vector3.one * .22f, "GoldGlow");
        Vector2[] shape = {
            new(x, bottom + 1.05f), new(x + 1.54f * side, bottom + .92f),
            new(x + 1.20f * side, bottom + 1.33f), new(x + 1.58f * side, bottom + 1.57f),
            new(x, bottom + 1.71f)
        };
        if (side < 0)
            Array.Reverse(shape);
        frame.Polygon(batch, shape, .06f, .052f, "FestivalRed");
    }

    private static void Basin(Batch batch, Frame frame, float x, float y, float z)
    {
        frame.Ellipsoid(batch, new Vector3(x, y + .10f, z), new Vector3(.96f, .40f, .80f), "Copper");
        frame.Ellipsoid(batch, new Vector3(x, y + .42f, z), new Vector3(.53f, .76f, .48f), "GoldGlow");
        frame.Ellipsoid(batch, new Vector3(x + .11f, y + .74f, z), new Vector3(.30f, .51f, .31f), "GoldGlow");
    }

    private static float RandomBetween(System.Random random, float first, float last) =>
        Mathf.Lerp(first, last, (float)random.NextDouble());

    private static Transform Child(Transform parent, string name)
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent, false);
        return child.transform;
    }

    private sealed class Track
    {
        private const float HalfWidth = 22.7f;
        private const float HalfDepth = 19.5f;
        private const float Radius = 6.25f;
        private readonly List<TrackPoint> points = new();
        private float length;

        public Track()
        {
            Add(new Vector2(0f, HalfDepth), Vector2.up);
            Add(new Vector2(HalfWidth - Radius, HalfDepth), Vector2.up);
            AddCorner(new Vector2(HalfWidth - Radius, HalfDepth - Radius), 90f);
            Add(new Vector2(HalfWidth, -HalfDepth + Radius), Vector2.right);
            AddCorner(new Vector2(HalfWidth - Radius, -HalfDepth + Radius), 0f);
            Add(new Vector2(-HalfWidth + Radius, -HalfDepth), Vector2.down);
            AddCorner(new Vector2(-HalfWidth + Radius, -HalfDepth + Radius), -90f);
            Add(new Vector2(-HalfWidth, HalfDepth - Radius), Vector2.left);
            AddCorner(new Vector2(-HalfWidth + Radius, HalfDepth - Radius), -180f);
            Add(new Vector2(0f, HalfDepth), Vector2.up);
        }

        private void AddCorner(Vector2 center, float from)
        {
            for (int step = 1; step <= 12; step++)
            {
                float angle = (from - step * 7.5f) * Mathf.Deg2Rad;
                Vector2 direction = new(Mathf.Cos(angle), Mathf.Sin(angle));
                Add(center + direction * Radius, direction);
            }
        }

        private void Add(Vector2 position, Vector2 normal)
        {
            if (points.Count > 0)
                length += Vector2.Distance(position, points[points.Count - 1].Position);
            points.Add(new TrackPoint(position, normal, length));
        }

        public Vector3 Edge(float segment, float setback)
        {
            Sample(segment, out Vector2 p, out Vector2 normal);
            Vector2 offset = p + normal * setback;
            return new Vector3(offset.x, 0f, offset.y);
        }

        public Frame Facing(float segment, float setback)
        {
            Sample(segment, out Vector2 p, out Vector2 normal);
            Vector2 offset = p + normal * setback;
            return new Frame(new Vector3(offset.x, 0f, offset.y),
                Quaternion.LookRotation(new Vector3(-normal.x, 0f, -normal.y)));
        }

        private void Sample(float segment, out Vector2 position, out Vector2 normal)
        {
            float distance = Mathf.Clamp01(segment / SegmentCount) * length;
            for (int i = 1; i < points.Count; i++)
            {
                TrackPoint next = points[i];
                if (next.Distance < distance)
                    continue;

                TrackPoint previous = points[i - 1];
                float t = Mathf.InverseLerp(previous.Distance, next.Distance, distance);
                position = Vector2.Lerp(previous.Position, next.Position, t);
                normal = Vector2.Lerp(previous.Normal, next.Normal, t).normalized;
                return;
            }
            position = points[0].Position;
            normal = points[0].Normal;
        }

        private readonly struct TrackPoint
        {
            public readonly Vector2 Position;
            public readonly Vector2 Normal;
            public readonly float Distance;

            public TrackPoint(Vector2 position, Vector2 normal, float distance)
            {
                Position = position;
                Normal = normal;
                Distance = distance;
            }
        }
    }

    private readonly struct Frame
    {
        private readonly Vector3 origin;
        public readonly Quaternion Rotation;

        public Frame(Vector3 origin, Quaternion rotation)
        {
            this.origin = origin;
            Rotation = rotation;
        }

        public Vector3 World(Vector3 point) => origin + Rotation * point;

        public void Box(Batch batch, Vector3 position, Vector3 size, string material) =>
            batch.Box(World(position), size, Rotation, material);

        public void Ellipsoid(Batch batch, Vector3 position, Vector3 size, string material, bool distant = false) =>
            batch.Ellipsoid(World(position), size, Rotation, material, distant);

        public void Polygon(Batch batch, Vector2[] outline, float z, float thickness, string material) =>
            batch.Polygon(this, outline, z, thickness, material);

        public void Beam(Batch batch, Vector3 start, Vector3 end, float width, float thickness, string material)
        {
            Vector3 direction = end - start;
            Quaternion local = Quaternion.FromToRotation(Vector3.up, direction.normalized);
            batch.Box(World((start + end) * .5f), new Vector3(width, direction.magnitude, thickness),
                Rotation * local, material);
        }

        public void Arch(Batch batch, float x, float floor, float spring, float radius, float trim,
            float depth, int blocks)
        {
            float pillarHeight = spring - floor;
            for (int side = -1; side <= 1; side += 2)
            {
                float pillar = x + side * (radius + trim * .5f);
                Box(batch, new Vector3(pillar, floor + pillarHeight * .5f, 0f), new Vector3(trim, pillarHeight, depth), "Stone");
                Box(batch, new Vector3(pillar, spring - .15f, .03f), new Vector3(trim + .26f, .26f, depth + .32f), "CreamStone");
            }

            for (int i = 0; i < blocks; i++)
            {
                float begin = Mathf.PI * i / blocks + .012f;
                float end = Mathf.PI * (i + 1) / blocks - .012f;
                float outer = radius + trim + (i == blocks / 2 ? .11f : 0f);
                Polygon(batch, new[] { Arc(x, spring, radius, begin), Arc(x, spring, outer, begin),
                    Arc(x, spring, outer, end), Arc(x, spring, radius, end) }, 0f, depth,
                    i % 3 == 0 || i == blocks / 2 ? "CreamStone" : "Stone");
            }
        }

        public void ArchDoor(Batch batch, float spring, float radius)
        {
            var door = new List<Vector2> { new(-radius, .42f), new(radius, .42f) };
            for (int i = 0; i <= 18; i++)
                door.Add(Arc(0f, spring, radius, Mathf.PI * i / 18f));
            Polygon(batch, door.ToArray(), -.61f, .32f, "DarkStone");
            for (int i = -5; i <= 5; i++)
            {
                float x = i * radius / 6f;
                float top = spring + Mathf.Sqrt(radius * radius - x * x) - .20f;
                Box(batch, new Vector3(x, (top + .53f) * .5f, -.33f),
                    new Vector3(.105f, top - .53f, .13f), "Grill");
            }
            for (int i = 1; i <= 4; i++)
                Box(batch, new Vector3(0f, i * 1.21f, -.24f),
                    new Vector3(i == 4 ? radius * 1.85f : radius * 1.98f, .14f, .13f), "Copper");
        }

        private static Vector2 Arc(float x, float y, float radius, float angle) =>
            new(x + Mathf.Cos(angle) * radius, y + Mathf.Sin(angle) * radius);
    }

    private sealed class Batch
    {
        private readonly List<Vector3> vertices = new();
        private readonly Dictionary<string, List<int>> triangles = new();
        private readonly List<Vector4> spectatorMotion = new();

        public int VertexCount => vertices.Count;

        public void MarkSpectator(int firstVertex, float height, float size, float phase, float speed, float amplitude)
        {
            for (int i = firstVertex; i < vertices.Count; i++)
            {
                float influence = Mathf.SmoothStep(0f, 1f,
                    Mathf.InverseLerp(height + .3f * size, height + 1.12f * size, vertices[i].y));
                spectatorMotion.Add(new Vector4(phase, speed, amplitude, influence));
            }
        }

        private List<int> For(string material)
        {
            if (!triangles.TryGetValue(material, out List<int> indices))
            {
                indices = new List<int>();
                triangles.Add(material, indices);
            }
            return indices;
        }

        public void Box(Vector3 center, Vector3 size, Quaternion rotation, string material)
        {
            var face = new Frame(center, rotation);
            float w = size.x * .5f;
            float h = size.y * .5f;
            Polygon(face, new[] { new Vector2(-w, -h), new Vector2(w, -h),
                new Vector2(w, h), new Vector2(-w, h) }, 0f, size.z, material);
        }

        public void Polygon(Frame frame, Vector2[] outline, float z, float thickness, string material)
        {
            List<int> indices = For(material);
            float front = z + thickness * .5f;
            float back = z - thickness * .5f;
            Vector3 Point(int i, float depth) => frame.World(new Vector3(outline[i].x, outline[i].y, depth));
            int first = vertices.Count;
            for (int i = 0; i < outline.Length; i++)
                vertices.Add(Point(i, front));
            for (int i = 1; i + 1 < outline.Length; i++)
                Triangle(indices, first, first + i, first + i + 1);
            int reverse = vertices.Count;
            for (int i = 0; i < outline.Length; i++)
                vertices.Add(Point(i, back));
            for (int i = 1; i + 1 < outline.Length; i++)
                Triangle(indices, reverse, reverse + i + 1, reverse + i);
            for (int i = 0; i < outline.Length; i++)
            {
                int next = (i + 1) % outline.Length;
                Quad(Point(next, front), Point(i, front), Point(i, back), Point(next, back), indices);
            }
        }

        public void Band(Track track, int segment, float inner, float outer, float bottom, float top, string material)
        {
            Vector3 Up(Vector3 p, float y) => new(p.x, y, p.z);
            Vector3 a = track.Edge(segment, inner);
            Vector3 b = track.Edge(segment + 1, inner);
            Vector3 c = track.Edge(segment + 1, outer);
            Vector3 d = track.Edge(segment, outer);
            Vector3 at = Up(a, top);
            Vector3 bt = Up(b, top);
            Vector3 ct = Up(c, top);
            Vector3 dt = Up(d, top);
            Vector3 ab = Up(a, bottom);
            Vector3 bb = Up(b, bottom);
            Vector3 cb = Up(c, bottom);
            Vector3 db = Up(d, bottom);
            List<int> indices = For(material);
            Quad(at, dt, ct, bt, indices);
            Quad(ab, at, bt, bb, indices);
            Quad(cb, ct, dt, db, indices);
            Quad(db, dt, at, ab, indices);
            Quad(bb, bt, ct, cb, indices);
        }

        public void Ellipsoid(Vector3 center, Vector3 size, Quaternion rotation, string material, bool distant)
        {
            int slices = distant ? 6 : 8;
            int steps = distant ? 2 : 3;
            Vector3 r = size * .5f;
            List<int> indices = For(material);
            int south = vertices.Count;
            vertices.Add(center + rotation * Vector3.down * r.y);
            for (int row = 1; row <= steps; row++)
            {
                float latitude = Mathf.PI * (row / (float)(steps + 1) - .5f);
                float radius = Mathf.Cos(latitude);
                float y = Mathf.Sin(latitude);
                for (int slice = 0; slice < slices; slice++)
                {
                    float angle = 2f * Mathf.PI * slice / slices;
                    Vector3 vertex = new(r.x * Mathf.Cos(angle) * radius, r.y * y, r.z * Mathf.Sin(angle) * radius);
                    vertices.Add(center + rotation * vertex);
                }
            }
            int north = vertices.Count;
            vertices.Add(center + rotation * Vector3.up * r.y);
            for (int slice = 0; slice < slices; slice++)
            {
                int next = (slice + 1) % slices;
                Triangle(indices, south, south + 1 + slice, south + 1 + next);
                for (int level = 0; level < steps - 1; level++)
                {
                    int first = south + 1 + level * slices;
                    Triangle(indices, first + slice, first + slices + slice, first + next);
                    Triangle(indices, first + next, first + slices + slice, first + slices + next);
                }
                int top = north - slices;
                Triangle(indices, north, top + next, top + slice);
            }
        }

        private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, List<int> indices)
        {
            int i = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);
            Triangle(indices, i, i + 1, i + 2);
            Triangle(indices, i, i + 2, i + 3);
        }

        private static void Triangle(List<int> target, int a, int b, int c)
        {
            target.Add(a);
            target.Add(b);
            target.Add(c);
        }

        public MeshRenderer Bake(Transform parent, string name, string assetName, Material crowdSurface = null)
        {
            string[] keys = triangles.Keys.OrderBy(key => key, StringComparer.Ordinal).ToArray();
            Material[] materials = keys.Select(key => AssetDatabase.LoadAssetAtPath<Material>(Art + "/" + key + ".mat")).ToArray();
            if (materials.Any(material => material == null))
                throw new InvalidOperationException("A Stage 3 coliseum material is missing.");

            var mesh = new Mesh { name = assetName, indexFormat = vertices.Count >= 65536 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(vertices);
            if (crowdSurface == null)
            {
                mesh.subMeshCount = keys.Length;
                for (int i = 0; i < keys.Length; i++)
                    mesh.SetTriangles(triangles[keys[i]], i, calculateBounds: false);
            }
            else
            {
                if (spectatorMotion.Count != vertices.Count)
                    throw new InvalidOperationException("A crowd vertex is missing independent animation data.");

                var colors = new Color32[vertices.Count];
                var mergedTriangles = new List<int>();
                for (int i = 0; i < keys.Length; i++)
                {
                    Color tint = materials[i].GetColor("_BaseColor");
                    Color32 color = QualitySettings.activeColorSpace == ColorSpace.Linear ? tint.linear : tint;
                    List<int> indices = triangles[keys[i]];
                    foreach (int index in indices)
                        colors[index] = color;
                    mergedTriangles.AddRange(indices);
                }
                mesh.colors32 = colors;
                mesh.SetUVs(1, spectatorMotion);
                mesh.SetTriangles(mergedTriangles, 0, calculateBounds: false);
                materials = new[] { crowdSurface };
            }

            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if (crowdSurface != null)
            {
                Bounds bounds = mesh.bounds;
                bounds.Expand(.18f);
                mesh.bounds = bounds;
            }

            string path = MeshDirectory + "/" + assetName + ".asset";
            var asset = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (asset == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                asset = mesh;
            }
            else
            {
                EditorUtility.CopySerialized(mesh, asset);
                EditorUtility.SetDirty(asset);
                Object.DestroyImmediate(mesh);
            }
            Transform child = Child(parent, name);
            child.gameObject.AddComponent<MeshFilter>().sharedMesh = asset;
            MeshRenderer renderer = child.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            renderer.shadowCastingMode = crowdSurface == null ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return renderer;
        }
    }
}
