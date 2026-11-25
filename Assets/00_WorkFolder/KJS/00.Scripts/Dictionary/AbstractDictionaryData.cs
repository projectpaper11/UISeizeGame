using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public abstract class AbstractDictionaryData : ScriptableObject
    {
        [SerializeField] public List<string> Data = new List<string>();
        public event Action Discovered;

        protected abstract string SaveFileName { get; }
        public string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);
        
        public bool TryDiscover(string assetName)
        {
            if (string.IsNullOrWhiteSpace(assetName))
                return false;

            Data ??= new List<string>();
            if (Data.Contains(assetName))
                return false;

            Data.Add(assetName);
            Discovered?.Invoke();
            return true;
        }
    }
}
