using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.Handlers
{
    public class StatusDescriptionManager : MonoBehaviour
    {
        public static StatusDescriptionManager Instance { get; private set; }
        [SerializeField] private StatusDescriptionPanel panel;
        [SerializeField] private Canvas canvas;
        [SerializeField] private CanvasGroup group;

        private void Awake()
        {
            Instance = this;
        }

        public void ShowDescription(StatusInstance data, Vector2 position)
        {
            panel.Show(data, position);
            canvas.sortingLayerName = "UI";
        }

        public void HideDescription()
        {
            panel.Hide();
            canvas.sortingLayerName = "Default";
        }

        public void EnableRayCast(bool enable)
        {
            group.blocksRaycasts = enable;
        }
        
    }
}