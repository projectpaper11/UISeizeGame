using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class DamageUI : MonoSeize, IPointerClickHandler
    {
        public void Initialize(Unit.Unit unit)
        {
            _targetUnit = unit;
        }

        protected override void Awake()
        {
            base.Awake();
            chainCount = 1;
        }

        public override void HoverEffect()
        {
            base.HoverEffect();
            if (!CanSeizeNow()) return; 
            StartHoverShake(transform, () =>
                transform.DOShakePosition(1f,0.025f, 30, 90f, false,false).SetLoops(-1, LoopType.Restart));
        }

        public override void UnHoverEffect()
        {
            base.UnHoverEffect();
            StopHoverShake();
        }

        public override bool CanSeizeNow() => base.CanSeizeNow() && !_targetUnit.DamageSeized;

        public override void SelectSeize()
        {
            if (SeizeMainManager.Instance.CurrentEnable)
                SeizeMainManager.Instance.FireChainEffect(_rectTrm, chainCount, _seizable,_targetUnit, this, SeizeType.damage).Forget();
        }

        public override void Pull(Unit.Unit target, Unit.Unit sender)
        {
            base.Pull(target, sender);
            WaitPull(target).Forget();
        }

        private async UniTaskVoid WaitPull(Unit.Unit target)
        {
            await UniTask.Delay(600);
            SeizeMainManager.Instance.SeizeMotion = false;
            SequenceManager.Instance.UnitViews[target].DrawDamage(target.Damage);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            SelectSeize();
        }
    }
}