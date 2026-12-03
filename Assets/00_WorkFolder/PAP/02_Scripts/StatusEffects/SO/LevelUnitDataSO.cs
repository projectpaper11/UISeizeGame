using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [CreateAssetMenu(fileName = "LevelUnitData", menuName = "SO/Data/LevelUnitData", order = 0)]
    public class LevelUnitDataSO : ScriptableObject
    {
        public List<UnitDataSO> units;
        public DeckTag DeckTags
        {
            get
            {
                DeckTag tags = DeckTag.None;
                if (units == null) return tags;
                foreach (var unit in units)
                {
                    if (!unit) continue;
                    if (unit.skillDatas != null)
                        foreach (var skill in unit.skillDatas) if (skill) tags |= skill.deckTag;
                    if (unit.passiveDatas != null)
                        foreach (var passive in unit.passiveDatas) if (passive) tags |= passive.deckTag;
                }
                return tags;
            }
        }
    }
}