using System;
using System.IO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.SeungChun
{
    public struct ClearData
    {
        public int ClearCount;
    }
    public class SeungChunManager : MonoBehaviour
    {
        public string FilePath { get; private set; }
        [SerializeField] private SeungChunViews views;


        private void Awake()
        {
            FilePath = Path.Combine(Application.persistentDataPath, "clearCount.json");
        }

        private void Start()
        {
            Load();
        }

        public void Save(ClearData data)
        {
            string json  = JsonUtility.ToJson(data);
            if (!File.Exists(FilePath))
            {
                return;
            }
            File.WriteAllText(FilePath, json);
        }

        public ClearData Load()
        {
            string json;
            try
            {
                json = File.ReadAllText(FilePath);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Failed to Load : {e.Message}");
                return new ClearData()
                {
                    ClearCount = 0,
                };
            }
        
            return JsonUtility.FromJson<ClearData>(json);
        }

        public void Open()
        {
            views.gameObject.SetActive(true);
        }
    }
}