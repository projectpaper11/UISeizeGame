using System;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class DictionaryManager : MonoBehaviour
    {
        public static DictionaryManager Instance { get; private set; }
        public string FilePath { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            FilePath = Path.Combine(Application.persistentDataPath,"dictionary.json");
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        public void Save<T>(T data)
        {
            if (data == null)
            {
                Debug.Log("IsNullValue");
                return;
            }
            
            string saveData = JsonUtility.ToJson(data, true);
            File.WriteAllText(FilePath, saveData);
        }

        public T Load<T>(T data)
        {
            if (!File.Exists(FilePath))
            {
                Debug.Log("IsEmptyFilePath");
                return default(T);
            } 
                
            string json = File.ReadAllText(FilePath);
            T loadedData = JsonUtility.FromJson<T>(json);
            return loadedData;
        }
    }
}
