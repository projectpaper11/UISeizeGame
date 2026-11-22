using TMPro;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class SkillItem : Item
    {
        [SerializeField] private TextMeshProUGUI skillName;
        [SerializeField] private TextMeshProUGUI skillDescription;

        public override void Reset(string id, string description, Sprite image, GameObject itemPanel)
        {
            Id = id;
            Description = description;
            this.itemPanel = itemPanel;
            RefreshSlotName();
        }

        public override void OpenItem()
        {
            if (itemPanel == null)
                return;

            skillName.text = Id;
            skillDescription.text = Description;
            itemPanel.SetActive(true);
        }
    }
}
