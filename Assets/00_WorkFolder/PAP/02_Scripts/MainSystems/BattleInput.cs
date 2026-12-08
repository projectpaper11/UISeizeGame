using UnityEngine;
using UnityEngine.InputSystem;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public static class BattleInput
    {
        public const string MapName = "Battle";
        public const string EndTurn = "EndTurn";
        public const string NextUnit = "NextUnit";
        public static readonly string[] Skills = { "Skill1", "Skill2", "Skill3", "Skill4" };

        private const string SaveKey = "KeyBindings_Battle";

        public static InputActionMap Map => InputSystem.actions?.FindActionMap(MapName);

        private static bool _loaded;
        internal static bool TutorialGuideOpen { get; set; }

        public static InputAction Find(string actionName)
        {
            if (!_loaded) Load();
            return Map?.FindAction(actionName);
        }

        public static bool WasPressed(string actionName)
        {
            if (TutorialGuideOpen) return false;
            InputAction action = Find(actionName);
            return action != null && action.WasPressedThisFrame();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetLoaded()
        {
            _loaded = false;
            TutorialGuideOpen = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Load()
        {
            InputActionMap map = Map;
            if (map == null) return;
            _loaded = true;
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (!string.IsNullOrEmpty(json)) map.LoadBindingOverridesFromJson(json);
            map.Enable();
        }

        public static void Save()
        {
            InputActionMap map = Map;
            if (map == null) return;
            PlayerPrefs.SetString(SaveKey, map.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            Map?.RemoveAllBindingOverrides();
            PlayerPrefs.DeleteKey(SaveKey);
        }
    }
}
