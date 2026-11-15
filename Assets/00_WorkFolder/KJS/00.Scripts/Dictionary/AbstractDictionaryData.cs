using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public abstract class AbstractDictionaryData<T> : ScriptableObject
    {
        [SerializeField]public List<T> Data;
        public string PilePath { get; set; }
        
        protected AbstractDictionaryData(string pilePath)
        {
            PilePath = pilePath;
        }
        
        public bool TryDiscover(T id)
        {
            if (Data.Contains(id))
                return false;

            Data.Add(id);
            return true;
        }
    }
}