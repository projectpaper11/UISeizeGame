using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SO;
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

        private void Start()
        {
            commandHandler.StartCutscene(graph1);
            commandHandler.OnEndCutscene += HandleOnEndCutscene;
        }

        private void HandleOnEndCutscene()
        {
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
            writer.ShowText("대상을 강탈하세요.");
        }
    }
}
