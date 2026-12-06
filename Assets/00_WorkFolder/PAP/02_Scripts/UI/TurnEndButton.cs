using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Tutorials;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class TurnEndButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private TutorialMain2 tutorial;

        private bool isActive = true;
        private bool CanPass => isActive && TurnManager.Instance.CurrentTeam != Team.Enemy &&
            !TurnManager.Instance.IsBusy && (!tutorial || (tutorial.CanStartTurn && !BattleInput.TutorialGuideOpen));
        private bool currentHover = false;
        private bool isScaled = false;
        public void PassTurnPlayer()
        {
            if (!CanPass) return;
            transform.DOScale(1.0f, 0.2f);
            isScaled = false;
            TurnManager.Instance.EndTurn();
            CooldownAsync().Forget();
        }

        private async UniTaskVoid CooldownAsync()
        {
            isActive = false;
            await UniTask.Delay(1000);
            isActive = true;
        }


        private void Update()
        {
            if (!CanPass) return;
            if (!OpenUI.IsOpen && !KeyBindController.IsRebinding && BattleInput.WasPressed(BattleInput.EndTurn))
            {
                PassTurnPlayer();
                return;
            }
            if (!isScaled && currentHover)
            {
                transform.DOScale(1.1f, 0.2f);
                isScaled = true;
            }
            else if (isScaled && !currentHover)
            {
                transform.DOScale(1.0f, 0.2f);
                isScaled = false;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            currentHover = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            currentHover = false;
        }
    }
}