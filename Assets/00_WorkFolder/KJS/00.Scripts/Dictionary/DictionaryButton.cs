using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public  class DictionaryButton : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler
    {
        [SerializeField] private Image image;
        [SerializeField] private RectTransform dictionary;
        private RectTransform rect;

        public void OnPointerEnter(PointerEventData eventData)
        {
            image.DOFade(1f, 0.1f);
            rect.DOScale(1.05f, 0.1f);
        }

        public void Open()
        {
            dictionary.gameObject.SetActive(true);
        }

        public void Close()
        {
            dictionary.gameObject.SetActive(false);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            image.DOFade(0f, 0.1f);
            rect.DOScale(1f, 0.1f);
        }

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
        }
    }
}
