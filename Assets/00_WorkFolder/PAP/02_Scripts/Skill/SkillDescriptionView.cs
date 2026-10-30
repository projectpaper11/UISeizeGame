using _00_WorkFolder.PAP._02_Scripts.SO;
using DG.Tweening;
using Febucci.UI;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill
{
    public class SkillDescriptionView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform descriptionView;
        [SerializeField] private TypewriterByCharacter nameWriter;
        [SerializeField] private TypewriterByCharacter descriptionWriter;
        [SerializeField] private TypewriterByCharacter costWriter;
        [SerializeField] private CanvasGroup group;

        [Header("Values")] 
        [SerializeField] private float openY;
        [SerializeField] private float closeY;

        private Sequence _seq;
        public void ShowSkill(SkillInstance skill)
        {
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.Append(descriptionView.DOAnchorPosY(openY,0.2f).SetEase(Ease.OutExpo));
            _seq.Join(group.DOFade(1f,0.5f).SetEase(Ease.OutExpo));
            nameWriter.ShowText(skill.data.skillName);
            descriptionWriter.ShowText(skill.data.skillDescription);
            string colorHex = "#FFFFFF";
            if (skill.data.Cost < skill.CurrentCost)
            {
                colorHex = "#FF4444";
            }
            costWriter.ShowText($"<color={colorHex}>{skill.CurrentCost.ToString()}</color>");
            
        }

        public void HideSkill()
        {
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.Append(descriptionView.DOAnchorPosY(closeY,0.5f).SetEase(Ease.InExpo));
            _seq.Join(group.DOFade(0f,0.2f).SetEase(Ease.OutExpo));
        }
    }
}