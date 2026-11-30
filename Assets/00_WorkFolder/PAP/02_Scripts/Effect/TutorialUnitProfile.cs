using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using UnityEngine.EventSystems;
using Cysharp.Threading.Tasks;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public class TutorialUnitProfile : UnitProfile, ISeizable, ISeizeHighlightTarget, IPointerClickHandler, IMonoSeize
    {
        public Transform HighlightRoot => transform;
        private RectTransform rect;
        private Unit.Unit _targetUnit;

        private void Awake()
        {
            GameObject uiObj = new GameObject("NewUI", typeof(RectTransform));
            rect = uiObj.GetComponent<RectTransform>();
            rect.position = transform.position;

            SeizeHighlight.Register(this);
        }

        private void Start()
        {
            _targetUnit = TurnManager.Instance.GetUnits(Team.Enemy,true)[0];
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
            WaitSeizeAsync().Forget();

        }

        private async UniTaskVoid WaitSeizeAsync()
        {
            await UniTask.Delay(1000);
            SeizeMainManager.Instance.SeizeMotion = false;
            MainMenu.Instance.FadeLoadScene((int)SceneIndex.Tutorial2);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            SelectSeize();
        }

        public int MaxCount()
        {
            return 0;
        }

        public void SelectSeize()
        {
            if (SeizeMainManager.Instance.CurrentEnable)
                SeizeMainManager.Instance.FireChainEffect(rect, 1, this, _targetUnit, this).Forget();
        }

        public void HoverEffect()
        {
        }

        public void UnHoverEffect()
        {
        }

        public void Pull(Unit.Unit target, Unit.Unit sender)
        {
        }

        public void Connect(Unit.Unit target, Unit.Unit sender)
        {
        }
    }
}
