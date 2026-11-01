using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class TurnEndButton : MonoBehaviour
    {
        private bool isActive = true;
        public void PassTurnPlayer()
        {
            if (TurnManager.Instance.CurrentTeam == Team.Enemy || TurnManager.Instance.IsBusy || !isActive) return;
            TurnManager.Instance.EndTurn();
            CooldownAsync().Forget();
        }

        private async UniTaskVoid CooldownAsync()
        {
            isActive = false;
            await UniTask.Delay(1000);
            isActive = true;
        }
    }
}