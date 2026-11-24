using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.U2D.Animation;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Image), typeof(SpriteLibrary))]
    public sealed class DictionaryHoverAnimation : MonoBehaviour
    {
        [SerializeField] private Image animationImage;
        [SerializeField, Min(1f)] private float framesPerSecond = 8f;
        [SerializeField, Range(0f, 1f)] private float shadowOpacity = 0.42f;
        [SerializeField] private float entranceTilt = 5f;
        [SerializeField] private Material entranceParticleMaterial;

        private const float ExitDuration = 0.26f;
        private static readonly System.Random AnimationRandom = new System.Random();

        private Image shadowImage;
        private RectTransform previewRect;
        private RectTransform menuRect;
        private Vector2 restingPosition;
        private Quaternion restingRotation;
        private SpriteLibrary shadowLibrary;
        private SpriteLibrary mainLibrary;
        private readonly Dictionary<string, (Sprite Main, Sprite Shadow)[]> animations =
            new Dictionary<string, (Sprite, Sprite)[]>();
        private readonly List<(Sprite Main, Sprite Shadow)[]> availableAnimations = new List<(Sprite, Sprite)[]>();
        private (Sprite Main, Sprite Shadow)[] frames = Array.Empty<(Sprite, Sprite)>();
        private DictionaryHoverBurst entranceBurst;
        private DictionaryButton hoveredButton;
        private Sequence motion;
        private double playbackStarted;
        private int currentFrame;
        private int shadowColorIndex = -1;

        private void Awake()
        {
            shadowImage = GetComponent<Image>();
            shadowImage.raycastTarget = false;
            previewRect = shadowImage.rectTransform;
            menuRect = previewRect.parent as RectTransform;
            restingPosition = previewRect.anchoredPosition;
            restingRotation = previewRect.localRotation;
            shadowLibrary = GetComponent<SpriteLibrary>();

            if (animationImage != null)
            {
                animationImage.raycastTarget = false;
                mainLibrary = animationImage.GetComponent<SpriteLibrary>();
            }

            if (entranceParticleMaterial != null)
                entranceBurst = new DictionaryHoverBurst(previewRect, entranceParticleMaterial);

            ResetVisuals();
        }

        internal void Show(DictionaryButton button, string[] categories)
        {
            if (!isActiveAndEnabled || menuRect == null || hoveredButton == button ||
                !TrySelectAnimation(categories, out var selectedFrames))
                return;

            hoveredButton = button;
            motion?.Kill();
            ResetVisuals();
            frames = selectedFrames;
            DictionaryPreviewEntrance.TintShadow(shadowImage, ref shadowColorIndex);
            shadowImage.enabled = true;
            animationImage.enabled = true;
            playbackStarted = Time.unscaledTimeAsDouble;
            SetFrame(0);

            motion = DictionaryPreviewEntrance.Play(shadowImage, animationImage, menuRect, entranceBurst, entranceTilt, shadowOpacity)
                .OnKill(() => motion = null);
        }

        internal void Hide(DictionaryButton button)
        {
            if (hoveredButton == button)
                Hide();
        }

        internal void Hide()
        {
            if (hoveredButton == null)
                return;

            hoveredButton = null;
            motion?.Kill();
            motion = DOTween.Sequence().SetUpdate(true)
                .Append(previewRect.DOAnchorPos(DictionaryPreviewEntrance.OffscreenPosition(previewRect, menuRect),
                    ExitDuration).SetEase(Ease.InCubic))
                .Join(animationImage.DOFade(0f, ExitDuration))
                .Join(shadowImage.DOFade(0f, ExitDuration))
                .OnComplete(ResetVisuals)
                .OnKill(() => motion = null);
        }

        private bool TrySelectAnimation(string[] categories, out (Sprite Main, Sprite Shadow)[] selectedFrames)
        {
            selectedFrames = null;
            if (categories.Length == 0 || !LoadAnimations())
                return false;

            availableAnimations.Clear();
            foreach (string category in categories)
            {
                if (!string.IsNullOrEmpty(category) && animations.TryGetValue(category, out var categoryFrames))
                    availableAnimations.Add(categoryFrames);
            }

            if (availableAnimations.Count == 0)
                return false;

            selectedFrames = availableAnimations[AnimationRandom.Next(availableAnimations.Count)];
            return true;
        }

        private bool LoadAnimations()
        {
            if (animations.Count > 0)
                return true;
            if (mainLibrary == null || !mainLibrary.isActiveAndEnabled || mainLibrary.spriteLibraryAsset == null)
                return false;

            var libraryAsset = mainLibrary.spriteLibraryAsset;
            foreach (string category in libraryAsset.GetCategoryNames())
            {
                var availableFrames = new List<(Sprite Main, Sprite Shadow)>();
                foreach (string label in libraryAsset.GetCategoryLabelNames(category))
                {
                    Sprite main = mainLibrary.GetSprite(category, label);
                    if (main == null)
                        continue;

                    Sprite shadow = shadowLibrary.isActiveAndEnabled ? shadowLibrary.GetSprite(category, label) : null;
                    availableFrames.Add((main, shadow != null ? shadow : main));
                }

                if (availableFrames.Count > 0)
                    animations.Add(category, availableFrames.ToArray());
            }

            return animations.Count > 0;
        }

        private void Update()
        {
            if (!shadowImage.enabled || frames.Length == 0)
                return;

            double elapsed = Time.unscaledTimeAsDouble - playbackStarted;
            int frame = (int)(elapsed * framesPerSecond % frames.Length);
            if (frame != currentFrame)
                SetFrame(frame);
        }

        private void SetFrame(int index)
        {
            currentFrame = index;
            var frame = frames[index];
            animationImage.sprite = frame.Main;
            shadowImage.sprite = frame.Shadow;
        }

        private void OnDisable()
        {
            hoveredButton = null;
            motion?.Kill();
            ResetVisuals();
        }

        private void ResetVisuals()
        {
            previewRect.anchoredPosition = restingPosition;
            previewRect.localRotation = restingRotation;
            entranceBurst?.Clear();
            HideImage(shadowImage);
            if (animationImage != null)
                HideImage(animationImage);
        }

        private static void HideImage(Image image)
        {
            image.enabled = false;
            var color = image.color;
            color.a = 0f;
            image.color = color;
        }
    }
}
