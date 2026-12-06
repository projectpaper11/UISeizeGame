using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.Handlers;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect
{
    public class StatusFrameView : MonoBehaviour
    {
        [SerializeField] private StatusIconView iconView;
        [SerializeField] private Transform targetTrm;
        private readonly Dictionary<StatusInstance, StatusIconView> _icons = new();
        private Unit.Unit _unit;

        public void Initialize(Unit.Unit unit)
        {
            _unit = unit;
        }

        public void Refresh(List<StatusInstance> instances)
        {
            // 유닛이 죽거나 정리되어 틀이 파괴된 뒤에도 대기 중인 갱신이 들어올 수 있다
            if (!this) return;

            StatusDescriptionManager.Instance.HideDescription();
            foreach (StatusInstance inst in instances)
            {
                if (!_icons.TryGetValue(inst, out StatusIconView view) || !view)
                {
                    view = Instantiate(iconView, targetTrm);
                    view.Initialize(inst);
                    _icons[inst] = view;
                }
                view.UpdateStack();
            }

            foreach (StatusInstance inst in _icons.Keys.ToList())
            {
                if (!instances.Contains(inst))
                {
                    if (_icons[inst]) _icons[inst].RemoveView();
                    _icons.Remove(inst);
                }
            }
        }
    }
}