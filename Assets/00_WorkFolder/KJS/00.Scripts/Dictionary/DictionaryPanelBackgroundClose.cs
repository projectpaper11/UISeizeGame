using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public sealed class DictionaryPanelBackgroundClose : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private PagedDictionaryView dictionary;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left ||
                eventData.pointerPressRaycast.gameObject != gameObject ||
                eventData.pointerCurrentRaycast.gameObject != gameObject)
                return;

            if (dictionary != null)
                dictionary.CloseItem();
        }
    }
}
