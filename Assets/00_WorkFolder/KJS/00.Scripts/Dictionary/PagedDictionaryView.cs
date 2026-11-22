using System;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public abstract class PagedDictionaryView : MonoBehaviour
    {
        [SerializeField] private Item[] slots = Array.Empty<Item>();
        [SerializeField] private GameObject itemPanel;

        private int pageIndex;

        protected abstract AbstractDictionaryData GetDiscoveries(DictionaryManager manager);
        protected abstract (string Name, string Description, Sprite Portrait) FindEntry(string savedName);

        protected virtual void OnEnable()
        {
            pageIndex = 0;
            RefreshPage();
        }

        private void Start()
        {
            RefreshPage();
        }

        public void NextPage()
        {
            var discoveries = GetDiscoveriesForView();
            if (slots.Length == 0 || (pageIndex + 1) * slots.Length >= (discoveries?.Data?.Count ?? 0))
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

        public void CloseItem()
        {
            if (itemPanel != null)
                itemPanel.SetActive(false);
        }

        private AbstractDictionaryData GetDiscoveriesForView()
        {
            var manager = DictionaryManager.Instance;
            return manager != null ? GetDiscoveries(manager) : null;
        }

        private void RefreshPage()
        {
            var discoveries = GetDiscoveriesForView()?.Data;
            int count = discoveries?.Count ?? 0;
            int firstIndex = pageIndex * slots.Length;

            for (int i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];
                if (slot == null)
                    continue;

                int index = firstIndex + i;
                var entry = index < count ? FindEntry(discoveries[index]) : default;
                slot.Reset(entry.Name, entry.Description, entry.Portrait, entry.Name != null ? itemPanel : null);
            }
        }
    }
}
