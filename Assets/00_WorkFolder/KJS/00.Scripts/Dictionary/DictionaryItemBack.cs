using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    // 도감 뒤로 가기 버튼: 항목 패널(스킬 영상)이 열려 있으면 그 패널만 닫는다
    public sealed class DictionaryItemBack : MonoBehaviour, IPointerClickHandler
    {
        internal PagedDictionaryView view;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && view != null && view.IsItemOpen)
                view.CloseItem();
        }
    }
}
