using Unity.Mathematics;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class UIRotateOnHover : MonoBehaviour, IPointerEnterHandler , IPointerExitHandler
    {

        RectTransform rect;
        Vector3 originRotation;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            originRotation = new Vector3(rect.rotation.x, rect.rotation.y, 0);
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            rect.DORotate(new Vector3(rect.rotation.x, rect.rotation.y,20), 0.2f).SetEase(Ease.OutCubic);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            rect.DORotate(new Vector3(rect.rotation.x, rect.rotation.y, 0), 0.2f).SetEase(Ease.OutCubic);
        }

        private void OnDisable()
        {
            rect.DOKill();
            rect.localEulerAngles = originRotation;
        }

    }
}
