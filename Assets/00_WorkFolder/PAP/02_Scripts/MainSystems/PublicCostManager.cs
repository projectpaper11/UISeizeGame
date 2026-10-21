using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class PublicCostManager : MonoBehaviour
    {
        public static PublicCostManager Instance { get; private set; }
        
        [SerializeField] private TextMeshProUGUI playerCostText;
        [SerializeField] private TextMeshProUGUI enemyCostText;

        [SerializeField] private TextMeshProUGUI playerDiscostText;
        [SerializeField] private TextMeshProUGUI enemyDiscostText;
        

        private void Awake() => Instance = this;

        private int PlayerCost;
        private int EnemyCost;

        public int GetTeamCost(Team targetTeam)
        {
            switch (targetTeam)
            {
                case Team.Player:
                    return PlayerCost;
                case Team.Enemy:
                    return EnemyCost;
            }
            return 0;
        }

        public void ChangeTeamCost(Team targetTeam, int amount)
        {
            switch (targetTeam)
            {
                case Team.Player:
                    PlayerCost = Mathf.Max(0, PlayerCost + amount);
                    break;
                case Team.Enemy:
                    EnemyCost = Mathf.Max(0, EnemyCost + amount);
                    break;
            }
            
            ChangeCost();
        }

        public void ResetCost(Team targetTeam)
        {
            switch (targetTeam)
            {
                case Team.Player:
                    PlayerCost = 0;
                    break;
                case Team.Enemy:
                    EnemyCost = 0;
                    break;
            }
            
            ChangeCost();
        }

        private void ChangeCost()
        {
            playerCostText.SetText(PlayerCost.ToString());
            enemyCostText.SetText(EnemyCost.ToString());
        }

        public void ShowDiscost(Team targetTeam, int amount)
        {
            if (amount >= 0) return;
            switch (targetTeam)
            {
                case Team.Player:
                    playerDiscostText.DOFade(1f, 0.2f);
                    playerDiscostText.SetText(amount.ToString());
                    break;
                case Team.Enemy:
                    enemyDiscostText.DOFade(1f, 0.2f);
                    enemyDiscostText.SetText(amount.ToString());
                    break;
            }
        }

        public void HideDiscost()
        {
            playerDiscostText.DOFade(0f, 0.2f);
            enemyDiscostText.DOFade(0f, 0.2f);
        }
    }
}