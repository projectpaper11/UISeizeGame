using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.SeungChun
{
    public class ItemHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public RectTransform rect;
        private Image _image;
        private Tween _tween;
        private SeungChunDescription _description;

        // Color는 0~1 범위다. 예전 값 (255, 245, 124)는 흰색으로 잘려서 색이 안 바뀌었다
        private static readonly Color HoverColor = new Color(1f, 245f / 255f, 124f / 255f);

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            _image = GetComponent<Image>();
            _description = GetComponentInParent<SeungChunDescription>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _description?.Show(rect);
            _tween?.Kill();
            _tween = DOTween.Sequence().Append(rect.DORotate(new Vector3(0f, 0f, 180f), 0.3f, RotateMode.FastBeyond360)
                    .SetEase(Ease.OutCubic)).Join(rect.DOScale(1.2f, 0.2f).SetEase(Ease.OutCubic))
                .Join(_image.DOColor(HoverColor, 0.2f).SetEase(Ease.OutCubic)).SetLink(gameObject);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _description?.Hide(rect);
            _tween?.Kill();
            _tween = DOTween.Sequence().Append(rect.DORotate(new Vector3(0f, 0f, 00f), 0.3f, RotateMode.FastBeyond360)
                    .SetEase(Ease.OutCubic)).Join(rect.DOScale(1.0f, 0.2f).SetEase(Ease.OutCubic))
                .Join(_image.DOColor(Color.white, 0.2f).SetEase(Ease.OutCubic)).SetLink(gameObject);
        }

        private void OnDisable()
        {
            if (_description != null)
                _description.Hide(rect);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _description.StartGame(rect);
        }
    }
}
