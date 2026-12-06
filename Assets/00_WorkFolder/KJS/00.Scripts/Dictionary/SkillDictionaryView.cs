using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SO;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class SkillDictionaryView : PagedDictionaryView
    {
        [SerializeField] private SkillDataSO[] entries = Array.Empty<SkillDataSO>();
        internal IReadOnlyList<SkillDataSO> Entries => entries;
        [SerializeField] private TextMeshProUGUI previewName;
        [SerializeField] private TextMeshProUGUI previewCost;
        [SerializeField] private TextMeshProUGUI previewCooldown;
        [SerializeField] private GameObject previewCostBadge;
        [SerializeField] private GameObject previewCooldownBadge;
        [SerializeField] private TextMeshProUGUI previewDescription;

        [Serializable]
        public struct SkillClip
        {
            public SkillDataSO skill;
            public VideoClip clip;
        }

        [Header("스킬 사용 영상 (슬롯 클릭 시 Skill Panel 가운데에서 재생)")]
        [SerializeField] private SkillVideoPreview videoPreview;
        [SerializeField] private SkillClip[] skillClips = Array.Empty<SkillClip>();

        private SkillItem hoveredSlot;
        private SkillItem pinnedSlot;

        protected override void OnEnable()
        {
            hoveredSlot = null;
            pinnedSlot = null;
            SetPreview(null);
            base.OnEnable();
        }

        internal void ShowPreview(SkillItem slot, string skillName)
        {
            if (pinnedSlot != null)
                return;
            if (previewName == null && previewCost == null && previewCooldown == null && previewDescription == null)
                return;

            hoveredSlot = slot;
            var skill = skillName != null? Array.Find(entries, entry => entry != null && entry.skillName == skillName): null;
            SetPreview(skill);
        }

        internal void ClearPreview(SkillItem slot)
        {
            if (pinnedSlot != null || hoveredSlot != slot)
                return;

            hoveredSlot = null;
            SetPreview(null);
        }

        // 영상 패널이 열려 있는 동안 아래 설명(이름/코스트/쿨다운/설명)을 클릭한 스킬로 고정
        private void Update()
        {
            if (pinnedSlot == null || (ItemPanel != null && ItemPanel.activeInHierarchy))
                return;

            pinnedSlot = null;
            hoveredSlot = null;
            SetPreview(null);
        }

        internal void ShowVideo(SkillItem slot, string skillName)
        {
            pinnedSlot = null;
            ShowPreview(slot, skillName);
            pinnedSlot = slot;

            if (videoPreview == null)
                return;

            VideoClip clip = null;
            foreach (var entry in skillClips)
            {
                if (entry.skill != null && entry.clip != null && entry.skill.skillName == skillName)
                {
                    clip = entry.clip;
                    break;
                }
            }
            videoPreview.Play(clip);
        }

        private void SetPreview(SkillDataSO skill)
        {
            bool showCooldown = skill != null && skill.skillCooldown > 0;
            if (previewName != null)
                previewName.text = skill != null ? skill.skillName : string.Empty;
            if (previewCost != null)
                previewCost.text = skill != null ? skill.Cost.ToString() : string.Empty;
            if (previewCooldown != null)
                previewCooldown.text = showCooldown ? skill.skillCooldown.ToString() : string.Empty;
            if (previewCostBadge != null)
                previewCostBadge.SetActive(skill != null);
            if (previewCooldownBadge != null)
                previewCooldownBadge.SetActive(showCooldown);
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
