using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using Febucci.UI;
using MainSystems.ScriptSystem.Graph;
using MainSystems.WriteSystem;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Tutorials
{
    public class TutorialMain : MonoBehaviour
    {
        [SerializeField] private CutsceneCommandHandler commandHandler;

        [Header("Cutscenes")]
        [SerializeField] private CutsceneGraph graph1;
        [SerializeField] private TypewriterByCharacter writer;
        [SerializeField] private CurrentGameDataSO gameData;
        [SerializeField] private UnitDataSO unitData;
        [SerializeField] private UnitDataSO targetData;
        [SerializeField] private GameObject publicCostHud;

        private bool _introFinished;
        private bool _seizeEnabled;

        private void Start()
        {
            commandHandler.OnEndCutscene += HandleOnEndCutscene;
            commandHandler.StartCutscene(graph1);
        }

        private void OnDestroy() => commandHandler.OnEndCutscene -= HandleOnEndCutscene;

        private void Update()
        {
            if (!_introFinished || !SeizeMainManager.Instance) return;
            bool enabled = SeizeMainManager.Instance.CurrentEnable;
            if (_seizeEnabled == enabled) return;
            if (!enabled && !SeizeMainManager.Instance.CanInteract()) return;

            _seizeEnabled = enabled;
            ShowGoal();
        }

        private void ShowGoal() => writer.ShowText(_seizeEnabled
            ? "강조된 대상을 클릭하세요."
            : "왼쪽의 ‘강탈’ 버튼을 누르세요.");

        private void HandleOnEndCutscene()
        {
            commandHandler.OnEndCutscene -= HandleOnEndCutscene;
            gameData.PlayerUnitList = new List<UnitDataSO>()
            {
                unitData
            };
            unitData.health = 5;
            unitData.damage = 5;
            
            unitData.skillDatas = new List<SkillDataSO>();

            gameData.TargetUnitList = new List<UnitDataSO>()
            {
                targetData
            };
            if (publicCostHud)
                publicCostHud.SetActive(true);
            _introFinished = true;
            ShowGoal();
        }
    }
}
