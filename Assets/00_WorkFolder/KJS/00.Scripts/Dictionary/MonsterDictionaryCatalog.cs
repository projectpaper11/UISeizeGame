using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [CreateAssetMenu(fileName = "MonsterDictionaryCatalog", menuName = "KJS/MonsterDictionaryCatalog")]
    public sealed class MonsterDictionaryCatalog : ScriptableObject
    {
        [SerializeField] private UnitDataSO[] monsters;

        public UnitDataSO FindByName(string savedName)
        {
            UnitDataSO legacyMatch = null;
            foreach (var monster in monsters)
            {
                if (monster == null)
                    continue;

                if (monster.unitName == savedName)
                    return monster;

                if (monster.name == savedName)
                    legacyMatch = monster;
            }

            return legacyMatch;
        }
    }
}
