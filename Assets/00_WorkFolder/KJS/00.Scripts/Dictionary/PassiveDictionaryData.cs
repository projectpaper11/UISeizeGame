using System;
using System.Collections.Generic;
using System.IO;
using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [Serializable]
    [CreateAssetMenu(fileName = "PassiveDictionaryData", menuName = "SO/PassiveDictionaryData", order = 0)]
    public class PassiveDictionaryData : AbstractDictionaryData<PassiveDataSO>
    {
        public PassiveDictionaryData(string pilePath) : base(pilePath)
        {
            PilePath = Path.Combine(Application.persistentDataPath,"PassiveDictionary.json");
            Data = new List<PassiveDataSO>();
        }
    }
}