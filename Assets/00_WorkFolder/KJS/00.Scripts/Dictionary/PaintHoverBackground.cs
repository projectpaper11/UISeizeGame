using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [DisallowMultipleComponent]
    public sealed class PaintHoverBackground : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image background;
        [SerializeField] private Sprite[] backgroundStains = Array.Empty<Sprite>();
        [SerializeField, Min(0.02f)] private float frameInterval = 0.12f;

        private const float FadeDuration = 0.1f;
        private Tween fade;
        private bool isHovered;
        private int frameIndex;
        private float nextFrameTime;

        private void Awake()
        {
            HideBackground();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (background == null)
                return;

            isHovered = true;
            frameIndex = 0;
            nextFrameTime = Time.unscaledTime + frameInterval;
            if (backgroundStains.Length > 0)
                background.sprite = backgroundStains[frameIndex];

            FadeTo(1f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            if (background != null)
                FadeTo(0f);
        }

        private void Update()
        {
            if (!isHovered || background == null || backgroundStains.Length < 2 || Time.unscaledTime < nextFrameTime)
                return;

            frameIndex = (frameIndex + 1) % backgroundStains.Length;
            background.sprite = backgroundStains[frameIndex];
            nextFrameTime = Time.unscaledTime + frameInterval;
        }

        private void FadeTo(float opacity)
        {
            fade?.Kill();
            fade = background.DOFade(opacity, FadeDuration).SetUpdate(true).OnKill(() => fade = null);
        }

        private void OnDisable()
        {
            isHovered = false;
            fade?.Kill();
            HideBackground();
        }

        private void HideBackground()
        {
            if (background == null)
                return;

            Color color = background.color;
            color.a = 0f;
            background.color = color;
        }
    }
}
