using UnityEngine;
using UnityEngine.UI;


namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class DictionaryView : MonoBehaviour
    {
        [SerializeField] private Image[] slots;
        [SerializeField] private Sprite emptySlot;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;

        private int pageIndex;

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
                Sprite portrait = null;
                if (monsterIndex < monsters.Count)
                {
                    var monster = monsters[monsterIndex];
                    if (monster != null && monster.profile != null)
                        portrait = monster.profile.PortraitSprite;
                }

                slots[i].sprite = portrait != null ? portrait : emptySlot;
            }

            previousButton.interactable = pageIndex > 0;
            nextButton.interactable = firstIndex + slots.Length < monsters.Count;
        }
    }
}
