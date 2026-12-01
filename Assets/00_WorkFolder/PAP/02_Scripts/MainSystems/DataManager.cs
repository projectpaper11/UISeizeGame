using System;
using System.IO;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public struct RogueLiteData
    {
        public int ChainPoint;
        public bool[] Nodes;
    }
    public static class DataManager
    {
        public static string FilePath => Path.Combine(Application.persistentDataPath, "RogueLiteDatas.json");

        public static bool TrySave(RogueLiteData data)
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

        public static bool TryLoad(out RogueLiteData data)
        {
            data = new RogueLiteData()
            {
                ChainPoint = 0,
                Nodes = new bool[13],
            };
            try
            {
                data = JsonUtility.FromJson<RogueLiteData>(File.ReadAllText(FilePath));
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
    }
}
