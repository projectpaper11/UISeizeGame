using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.SeizeSystem
{
    public interface IMonoSeize
    {
        int MaxCount();
        void SelectSeize();
        void HoverEffect();
        void UnHoverEffect();
        void Pull(Unit.Unit target, Unit.Unit sender);
        void Connect(Unit.Unit target, Unit.Unit sender);
    }

    public class MonoSeize : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IMonoSeize
    {
        protected ISeizable _seizable;
        protected Unit.Unit _targetUnit;
        protected RectTransform _rectTrm;
        protected int chainCount = 5;

        public virtual int MaxCount()
        {
            return 0;
        }

        protected virtual void Awake()
        {
            _rectTrm = GetComponent<RectTransform>();
        }
        
        public virtual void OnPointerEnter(PointerEventData eventData)
        {
            if (SeizeMainManager.Instance.CurrentEnable && !_targetUnit.IsDead)
                HoverEffect();
        }

        public virtual void OnPointerExit(PointerEventData eventData)
        {
            if (SeizeMainManager.Instance.CurrentEnable && !_targetUnit.IsDead)
                UnHoverEffect();
        }

        public virtual void SelectSeize()
        {
            if (SeizeMainManager.Instance.CurrentEnable)
                SeizeMainManager.Instance.FireChainEffect(_rectTrm, chainCount, _seizable,_targetUnit, this).Forget();
        }

        public virtual void HoverEffect()
        {
            SeizeMainManager.Instance.SetLastSeize(this);
        }

        public virtual void UnHoverEffect()
        {
            SeizeMainManager.Instance.SetLastSeize(this);
        }

        public virtual void Pull(Unit.Unit target, Unit.Unit sender)
        {
        }

        public virtual void Connect(Unit.Unit target, Unit.Unit sender)
        {
            
        }
    }
}