using _00_WorkFolder.KJS._00.Scripts;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class PassiveHoverSelector : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private CharacterListView listView; 
        public void OnPointerEnter(PointerEventData eventData)
        {
            PassiveInstance data = listView.GetCurrentData();
            if (data == null) return;
            PassiveDescriptionManager.Instance.DetailPanel.Show(data, transform.parent.position);
            PassiveDescriptionManager.Instance.DetailPanel.Open(transform.parent.position);
        }
    }
}