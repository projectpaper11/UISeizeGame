using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public sealed class DictionaryPanelReveal : MonoBehaviour
    {
        [SerializeField] private Graphic[] elements = Array.Empty<Graphic>();

        private (Vector2 Position, float Opacity)[] resting;
        private Sequence motion;

        private void Awake()
        {
            resting = new (Vector2, float)[elements.Length];
            for (int i = 0; i < elements.Length; i++)
            {
                var element = elements[i];
                if (element != null)
                    resting[i] = (element.rectTransform.anchoredPosition, element.color.a);
            }
        }

        private void OnEnable()
        {
            motion = DOTween.Sequence().SetUpdate(true).OnKill(() => motion = null);
            for (int i = 0; i < elements.Length; i++)
            {
                var element = elements[i];
                if (element != null && element.isActiveAndEnabled)
                    Insert(motion, element, resting[i].Position, i, resting[i].Opacity);
            }
        }

        private void OnDisable()
        {
            motion?.Kill();
            for (int i = 0; i < elements.Length; i++)
            {
                var element = elements[i];
                if (element == null)
                    continue;

                element.rectTransform.anchoredPosition = resting[i].Position;
                SetOpacity(element, resting[i].Opacity);
            }
        }

        internal static void Insert(Sequence sequence, Graphic element, Vector2 position, int order, float opacity = 1f)
        {
            SetOpacity(element, 0f);
            element.rectTransform.anchoredPosition = position + Vector2.up * 34f;
            float delay = 0.04f + order * 0.055f;
            sequence.Insert(delay, element.rectTransform.DOAnchorPos(position, 0.22f).SetEase(Ease.OutCubic))
                .Insert(delay, element.DOFade(opacity, 0.18f));
        }

        private static void SetOpacity(Graphic element, float opacity)
        {
            var color = element.color;
            color.a = opacity;
            element.color = color;
        }
    }
}
