using Coffee.UIExtensions;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    internal sealed class DictionaryHoverBurst
    {
        private const int SparkCount = 22;
        private static readonly System.Random SparkRandom = new System.Random();
        private static readonly Color32[] SparkColors =
        {
            new Color32(238, 255, 184, 205),
            new Color32(182, 255, 95, 180),
            new Color32(243, 255, 234, 225),
        };

        private readonly UIParticle uiParticle;
        private readonly ParticleSystem sparks;
        private readonly int sparkCount;
        private readonly float horizontalDirection;

        public DictionaryHoverBurst(RectTransform preview, Material material, int sparkCount = SparkCount,
            float effectScale = 1f, bool mirrorHorizontally = false)
        {
            this.sparkCount = sparkCount;
            horizontalDirection = mirrorHorizontally ? -1f : 1f;
            var root = new GameObject("Entrance Burst", typeof(RectTransform));
            root.SetActive(false);
            root.layer = preview.gameObject.layer;
            var rect = (RectTransform)root.transform;
            rect.SetParent(preview, false);
            rect.anchoredPosition = new Vector2(112f * horizontalDirection, 34f) * effectScale;

            var emitter = new GameObject("Sparks", typeof(ParticleSystem));
            emitter.layer = root.layer;
            emitter.transform.SetParent(rect, false);
            sparks = emitter.GetComponent<ParticleSystem>();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = sparks.main;
            main.loop = false;
            main.playOnAwake = false;
            main.useUnscaledTime = true;
            main.startSize3D = true;
            main.maxParticles = sparkCount;
            main.scalingMode = ParticleSystemScalingMode.Local;
            var emission = sparks.emission;
            emission.enabled = false;
            var shape = sparks.shape;
            shape.enabled = false;

            var fade = sparks.colorOverLifetime;
            fade.enabled = true;
            fade.color = new Gradient
            {
                colorKeys = new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                alphaKeys = new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.7f, 0.35f), new GradientAlphaKey(0f, 1f) }
            };

            var renderer = emitter.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            uiParticle = root.AddComponent<UIParticle>();
            uiParticle.raycastTarget = false;
            uiParticle.scale = effectScale;
            uiParticle.autoScalingMode = UIParticle.AutoScalingMode.UIParticle;
            root.SetActive(true);
        }

        public void Play()
        {
            uiParticle.Clear();
            uiParticle.Play();
            for (int i = 0; i < sparkCount; i++)
            {
                float angle = Range(-112f, 112f);
                float radians = angle * Mathf.Deg2Rad;
                var direction = new Vector3(Mathf.Cos(radians) * horizontalDirection, Mathf.Sin(radians), 0f);
                float width = Range(2.5f, 5f);
                float length = i % 3 == 0 ? Range(16f, 37f) : Range(5f, 12f);
                sparks.Emit(new ParticleSystem.EmitParams
                {
                    position = new Vector3(Range(-115f, 45f) * horizontalDirection, Range(-230f, 215f), 0f),
                    velocity = direction * Range(170f, 440f),
                    rotation = horizontalDirection > 0f ? angle : 180f - angle,
                    startSize3D = new Vector3(length, width, 1f),
                    startLifetime = Range(0.22f, 0.53f),
                    startColor = SparkColors[i % SparkColors.Length],
                }, 1);
            }
        }

        public void Clear()
        {
            uiParticle.Clear();
        }

        private static float Range(float min, float max)
        {
            return Mathf.Lerp(min, max, (float)SparkRandom.NextDouble());
        }
    }
}
