using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class PublicCostManager : MonoBehaviour
    {
        public static PublicCostManager Instance { get; private set; }
        
        [SerializeField] private TextMeshProUGUI playerCostText;
        [SerializeField] private TextMeshProUGUI enemyCostText;

        [SerializeField] private TextMeshProUGUI playerDiscostText;
        [SerializeField] private TextMeshProUGUI enemyDiscostText;
        [SerializeField] private Image playerCostFrame;
        [SerializeField] private Image enemyCostFrame;
        

        private Color playerFrameColor;
        private Color enemyFrameColor;
        private static readonly Color SpendColor = new(1f, 0.24f, 0.27f);

        private void Awake()
        {
            Instance = this;
            playerFrameColor = playerCostFrame.color;
            enemyFrameColor = enemyCostFrame.color;
        }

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
            int beforePlayerCost = PlayerCost;
            int beforeEnemyCost = EnemyCost;
            switch (targetTeam)
            {
                case Team.Player:
                    PlayerCost = Mathf.Max(0, PlayerCost + amount);
                    break;
                case Team.Enemy:
                    EnemyCost = Mathf.Max(0, EnemyCost + amount);
                    break;
            }
            
            ChangeCost(beforePlayerCost, beforeEnemyCost);
        }

        public void ResetCost(Team targetTeam)
        {
            int beforePlayerCost = PlayerCost;
            int beforeEnemyCost = EnemyCost;
            switch (targetTeam)
            {
                case Team.Player:
                    PlayerCost = 0;
                    break;
                case Team.Enemy:
                    EnemyCost = 0;
                    break;
            }
            
            ChangeCost(beforePlayerCost, beforeEnemyCost);
        }

        private void ChangeCost(int beforePlayerCost, int beforeEnemyCost)
        {
            if (beforePlayerCost != PlayerCost)
            {
                playerCostText.SetText(PlayerCost.ToString());
                playerCostFrame.transform.DORotate(playerCostFrame.transform.eulerAngles + new Vector3(0, 0, 90), 0.5f, RotateMode.FastBeyond360)
                    .SetEase(Ease.InCubic);
            }

            if (beforeEnemyCost != EnemyCost)
            {
                enemyCostText.SetText(EnemyCost.ToString());
                enemyCostFrame.transform.DORotate(enemyCostFrame.transform.eulerAngles + new Vector3(0,0,90),0.5f,RotateMode.FastBeyond360)
                    .SetEase(Ease.InCubic);
            }
        }

        public void ShowDiscost(Team targetTeam, int amount)
        {
            if (amount >= 0 || targetTeam is not (Team.Player or Team.Enemy)) return;
            var text = targetTeam == Team.Player ? playerDiscostText : enemyDiscostText;
            var frame = targetTeam == Team.Player ? playerCostFrame : enemyCostFrame;
            text.DOKill();
            frame.DOKill();
            text.SetText(amount.ToString());
            text.DOColor(SpendColor, 0.12f);
            frame.DOColor(SpendColor, 0.12f);
        }

        public void HideDiscost()
        {
            RestoreCost(playerDiscostText, playerCostFrame, playerFrameColor);
            RestoreCost(enemyDiscostText, enemyCostFrame, enemyFrameColor);
        }

        private static void RestoreCost(TextMeshProUGUI text, Image frame, Color color)
        {
            text.DOKill();
            frame.DOKill();
            text.DOFade(0f, 0.12f);
            frame.DOColor(color, 0.12f);
        }
    }
}
