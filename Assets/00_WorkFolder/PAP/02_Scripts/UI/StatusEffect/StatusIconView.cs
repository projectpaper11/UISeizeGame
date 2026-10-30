using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.Handlers;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Febucci.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect
{
    public class StatusIconView : MonoSeize, IPointerClickHandler
    {
        [SerializeField] private Image profile;
        [SerializeField] private TextMeshProUGUI stackText;
        private StatusInstance _inst;
        private Tween _shakeTween;
        private Vector3 _originPos;

        public void Initialize(StatusInstance inst)
        {
            _inst = inst;
            profile.sprite = _inst.Data.EffectIcon;
            OpenAnimation();
            chainCount = 1;
            _rectTrm = GetComponent<RectTransform>();
            _seizable = inst;
            _targetUnit = inst.owner;
        }

        private void OnDestroy()
        {
            if (_shakeTween != null)
                _shakeTween.Kill();
        }

        private void OpenAnimation()
        {
            
        }

        public void UpdateStack()
        {
            stackText.SetText(_inst.Stacks.ToString());
        }

        public void RemoveView()
        {
            Destroy(gameObject);
            // profile.DOFade(0f, 0.15f).OnComplete(() => Destroy(gameObject));
            // stackText.StartDisappearingText();
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            StatusDescriptionManager.Instance.ShowDescription(_inst,transform.position);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            StatusDescriptionManager.Instance.HideDescription();
        }

        public override void HoverEffect()
        {
            base.HoverEffect();
            if (_inst.owner.CurrentTeam == Team.Player) return;
            _shakeTween = _rectTrm.DOShakeAnchorPos(1f,2f, 30, 90f, false,false).SetLoops(-1, LoopType.Restart);
            _originPos = transform.position;
            
        }

        public override void UnHoverEffect()
        {
            base.UnHoverEffect();
            if (_inst.owner.CurrentTeam == Team.Player) return;
            if (_shakeTween != null)
                _shakeTween.Kill();
            transform.position = _originPos;
        }

        public override void SelectSeize()
        {
            if (_inst.owner.CurrentTeam == Team.Player) return;
            if (SeizeMainManager.Instance.CurrentEnable)
                SeizeMainManager.Instance.FireChainEffect(_rectTrm, chainCount, _seizable,_targetUnit, this, SeizeType.statusEffect).Forget();        }
        

        public void OnPointerClick(PointerEventData eventData)
        {
            SelectSeize();
        }

        public override void Pull(Unit.Unit target, Unit.Unit sender)
        {
            base.Pull(target, sender);

            WaitPull(target, sender).Forget();
        }

        private async UniTaskVoid WaitPull(Unit.Unit target, Unit.Unit sender)
        {
            await UniTask.Delay(Random.Range(300,600));
            SeizeMainManager.Instance.SeizeMotion = false;
            SequenceManager.Instance.UnitViews[target].StatusFrameView.Refresh(target.StatusInstances);
            SequenceManager.Instance.UnitViews[sender].StatusFrameView.Refresh(sender.StatusInstances);        
        }
    }
}