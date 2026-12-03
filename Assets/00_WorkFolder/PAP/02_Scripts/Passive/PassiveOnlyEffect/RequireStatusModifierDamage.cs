using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RequireStatusModifierDamage : AbstractSkillEffect
    {
        public AbstractStatusSO targetEffect;
        public int percent = 100;
        public int minStacks = 1;
        
        public override void ApplyModifier(PassiveContext effectContext, int currentDamage, out int damage)
        {
            damage = currentDamage;
            if (effectContext.Other?.StatusInstances.Find(x => x.Data == targetEffect)?.Stacks < Mathf.Max(1, minStacks) ||
                effectContext.Other?.StatusInstances.Find(x => x.Data == targetEffect) == null) return;
            damage = Mathf.Max(0,damage + (int)(effectContext.Damage * (percent/100f)));
        }

        public override bool Apply(EffectContext effectContext)
        {
            return true;
        }
    }
}