using System;
using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    [DisallowMultipleComponent]
    public sealed class PaintedSkillVfx : MonoBehaviour
    {
        private enum ImageSource { Art, Fragments }

        [Serializable]
        private struct Layer
        {
            public ImageSource source;
            public Vector4 atlasRegion;
            [ColorUsage(true, true)] public Color tint;
            public Vector2 position;
            public Vector2 travel;
            public Vector2 size;
            public float angle;
            public float rotation;
            [Min(0f)] public float delay;
            [Min(0.02f)] public float duration;
            [Min(0f)] public float startScale;
            [Min(0f)] public float endScale;
            [Range(0f, 1f)] public float reveal;
            [Min(0f)] public float intensity;
            public bool useImpactTint;
        }

        [SerializeField] private Material material;
        [SerializeField] private Texture2D art;
        [SerializeField] private Texture2D fragments;
        [SerializeField] private Vector2 backgroundThreshold;
        [SerializeField] private Vector2 offset = new(0f, 0.7f);
        [SerializeField, Min(0f)] private float shake;
        [SerializeField] private Layer[] layers;

        private static readonly int ArtId = Shader.PropertyToID("_Art");
        private static readonly int FragmentsId = Shader.PropertyToID("_Fragments");
        private static readonly int BackgroundThresholdId = Shader.PropertyToID("_BackgroundThreshold");
        private static readonly Vector2[] Corners =
        {
            new(-0.5f, -0.5f), new(0.5f, -0.5f), new(0.5f, 0.5f), new(-0.5f, 0.5f)
        };

        private readonly List<Vector3> positions = new(128);
        private readonly List<Vector2> atlasCoordinates = new(128);
        private readonly List<Vector4> controls = new(128);
        private readonly List<Color> colors = new(128);
        private readonly List<int> indices = new(192);
        private Mesh mesh;
        private float elapsed;
        private float lifetime;
        private Color impactTint = Color.white;
        private float impactOpacity = 1f;

        internal void PlayImpact(Color tint, float opacity)
        {
            impactTint = tint;
            impactOpacity = opacity;
            Play();
        }

        public void Play()
        {
            if (mesh || !material || !art || !fragments || layers == null || layers.Length == 0)
                return;

            foreach (Layer layer in layers)
                lifetime = Mathf.Max(lifetime, layer.delay + layer.duration);

            mesh = new Mesh { name = "Painted skill layers" };
            mesh.MarkDynamic();
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingLayerName = "Effect";
            renderer.sortingOrder = 7;

            var properties = new MaterialPropertyBlock();
            properties.SetTexture(ArtId, art);
            properties.SetTexture(FragmentsId, fragments);
            properties.SetVector(BackgroundThresholdId, new Vector4(backgroundThreshold.x, backgroundThreshold.y, 0f, 0f));
            renderer.SetPropertyBlock(properties);

            if (shake > 0f)
                MariaCameraImpact.Trigger(new Vector2(transform.up.x * shake, -shake * 0.55f), 0.15f, 1.4f);

            DrawFrame(0f);
        }

        private void Update()
        {
            if (!mesh)
                return;

            elapsed += Time.deltaTime;
            if (elapsed >= lifetime)
                Destroy(gameObject);
            else
                DrawFrame(elapsed);
        }

        private void OnDestroy()
        {
            if (mesh)
                Destroy(mesh);
        }

        private void DrawFrame(float seconds)
        {
            positions.Clear();
            atlasCoordinates.Clear();
            controls.Clear();
            colors.Clear();
            indices.Clear();

            var origin = (Vector2)transform.InverseTransformDirection(new Vector3(offset.x, offset.y));
            foreach (Layer layer in layers)
            {
                float t = (seconds - layer.delay) / layer.duration;
                if (t >= 0f && t < 1f)
                    DrawLayer(layer, origin, t);
            }

            mesh.Clear();
            mesh.SetVertices(positions);
            mesh.SetUVs(0, atlasCoordinates);
            mesh.SetUVs(1, controls);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices, 0);
        }

        private void DrawLayer(Layer layer, Vector2 origin, float t)
        {
            float motion = 1f - (1f - t) * (1f - t);
            Vector2 pivot = origin + layer.position + layer.travel * motion;
            Vector2 size = layer.size * Mathf.Lerp(layer.startScale, layer.endScale, motion);
            float angle = (layer.angle + layer.rotation * motion) * Mathf.Deg2Rad;
            float sin = Mathf.Sin(angle);
            float cos = Mathf.Cos(angle);
            float reveal = layer.reveal > 0f ? Mathf.Lerp(0.15f, 1.17f, Mathf.Clamp01(t / layer.reveal)) : 1.17f;
            Color color = layer.tint;
            if (layer.useImpactTint)
                color *= impactTint;
            color.a *= impactOpacity;
            color.a *= Mathf.SmoothStep(0.10f, 1f, t * 11f)
                       * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.34f, 1f, t)));

            var atlasOrigin = new Vector2(layer.atlasRegion.x, layer.atlasRegion.y);
            var atlasSize = new Vector2(layer.atlasRegion.z, layer.atlasRegion.w);
            int first = positions.Count;
            foreach (Vector2 corner in Corners)
            {
                Vector2 point = Vector2.Scale(corner, size);
                positions.Add(pivot + new Vector2(point.x * cos - point.y * sin, point.x * sin + point.y * cos));
                Vector2 uv = corner + Vector2.one * 0.5f;
                atlasCoordinates.Add(atlasOrigin + Vector2.Scale(uv, atlasSize));
                controls.Add(new Vector4((float)layer.source, uv.x, reveal, layer.intensity));
                colors.Add(color);
            }

            indices.Add(first);
            indices.Add(first + 1);
            indices.Add(first + 2);
            indices.Add(first);
            indices.Add(first + 2);
            indices.Add(first + 3);
        }
    }
}
