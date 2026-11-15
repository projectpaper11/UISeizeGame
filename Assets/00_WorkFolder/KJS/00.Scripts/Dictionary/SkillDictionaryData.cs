using System;
using System.Collections.Generic;
using System.IO;
using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [Serializable]
    [CreateAssetMenu(fileName = "SkillDictionaryData", menuName = "SO/SkillDictionaryData", order = 0)]
    public class SkillDictionaryData : AbstractDictionaryData<SkillDataSO>
    {
        public SkillDictionaryData(string pilePath) : base(pilePath)
        {
            PilePath = Path.Combine(Application.persistentDataPath,"SkillDictionary.json");
            Data = new List<SkillDataSO>();
        }

        
    }
}