using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.UI;
using DG.Tweening;
using Febucci.UI;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts
{
    public class CharacterDetailPanel : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] Image portraitImage;
        [SerializeField] TypewriterByCharacter nameText;
        [SerializeField] TypewriterByCharacter descriptionText;
        [SerializeField] private DetailDescriptionFrame descriptionFrame;
        private PassiveInstance _inst;
        
        public void Show(PassiveInstance inst)
        {
            _inst = inst;
            nameText.ShowText(inst.data.PassiveName);
            descriptionText.ShowText(inst.data.Description);

            bool hasPortrait = inst.data.Portrait != null;
            
            portraitImage.enabled = hasPortrait;
            portraitImage.sprite = inst.data.Portrait;
            descriptionFrame.HidePanel();
        }

        public void Open()
        {
            if (_inst == null) return;
            Sequence seq = DOTween.Sequence();
            seq.Append(group.DOFade(1f, 0.2f).SetEase(Ease.OutExpo));
            seq.Play();
            nameText.StartShowingText();
            descriptionText.StartShowingText();
            descriptionFrame.EnableDescription();
        }

        public void Close()
        {
            group.DOFade(0f, 0.2f).SetEase(Ease.OutExpo);
            descriptionFrame.DisableDescription();
        }
        
        
    }
}