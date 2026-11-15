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
        public void PassTurnPlayer()
        {
            if (TurnManager.Instance.CurrentTeam == Team.Enemy || TurnManager.Instance.IsBusy || !isActive) return;
            OnPointerExit(null);
            TurnManager.Instance.EndTurn();
            CooldownAsync().Forget();
        }
        
        private async UniTaskVoid CooldownAsync()
        {
            isActive = false;
            await UniTask.Delay(1000);
            isActive = true;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (TurnManager.Instance.CurrentTeam == Team.Enemy || TurnManager.Instance.IsBusy || !isActive) return;
            transform.DOScale(1.1f, 0.2f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (TurnManager.Instance.CurrentTeam == Team.Enemy || TurnManager.Instance.IsBusy || !isActive) return;
            transform.DOScale(1.0f, 0.2f);
        }
    }
}