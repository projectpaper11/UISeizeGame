using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public abstract class PagedDictionaryView : MonoBehaviour
    {
        [SerializeField] private Item[] slots = Array.Empty<Item>();
        [SerializeField] private GameObject itemPanel;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private TextMeshProUGUI pageCounter;
        [SerializeField] private RectTransform movePosition;

        private (string Name, string Description, Sprite Portrait)[] catalogEntries = Array.Empty<(string, string, Sprite)>();
        private AbstractDictionaryData discoveries;
        private int pageIndex;

        protected GameObject ItemPanel => itemPanel;
        public bool IsItemOpen => itemPanel != null && itemPanel.activeSelf;

        private int PageCount => slots.Length == 0 || catalogEntries.Length == 0
            ? 0
            : 1 + (catalogEntries.Length - 1) / slots.Length;

        protected abstract AbstractDictionaryData GetDiscoveries(DictionaryManager manager);
        protected abstract IEnumerable<(string Name, string Description, Sprite Portrait)> GetEntries(DictionaryManager manager);

        protected virtual void OnEnable()
        {
            pageIndex = 0;
            if (previousButton != null)
                previousButton.onClick.AddListener(PreviousPage);
            if (nextButton != null)
                nextButton.onClick.AddListener(NextPage);
            LoadEntries();
        }

        protected virtual void BindSlot(Item slot, int index, (string Name, string Description, Sprite Portrait) entry,
            bool unlocked, GameObject detailPanel)
        {
            if (unlocked)
                slot.Reset(entry.Name, entry.Description, entry.Portrait, detailPanel);
            else
                slot.Reset(entry.Name != null ? "???" : null, null, null, null);
        }

        private void Start()
        {
            LoadEntries();
        }

        private void OnDisable()
        {
            CloseItem();

            if (previousButton != null)
                previousButton.onClick.RemoveListener(PreviousPage);
            if (nextButton != null)
                nextButton.onClick.RemoveListener(NextPage);
            if (discoveries != null)
                discoveries.Discovered -= RefreshPage;
            discoveries = null;
        }

        public void NextPage()
        {
            if (pageIndex + 1 >= PageCount)
                return;

            pageIndex++;
            Seize.Audio.SeizeAudio.Instance?.PlayPageFlip();
            RefreshPage();
        }

        public void PreviousPage()
        {
            if (pageIndex == 0)
                return;

            pageIndex--;
            Seize.Audio.SeizeAudio.Instance?.PlayPageFlip();
            RefreshPage();
        }

        public void CloseItem()
        {
            if (itemPanel == null)
                return;
            if (itemPanel.activeSelf)
                Seize.Audio.SeizeAudio.Instance?.PlayWindowClose();
            itemPanel.SetActive(false);
        }

        private void LoadEntries()
        {
            var manager = DictionaryManager.Instance;
            if (discoveries != null)
                discoveries.Discovered -= RefreshPage;
            discoveries = manager != null ? GetDiscoveries(manager) : null;
            if (discoveries != null)
                discoveries.Discovered += RefreshPage;

            catalogEntries = GetEntries(manager).ToArray();
            RefreshPage();
        }

        private void RefreshPage()
        {
            int firstIndex = pageIndex * slots.Length;

            for (int i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];
                if (slot == null)
                    continue;

                int index = firstIndex + i;
                var entry = index < catalogEntries.Length ? catalogEntries[index] : default;
                bool unlocked = entry.Name != null && discoveries?.Data?.Contains(entry.Name) == true;
                BindSlot(slot, index, entry, unlocked, itemPanel);
            }

            int totalPages = PageCount;
            if (pageCounter != null)
                pageCounter.text = totalPages == 0 ? "0 / 0" : $"{pageIndex + 1} / {totalPages}";

            if (previousButton != null)
                previousButton.interactable = pageIndex > 0;
            if (nextButton != null)
                nextButton.interactable = pageIndex + 1 < totalPages;
        }
    }
}
