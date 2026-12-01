using System.Collections.Generic;
using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.SeungChun
{
    public class SeungChunDescription : MonoBehaviour
    {
        [SerializeField] private RectTransform descriptionBar;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private RectTransform[] levels;
        [SerializeField, TextArea] private List<string> descriptions;
        [SerializeField] private SeungChunManager manager;

        private const float Gap = 16f;
        private const float Duration = 0.2f;

        private readonly Vector3[] _cardCorners = new Vector3[4];
        private RectTransform _panel;
        private RectTransform _hoveredLevel;
        private Tween _scaleTween;
        private bool _opensToRight;

        private void Awake()
        {
            _panel = (RectTransform)descriptionBar.parent;
            descriptionBar.gameObject.SetActive(false);
        }

        public void Show(RectTransform level)
        {
            if (!isActiveAndEnabled || level == _hoveredLevel)
                return;

            int index = Array.IndexOf(levels, level);
            if (index < 0 || index >= descriptions.Count)
                return;

            _scaleTween?.Kill();
            _hoveredLevel = level;
            descriptionText.text = descriptions[index];

            Vector3 scale = descriptionBar.localScale;
            scale.x = 0f;
            descriptionBar.localScale = scale;
            PositionBar(chooseSide: true);
            descriptionBar.gameObject.SetActive(true);
            _scaleTween = descriptionBar.DOScaleX(1f, Duration).SetEase(Ease.Linear);
        }

        public void Hide(RectTransform level)
        {
            if (_hoveredLevel != level)
                return;

            _hoveredLevel = null;
            _scaleTween?.Kill();
            _scaleTween = descriptionBar.DOScaleX(0f, Duration).SetEase(Ease.Linear)
                .OnComplete(() => descriptionBar.gameObject.SetActive(false));
        }

        public void StartGame(RectTransform level)
        {
            int index = Array.IndexOf(levels, level) - 1;
            manager.StartGame(index);
        }

        private void LateUpdate()
        {
            if (_hoveredLevel != null)
                PositionBar(chooseSide: false);
        }

        private void OnDisable()
        {
            _scaleTween?.Kill();
            _hoveredLevel = null;
            descriptionBar.gameObject.SetActive(false);
        }

        private void PositionBar(bool chooseSide)
        {
            _hoveredLevel.GetWorldCorners(_cardCorners);
            float cardLeft = float.PositiveInfinity;
            float cardRight = float.NegativeInfinity;
            foreach (Vector3 corner in _cardCorners)
            {
                float x = _panel.InverseTransformPoint(corner).x;
                cardLeft = Mathf.Min(cardLeft, x);
                cardRight = Mathf.Max(cardRight, x);
            }

            Rect panelRect = _panel.rect;
            float width = descriptionBar.rect.width;
            float rightStart = cardRight + Gap;
            float leftStart = cardLeft - Gap;
            float rightSpace = panelRect.xMax - rightStart;
            float leftSpace = leftStart - panelRect.xMin;
            if (chooseSide || (_opensToRight ? rightSpace : leftSpace) < width)
            {
                _opensToRight = rightSpace >= width || rightSpace >= leftSpace;
                descriptionBar.pivot = new Vector2(_opensToRight ? 0f : 1f, 0.5f);
            }

            float xPosition = _opensToRight
                ? Mathf.Min(rightStart, panelRect.xMax - width)
                : Mathf.Max(leftStart, panelRect.xMin + width);
            Vector3 center = _hoveredLevel.TransformPoint(_hoveredLevel.rect.center);
            float yPosition = _panel.InverseTransformPoint(center).y;
            descriptionBar.localPosition = new Vector3(xPosition, yPosition, 0f);
        }
    }
}
