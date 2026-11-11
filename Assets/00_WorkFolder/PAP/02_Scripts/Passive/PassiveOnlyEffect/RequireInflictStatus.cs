using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RequireInflictStatus : AbstractSkillEffect
    {
        public AbstractStatusSO targetEffect;
        
        public override bool Apply(EffectContext effectContext)
        {
            if (effectContext.statusEffect.Data != targetEffect) return false;
            return true;
        }
    }
}