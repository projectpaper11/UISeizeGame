using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.DamageModifiers
{
    [Serializable]
    public class ManaDamage : AbstractDamageModifier
    {
        [SerializeField] private int percent = 100;
        public override void Apply(EffectContext ctx, int currentDamage, out int damage)
        {
            damage = (int)(currentDamage + ctx.caster.MaxCost * percent/100f);
        }
    }
}