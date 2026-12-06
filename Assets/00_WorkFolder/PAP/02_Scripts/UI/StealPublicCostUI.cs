using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class StealPublicCostUI : MonoSeize, IPointerClickHandler
    {
        protected override void Awake()
        {
            base.Awake();
            chainCount = 1;
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            if (SeizeMainManager.Instance.CurrentEnable && CanSeizeNow())
                HoverEffect();
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            if (SeizeMainManager.Instance.CurrentEnable)
                UnHoverEffect();
        }

        public override void HoverEffect()
        {
            base.HoverEffect();
            StartHoverShake(_rectTrm, () =>
                _rectTrm.DOShakeAnchorPos(1f,2f, 30, 90f, false,false).SetLoops(-1, LoopType.Restart));
        }

        public override void UnHoverEffect()
        {
            base.UnHoverEffect();
            StopHoverShake();
        }

        public override bool CanSeizeNow() => PublicCostManager.Instance.GetTeamCost(Team.Enemy) > 0;

        public override void SelectSeize()
        {
            if (SeizeMainManager.Instance.CurrentEnable)
                SeizeMainManager.Instance.FireChainEffect(_rectTrm, chainCount, _seizable,_targetUnit, this, SeizeType.cost).Forget();
        }

        public override void Pull(Unit.Unit target, Unit.Unit sender)
        {
            base.Pull(target, sender);
            WaitPull().Forget();
        }

        private async UniTaskVoid WaitPull()
        {
            await UniTask.Delay(600);
            SeizeMainManager.Instance.SeizeMotion = false;
            PublicCostManager.Instance.ChangeTeamCost(Team.Player, PublicCostManager.Instance.GetTeamCost(Team.Enemy));
            PublicCostManager.Instance.ResetCost(Team.Enemy);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            SelectSeize();
        }
    }
}
