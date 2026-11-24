using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class PassiveDictionaryView : PagedDictionaryView
    {
        [SerializeField] private PassiveDataSO[] entries = Array.Empty<PassiveDataSO>();

        internal IReadOnlyList<PassiveDataSO> Entries => entries;

        protected override AbstractDictionaryData GetDiscoveries(DictionaryManager manager)
        {
            return manager.passiveDictionaryData;
        }

        protected override IEnumerable<(string Name, string Description, Sprite Portrait)> GetEntries(DictionaryManager manager)
        {
            foreach (var passive in entries)
            {
                if (passive != null && !string.IsNullOrWhiteSpace(passive.PassiveName))
                    yield return (passive.PassiveName, passive.Description, passive.Portrait);
            }
        }
    }
}
