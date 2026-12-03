using System;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;
namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers
{
    [Serializable]
    public class StackScaledDamageModifier : AbstractDamageModifier
    {
        public AbstractStatusSO targetStatus;
        public int percent;
        public bool checkCaster;
        public override void Apply(EffectContext ctx, int currentDamage, out int damage)
        {
            var unit = checkCaster ? ctx.caster : ctx.target;
            int stacks = unit?.StatusInstances.Find(status => status.Data == targetStatus)?.Stacks ?? 0;
            damage = Mathf.Max(0, Mathf.RoundToInt(currentDamage * (1f + stacks * percent / 100f)));
        }
    }
}
