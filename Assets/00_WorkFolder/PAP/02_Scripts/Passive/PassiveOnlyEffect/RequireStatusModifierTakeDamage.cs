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
    public class RequireStatusModifierTakeDamage : AbstractSkillEffect
    {
        public AbstractStatusSO targetEffect;
        public int percent = 100;
        
        public override void ApplyTakeModifier(PassiveContext effectContext, int currentDamage, out int damage)
        {
            damage = currentDamage;
            if (effectContext.Other.StatusInstances.Count(x => x.Data == targetEffect) <= 0) return;
            damage = Mathf.Max(0,damage + (int)(effectContext.Damage * (percent/100f)));
        }

        public override bool Apply(EffectContext effectContext)
        {
            return true;
        }
    }
}