using System;
using System.Collections.Generic;
using System.IO;
using _00_WorkFolder.KJS._00.Scripts.Dictionary;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _00_WorkFolder.KJS._00.Scripts.SeungChun
{
    [Serializable]
    public struct ClearData
    {
        public int ClearCount;
    }
    public class SeungChunManager : MonoBehaviour
    {
        public static string FilePath => Path.Combine(Application.persistentDataPath, "clearCount.json");
        [SerializeField] private SeungChunViews views;
        [SerializeField] private DictionaryPaintTransition paintTransition;
        [SerializeField] private CurrentGameDataSO gameData;

        [Header("Tutorial")]
        [SerializeField] private UnitDataSO tutoChar;
        [SerializeField] private UnitDataSO tutoTarget;

        [Header("처음 온 사람에게는 숨길 것 (파편, 노드 초기화, 업그레이드 노드)")]
        [SerializeField] private GameObject[] hideOnFirstVisit;

        public int CurrentLevel { get; private set; }
        private int _maxUnlockedLevel;
        private bool _startingRun;

        private void Awake()
        {
            // 프롤로그를 아직 안 깬 사람에게는 메타 시스템을 숨겨서 "프롤로그"만 눈에 띄게 한다
            bool firstVisit = TryLoad(out ClearData data) && data.ClearCount == 0;
            foreach (GameObject obj in hideOnFirstVisit)
            {
                if (obj != null) obj.SetActive(!firstVisit);
            }
        }

        public static void RecordClear(CurrentGameDataSO gameData)
        {
            if (gameData.HasRecordedClear || !gameData.IsFinalStage || !TryLoad(out ClearData data))
                return;

            if (data.ClearCount < int.MaxValue && data.ClearCount == gameData.AscensionLevel+1)
                data.ClearCount++;

            if (TrySave(data))
                gameData.MarkClearRecorded();
        }

        public static bool TrySave(ClearData data)
        {
            string path = FilePath;
            string temporaryPath = path + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(data));
                if (File.Exists(path))
                    File.Replace(temporaryPath, path, null);
                else
                    File.Move(temporaryPath, path);

                return true;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Failed to save clear count: {exception.Message}");
                return false;
            }
        }

        public static bool TryLoad(out ClearData data)
        {
            data = default;
            try
            {
                data = JsonUtility.FromJson<ClearData>(File.ReadAllText(FilePath));
                data.ClearCount = Mathf.Max(0, data.ClearCount);
                return true;
            }
            catch (FileNotFoundException)
            {
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                return true;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException)
            {
                Debug.LogWarning($"Failed to load clear count: {exception.Message}");
                return false;
            }
        }

        public void Open()
        {
            paintTransition.Open(views.gameObject);
        }

        public void Close()
        {
            paintTransition.Close(views.gameObject);
        }

        public void StartGame(int level)
        {
            MainMenu mainMenu = MainMenu.Instance;
            if (_startingRun || (mainMenu != null && mainMenu.IsFading)) return;

            _startingRun = true;
            if (level == -1)
            {
                gameData.PrepareTutorial();
                mainMenu.FadeLoadScene((int)SceneIndex.Tutorial);
                gameData.PlayerUnitList = new List<UnitDataSO>()
                {
                    tutoChar
                };

                gameData.TargetUnitList = new List<UnitDataSO>()
                {
                    tutoTarget
                };
                return;
            }
            gameData.StartRun(level);


            if (mainMenu != null)
                mainMenu.FadeLoadScene((int)SceneIndex.Select);
            else
                SceneManager.LoadSceneAsync((int)SceneIndex.Select);
        }
    }
}
