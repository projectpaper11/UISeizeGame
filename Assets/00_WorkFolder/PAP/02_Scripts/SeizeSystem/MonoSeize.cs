using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using DG.Tweening;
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

    public class MonoSeize : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IMonoSeize, ISeizeHighlightTarget
    {
        protected ISeizable _seizable;
        protected Unit.Unit _targetUnit;
        protected RectTransform _rectTrm;
        protected int chainCount = 5;

        private static readonly HashSet<MonoSeize> HoverShaking = new HashSet<MonoSeize>();
        private Tween _hoverShake;
        private Transform _hoverShakeTrm;
        private Vector3 _hoverShakeOrigin;

        protected void StartHoverShake(Transform trm, Func<Tween> shake)
        {
            if (_hoverShakeTrm != null) return;
            _hoverShakeTrm = trm;
            _hoverShakeOrigin = trm.localPosition;
            _hoverShake = shake().SetLink(trm.gameObject);
            HoverShaking.Add(this);
        }

        protected bool StopHoverShake()
        {
            HoverShaking.Remove(this);
            if (_hoverShakeTrm == null) return false;
            _hoverShake?.Kill();
            _hoverShake = null;
            _hoverShakeTrm.localPosition = _hoverShakeOrigin;
            _hoverShakeTrm = null;
            return true;
        }

        public static void StopAllHoverShakes()
        {
            HoverShaking.RemoveWhere(s => s == null);
            foreach (MonoSeize seize in new List<MonoSeize>(HoverShaking))
            {
                seize.UnHoverEffect();
                seize.StopHoverShake();
            }
        }

        public virtual int MaxCount()
        {
            return 0;
        }

        protected virtual void Awake()
        {
            _rectTrm = GetComponent<RectTransform>();
        }

        protected virtual void OnEnable() => SeizeHighlight.Register(this);
        protected virtual void OnDisable() => SeizeHighlight.Unregister(this);

        public virtual Transform HighlightRoot => transform;

        public virtual Rect ChainHitRect(RectTransform toTrm) => toTrm.rect;

        public virtual bool CanSeizeNow() =>
            _targetUnit != null && !_targetUnit.IsDead && _targetUnit.CurrentTeam != Team.Player;
        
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