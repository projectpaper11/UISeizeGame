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
        [SerializeField] private float rightOffsetX = -6.5f; 
        [SerializeField] private float leftOffsetX = -12.5f; 
        private PassiveInstance _inst;
        private bool _isOpen;
        private readonly Vector3[] _corners = new Vector3[4];
        public bool IsEnable = true;

        private void Awake()
        {
            group.blocksRaycasts = false;
        }

        private void Place(Vector3 pos)
        {
            transform.position = pos + new Vector3(rightOffsetX, 0, 0);

            ((RectTransform)transform).GetWorldCorners(_corners);
            float screenRight = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0.5f, 0f)).x;
            if (_corners[2].x > screenRight)
                transform.position = pos + new Vector3(leftOffsetX, 0, 0);
        }

        public void Show(PassiveInstance inst, Vector3 pos)
        {
            if (!IsEnable) return;
            Place(pos);

            if (_inst == inst) return;

            _inst = inst;
            nameText.ShowText(inst.data.PassiveName);
            descriptionText.ShowText(inst.data.Description);

            bool hasPortrait = inst.data.Portrait != null;
            
            portraitImage.enabled = hasPortrait;
            portraitImage.sprite = inst.data.Portrait;
            descriptionFrame.HidePanel();
        }

        public void Open(Vector3 pos)
        {
            if (!IsEnable) return;
            if (_inst == null) return;
            Place(pos);

            if (_isOpen) return;
            _isOpen = true;

            group.DOKill();
            Sequence seq = DOTween.Sequence();
            seq.Append(group.DOFade(1f, 0.2f).SetEase(Ease.OutExpo));
            seq.Play();
            group.blocksRaycasts = true;
            nameText.StartShowingText();
            descriptionText.StartShowingText();
            descriptionFrame.EnableDescription();
        }

        public void Close()
        {
            if (!IsEnable) return;
            _isOpen = false;
            group.DOKill();
            group.DOFade(0f, 0.2f).SetEase(Ease.OutExpo);
            group.blocksRaycasts = false;
            descriptionFrame.DisableDescription();
        }
        
        
    }
}