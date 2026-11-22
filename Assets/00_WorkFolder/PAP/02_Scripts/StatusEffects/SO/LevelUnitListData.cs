using System.Collections.Generic;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [CreateAssetMenu(fileName = "Level Unit list", menuName = "SO/Level Unit list", order = 0)]
    public class LevelUnitListData : ScriptableObject
    {
        public List<LevelUnitDataSO> level1Units;
        public List<LevelUnitDataSO> level2Units;
        public List<LevelUnitDataSO> level3Units;
        public List<LevelUnitDataSO> level4Units;
        public List<LevelUnitDataSO> level2Boss;
        public List<LevelUnitDataSO> level3Boss;
    }
}