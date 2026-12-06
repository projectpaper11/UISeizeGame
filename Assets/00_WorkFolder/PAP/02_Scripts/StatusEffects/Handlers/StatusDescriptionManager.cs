using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.Handlers
{
    public class StatusDescriptionManager : MonoBehaviour
    {
        public static StatusDescriptionManager Instance { get; private set; }
        [SerializeField] private StatusDescriptionPanel panel;
        [SerializeField] private Canvas canvas;
        [SerializeField] private CanvasGroup group;

        // 설명을 닫으면 씬에 설정된 원래 레이어(Unit)로 돌린다. Default로 내리면 유닛 아래로 깔려 최종 보스 그림에 아이콘이 가려진다
        private int _baseSortingLayerId;

        private void Awake()
        {
            Instance = this;
            _baseSortingLayerId = canvas.sortingLayerID;
        }

        public void ShowDescription(StatusInstance data, Vector2 position)
        {
            panel.Show(data, position);
            canvas.sortingLayerName = "UI";
        }

        public void HideDescription()
        {
            panel.Hide();
            canvas.sortingLayerID = _baseSortingLayerId;
        }

        public void EnableRayCast(bool enable)
        {
            group.blocksRaycasts = enable;
        }
        
    }
}