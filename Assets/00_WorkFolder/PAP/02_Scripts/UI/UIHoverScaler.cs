using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class UIHoverScaler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private float upScale = 1.1f;
        [SerializeField] private float duration = 0.3f;
        public void OnPointerEnter(PointerEventData eventData)
        {
            transform.DOScale(upScale, duration).SetEase(Ease.OutCubic);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            transform.DOScale(Vector3.one, duration).SetEase(Ease.InCubic);
            
        }
    }
}