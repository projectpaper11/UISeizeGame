using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class DetailDescriptionFrame : MonoBehaviour
    {
        [SerializeField] private PassiveDescriptionClick clickDescription;
        [SerializeField] private StatusEffectDescriptionList statusList;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private Image profile;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;

        public void EnableDescription()
        {
            clickDescription.OnLinkClicked += HandleLinkClicked;
        }

        public void DisableDescription()
        {
            clickDescription.OnLinkClicked -= HandleLinkClicked;
            HidePanel();
        }

        private void ShowPanel(AbstractStatusSO data)
        {
            Vector3 mousePos = Camera.main!.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;
            transform.position = mousePos + new Vector3(-0.25f,0.25f,0);
            profile.sprite = data.EffectIcon;
            nameText.SetText(data.EffectName);
            descriptionText.SetText(data.DefaultDescription());
            group.DOFade(1f, 0.1f);
        }

        private void HidePanel()
        {
            group.DOFade(0f, 0.1f);
        }
        
        private void HandleLinkClicked(string linkId, string text)
        {
            if (linkId == null && text == null)
            {
                HidePanel();
                return;
            }
            
            AbstractStatusSO data = null;
            foreach (StatusEffectDict dict in statusList.StatusEffectDictionary)
            {
                if (dict.Key == linkId)
                {
                    data = dict.Effect;
                    break;
                }
            }
            if (data == null) return;
            
            ShowPanel(data);
        }
    }
}