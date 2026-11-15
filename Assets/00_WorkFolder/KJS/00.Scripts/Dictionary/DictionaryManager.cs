using System;
using System.Diagnostics;
using System.IO;
using _00_WorkFolder.PAP._02_Scripts.SO;
using Unity.VisualScripting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class DictionaryManager : MonoBehaviour
    {
        public static DictionaryManager Instance { get; private set; }
        
        [SerializeField]private RectTransform dictionary;
        
        [Header("Monster")]
        public MonsterDictionaryData monsterDictionaryData;
        
        [Header("Passive")]
        public PassiveDictionaryData passiveDictionaryData;
        
        [Header("Skill")]
        public SkillDictionaryData skillDictionaryData;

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
            
            if (monsterDictionaryData == null)
                monsterDictionaryData = ScriptableObject.CreateInstance<MonsterDictionaryData>();
            
            if (passiveDictionaryData == null)
                passiveDictionaryData = ScriptableObject.CreateInstance<PassiveDictionaryData>();
            
            if (skillDictionaryData == null)
                skillDictionaryData = ScriptableObject.CreateInstance<SkillDictionaryData>();
            
            
            monsterDictionaryData = Load(monsterDictionaryData);
            passiveDictionaryData = Load(passiveDictionaryData);
            skillDictionaryData = Load(skillDictionaryData);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        #region System
        public void Save<T>(T data) where T : ScriptableObject
        {
            if (data == null)
            {
                Debug.Log("IsNullValue");
                return;
            }
            string path = GetPilePath(data);

            if (string.IsNullOrWhiteSpace(path))
            {
                Debug.LogWarning("도감 저장 경로를 찾을 수 없습니다.");
                return;
            }
            
            string saveData = JsonUtility.ToJson(data, true);
            
            File.WriteAllText(path, saveData);
        }

        public T Load<T>(T data) where T : ScriptableObject
        {
            string path = GetPilePath(data);
            
            if (!File.Exists(path))
            {
                Debug.Log("IsEmptyFilePath");
                return data;
            }

            string json = File.ReadAllText(path);

            JsonUtility.FromJsonOverwrite(json,data);

            return data;
        }
        
        private string GetPilePath(ScriptableObject data)
        {
            switch (data)
            {
                case MonsterDictionaryData monster:
                    return monster.PilePath;
                case PassiveDictionaryData passive:
                    return passive.PilePath;
                case SkillDictionaryData skill:
                    return skill.PilePath;
                default:
                    return null;
            }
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
