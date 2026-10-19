using System;
using System.Collections.Generic;
using EasingCore;
using FancyScrollView;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class FocusScrollView : FancyScrollView<ItemData, Context>
    {
        [SerializeField] Scroller scroller;
        [SerializeField] GameObject cellPrefab;
        [SerializeField] float scrollDuration = 0.35f;

        public event Action<int> OnSelectionChanged;

        protected override GameObject CellPrefab => cellPrefab;

        protected override void Initialize()
        {
            base.Initialize();

            Context.OnCellClicked = SelectCell;
            scroller.OnValueChanged(UpdatePosition);
            scroller.OnSelectionChanged(UpdateSelection); // 드래그 후 스냅된 셀
        }

        void UpdateSelection(int index)
        {
            if (Context.SelectedIndex == index) return;

            Context.SelectedIndex = index;
            Refresh(); // 셀 색상 갱신
            OnSelectionChanged?.Invoke(index);
        }

        public void UpdateData(IList<ItemData> items)
        {
            UpdateContents(items);
            scroller.SetTotalCount(items.Count);
        }

        public void SelectCell(int index)
        {
            if (index < 0 || index >= ItemsSource.Count || index == Context.SelectedIndex) return;

            UpdateSelection(index);
            scroller.ScrollTo(index, scrollDuration, Ease.OutCubic);
        }
    }
}