using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class TurnEndButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private bool isActive = true;
        private bool currentHover = false;
        private bool isScaled = false;
        public void PassTurnPlayer()
        {
            if (TurnManager.Instance.CurrentTeam == Team.Enemy || TurnManager.Instance.IsBusy || !isActive) return;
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
            if (TurnManager.Instance.CurrentTeam == Team.Enemy || TurnManager.Instance.IsBusy || !isActive) return;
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