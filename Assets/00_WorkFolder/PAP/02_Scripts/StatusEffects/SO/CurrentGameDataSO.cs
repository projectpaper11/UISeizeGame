using System.Collections.Generic;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [CreateAssetMenu(fileName = "Current Game data", menuName = "SO/Main/CurrentGameDataSO", order = 0)]
    public class CurrentGameDataSO : ScriptableObject
    {
        public List<UnitDataSO> TargetUnitList;
        public List<UnitDataSO> PlayerUnitList;
        public int CurrentLevel;
        public int CurrentStage;
        public BalanceDataSO Balance;

        private static readonly (int level, bool boss)[] Stages =
        {
            (1, false), (1, false), (1, false),
            (2, true),
            (2, false), (2, false), (2, false),
            (3, true),
            (3, false), (3, false),
            (4, true),
        };

        public bool IsBossStage => Stages[Mathf.Clamp(CurrentStage, 0, Stages.Length - 1)].boss;

        public void ResetRun()
        {
            CurrentStage = 0;
            CurrentLevel = Stages[0].level;
        }

        public void AdvanceStage()
        {
            CurrentStage = Mathf.Min(CurrentStage + 1, Stages.Length - 1);
            CurrentLevel = Stages[CurrentStage].level;
        }
    }
}