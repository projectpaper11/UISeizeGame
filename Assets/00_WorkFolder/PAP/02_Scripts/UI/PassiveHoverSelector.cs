using _00_WorkFolder.KJS._00.Scripts;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class PassiveHoverSelector : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private CharacterDetailPanel detailPanel;

        public void OnPointerEnter(PointerEventData eventData)
        {
            detailPanel.Open();
        }
    }
}