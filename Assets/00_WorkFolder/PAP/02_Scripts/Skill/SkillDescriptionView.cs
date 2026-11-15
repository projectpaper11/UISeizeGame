using System;
using _00_WorkFolder.PAP._02_Scripts.SO;
using DG.Tweening;
using Febucci.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.Skill
{
    public class SkillDescriptionView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform descriptionView;
        [SerializeField] private TextMeshProUGUI nameWriter;
        [SerializeField] private TextMeshProUGUI descriptionWriter;
        [SerializeField] private TextMeshProUGUI costWriter;
        [SerializeField] private Image cooldownTimer;
        [SerializeField] private TextMeshProUGUI cooldownWriter;
        [SerializeField] private CanvasGroup group;

        [Header("Values")] 
        [SerializeField] private float openY;
        [SerializeField] private float closeY;

        private Sequence _seq;

        private void Awake()
        {
            descriptionView.localScale = Vector3.zero;
        }

        private void OnDestroy()
        {
            _seq?.Kill();
        }

        public void ShowSkill(SkillInstance skill)
        {
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.Append(descriptionView.DOAnchorPosY(openY,1f).SetEase(Ease.OutExpo));
            _seq.Join(group.DOFade(1f,1f).SetEase(Ease.OutExpo));
            _seq.Join(descriptionView.DOScale(new Vector3(1,1,1),1f)).SetEase(Ease.OutExpo);
            nameWriter.SetText(skill.data.skillName);
            descriptionWriter.SetText(skill.data.skillDescription);
            string colorHex = "#FFFFFF";
            if (skill.data.Cost < skill.CurrentCost)
            {
                colorHex = "#FF4444";
            }
            costWriter.SetText($"<color={colorHex}>{skill.CurrentCost.ToString()}</color>");

            if (skill.data.skillCooldown <= 0)
            {
                cooldownTimer.color = Color.clear;
                cooldownWriter.SetText("");
            }
            else
            {
                cooldownTimer.color = Color.white;
                if (skill.OnCooldown())
                {
                    cooldownWriter.color = Color.red;
                    cooldownWriter.SetText(skill.cooldownLeft.ToString());
                }
                else
                {
                    cooldownWriter.color = Color.white;
                    cooldownWriter.SetText(skill.data.skillCooldown.ToString());
                }
            }
            
        }

        public void HideSkill()
        {
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.AppendInterval(0.2f);
            _seq.Append(descriptionView.DOAnchorPosY(closeY,0.5f).SetEase(Ease.InSine));
            _seq.Join(group.DOFade(0f,0.5f).SetEase(Ease.InSine));
            _seq.Join(descriptionView.DOScale(new Vector3(0,0,0),0.5f)).SetEase(Ease.OutSine);
        }
    }
}