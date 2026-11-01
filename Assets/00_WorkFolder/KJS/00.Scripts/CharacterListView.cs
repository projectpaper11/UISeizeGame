using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using EasingCore;
using FancyScrollView;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts
{
    public class CharacterListView : FancyScrollView<PassiveInstance, CharacterListContext>
    {
        [SerializeField] Scroller scroller;
        [SerializeField] GameObject cellPrefab;

        public event Action<PassiveInstance, Vector3> SelectionChanged;

        protected override GameObject CellPrefab => cellPrefab;


        protected override void Initialize()
        {
            base.Initialize();
            Context.onCellClicked = SelectCell;
            scroller.OnValueChanged(UpdatePosition);
            scroller.OnSelectionChanged(UpdateSelection);
        }

        public void SetItems(IList<PassiveInstance> items, int initialIndex = 0)
        {
            if (items == null)
            {
                return;
            }

            UpdateContents(new List<PassiveInstance>(items));
            scroller.SetTotalCount(items.Count);

            if (items.Count == 0)
            {
                return;
            }

            initialIndex = Mathf.Clamp(initialIndex, 0, items.Count - 1);
            scroller.JumpTo(initialIndex);
        }

        public void SelectCell(int index)
        {
            if (index < 0 || index >= ItemsSource.Count || index == Context.selectedIndex)
            {
                return;
            }

            UpdateSelection(index);
            scroller.ScrollTo(index, 0.25f, Ease.OutCubic);
        }

        public void UpdateSelection(int index)
        {
            if (ItemsSource.Count <= 0) return;
            if (Context.selectedIndex == index)
            {
                SelectionChanged?.Invoke(ItemsSource[index], transform.parent.position);
                return;
            }

            Context.selectedIndex = index;
            Refresh();

            SelectionChanged?.Invoke(ItemsSource[index], transform.parent.position);
        }

        public void Open() => Context.OnOpen?.Invoke();
        public void Close() => Context.OnClose?.Invoke();

        public PassiveInstance GetCurrentData()
        {
            if (ItemsSource.Count <= 0) return null;
            return ItemsSource[Context.selectedIndex];
        }
    }
}