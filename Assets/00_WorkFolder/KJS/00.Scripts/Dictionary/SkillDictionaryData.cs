using System;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [Serializable]
    [CreateAssetMenu(fileName = "SkillDictionaryData", menuName = "SO/SkillDictionaryData", order = 0)]
    public class SkillDictionaryData : AbstractDictionaryData
    {
        protected override string SaveFileName => "SkillDictionary.names.json";
    }
}
