using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    internal static class DictionaryPreviewEntrance
    {
        private const float Duration = 0.48f;
        private const float Padding = 8f;
        private static readonly System.Random Random = new System.Random();
        private static readonly Color32[] ShadowColors =
        {
            new Color32(255, 92, 140, 255),
            new Color32(255, 160, 61, 255),
            new Color32(146, 255, 0, 255),
            new Color32(53, 231, 200, 255),
            new Color32(90, 154, 255, 255),
            new Color32(195, 103, 255, 255),
        };

        public static void TintShadow(Image shadow, ref int lastColor)
        {
            lastColor = lastColor < 0
                ? Random.Next(ShadowColors.Length)
                : (lastColor + Random.Next(1, ShadowColors.Length)) % ShadowColors.Length;
            Color tint = ShadowColors[lastColor];
            tint.a = shadow.color.a;
            shadow.color = tint;
        }

        public static Sequence Play(Image shadow, Image profile, RectTransform viewport,
            DictionaryHoverBurst burst, float tilt, float shadowOpacity, bool fromLeft = false)
        {
            var rect = shadow.rectTransform;
            var restingPosition = rect.anchoredPosition;
            var restingRotation = rect.localRotation;
            rect.localRotation = restingRotation * Quaternion.Euler(0f, 0f, fromLeft ? -tilt : tilt);
            rect.anchoredPosition = OffscreenPosition(rect, viewport, fromLeft);

            return DOTween.Sequence().SetUpdate(true)
                .Append(rect.DOAnchorPos(restingPosition, Duration).SetEase(Ease.OutBack, 0.72f))
                .Join(rect.DOLocalRotateQuaternion(restingRotation, Duration).SetEase(Ease.OutCubic))
                .Join(profile.DOFade(1f, 0.25f))
                .Join(DOTween.Sequence()
                    .Append(shadow.DOFade(Mathf.Max(shadowOpacity, 0.78f), 0.14f))
                    .Append(shadow.DOFade(shadowOpacity, 0.3f)))
                .InsertCallback(0.14f, () => burst?.Play());
        }

        public static Vector2 OffscreenPosition(RectTransform rect, RectTransform viewport, bool fromLeft = false)
        {
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, rect);
            float travel = fromLeft ? viewport.rect.xMin - bounds.max.x - Padding : viewport.rect.xMax - bounds.min.x + Padding;
            return rect.anchoredPosition + Vector2.right * travel;
        }
    }
}
