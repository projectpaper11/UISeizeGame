using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.Handlers;
using Febucci.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect
{
    public class StatusIconView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image profile;
        [SerializeField] private TypewriterByCharacter stackText;
        private StatusInstance _inst;

        public void Initialize(StatusInstance inst)
        {
            _inst = inst;
            profile.sprite = _inst.Data.EffectIcon;
            OpenAnimation();
        }

        private void OpenAnimation()
        {
            
        }

        public void UpdateStack()
        {
            stackText.ShowText(_inst.Stacks.ToString());
        }

        public void RemoveView()
        {
            Destroy(gameObject);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            StatusDescriptionManager.Instance.ShowDescription(_inst,transform.position);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            StatusDescriptionManager.Instance.HideDescription();
        }
    }
}