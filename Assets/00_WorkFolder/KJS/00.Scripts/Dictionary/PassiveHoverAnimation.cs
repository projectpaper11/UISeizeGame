using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public sealed class PassiveHoverAnimation : MonoBehaviour
    {
        [Serializable]
        private sealed class PreviewIcon
        {
            public Image shadow;
            public Image image;
        }

        [SerializeField] private PassiveDictionaryView dictionary;
        [SerializeField] private PreviewIcon[] icons = Array.Empty<PreviewIcon>();
        [SerializeField] private Material entranceParticleMaterial;
        [SerializeField, Min(0f)] private float stagger = 0.12f;
        [SerializeField] private float entranceTilt = 5f;

        private const float EnterDuration = 0.46f;
        private const float ExitDuration = 0.24f;
        private static readonly System.Random Random = new System.Random();
        private readonly List<Sprite> portraits = new List<Sprite>();
        private readonly List<(PreviewIcon Icon, Vector2 Position, Quaternion Rotation, DictionaryHoverBurst Burst)> previews =
            new List<(PreviewIcon, Vector2, Quaternion, DictionaryHoverBurst)>();

        private RectTransform menuRect;
        private Sequence motion;
        private int visibleCount;
        private bool isShowing;

        private void Awake()
        {
            menuRect = transform.parent as RectTransform;
            var distinct = new HashSet<Sprite>();
            if (dictionary != null)
            {
                foreach (var passive in dictionary.Entries)
                {
                    if (passive != null && passive.Portrait != null && distinct.Add(passive.Portrait))
                        portraits.Add(passive.Portrait);
                }
            }

            foreach (var icon in icons)
            {
                if (icon == null || icon.shadow == null || icon.image == null)
                    continue;

                var rect = icon.shadow.rectTransform;
                var burst = entranceParticleMaterial != null
                    ? new DictionaryHoverBurst(rect, entranceParticleMaterial, sparkCount: 9, effectScale: 0.55f)
                    : null;
                icon.shadow.raycastTarget = false;
                icon.image.raycastTarget = false;
                icon.image.preserveAspect = true;
                previews.Add((icon, rect.anchoredPosition, rect.localRotation, burst));
            }

            ResetVisuals();
        }

        internal void Show()
        {
            if (!isActiveAndEnabled || isShowing || menuRect == null || portraits.Count == 0 || previews.Count == 0)
                return;

            motion?.Kill();
            ResetVisuals();
            isShowing = true;
            visibleCount = Mathf.Min(portraits.Count, previews.Count);
            motion = DOTween.Sequence().SetUpdate(true).OnKill(() => motion = null);

            for (int i = 0; i < visibleCount; i++)
            {
                int selected = Random.Next(i, portraits.Count);
                (portraits[i], portraits[selected]) = (portraits[selected], portraits[i]);

                var (icon, position, rotation, burst) = previews[i];
                icon.image.sprite = portraits[i];
                icon.shadow.color = new Color(1f, 1f, 1f, 0f);
                icon.shadow.enabled = true;
                icon.image.enabled = true;

                var rect = icon.shadow.rectTransform;
                float tilt = i % 2 == 0 ? entranceTilt : -entranceTilt;
                rect.localRotation = rotation * Quaternion.Euler(0f, 0f, tilt);
                rect.anchoredPosition = Offscreen(rect);
                float delay = i * stagger;
                motion.Insert(delay, rect.DOAnchorPos(position, EnterDuration).SetEase(Ease.OutBack, 0.8f))
                    .Insert(delay, rect.DOLocalRotateQuaternion(rotation, EnterDuration).SetEase(Ease.OutCubic))
                    .Insert(delay, icon.image.DOFade(1f, 0.22f))
                    .Insert(delay, DOTween.Sequence()
                        .Append(icon.shadow.DOFade(0.76f, 0.13f))
                        .Append(icon.shadow.DOFade(0.42f, 0.27f)));

                if (burst != null)
                    motion.InsertCallback(delay + 0.13f, burst.Play);
            }
        }

        internal void Hide()
        {
            if (!isShowing)
                return;

            isShowing = false;
            motion?.Kill();
            motion = DOTween.Sequence().SetUpdate(true)
                .OnComplete(ResetVisuals)
                .OnKill(() => motion = null);
            for (int i = 0; i < visibleCount; i++)
            {
                var icon = previews[i].Icon;
                var rect = icon.shadow.rectTransform;
                motion.Insert(0f, rect.DOAnchorPos(Offscreen(rect), ExitDuration).SetEase(Ease.InCubic))
                    .Insert(0f, icon.image.DOFade(0f, ExitDuration))
                    .Insert(0f, icon.shadow.DOFade(0f, ExitDuration));
            }
        }

        private Vector2 Offscreen(RectTransform rect)
        {
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(menuRect, rect);
            return rect.anchoredPosition + Vector2.right * (menuRect.rect.xMax - bounds.min.x + 8f);
        }

        private void OnDisable()
        {
            isShowing = false;
            motion?.Kill();
            ResetVisuals();
        }

        private void ResetVisuals()
        {
            visibleCount = 0;
            foreach (var (icon, position, rotation, burst) in previews)
            {
                var rect = icon.shadow.rectTransform;
                rect.anchoredPosition = position;
                rect.localRotation = rotation;
                burst?.Clear();
                HideImage(icon.shadow);
                HideImage(icon.image);
            }
        }

        private void HideImage(Image image)
        {
            image.enabled = false;
            Color color = image.color;
            color.a = 0f;
            image.color = color;
        }
    }
}
