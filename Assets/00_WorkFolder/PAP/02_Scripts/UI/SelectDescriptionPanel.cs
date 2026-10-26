using System;
using _00_WorkFolder.PAP._02_Scripts.SO;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class SelectDescriptionPanel : MonoBehaviour
    {
        [SerializeField] private RectTransform panel;
        [SerializeField] private TextMeshProUGUI descriptionText;
        public static SelectDescriptionPanel Instance;

        private void Awake()
        {
            Instance = this;
        }

        public void ShowDescription(UnitDataSO data)
        {
            descriptionText.SetText(data.behindDescription);
            panel.DOAnchorPosY(100, 0.3f);
        }

        public void HideDescription()
        {
            panel.DOAnchorPosY(-100, 0.3f);
        }
    }
}