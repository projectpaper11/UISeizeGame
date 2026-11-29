using DG.Tweening;
using UnityEngine;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using UnityEngine.EventSystems;
using Cysharp.Threading.Tasks;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public class TutorialUnitProfile : UnitProfile, ISeizable, ISeizeHighlightTarget, IPointerClickHandler
    {
        public Transform HighlightRoot => transform;
        private RectTransform rect;

        private void Awake()
        {
            GameObject uiObj = new GameObject("NewUI", typeof(RectTransform));
            rect = uiObj.GetComponent<RectTransform>();
            rect.position = transform.position;

            SeizeHighlight.Register(this);
        }

        public void Attach(Unit.Unit unit)
        {
        }

        public bool CanSeizeNow()
        {
            return true;
        }

        public void Detach(Unit.Unit unit)
        {
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (SeizeMainManager.Instance.CurrentEnable)
                SeizeMainManager.Instance.FireChainEffect(rect, 1, this, null, null).Forget();
        }
    }
}
