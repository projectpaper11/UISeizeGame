using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RequireManaAmount : AbstractSkillEffect
    {
        public int needCount;

        public override bool Apply(EffectContext effectContext)
        {
            return effectContext.target.MaxCost >= needCount;
        }
    }
}