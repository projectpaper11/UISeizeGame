using System;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class RequireHealthBelowEffect : AbstractSkillEffect
    {
        [Range(1, 100)] public int percent = 50;

        public override bool CanUse(Unit.Unit caster) =>
            caster != null && caster.Health * 100 <= caster.MaxHealth * percent;

        public override bool Apply(EffectContext context) => true;
    }
}
