using System;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class RequireStatusStacksEffect : AbstractSkillEffect
    {
        public AbstractStatusSO requiredStatus;
        [Min(1)] public int minimumStacks = 1;

        public override bool CanUse(Unit.Unit caster) =>
            caster != null && requiredStatus && caster.StatusInstances.Exists(status =>
                status.Data == requiredStatus && status.Stacks >= minimumStacks);

        public override bool Apply(EffectContext context) => true;
    }
}
