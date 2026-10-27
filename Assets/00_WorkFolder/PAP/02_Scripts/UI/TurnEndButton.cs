using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class TurnEndButton : MonoBehaviour
    {
        public void PassTurnPlayer()
        {
            if (TurnManager.Instance.CurrentTeam == Team.Enemy || TurnManager.Instance.IsBusy) return;
            TurnManager.Instance.EndTurn();
        }
    }
}