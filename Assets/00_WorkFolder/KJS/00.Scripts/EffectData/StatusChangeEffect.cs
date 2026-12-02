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
        public int MaxCostLimit = 0;   // 0이면 제한 없음. 최대 마나 증가가 이 값을 넘지 않는다
        public int ChangeCurrentCost = 0;
        public int ChangeDamage = 0;
        
        public override bool Apply(EffectContext effectContext)
        {
            int maxCost = effectContext.target.MaxCost + ChangeMaxCost;
            if (MaxCostLimit > 0 && ChangeMaxCost > 0)
                maxCost = Mathf.Max(effectContext.target.MaxCost, Mathf.Min(maxCost, MaxCostLimit));
            effectContext.target.MaxCost = maxCost;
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