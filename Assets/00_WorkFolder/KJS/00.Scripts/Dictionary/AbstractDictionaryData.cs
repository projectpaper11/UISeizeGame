using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public abstract class AbstractDictionaryData<T> : ScriptableObject
    {
        public List<T> Data { get; set; }
        public string PilePath { get; set; }
        protected AbstractDictionaryData(string pilePath)
        {
            PilePath = pilePath;
        }
        
    }
}