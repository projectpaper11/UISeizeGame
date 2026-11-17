using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class FullHealthDamageMultiplier : AbstractSkillEffect
    {
        public float multiplier = 2f;

        public override bool Apply(EffectContext context) => true;

        public override void ApplyModifier(PassiveContext context, int currentDamage, out int damage)
        {
            var owner = context.Owner;
            damage = owner != null && owner.Health > 0 && owner.Health >= owner.MaxHealth
                ? Mathf.RoundToInt(currentDamage * multiplier)
                : currentDamage;
        }
    }
}
