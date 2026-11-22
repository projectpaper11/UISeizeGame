using System;
using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class SkillDictionaryView : PagedDictionaryView
    {
        [SerializeField] private SkillDataSO[] entries = Array.Empty<SkillDataSO>();

        protected override AbstractDictionaryData GetDiscoveries(DictionaryManager manager)
        {
            return manager.skillDictionaryData;
        }

        protected override (string Name, string Description, Sprite Portrait) FindEntry(string savedName)
        {
            var skill = Array.Find(entries, entry => entry != null && entry.skillName == savedName);
            return skill != null ? (skill.skillName, skill.skillDescription, null) : default;
        }
    }
}
