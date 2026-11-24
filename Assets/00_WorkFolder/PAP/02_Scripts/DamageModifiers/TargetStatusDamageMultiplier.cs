using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.DamageModifiers
{
    [Serializable]
    public class TargetStatusDamageMultiplier : AbstractDamageModifier
    {
        [Tooltip("비워 두면 대상의 모든 디버프가 조건에 해당합니다.")]
        public AbstractStatusSO targetStatus;
        [Min(1)] public int minimumStacks = 1;
        [Min(0)] public int damagePercent = 100;

        public override void Apply(EffectContext ctx, int currentDamage, out int damage)
        {
            bool hasRequiredStatus = ctx.target.StatusInstances.Exists(status =>
                status.Stacks >= minimumStacks &&
                (targetStatus ? status.Data == targetStatus : status.Data.IsDebuff));

            damage = hasRequiredStatus
                ? Mathf.RoundToInt(currentDamage * (damagePercent / 100f))
                : currentDamage;
        }
    }
}
