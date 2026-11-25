using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.Handlers
{
    public class StatusDescriptionPanel : MonoBehaviour
    {
        [SerializeField] private Image profile;
        [SerializeField] private TextMeshProUGUI nameWriter;
        [SerializeField] private TextMeshProUGUI descriptionWriter;
        [SerializeField] private CanvasGroup group;
        RectTransform _rect;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
        }

        public void Show(StatusInstance data, Vector2 position)
        {
            _rect.position = position + new Vector2(-0.25f,0.5f);
            group.DOFade(1f, 0.2f);
            profile.sprite = data.Data.EffectIcon;
            nameWriter.SetText($"{data.Data.EffectName} {data.Stacks.ToString()}");
            string description = data.Data.GetDescription(data);
            if (data.Data.ShowMaxStackInDescription)
                description += $"\n최대:{data.Data.MaxStack}";

            descriptionWriter.SetText(description);
        }

        public void Hide()
        {
            group.DOFade(0f, 0.2f);
        }
    }
}