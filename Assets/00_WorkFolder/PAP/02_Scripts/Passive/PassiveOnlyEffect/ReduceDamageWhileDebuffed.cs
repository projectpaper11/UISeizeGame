using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class ReduceDamageWhileDebuffed : AbstractSkillEffect
    {
        [Min(0)] public int reduction = 2;

        public override void ApplyTakeModifier(PassiveContext context, int currentDamage, out int damage)
        {
            damage = context.Owner.StatusInstances.Exists(status => status.Data.IsDebuff && status.Stacks > 0)
                ? Mathf.Max(0, currentDamage - reduction)
                : currentDamage;
        }

        public override bool Apply(EffectContext context) => true;
    }
}
