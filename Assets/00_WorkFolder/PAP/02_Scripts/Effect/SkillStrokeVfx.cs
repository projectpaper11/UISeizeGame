using System;
using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    [DisallowMultipleComponent]
    public sealed class SkillStrokeVfx : MonoBehaviour
    {
        public enum Shape
        {
            Glow, Arc, Bolt, Threads, Shard, Feather, Flame, Bone, Flash, Shield, Drop, Link, Slash,
            Match, Heel, Note, Harpoon, Page, Bottle, Crown, Wave, Teeth, Lamp, Bell, Wing, Crack,
            BrushSweep, BrushTrail, BrushSpiral
        }

        [Serializable]
        private struct Layer
        {
            public Shape shape;
            [ColorUsage(true, true)] public Color color;
            public Vector2 offset;
            public Vector2 travel;
            public Vector2 size;
            public float angle;
            public float spin;
            [Min(0)] public float delay;
            [Min(0.02f)] public float duration;
            [Min(0)] public float endScale;
            [Min(0)] public float emission;
        }

        [SerializeField] private Material material;
        [SerializeField] private Vector2 offset = new(0f, 0.8f);
        [SerializeField, Min(0)] private float shake;
        [SerializeField] private Layer[] layers;

        private readonly List<Vector3> vertices = new(768);
        private readonly List<Color> colors = new(768);
        private readonly List<Vector2> paint = new(768);
        private readonly List<Vector2> uv = new(768);
        private readonly List<int> triangles = new(1152);
        private Mesh mesh;
        private float elapsed;
        private float lifetime;
        private static readonly Vector2[] Bolt =
        {
            new(-0.22f, 0.5f), new(0.19f, 0.23f), new(-0.17f, 0.15f),
            new(0.1f, -0.04f), new(-0.08f, -0.16f), new(0.14f, -0.5f)
        };
        private static readonly Vector2[] Feather =
        {
            new(0.01f, -0.5f), new(-0.35f, -0.24f), new(-0.22f, -0.1f), new(-0.48f, 0.0f),
            new(-0.3f, 0.27f), new(0.28f, 0.5f), new(0.49f, 0.27f), new(0.3f, 0.04f),
            new(0.46f, -0.03f), new(0.23f, -0.23f)
        };
        private static readonly Vector2[] Flame =
        {
            new(0, -0.5f), new(-0.45f, -0.29f), new(-0.44f, -0.04f), new(-0.35f, 0.22f),
            new(-0.21f, 0.0f), new(0.06f, 0.2f), new(0.02f, 0.5f), new(0.37f, 0.24f),
            new(0.25f, -0.03f), new(0.48f, 0.1f), new(0.4f, -0.26f)
        };
        private static readonly Vector2[] Shield =
        {
            new(-0.47f, 0.29f), new(0, 0.49f), new(0.47f, 0.29f), new(0.36f, -0.14f),
            new(0, -0.5f), new(-0.36f, -0.14f), new(-0.47f, 0.29f)
        };

        private static readonly Vector2[] Crown =
        {
            new(-0.46f, -0.34f), new(-0.46f, 0.36f), new(-0.21f, 0.03f), new(0f, 0.48f),
            new(0.21f, 0.03f), new(0.46f, 0.36f), new(0.46f, -0.34f)
        };
        private static readonly Vector2[] Bottle =
        {
            new(-0.15f, 0.49f), new(0.15f, 0.49f), new(0.15f, 0.21f), new(0.42f, -0.06f),
            new(0.32f, -0.45f), new(-0.32f, -0.45f), new(-0.42f, -0.06f), new(-0.15f, 0.21f),
            new(-0.15f, 0.49f)
        };
        private static readonly Vector2[] Crack =
        {
            new(-0.5f, 0.31f), new(-0.29f, 0.17f), new(-0.17f, 0.26f), new(-0.07f, -0.04f),
            new(0.12f, 0.08f), new(0.27f, -0.14f), new(0.37f, -0.12f), new(0.5f, -0.39f)
        };
        private static readonly Vector2[] Wave =
        {
            new(-0.5f, -0.41f), new(-0.3f, -0.32f), new(-0.17f, 0.09f), new(0.11f, 0.41f),
            new(0.43f, 0.4f), new(0.49f, 0.13f), new(0.26f, 0.29f), new(0.12f, 0.11f),
            new(0.33f, -0.05f), new(0.47f, -0.42f)
        };
        private static readonly Vector2[] Wing =
        {
            new(-0.48f, -0.36f), new(-0.37f, 0.17f), new(0.05f, 0.43f), new(0.49f, 0.48f),
            new(0.24f, 0.14f), new(0.4f, 0.18f), new(0.1f, -0.16f), new(0.24f, -0.08f),
            new(-0.17f, -0.42f)
        };

        // The prefab calls this through its MMF player's play event.
        public void Play()
        {
            if (mesh || !material || layers == null || layers.Length == 0)
                return;

            foreach (var layer in layers)
                lifetime = Mathf.Max(lifetime, layer.delay + layer.duration);

            mesh = new Mesh { name = "Animated skill strokes" };
            mesh.MarkDynamic();
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingLayerName = "Effect";
            renderer.sortingOrder = 7;

            if (shake > 0)
                MariaCameraImpact.Trigger(new Vector2(transform.up.x * shake, -shake * 0.55f), 0.15f, 1.4f);

            DrawFrame(0);
        }

        private void Update()
        {
            if (!mesh) return;
            elapsed += Time.deltaTime;
            if (elapsed >= lifetime)
                Destroy(gameObject);
            else
                DrawFrame(elapsed);
        }

        private void OnDestroy()
        {
            if (mesh) Destroy(mesh);
        }

        private void DrawFrame(float seconds)
        {
            vertices.Clear();
            colors.Clear();
            paint.Clear();
            uv.Clear();
            triangles.Clear();
            foreach (var layer in layers)
            {
                float t = (seconds - layer.delay) / layer.duration;
                if (t < 0 || t >= 1f) continue;
                DrawLayer(layer, t);
            }

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uv);
            mesh.SetUVs(1, paint);
            mesh.SetTriangles(triangles, 0);
        }

        private void DrawLayer(Layer layer, float t)
        {
            float move = 1f - (1f - t) * (1f - t);
            float scale = Mathf.Lerp(1f, layer.endScale, move);
            float alpha = Mathf.SmoothStep(0.12f, 1f, t * 12f)
                * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.25f, 1f, t)));
            var color = layer.color;
            color.a *= alpha;
            var pivot = (Vector2)transform.InverseTransformDirection(new Vector3(offset.x, offset.y)) +
                layer.offset + layer.travel * move;
            float angle = (layer.angle + layer.spin * move) * Mathf.Deg2Rad;
            var pose = new Pose(pivot, layer.size * scale, angle, color,
                layer.emission > 0f ? layer.emission : 1f);
            switch (layer.shape)
            {
                case Shape.Glow: Disk(pose, Vector2.zero, 0.5f, 0f); break;
                case Shape.Arc: Arc(pose, 0.22f + t * 0.42f, 4.9f + t * 0.64f, 0.12f); break;
                case Shape.Slash: Arc(pose, 1.1f + t * 0.22f, 2.5f + t * 0.45f, 0.15f); break;
                case Shape.Link: Arc(pose, 0f, 2f * Mathf.PI, 0.105f, false); break;
                case Shape.Bolt: Path(pose, Bolt, 0.067f, true); break;
                case Shape.Threads: Threads(pose); break;
                case Shape.Shard:
                    Quad(pose, new(-0.5f, -0.09f), new(0.02f, -0.28f), new(0.5f, 0.2f), new(-0.12f, 0.36f));
                    break;
                case Shape.Feather: Fan(pose, Feather, new(0, -0.06f)); break;
                case Shape.Flame: Fan(pose, Flame, new(0, -0.15f)); break;
                case Shape.Bone: Bone(pose); break;
                case Shape.Flash: Flash(pose); break;
                case Shape.Shield: Path(pose, Shield, 0.038f, false); break;
                case Shape.Drop:
                    Quad(pose, new(-0.48f, -0.05f), new(-0.18f, -0.38f), new(0.48f, 0.43f), new(-0.39f, 0.27f));
                    break;
                case Shape.Match:
                    Line(pose, new(0, -0.5f), new(0, 0.29f), 0.015f, 0.028f);
                    Disk(pose, new(0, 0.37f), 0.097f, 1f);
                    break;
                case Shape.Heel: Heel(pose); break;
                case Shape.Note: Note(pose); break;
                case Shape.Harpoon: Harpoon(pose); break;
                case Shape.Page: Page(pose, t); break;
                case Shape.Bottle: Path(pose, Bottle, 0.043f, false); break;
                case Shape.Crown: Fan(pose, Crown, new(0, -0.25f)); break;
                case Shape.Wave: Fan(pose, Wave, new(0.02f, -0.33f)); break;
                case Shape.Teeth: Teeth(pose); break;
                case Shape.Lamp: Lamp(pose); break;
                case Shape.Bell: Bell(pose); break;
                case Shape.Wing: Fan(pose, Wing, new(-0.29f, 0.06f)); break;
                case Shape.Crack: Path(pose, Crack, 0.052f, true); break;
                case Shape.BrushSweep: Brush(pose, t, BrushProfile.Sweep); break;
                case Shape.BrushTrail: Brush(pose, t, BrushProfile.Trail); break;
                case Shape.BrushSpiral: Brush(pose, t, BrushProfile.Spiral); break;
            }
        }

        private readonly struct Pose
        {
            public readonly Vector2 center;
            private readonly Vector2 size;
            private readonly float sine;
            private readonly float cosine;
            public readonly Color color;
            public readonly float emission;
            public Pose(Vector2 center, Vector2 size, float angle, Color color, float emission)
            {
                this.center = center;
                this.size = size;
                sine = Mathf.Sin(angle);
                cosine = Mathf.Cos(angle);
                this.color = color;
                this.emission = emission;
            }

            public Vector2 Point(Vector2 position)
            {
                var p = Vector2.Scale(position, size);
                return center + new Vector2(p.x * cosine - p.y * sine, p.x * sine + p.y * cosine);
            }
        }

        private void Arc(Pose pose, float start, float end, float thickness, bool taper = true)
        {
            const int segments = 27;
            for (int i = 0; i < segments; i++)
            {
                float a = (float)i / segments;
                float b = (float)(i + 1) / segments;
                Vector2 from = Circle(Mathf.Lerp(start, end, a));
                Vector2 to = Circle(Mathf.Lerp(start, end, b));
                float widthA = taper ? 0.005f + thickness * Mathf.Sin(a * Mathf.PI) * (0.42f + 0.58f * a) : thickness;
                float widthB = taper ? 0.005f + thickness * Mathf.Sin(b * Mathf.PI) * (0.42f + 0.58f * b) : thickness;
                Quad(pose, from * 0.5f, to * 0.5f, to * (0.5f - widthB), from * (0.5f - widthA));
            }
        }

        private enum BrushProfile { Sweep, Trail, Spiral }

        private void Brush(Pose pose, float time, BrushProfile profile)
        {
            const int segments = 26;
            float lead = Mathf.SmoothStep(0.38f, 1f, Mathf.Clamp01(time * 3.7f));
            float tail = Mathf.SmoothStep(0f, 0.31f, time);
            for (int i = 0; i <= segments; i++)
            {
                float progress = (float)i / segments;
                float u = Mathf.Lerp(tail, lead, progress);
                Vector2 center = BrushPoint(profile, u);
                Vector2 normal = Vector2.Perpendicular(
                    (BrushPoint(profile, u + 0.002f) - center).normalized);
                float taper = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(progress * Mathf.PI)), 0.72f);
                float width = 0.003f + taper * (0.09f + 0.065f * progress);
                float textureU = u + time * 0.15f;

                int inner = Vertex(pose, center - normal * width, 1f, new Vector2(textureU, 0f), true);
                Vertex(pose, center + normal * width, 1f, new Vector2(textureU, 1f), true);
                if (i > 0)
                {
                    Triangle(inner - 2, inner - 1, inner + 1);
                    Triangle(inner - 2, inner + 1, inner);
                }
            }
        }

        private static Vector2 BrushPoint(BrushProfile profile, float t)
        {
            switch (profile)
            {
                case BrushProfile.Trail:
                    return new Vector2(t - 0.5f, (t - 0.5f) * 0.46f + Mathf.Sin(t * Mathf.PI) * 0.16f);
                case BrushProfile.Spiral:
                    return Circle(Mathf.Lerp(-0.7f, 6.4f, t)) * Mathf.Lerp(0.13f, 0.53f, t);
                default:
                    return Circle(Mathf.Lerp(1.14f, 3.92f, t)) * 0.50f;
            }
        }

        private void Heel(Pose pose)
        {
            Quad(pose, new(-0.48f, -0.22f), new(-0.33f, -0.03f), new(0.23f, 0.02f), new(0.42f, -0.06f));
            Quad(pose, new(-0.48f, -0.22f), new(0.4f, -0.16f), new(0.49f, 0.4f), new(0.17f, 0.19f));
            Line(pose, new(0.39f, -0.07f), new(0.35f, -0.48f), 0.079f, 0.009f);
        }

        private void Note(Pose pose)
        {
            Disk(pose, new(-0.2f, -0.30f), 0.17f, 1f);
            Line(pose, new(-0.07f, -0.3f), new(-0.07f, 0.44f), 0.034f, 0.034f);
            Line(pose, new(-0.07f, 0.44f), new(0.31f, 0.21f), 0.058f, 0.018f);
        }

        private void Harpoon(Pose pose)
        {
            Line(pose, new(0, -0.5f), new(0, 0.28f), 0.02f, 0.025f);
            Quad(pose, new(0, 0.5f), new(-0.16f, 0.14f), new(0, 0.23f), new(0.16f, 0.14f));
        }

        private void Page(Pose pose, float t)
        {
            var fold = new Vector2(Mathf.Lerp(-0.28f, 0.21f, t), 0.39f);
            Quad(pose, new(-0.49f, -0.28f), fold, new(0.49f, 0.20f), new(0.28f, -0.46f));
            Line(pose, fold, new(0.28f, -0.46f), 0.014f, 0.004f);
        }

        private void Teeth(Pose pose)
        {
            for (int i = -2; i <= 2; i++)
            {
                var root = new Vector2(i * 0.19f, 0.37f - i * i * 0.047f);
                Line(pose, root, root + new Vector2(-i * 0.019f, -0.28f), 0.075f, 0.003f);
            }
        }

        private void Lamp(Pose pose)
        {
            Quad(pose, new(-0.49f, 0.18f), new(-0.14f, 0.01f), new(0.33f, 0.13f), new(0.25f, -0.21f));
            Line(pose, new(0.11f, -0.15f), new(0.12f, -0.32f), 0.058f, 0.12f);
            Disk(pose, new(0.42f, 0.13f), 0.08f, 1f);
            Line(pose, new(0.02f, 0.14f), new(0.12f, 0.33f), 0.14f, 0.023f);
        }

        private void Bell(Pose pose)
        {
            Quad(pose, new(-0.44f, -0.21f), new(-0.19f, 0.29f), new(0.19f, 0.29f), new(0.44f, -0.21f));
            Disk(pose, new(0, -0.27f), 0.11f, 1f);
        }

        private void Threads(Pose pose)
        {
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * 0.15f;
                var outer = new Vector2(x * 2.1f, 0.5f);
                var bend = new Vector2(x * 0.54f, -0.09f);
                var end = new Vector2(-x * 1.35f, -0.5f);
                Line(pose, outer, bend, 0.008f, 0.018f);
                Line(pose, bend, end, 0.018f, 0.004f);
            }
        }

        private void Bone(Pose pose)
        {
            Line(pose, new(0, -0.37f), new(0, 0.37f), 0.105f, 0.085f);
            Disk(pose, new(-0.115f, 0.35f), 0.13f, 1f);
            Disk(pose, new(0.115f, 0.35f), 0.13f, 1f);
            Disk(pose, new(-0.12f, -0.37f), 0.12f, 1f);
            Disk(pose, new(0.105f, -0.37f), 0.13f, 1f);
        }

        private void Flash(Pose pose)
        {
            Quad(pose, new(-0.11f, 0), new(0, 0.5f), new(0.10f, 0), new(0, -0.5f));
            Quad(pose, new(0, -0.09f), new(-0.5f, 0), new(0, 0.09f), new(0.5f, 0));
        }

        private void Path(Pose pose, Vector2[] points, float width, bool taper)
        {
            for (int i = 1; i < points.Length; i++)
            {
                float start = taper ? 1f - (i - 1f) / points.Length : 1f;
                float end = taper ? 1f - (float)i / points.Length : 1f;
                Line(pose, points[i - 1], points[i], width * start, width * end);
            }
        }

        private void Line(Pose pose, Vector2 from, Vector2 to, float widthA, float widthB)
        {
            Vector2 normal = Vector2.Perpendicular((to - from).normalized);
            Quad(pose, from + normal * widthA, to + normal * widthB, to - normal * widthB, from - normal * widthA);
        }

        private void Fan(Pose pose, Vector2[] edges, Vector2 center)
        {
            int root = Vertex(pose, center);
            int start = vertices.Count;
            foreach (var vertex in edges) Vertex(pose, vertex);
            for (int i = 0; i < edges.Length; i++)
                Triangle(root, start + i, start + (i + 1) % edges.Length);
        }

        private void Disk(Pose pose, Vector2 center, float radius, float edgeAlpha)
        {
            const int edges = 24;
            int root = Vertex(pose, center);
            int start = vertices.Count;
            for (int i = 0; i < edges; i++)
                Vertex(pose, center + Circle(i * 2f * Mathf.PI / edges) * radius, edgeAlpha);
            for (int i = 0; i < edges; i++)
                Triangle(root, start + i, start + (i + 1) % edges);
        }

        private void Quad(Pose pose, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            int i = Vertex(pose, a);
            Vertex(pose, b);
            Vertex(pose, c);
            Vertex(pose, d);
            Triangle(i, i + 1, i + 2);
            Triangle(i, i + 2, i + 3);
        }

        private int Vertex(Pose pose, Vector2 point, float alpha = 1f, Vector2 brushUv = default, bool brushed = false)
        {
            var color = pose.color;
            color.a *= alpha;
            int index = vertices.Count;
            vertices.Add(pose.Point(point));
            colors.Add(color);
            uv.Add(brushUv);
            paint.Add(new Vector2(brushed ? 5f : 0f, pose.emission));
            return index;
        }

        private void Triangle(int a, int b, int c)
        {
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
        }

        private static Vector2 Circle(float angle) => new(Mathf.Cos(angle), Mathf.Sin(angle));
    }
}
