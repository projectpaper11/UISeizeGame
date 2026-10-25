using _00_WorkFolder.KJS._00.Scripts;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class PassiveHoverSelector : MonoBehaviour, IPointerEnterHandler
    {

        public void OnPointerEnter(PointerEventData eventData)
        {
            PassiveDescriptionManager.Instance.DetailPanel.Open(transform.parent.position);
        }
    }
}