using System;
using System.Collections.Generic;
using System.IO;
using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [Serializable]
    [CreateAssetMenu(fileName = "MonsterDictionaryData", menuName = "SO/MonsterDictionaryData", order = 0)]
    public class MonsterDictionaryData : AbstractDictionaryData<UnitDataSO>
    {
        public MonsterDictionaryData(string pilePath) : base(pilePath)
        {
            PilePath = Path.Combine(Application.persistentDataPath,"MonsterDictionary.json");
            Data = new List<UnitDataSO>();
        }
    }
}