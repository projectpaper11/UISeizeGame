using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [CreateAssetMenu(fileName = "Level Unit list", menuName = "SO/Level Unit list", order = 0)]
    public class LevelUnitListData : ScriptableObject
    {
        public List<UnitDataSO> level1Units;
        public List<UnitDataSO> level2Units;
        public List<UnitDataSO> level3Units;
        public List<UnitDataSO> level4Units;
    }
}