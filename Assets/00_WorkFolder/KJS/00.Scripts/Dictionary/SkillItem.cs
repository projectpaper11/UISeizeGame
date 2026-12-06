using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class SkillItem : Item, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private TextMeshProUGUI skillName;
        [SerializeField] private TextMeshProUGUI skillDescription;

        private SkillDictionaryView dictionaryView;
        private bool isHovered;

        private void Awake()
        {
            dictionaryView = GetComponentInParent<SkillDictionaryView>();

            // 슬롯 클릭 시 Skill Panel(영상) 열기 — 씬에서 버튼 onClick이 비어 있어도 동작하도록
            if (TryGetComponent<Button>(out var button))
            {
                button.onClick.RemoveListener(OpenItem);
                button.onClick.AddListener(OpenItem);
            }
        }

        public override void Reset(string id, string description, Sprite image, GameObject itemPanel)
        {
            base.Reset(id, description, image, itemPanel);
            if (isHovered)
                RefreshPreview();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isHovered = true;
            RefreshPreview();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ClearHover();
        }

        private void OnDisable()
        {
            ClearHover();
        }

        private void RefreshPreview()
        {
            if (dictionaryView != null)
                dictionaryView.ShowPreview(this, itemPanel != null ? Id : null);
        }

        private void ClearHover()
        {
            isHovered = false;
            if (dictionaryView != null)
                dictionaryView.ClearPreview(this);
        }

        public override void OpenItem()
        {
            if (itemPanel == null)
                return;

            Seize.Audio.SeizeAudio.Instance?.PlayWindowOpen();
            skillName.text = Id;
            skillDescription.text = Description;
            itemPanel.SetActive(true);
            if (dictionaryView != null)
                dictionaryView.ShowVideo(this, Id);
        }
    }
}
