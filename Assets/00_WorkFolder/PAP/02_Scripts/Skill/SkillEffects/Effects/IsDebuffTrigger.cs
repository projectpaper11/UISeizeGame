using System;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class IsDebuffTrigger : AbstractSkillEffect
    {
        public override bool Apply(EffectContext effectContext)
        {
            return effectContext.statusEffect.Data.IsDebuff;
        }
    }
}