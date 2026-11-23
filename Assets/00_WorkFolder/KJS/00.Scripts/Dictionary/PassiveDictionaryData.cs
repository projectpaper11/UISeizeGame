using System;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [Serializable]
    [CreateAssetMenu(fileName = "PassiveDictionaryData", menuName = "SO/PassiveDictionaryData", order = 0)]
    public class PassiveDictionaryData : AbstractDictionaryData
    {
        protected override string SaveFileName => "PassiveDictionary.names.json";
    }
}
