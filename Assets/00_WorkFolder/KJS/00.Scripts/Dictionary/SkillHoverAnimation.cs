using System;
using System.Collections;
using System.Collections.Generic;
using Coffee.UIExtensions;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public sealed class SkillHoverAnimation : MonoBehaviour
    {
        [SerializeField] private SkillDictionaryView dictionary;
        [SerializeField] private RectTransform[] effectPositions = Array.Empty<RectTransform>();
        [SerializeField] private Material particleMaterial;
        [SerializeField, Min(1f)] private float particleScale = 84f;
        [SerializeField, Min(0f)] private float stagger = 0.12f;

        private const float EffectDelay = 0.15f;
        private static readonly System.Random Random = new System.Random();
        private readonly List<ParticleSystem[]> previews = new List<ParticleSystem[]>();
        private readonly List<Vector3> restingPositions = new List<Vector3>();
        private readonly List<UIParticle> activeEffects = new List<UIParticle>();
        private readonly List<Material> previewMaterials = new List<Material>();
        private RectTransform menuRect;
        private Coroutine previewRoutine;
        private bool showing;

        private void Awake()
        {
            menuRect = transform.parent as RectTransform;
            if (dictionary == null || menuRect == null)
                return;

            foreach (var position in effectPositions)
                if (position != null)
                    restingPositions.Add(menuRect.InverseTransformPoint(position.TransformPoint(position.rect.center)));

            var skillNames = new HashSet<string>();
            foreach (var skill in dictionary.Entries)
            {
                if (skill == null || string.IsNullOrWhiteSpace(skill.skillName))
                    continue;

                var particles = SkillHoverEffects.Find(skill);
                if (particles.Length > 0 && skillNames.Add(skill.skillName))
                    previews.Add(particles);
            }
        }

        internal void Show()
        {
            if (!isActiveAndEnabled || showing || restingPositions.Count == 0 || previews.Count == 0)
                return;

            showing = true;
            previewRoutine = StartCoroutine(PlayPreview());
        }

        private IEnumerator PlayPreview()
        {
            yield return new WaitForSecondsRealtime(EffectDelay);
            int count = Mathf.Min(restingPositions.Count, previews.Count);
            for (int i = 0; i < count; i++)
            {
                int selected = Random.Next(i, previews.Count);
                (previews[i], previews[selected]) = (previews[selected], previews[i]);
                activeEffects.Add(PlayParticles(previews[i], restingPositions[i]));
                if (i + 1 < count)
                    yield return new WaitForSecondsRealtime(stagger);
            }

            yield return null;
            while (activeEffects.Exists(IsPlaying))
                yield return null;

            ClearParticles();
            previewRoutine = null;
        }

        private static bool IsPlaying(UIParticle effect)
        {
            return effect != null && effect.particles.Exists(
                system => system != null && system.gameObject.activeInHierarchy && system.IsAlive(false));
        }

        internal void Hide()
        {
            showing = false;
            if (previewRoutine != null)
            {
                StopCoroutine(previewRoutine);
                previewRoutine = null;
            }
            ClearParticles();
        }

        private UIParticle PlayParticles(ParticleSystem[] sources, Vector3 position)
        {
            var effectRoot = new GameObject("Skill Hover VFX", typeof(RectTransform));
            effectRoot.SetActive(false);
            effectRoot.layer = gameObject.layer;
            var anchor = (RectTransform)effectRoot.transform;
            anchor.SetParent(menuRect, false);
            anchor.SetSiblingIndex(transform.GetSiblingIndex());
            anchor.localPosition = position;

            foreach (var source in sources)
            {
                var copy = Instantiate(source, anchor, false);
                copy.gameObject.SetActive(true);
                foreach (var emitter in copy.GetComponentsInChildren<ParticleSystem>(true))
                {
                    var main = emitter.main;
                    main.playOnAwake = false;
                    main.loop = false;
                    main.useUnscaledTime = true;
                    main.stopAction = ParticleSystemStopAction.None;

                    if (particleMaterial == null || !emitter.TryGetComponent<ParticleSystemRenderer>(out var renderer))
                        continue;

                    ApplyPreviewMaterials(renderer, emitter.trails.enabled);
                }
            }

            var particles = effectRoot.AddComponent<UIParticle>();
            particles.raycastTarget = false;
            particles.autoScalingMode = UIParticle.AutoScalingMode.UIParticle;
            particles.scale = particleScale;
            effectRoot.SetActive(true);
            particles.Play();
            return particles;
        }

        private void ApplyPreviewMaterials(ParticleSystemRenderer renderer, bool hasTrails)
        {
            var originals = renderer.sharedMaterials;
            var materials = new Material[Mathf.Max(originals.Length, hasTrails ? 2 : 1)];
            for (int i = 0; i < materials.Length; i++)
            {
                var original = i < originals.Length ? originals[i] : null;
                var material = new Material(particleMaterial);
                if (original != null)
                {
                    var texture = original.HasTexture("_MainTex") ? original.GetTexture("_MainTex") : null;
                    if (texture == null && original.HasTexture("_BaseMap"))
                        texture = original.GetTexture("_BaseMap");
                    if (texture != null)
                        material.mainTexture = texture;
                }
                materials[i] = material;
                previewMaterials.Add(material);
            }
            renderer.sharedMaterials = materials;
        }

        private void OnDisable()
        {
            Hide();
        }

        private void ClearParticles()
        {
            foreach (var effect in activeEffects)
            {
                if (effect == null)
                    continue;
                effect.gameObject.SetActive(false);
                Destroy(effect.gameObject);
            }
            activeEffects.Clear();

            foreach (var material in previewMaterials)
                Destroy(material);
            previewMaterials.Clear();
        }
    }
}
