using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class MonsterItem : Item
    {

        [SerializeField] private TextMeshProUGUI monsterName;
        [SerializeField] private TextMeshProUGUI monsterDescription;
        [SerializeField] private Image monsterImage;

        public override void Reset(string id, string description, Sprite image, GameObject itemPanel)
        {
            Id = id;
            Description = description;
            Image = image;
            this.itemPanel = itemPanel;
            RefreshSlotName();

            if (TryGetComponent<Button>(out var button))
                button.interactable = itemPanel != null;
        }

        public override void OpenItem()
        {
            if (itemPanel == null)
                return;

            monsterName.text = Id;
            monsterDescription.text = Description;
            monsterImage.sprite = Image;
            itemPanel.SetActive(true);
        }

       

    }
}
