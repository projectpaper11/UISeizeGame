using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    public static class DeckEncounterSelection
    {
        public static List<LevelUnitDataSO> Draw(IEnumerable<LevelUnitDataSO> pool, int count, DeckTag preferred)
        {
            var remaining = pool == null ? new List<LevelUnitDataSO>() : pool.Where(item => item != null).Distinct().ToList();
            var result = new List<LevelUnitDataSO>();
            if (count <= 0) return result;
            var matching = remaining.Where(item => preferred != DeckTag.None && (item.DeckTags & preferred) != 0).ToList();
            if (matching.Count > 0)
            {
                var first = matching[Random.Range(0, matching.Count)];
                result.Add(first);
                remaining.Remove(first);
            }
            while (result.Count < count && remaining.Count > 0)
            {
                int index = Random.Range(0, remaining.Count);
                result.Add(remaining[index]);
                remaining.RemoveAt(index);
            }
            for (int i = result.Count - 1; i > 0; i--)
            {
                int index = Random.Range(0, i + 1);
                (result[i], result[index]) = (result[index], result[i]);
            }
            return result;
        }
    }
}
