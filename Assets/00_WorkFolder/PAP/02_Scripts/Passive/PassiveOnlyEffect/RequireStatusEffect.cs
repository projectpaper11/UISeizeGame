using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RequireStatusEffect : AbstractSkillEffect
    {
        public AbstractStatusSO targetEffect;
        public int amount = 1;

        public override bool Apply(EffectContext effectContext)
        {
            StatusInstance inst = effectContext.target.StatusInstances.Find(x => x.Data == targetEffect);
            if (inst == null) return false;
            return inst.Stacks >= amount;
        }
    }
}