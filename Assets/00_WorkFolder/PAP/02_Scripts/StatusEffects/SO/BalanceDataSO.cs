using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.SO;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO
{
    [CreateAssetMenu(fileName = "Balance data", menuName = "SO/Main/BalanceData", order = 0)]
    public class BalanceDataSO : ScriptableObject
    {
        [Header("체력")]

        public float healthBaseRate = 0.7f;
        public float healthPerLevel = 0.15f;
        public float healthPerStage = 0.05f;

        [Header("데미지")]

        public float damageBaseRate;
        public float damagePerLevel = 0.1f;
        public float damagePerStage = 0.02f;

        public float HealthRate(int level, int stage) =>
            healthBaseRate + (level-1) * healthPerLevel + (stage-1) * healthPerStage;

        public float DamageRate(int level, int stage) =>
            damageBaseRate + level  * damagePerLevel + stage * damagePerStage;
    }
}
