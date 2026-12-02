using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class DictionaryManager : MonoBehaviour
    {
        public static DictionaryManager Instance { get; private set; }
        
        [SerializeField]private RectTransform dictionary;

        [Header("Monster")]
        public MonsterDictionaryData monsterDictionaryData;
        public MonsterDictionaryCatalog monsterCatalog;


        [Header("Passive")]
        public PassiveDictionaryData passiveDictionaryData;

        [Header("Skill")]
        public SkillDictionaryData skillDictionaryData;


        [Header("UI")]
        [SerializeField] private RectTransform title;
        [SerializeField] private RectTransform bar;
        
        private void OnEnable()
        {
            
        }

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

            monsterCatalog = Resources.Load<MonsterDictionaryCatalog>("MonsterDictionaryCatalog");

            if (monsterDictionaryData == null)
                monsterDictionaryData = ScriptableObject.CreateInstance<MonsterDictionaryData>();
            
            if (passiveDictionaryData == null)
                passiveDictionaryData = ScriptableObject.CreateInstance<PassiveDictionaryData>();
            
            if (skillDictionaryData == null)
                skillDictionaryData = ScriptableObject.CreateInstance<SkillDictionaryData>();
            
            
            Load(monsterDictionaryData);
            Load(passiveDictionaryData);
            Load(skillDictionaryData);

            if (passiveDictionaryData.Data.Remove("체력"))
                passiveDictionaryData.TryDiscover("체력 II");
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
            Save(monsterDictionaryData);
            Save(passiveDictionaryData);
            Save(skillDictionaryData);
        }
        
        #region System
        public void Save(AbstractDictionaryData data)
        {
            if (data == null)
                return;

            string path = data.SavePath;
            try
            {
                File.WriteAllText(path, JsonUtility.ToJson(data, true));
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"도감을 저장할 수 없습니다 ({path}). {ex.Message}", this);
                return;
            }
            
            Debug.Log($"Data Saved : {data}");
        }

        private void Load(AbstractDictionaryData data)
        {
            string path = data.SavePath;
            if (File.Exists(path))
            {
                try
                {
                    JsonUtility.FromJsonOverwrite(File.ReadAllText(path), data);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"도감을 불러올 수 없습니다 ({path}). {ex.Message}", this);
                }
            }

            data.Data ??= new List<string>();
            
        }

        #endregion
        
        #region UI
        
        public void OpenDictionary()
        {
            dictionary.gameObject.SetActive(true);
        }
        
        public void CloseDictionary()
        {
            dictionary.gameObject.SetActive(false);
        }
        
        #endregion
    }
}
