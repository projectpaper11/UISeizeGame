using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [CreateAssetMenu(fileName = "LevelUnitData", menuName = "SO/Data/LevelUnitData", order = 0)]
    public class LevelUnitDataSO : ScriptableObject
    {
        public List<UnitDataSO> units;
    }
}