using System;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _00.Scripts.Select
{
    public class FrameSelection : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler , IPointerClickHandler
    {
        private RectTransform _rect;
        private Image _image;
        private Shadow _shadow;
        public event Action OnClicked;
        public event Action OnShownDown;   // 프레임이 다 내려왔을 때
        private bool _canClick = true;
        public bool CanClick
        {
            get => _canClick;
            set => _canClick = value;
        }

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _image = GetComponent<Image>();
            _shadow = GetComponent<Shadow>();
            _shadow.enabled = false;
            
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_canClick)
                return;
            _rect.DOScale(1.08f, 0.2f).SetEase(Ease.OutCubic);
            _rect.DORotate(new Vector3(0f, 0f, 5f), 0.1f);
            _image.DOFade(1f, 0.1f).SetEase(Ease.OutCubic);
            _shadow.enabled = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_canClick)
                return;
            _rect.DOScale(1f, 0.2f).SetEase(Ease.OutCubic);
            _rect.DORotate(new Vector3(0f, 0f, 0f), 0.1f);
            _image.DOFade(0.2f, 0.1f).SetEase(Ease.OutCubic);
            _shadow.enabled = false;
            
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_canClick)
                return;
            _rect.DORotate(new Vector3(0f, 0f, 360f), 0.3f);
             OnClicked?.Invoke();
            _canClick = false;
        }

        public void ShowDownFrame()
        {
            _rect.parent.GetComponent<RectTransform>().DOAnchorPosY(-859f, 0.4f)
                .OnComplete(() => OnShownDown?.Invoke());
        }
    }
}
