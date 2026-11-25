using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SO;
using TMPro;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class SkillDictionaryView : PagedDictionaryView
    {
        [SerializeField] private SkillDataSO[] entries = Array.Empty<SkillDataSO>();
        internal IReadOnlyList<SkillDataSO> Entries => entries;
        [SerializeField] private TextMeshProUGUI previewName;
        [SerializeField] private TextMeshProUGUI previewCost;
        [SerializeField] private TextMeshProUGUI previewCooldown;
        [SerializeField] private TextMeshProUGUI previewDescription;

        private SkillItem hoveredSlot;

        protected override void OnEnable()
        {
            if (previewCooldown == null)
                previewCooldown = Array.Find(GetComponentsInChildren<TextMeshProUGUI>(true),
                    text => string.Equals(text.gameObject.name, "SkillCooltime", StringComparison.OrdinalIgnoreCase));

            hoveredSlot = null;
            SetPreview(null);
            base.OnEnable();
        }

        internal void ShowPreview(SkillItem slot, string skillName)
        {
            if (previewName == null && previewCost == null && previewCooldown == null && previewDescription == null)
                return;

            hoveredSlot = slot;
            var skill = skillName != null? Array.Find(entries, entry => entry != null && entry.skillName == skillName): null;
            SetPreview(skill);
        }

        internal void ClearPreview(SkillItem slot)
        {
            if (hoveredSlot != slot)
                return;

            hoveredSlot = null;
            SetPreview(null);
        }

        private void SetPreview(SkillDataSO skill)
        {
            if (previewName != null)
                previewName.text = skill != null ? skill.skillName : string.Empty;
            if (previewCost != null)
                previewCost.text = skill != null ? $"Cost {skill.Cost}" : string.Empty;
            if (previewCooldown != null)
                previewCooldown.text = skill != null ? $"Cooldown {skill.skillCooldown}" : string.Empty;
            if (previewDescription != null)
                previewDescription.text = skill != null ? skill.skillDescription ?? string.Empty : string.Empty;
        }

        protected override AbstractDictionaryData GetDiscoveries(DictionaryManager manager)
        {
            return manager.skillDictionaryData;
        }

        protected override IEnumerable<(string Name, string Description, Sprite Portrait)> GetEntries(DictionaryManager manager)
        {
            foreach (var skill in entries)
            {
                if (skill != null && !string.IsNullOrWhiteSpace(skill.skillName))
                    yield return (skill.skillName, skill.skillDescription, null);
            }
        }
    }
}
