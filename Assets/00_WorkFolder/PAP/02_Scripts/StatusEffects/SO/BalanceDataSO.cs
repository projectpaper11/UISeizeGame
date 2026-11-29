using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.SO;
using System;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO
{
    [CreateAssetMenu(fileName = "Balance data", menuName = "SO/Main/BalanceData", order = 0)]
    public class BalanceDataSO : ScriptableObject
    {
        // level 은 1부터, stage 는 CurrentGameDataSO 기준 0부터 시작한다.
        // 배율 = base + (level-1) * perLevel + stage * perStage, 보스 스테이지면 boss 배율을 추가로 곱한다.

        [Header("체력")]
        public float healthBaseRate = 0.85f;
        public float healthPerLevel = 0.15f;
        public float healthPerStage = 0.03f;
        public float bossHealthMultiplier = 1.2f;

        [Header("데미지")]
        public float damageBaseRate = 0.9f;
        public float damagePerLevel = 0.1f;
        public float damagePerStage = 0.02f;
        public float bossDamageMultiplier = 1.1f;

        [Header("체력 강탈")]
        [Tooltip("대상 최대 체력 중 빼앗는 비율")]
        public float healthStealRate = 0.2f;
        [Tooltip("빼앗은 양 중 영구 최대 체력으로 남는 비율")]
        public float healthStealPermanentRate = 0.5f;
        [Tooltip("한 전투에서 영구로 얻을 수 있는 최대 체력 상한")]
        public int healthStealPermanentCapPerBattle = 12;

        [Header("공격력 강탈")]
        [Tooltip("대상 공격력 중 빼앗는 비율")]
        public float damageStealRate = 0.25f;
        [Tooltip("한 전투에서 영구로 얻을 수 있는 공격력 상한")]
        public int damageStealPermanentCapPerBattle = 2;

        [SerializeField] private UnitDataSO[] ascensionBossUnits = Array.Empty<UnitDataSO>();

        public bool IsAscensionBoss(UnitDataSO unit) => Array.IndexOf(ascensionBossUnits, unit) >= 0;

        public float HealthRate(int level, int stage, bool boss = false) =>
            Rate(healthBaseRate, healthPerLevel, healthPerStage, level, stage) * (boss ? bossHealthMultiplier : 1f);

        public float DamageRate(int level, int stage, bool boss = false) =>
            Rate(damageBaseRate, damagePerLevel, damagePerStage, level, stage) * (boss ? bossDamageMultiplier : 1f);

        private static float Rate(float baseRate, float perLevel, float perStage, int level, int stage) =>
            Mathf.Max(0.1f, baseRate + Mathf.Max(0, level - 1) * perLevel + Mathf.Max(0, stage) * perStage);
    }
}
