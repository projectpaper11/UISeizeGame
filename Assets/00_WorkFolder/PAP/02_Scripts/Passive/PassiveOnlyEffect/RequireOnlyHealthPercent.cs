using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RequireOnlyHealthPercent : AbstractSkillEffect
    {
        public int percent;

        public override bool Apply(EffectContext effectContext)
        {
            if (effectContext.target.Health / (float)effectContext.target.MaxHealth <= percent / 100f && effectContext.passiveInstance.enableValue)
                return true;
            return false;
        }
    }
}