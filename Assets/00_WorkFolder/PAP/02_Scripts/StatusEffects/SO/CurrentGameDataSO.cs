using System.Collections.Generic;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.SO;
using System;
using System.Linq;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO
{
    [CreateAssetMenu(fileName = "Current Game data", menuName = "SO/Main/CurrentGameDataSO", order = 0)]
    public class CurrentGameDataSO : ScriptableObject
    {
        public const int MaxAscensionLevel = 7;

        public List<UnitDataSO> TargetUnitList;
        public List<UnitDataSO> PlayerUnitList;
        public int CurrentLevel;
        public int CurrentStage;
        public BalanceDataSO Balance;
        [NonSerialized] public int[] currentChainCount = { 2, 2, 2 };

        public int AscensionLevel { get; private set; }
        public bool HasStartedRun { get; private set; }
        public bool HasRecordedClear { get; private set; }

        [Header("Settings")]
        [SerializeField] private UnitDataSO originCharacter;
        [SerializeField] private UnitDataSO currentCharacter;

        private readonly Dictionary<UnitDataSO, (int health, int damage)> _seizedStats = new();

        private static readonly (int level, bool boss)[] Stages =
        {
            (1, false), (1, false), (1, false),
            (2, true),
            (2, false), (2, false), (2, false),
            (3, true),
            (3, false), (3, false),
            (4, true),
        };

        public bool IsBossStage => Stages[Mathf.Clamp(CurrentStage, 0, Stages.Length - 1)].boss;
        public bool IsFinalStage => CurrentStage == Stages.Length - 1;

        public void StartRun(int ascensionLevel)
        {
            PlayerUnitList = new List<UnitDataSO>()
            {
                currentCharacter
            };
            currentCharacter.health = originCharacter.health;
            currentCharacter.damage = originCharacter.damage;
            currentCharacter.skillDatas = originCharacter.skillDatas.ToList();
            currentCharacter.passiveDatas = originCharacter.passiveDatas.ToList();
            AscensionLevel = Mathf.Clamp(ascensionLevel, 0, MaxAscensionLevel);
            CurrentStage = 0;
            CurrentLevel = Stages[0].level;
            currentChainCount = new[] { 2, 2, AscensionLevel >= 6 ? 1 : 2 };
            _seizedStats.Clear();
            HasStartedRun = true;
            HasRecordedClear = false;
        }

        public void MarkClearRecorded() => HasRecordedClear = true;

        public (int health, int damage) GetSeizedStats(UnitDataSO data)
        {
            _seizedStats.TryGetValue(data, out var stats);
            return stats;
        }

        public void AddSeizedStats(UnitDataSO data, int health = 0, int damage = 0)
        {
            var stats = GetSeizedStats(data);
            _seizedStats[data] = (stats.health + health, stats.damage + damage);
        }

        public void AdvanceStage()
        {
            CurrentStage = Mathf.Min(CurrentStage + 1, Stages.Length - 1);
            CurrentLevel = Stages[CurrentStage].level;
        }
    }
}
