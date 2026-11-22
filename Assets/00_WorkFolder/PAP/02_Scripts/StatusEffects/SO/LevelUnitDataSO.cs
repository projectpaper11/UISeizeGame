using System.Collections.Generic;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [CreateAssetMenu(fileName = "LevelUnitData", menuName = "SO/Data/LevelUnitData", order = 0)]
    public class LevelUnitDataSO : ScriptableObject
    {
        public List<UnitDataSO> units;
    }
}