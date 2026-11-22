using System;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [Serializable]
    [CreateAssetMenu(fileName = "MonsterDictionaryData", menuName = "SO/MonsterDictionaryData", order = 0)]
    public class MonsterDictionaryData : AbstractDictionaryData
    {
        protected override string SaveFileName => "MonsterDictionary.names.json";
    }
}
