using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;


namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class UIHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private RectTransform rectTransform;
        [SerializeField] private float scale = 1.2f;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Seize.Audio.SeizeAudio.Instance?.PlayUiHover();
            rectTransform.DOScale(scale, 0.2f).SetEase(Ease.OutCubic);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            rectTransform.DOScale(1f, 0.2f).SetEase(Ease.OutCubic);
        }
    }
}
