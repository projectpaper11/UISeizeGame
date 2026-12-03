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
        public _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData.Combo comboStatus;
        private readonly Dictionary<DeckTag, int> _acquiredDeckTags = new();

        public void RecordAcquiredTags(DeckTag tags)
        {
            foreach (DeckTag tag in Enum.GetValues(typeof(DeckTag)))
                if (tag != DeckTag.None && (tags & tag) != 0)
                    _acquiredDeckTags[tag] = GetAcquiredTagCount(tag) + 1;
        }

        public int GetAcquiredTagCount(DeckTag tag) => _acquiredDeckTags.TryGetValue(tag, out int count) ? count : 0;

        public DeckTag GetLeadingDeckTag()
        {
            if (_acquiredDeckTags.Count == 0) return DeckTag.None;
            int maximum = _acquiredDeckTags.Values.Max();
            var leaders = _acquiredDeckTags.Where(pair => pair.Value == maximum).Select(pair => pair.Key).ToArray();
            return leaders[UnityEngine.Random.Range(0, leaders.Length)];
        }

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

        [Header("RogueLite")]
        public int chainPoint;
        public int addHp;
        public int addDamage;
        public int addCost;
        public int addChain;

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

        public static int StageCount => Stages.Length;
        public static (int level, bool boss) GetStageInfo(int stage) => Stages[stage];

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
            currentCharacter.cost = originCharacter.cost;

            currentCharacter.health += addHp;
            currentCharacter.damage += addDamage;
            currentCharacter.cost += addCost;

            if (addChain == 1)
                currentChainCount = new[] { 2, 2, 2, AscensionLevel >= 6 ? 1 : 2 };
            else
                currentChainCount = new[] { 2, 2, AscensionLevel >= 6 ? 1 : 2 };
            
            AscensionLevel = Mathf.Clamp(ascensionLevel, 0, MaxAscensionLevel);
            CurrentStage = 0;
            CurrentLevel = Stages[0].level;
            _seizedStats.Clear();
            _acquiredDeckTags.Clear();
            HasStartedRun = true;
            HasRecordedClear = false;
        }

        public void MarkClearRecorded() => HasRecordedClear = true;

        // 튜토리얼은 이전 판 상태(사슬 소진, 최종 스테이지 강탈 봉인)와 상관없이 항상 강탈할 수 있어야 한다
        public void PrepareTutorial()
        {
            CurrentStage = 0;
            CurrentLevel = Stages[0].level;
            currentChainCount = new[] { 2, 2, 2 };
        }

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
            bool clearedBoss = IsBossStage;
            CurrentStage = Mathf.Min(CurrentStage + 1, Stages.Length - 1);
            CurrentLevel = Stages[CurrentStage].level;
            if (clearedBoss)
            {
                if (addChain == 1)
                    currentChainCount = new[] { 2, 2, 2, AscensionLevel >= 6 ? 1 : 2 };
                else
                    currentChainCount = new[] { 2, 2, AscensionLevel >= 6 ? 1 : 2 };
            }

            if (IsFinalStage)
            {
                currentChainCount = new[] { 0, 0, 0 };
            }
        }
    }
}
