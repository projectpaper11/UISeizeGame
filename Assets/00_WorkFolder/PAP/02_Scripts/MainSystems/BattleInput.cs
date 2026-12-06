using UnityEngine;
using UnityEngine.InputSystem;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    /// <summary>
    /// 전투 단축키. InputSystem_Actions 에셋의 "Battle" 액션 맵을 쓴다.
    /// 설정창에서 바꾼 키는 PlayerPrefs에 저장하고 게임 시작 때 불러온다.
    /// </summary>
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

        // 도메인 리로드를 끈 경우에도 플레이할 때마다 다시 불러오게 한다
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
