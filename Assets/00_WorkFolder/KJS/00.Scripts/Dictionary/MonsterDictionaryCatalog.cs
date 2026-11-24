using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [CreateAssetMenu(fileName = "MonsterDictionaryCatalog", menuName = "KJS/MonsterDictionaryCatalog")]
    public sealed class MonsterDictionaryCatalog : ScriptableObject
    {
        [SerializeField] private UnitDataSO[] monsters;

        public System.Collections.Generic.IReadOnlyList<UnitDataSO> Monsters =>
            monsters ?? System.Array.Empty<UnitDataSO>();

        public UnitDataSO FindByName(string savedName)
        {
            UnitDataSO target = null;
            foreach (var monster in Monsters)
            {
                if (monster == null)
                    continue;

                if (monster.unitName == savedName)
                {
                    target = monster;
                    break;
                }
            }

            return target;
        }
    }
}
