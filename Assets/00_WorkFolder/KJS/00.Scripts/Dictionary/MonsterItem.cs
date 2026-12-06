using _00_WorkFolder.PAP._02_Scripts.SO;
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
        [SerializeField] private Image enemyImage;

        private UnitDataSO monster;
        private Material silhouetteMaterial;

        internal void BindMonster(UnitDataSO entry, Sprite portrait, bool unlocked)
        {
            monster = unlocked ? entry : null;
            if (enemyImage == null)
                return;

            if (silhouetteMaterial == null)
                silhouetteMaterial = enemyImage.material;

            enemyImage.sprite = portrait;
            enemyImage.material = unlocked ? null : silhouetteMaterial;
            enemyImage.color = unlocked ? Color.white : Color.black;
            enemyImage.enabled = portrait != null;
        }

        public override void OpenItem()
        {
            if (itemPanel == null)
                return;

            Seize.Audio.SeizeAudio.Instance?.PlayWindowOpen();
            if (monster != null && itemPanel.TryGetComponent<MonsterPanelView>(out var panel))
            {
                panel.Show(monster, Image);
                return;
            }

            if (monsterName != null)
                monsterName.text = Id;
            if (monsterDescription != null)
                monsterDescription.text = Description;
            if (monsterImage != null)
                monsterImage.sprite = Image;
            itemPanel.SetActive(true);
        }

    }
}
