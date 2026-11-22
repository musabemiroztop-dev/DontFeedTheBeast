using UnityEngine;
using UnityEngine.UI;

namespace DontFeedTheBeast.UI
{
    internal enum HudSymbol
    {
        None, Heart, Weight, Hunger, Energy, Star, Clock, Shoulder, Slam, Shockwave, Dodge
    }

    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class HudShape : MaskableGraphic
    {
        private const int SegmentsPerCorner = 6;
        private static readonly Vector2[] Heart = Points(
            .5f, .13f, .15f, .42f, .06f, .57f, .055f, .71f, .10f, .83f, .21f, .90f,
            .32f, .90f, .43f, .84f, .5f, .75f, .57f, .84f, .68f, .90f, .79f, .90f,
            .90f, .83f, .945f, .71f, .94f, .57f, .85f, .42f);
        private static readonly Vector2[] Weight = Points(
            .20f, .16f, .80f, .16f, .86f, .22f, .75f, .65f, .67f, .71f, .33f, .71f, .25f, .65f, .14f, .22f);
        private static readonly Vector2[] Energy = Points(
            .52f, .95f, .15f, .46f, .43f, .46f, .35f, .06f, .85f, .60f, .56f, .60f, .69f, .95f);
        private static readonly Vector2[] Shoulder = Points(
            .48f, .17f, .95f, .49f, .48f, .82f, .48f, .66f, .09f, .66f, .09f, .53f,
            .43f, .53f, .43f, .43f, .21f, .43f, .21f, .30f, .48f, .30f);
        private static readonly Vector2[] Slam = Points(
            .50f, .19f, .11f, .57f, .32f, .57f, .32f, .89f, .68f, .89f, .68f, .57f, .89f, .57f);
        private static readonly Vector2[] Dodge = Points(
            .32f, .20f, .75f, .51f, .32f, .82f, .32f, .63f, .49f, .51f, .32f, .39f);
        private static readonly Vector2[] Star = CreateStar();

        public float Radius { get; set; }
        public HudSymbol Symbol { get; set; }

        public HudShape()
        {
            useLegacyMeshGeneration = false;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
                return;

            switch (Symbol)
            {
                case HudSymbol.Heart: Polygon(mesh, rect, Heart, new Vector2(.5f, .5f)); break;
                case HudSymbol.Weight:
                    Ring(mesh, rect, new Vector2(.5f, .73f), new Vector2(.19f, .20f), .45f);
                    Polygon(mesh, rect, Weight, new Vector2(.5f, .45f));
                    break;
                case HudSymbol.Hunger:
                    Rounded(mesh, SubRect(rect, .12f, .54f, .76f, .30f), rect.height * .15f);
                    Rounded(mesh, SubRect(rect, .09f, .40f, .82f, .08f), rect.height * .04f);
                    Rounded(mesh, SubRect(rect, .12f, .17f, .76f, .17f), rect.height * .08f);
                    break;
                case HudSymbol.Energy: Polygon(mesh, rect, Energy, new Vector2(.51f, .52f)); break;
                case HudSymbol.Star: Polygon(mesh, rect, Star, new Vector2(.5f, .5f)); break;
                case HudSymbol.Clock:
                    Ring(mesh, rect, new Vector2(.50f, .45f), new Vector2(.37f, .38f), .77f);
                    Rounded(mesh, SubRect(rect, .39f, .84f, .22f, .10f), rect.height * .04f);
                    Rounded(mesh, SubRect(rect, .46f, .42f, .075f, .24f), rect.height * .03f);
                    Rounded(mesh, SubRect(rect, .49f, .42f, .19f, .075f), rect.height * .03f);
                    break;
                case HudSymbol.Shoulder: Polygon(mesh, rect, Shoulder, new Vector2(.51f, .50f)); break;
                case HudSymbol.Slam:
                    Polygon(mesh, rect, Slam, new Vector2(.50f, .50f));
                    Rounded(mesh, SubRect(rect, .11f, .08f, .78f, .07f), rect.height * .035f);
                    break;
                case HudSymbol.Shockwave:
                    Ring(mesh, rect, new Vector2(.50f, .40f), new Vector2(.44f, .28f), .77f);
                    Ring(mesh, rect, new Vector2(.50f, .43f), new Vector2(.28f, .14f), .67f);
                    Rounded(mesh, SubRect(rect, .44f, .52f, .12f, .32f), rect.height * .05f);
                    break;
                case HudSymbol.Dodge:
                    Polygon(mesh, rect, Dodge, new Vector2(.53f, .51f));
                    Polygon(mesh, SubRect(rect, .25f, 0f, 1f, 1f), Dodge, new Vector2(.53f, .51f));
                    break;
                default: Rounded(mesh, rect, Radius); break;
            }
        }

        private void Rounded(VertexHelper mesh, Rect rect, float radius)
        {
            float r = Mathf.Clamp(radius, 0f, Mathf.Min(rect.width, rect.height) * .5f);
            int start = mesh.currentVertCount;
            mesh.AddVert(rect.center, color, Vector2.zero);
            for (int quadrant = 0; quadrant < 4; quadrant++)
            {
                var corner = new Vector2(
                    quadrant == 0 || quadrant == 3 ? rect.xMax - r : rect.xMin + r,
                    quadrant < 2 ? rect.yMax - r : rect.yMin + r);
                for (int step = 0; step <= SegmentsPerCorner; step++)
                {
                    float angle = (quadrant + (float)step / SegmentsPerCorner) * Mathf.PI * .5f;
                    mesh.AddVert(corner + Direction(angle) * r, color, Vector2.zero);
                }
            }

            AddFan(mesh, start, 4 * (SegmentsPerCorner + 1));
        }

        private void Polygon(VertexHelper mesh, Rect rect, Vector2[] outline, Vector2 center)
        {
            int start = mesh.currentVertCount;
            mesh.AddVert(Point(rect, center), color, Vector2.zero);
            foreach (Vector2 vertex in outline)
                mesh.AddVert(Point(rect, vertex), color, Vector2.zero);
            AddFan(mesh, start, outline.Length);
        }

        private void Ring(VertexHelper mesh, Rect rect, Vector2 center, Vector2 radius, float innerScale)
        {
            const int segments = 32;
            int start = mesh.currentVertCount;
            for (int i = 0; i < segments; i++)
            {
                Vector2 direction = Vector2.Scale(Direction(i * Mathf.PI * 2f / segments), radius);
                mesh.AddVert(Point(rect, center + direction), color, Vector2.zero);
                mesh.AddVert(Point(rect, center + direction * innerScale), color, Vector2.zero);
            }
            for (int i = 0; i < segments; i++)
            {
                int current = start + i * 2;
                int next = start + (i + 1) % segments * 2;
                mesh.AddTriangle(current, next, next + 1);
                mesh.AddTriangle(current, next + 1, current + 1);
            }
        }

        private static void AddFan(VertexHelper mesh, int start, int count)
        {
            for (int i = 0; i < count; i++)
                mesh.AddTriangle(start, start + 1 + i, start + 1 + (i + 1) % count);
        }

        private static Vector2 Point(Rect rect, Vector2 point) =>
            rect.min + Vector2.Scale(rect.size, point);

        private static Rect SubRect(Rect rect, float x, float y, float width, float height) =>
            new(rect.x + x * rect.width, rect.y + y * rect.height, width * rect.width, height * rect.height);

        private static Vector2 Direction(float radians) => new(Mathf.Cos(radians), Mathf.Sin(radians));

        private static Vector2[] Points(params float[] coordinates)
        {
            var points = new Vector2[coordinates.Length / 2];
            for (int i = 0; i < points.Length; i++)
                points[i] = new Vector2(coordinates[i * 2], coordinates[i * 2 + 1]);
            return points;
        }

        private static Vector2[] CreateStar()
        {
            var star = new Vector2[10];
            for (int i = 0; i < star.Length; i++)
                star[i] = new Vector2(.5f, .5f) + Direction(Mathf.PI * (.5f + i / 5f)) *
                    (i % 2 == 0 ? .46f : .21f);
            return star;
        }
    }
}
