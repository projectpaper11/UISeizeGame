using UnityEngine;
using UnityEngine.UI;


namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class DictionaryView : MonoBehaviour
    {
        [SerializeField] private MonsterItem[] slots;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private GameObject itemPanel;

        private int pageIndex;
        private MonsterDictionaryCatalog monsterCatalog;

        private void Awake()
        {
            monsterCatalog = Resources.Load<MonsterDictionaryCatalog>("MonsterDictionaryCatalog");
        }

        private void OnEnable()
        {
            pageIndex = 0;
            RefreshPage();
        }

        public void NextPage()
        {
            var monsters = DictionaryManager.Instance.monsterDictionaryData.Data;

            if ((pageIndex + 1) * slots.Length >= monsters.Count)
                return;

            pageIndex++;
            RefreshPage();
        }

        public void PreviousPage()
        {
            if (pageIndex == 0)
                return;

            pageIndex--;
            RefreshPage();
        }

        private void RefreshPage()
        {
            var monsters = DictionaryManager.Instance.monsterDictionaryData.Data;
            int firstIndex = pageIndex * slots.Length;

            for (int i = 0; i < slots.Length; i++)
            {
                int monsterIndex = firstIndex + i;
                var monster = monsterIndex < monsters.Count && monsterCatalog != null
                    ? monsterCatalog.FindByName(monsters[monsterIndex])
                    : null;

                if (monster == null)
                {
                    slots[i].Reset(null, null, null, null);
                    continue;
                }

                var portrait = monster.profile != null ? monster.profile.PortraitSprite : null;
                slots[i].Reset(monster.unitName, monster.behindDescription, portrait, itemPanel);
            }

            previousButton.interactable = pageIndex > 0;
            nextButton.interactable = firstIndex + slots.Length < monsters.Count;
        }
        
        public void CloseItem()
        {
            itemPanel.SetActive(false);
        }
        
        
    }
}
