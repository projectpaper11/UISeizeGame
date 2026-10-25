using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Passive
{
    [Serializable]
    public class StatusChangeByStatusEffect : AbstractSkillEffect
    {
        public UnitState casterState;
        public UnitState targetState;
        
        public override void Apply(EffectContext effectContext)
        {
            
        }
    }
}