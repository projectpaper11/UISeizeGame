using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [CreateAssetMenu(fileName = "Current Game data", menuName = "SO/Main/CurrentGameDataSO", order = 0)]
    public class CurrentGameDataSO : ScriptableObject
    {
        public List<UnitDataSO> TargetUnitList;
        public List<UnitDataSO> PlayerUnitList;
        public int CurrentLevel;
    }
}