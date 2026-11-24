using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class MonsterDictionaryView : PagedDictionaryView
    {
        private readonly List<UnitDataSO> monsters = new List<UnitDataSO>();

        protected override AbstractDictionaryData GetDiscoveries(DictionaryManager manager)
        {
            return manager.monsterDictionaryData;
        }

        protected override IEnumerable<(string Name, string Description, Sprite Portrait)> GetEntries(DictionaryManager manager)
        {
            monsters.Clear();
            if (manager == null || manager.monsterCatalog == null)
                yield break;

            foreach (var monster in manager.monsterCatalog.Monsters)
            {
                if (monster == null || string.IsNullOrWhiteSpace(monster.unitName))
                    continue;

                var portrait = monster.profile != null ? monster.profile.PortraitSprite : null;
                monsters.Add(monster);
                yield return (monster.unitName, monster.behindDescription, portrait);
            }
        }

        protected override void BindSlot(Item slot, int index,
            (string Name, string Description, Sprite Portrait) entry, bool unlocked, GameObject detailPanel)
        {
            base.BindSlot(slot, index, entry, unlocked, detailPanel);
            if (slot is MonsterItem monsterSlot)
                monsterSlot.BindMonster(index < monsters.Count ? monsters[index] : null, entry.Portrait, unlocked);
        }
    }
}
