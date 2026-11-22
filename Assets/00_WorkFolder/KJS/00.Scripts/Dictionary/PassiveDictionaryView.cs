using System;
using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class PassiveDictionaryView : PagedDictionaryView
    {
        [SerializeField] private PassiveDataSO[] entries = Array.Empty<PassiveDataSO>();

        protected override AbstractDictionaryData GetDiscoveries(DictionaryManager manager)
        {
            return manager.passiveDictionaryData;
        }

        protected override (string Name, string Description, Sprite Portrait) FindEntry(string savedName)
        {
            var passive = Array.Find(entries, entry => entry != null && entry.PassiveName == savedName);
            return passive != null ? (passive.PassiveName, passive.Description, passive.Portrait) : default;
        }
    }
}
