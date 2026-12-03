using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;

namespace _00_WorkFolder.KJS._00.Scripts.SeungChun
{
    public class UpgradeHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public RectTransform rect;
        private Image _image;
        private Tween _tween;
        private UpgradeDescription _description;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            _image = GetComponent<Image>();
            _description = GetComponentInParent<UpgradeDescription>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _description?.Show(this);
            _tween?.Kill();
            _tween = DOTween.Sequence().Append(rect.DORotate(new Vector3(0f, 0f, 180f), 0.3f, RotateMode.FastBeyond360)
                    .SetEase(Ease.OutCubic)).Join(rect.DOScale(1.2f, 0.2f).SetEase(Ease.OutCubic)).SetLink(gameObject);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _description?.Hide(this);
            _tween?.Kill();
            _tween = DOTween.Sequence().Append(rect.DORotate(new Vector3(0f, 0f, 00f), 0.3f, RotateMode.FastBeyond360)
                    .SetEase(Ease.OutCubic)).Join(rect.DOScale(1.0f, 0.2f).SetEase(Ease.OutCubic)).SetLink(gameObject);
        }

        private void OnDisable()
        {
            if (_description != null)
                _description.Hide(this);
        }

        public void SetEnable(bool enable)
        {
            if (_image == null)
                _image = GetComponent<Image>();
            _image.DOColor(enable ? Color.white : Color.black, 0.5f).SetLink(gameObject);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _description.TryEnableNode(this);
        }
    }
}
