using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.SO;

namespace Seize.Audio.Editor
{
    public static class SeizeAudioValidation
    {
        [MenuItem("Seize/Validate Audio Setup")]
        public static void Run()
        {
            try
            {
                var config = Resources.Load<SeizeAudioConfig>("SeizeAudioConfig");
                Require(config, "Audio config missing");
                Require(config.sfxGroup && config.sfxGroup.name.Equals("Sfx", StringComparison.OrdinalIgnoreCase), "SFX group missing");
                Require(config.bgmGroup && config.bgmGroup.name.Equals("Bgm", StringComparison.OrdinalIgnoreCase), "BGM group missing");
                Require(config.mainMenuMusic && config.mainMenuMusic.length > 10, "Menu music missing or sample only");
                Require(config.defeatLoop && config.defeatLoop.length > 1, "Defeat loop missing");
                Require(config.victory, "Victory audio missing");
                string report = "Audio validation passed\n" +
                    $"Menu: {config.mainMenuMusic.name} ({config.mainMenuMusic.length:F2}s)\n" +
                    $"Defeat loop: {config.defeatLoop.length:F2}s\n" +
                    $"Victory: {config.victory.length:F2}s\n" +
                    "Skill audio is serialized directly inside HitEffects MMF Players. No click audio binding.\n";
                Debug.Log(report);
                File.WriteAllText(Path.Combine(Application.dataPath, "../Logs/SeizeAudioValidation.txt"), report);
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                if (Application.isBatchMode) EditorApplication.Exit(2);
                else throw;
            }
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
