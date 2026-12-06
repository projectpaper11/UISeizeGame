using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class PassiveItem : Item
    {
        [SerializeField] private TextMeshProUGUI passiveName;
        [SerializeField] private TextMeshProUGUI passiveDescription;
        [SerializeField] private Image passivePortrait;
        [SerializeField] private Image slotPortrait;

        public override void Reset(string id, string description, Sprite image, GameObject itemPanel)
        {
            base.Reset(id, description, image, itemPanel);

            if (slotPortrait != null)
            {
                slotPortrait.sprite = image;
                slotPortrait.enabled = image != null;
            }
        }

        public override void OpenItem()
        {
            if (itemPanel == null)
                return;

            Seize.Audio.SeizeAudio.Instance?.PlayWindowOpen();
            passiveName.text = Id;
            passiveDescription.text = Description;
            passivePortrait.sprite = Image;
            passivePortrait.enabled = Image != null;
            itemPanel.SetActive(true);
        }
    }
}
