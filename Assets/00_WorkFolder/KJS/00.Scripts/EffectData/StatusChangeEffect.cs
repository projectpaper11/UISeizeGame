using System;
using System.Reflection;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Passive
{
    [Serializable]
    public class StatusChangeEffect : AbstractSkillEffect
    {
        public int ChangeMaxHealth = 0;
        public int AddHealth = 0;
        public int ChangeMaxCost = 0;
        public int ChangeCurrentCost = 0;
        public int ChangeDamage = 0;
        
        public override bool Apply(EffectContext effectContext)
        {
            effectContext.target.MaxCost +=  ChangeMaxCost;
            effectContext.target.Cost +=  ChangeCurrentCost;
            effectContext.target.MaxHealth+=  ChangeMaxHealth;
            effectContext.target.Damage+=  ChangeDamage;
            effectContext.target.TakeHeal(AddHealth, effectContext);
            SequenceManager.Instance.Append(new DrawHealthAction(
                SequenceManager.Instance.UnitViews[effectContext.target],
                effectContext.target.Health));
            SequenceManager.Instance.UnitViews[effectContext.target].DrawMaxCost();
            SequenceManager.Instance.UnitViews[effectContext.target].DrawDamage(effectContext.target.Damage);
            return true;
        }
    }
}