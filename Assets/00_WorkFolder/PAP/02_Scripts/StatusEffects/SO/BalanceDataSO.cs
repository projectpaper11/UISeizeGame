using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.SO;
using System;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO
{
    [CreateAssetMenu(fileName = "Balance data", menuName = "SO/Main/BalanceData", order = 0)]
    public class BalanceDataSO : ScriptableObject
    {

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

        [Header("공격력 강탈")]
        [Tooltip("대상 공격력 중 빼앗는 비율")]
        public float damageStealRate = 0.25f;

        [SerializeField] private UnitDataSO[] ascensionBossUnits = Array.Empty<UnitDataSO>();

        public bool IsAscensionBoss(UnitDataSO unit) => Array.IndexOf(ascensionBossUnits, unit) >= 0;

        // 막별 체급 보정 (스테이지 번호 기준: 1막 0~3, 2막 4~7, 3막 8~10)
        private const int Act1BossStage = 3;
        private const int Act3FirstStage = 8;
        private const int FinalBossStage = 10;
        private const float Act1BossRate = 0.9f;   // 1막 보스 체력·공격력
        private const float Act3Rate = 1f;         // 3막 일반 몬스터 체력·공격력
        private const float FinalBossRate = 1f;    // 최종 보스 체력·공격력

        public float HealthRate(int level, int stage, bool boss = false) =>
            Rate(healthBaseRate, healthPerLevel, healthPerStage, level, stage) * (boss ? bossHealthMultiplier : 1f) * ActRate(stage);

        public float DamageRate(int level, int stage, bool boss = false) =>
            Rate(damageBaseRate, damagePerLevel, damagePerStage, level, stage) * (boss ? bossDamageMultiplier : 1f) * ActRate(stage);

        private static float ActRate(int stage) =>
            stage >= FinalBossStage ? FinalBossRate :
            stage >= Act3FirstStage ? Act3Rate :
            stage == Act1BossStage ? Act1BossRate : 1f;

        private static float Rate(float baseRate, float perLevel, float perStage, int level, int stage) =>
            Mathf.Max(0.1f, baseRate + Mathf.Max(0, level - 1) * perLevel + Mathf.Max(0, stage) * perStage);
    }
}
