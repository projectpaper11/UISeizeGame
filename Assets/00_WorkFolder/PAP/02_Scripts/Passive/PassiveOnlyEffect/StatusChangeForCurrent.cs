using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class StatusChangeForCurrent : AbstractSkillEffect
    {    
        [Header("Percents")]
        [Tooltip("이거 변수 설정 하는 애들은 퍼센트로 되는거임!!")]
        public int ChangeMaxHealth = 0;
        public int AddHealth = 0;
        public int ChangeMaxCost = 0;
        public int ChangeCurrentCost = 0;
        public int ChangeDamage = 0;

        public override bool Apply(EffectContext effectContext)
        {
            effectContext.target.MaxCost +=  (int)(effectContext.target.MaxCost*ChangeMaxCost/100f);
            effectContext.target.Cost +=  (int)(effectContext.target.Cost*ChangeCurrentCost/100f);
            effectContext.target.MaxHealth+=  (int)(effectContext.target.MaxHealth*ChangeMaxHealth/100f);
            effectContext.target.Damage+=  (int)(effectContext.target.Damage*ChangeDamage/100f);
            effectContext.target.TakeHeal((int)(effectContext.target.Health * AddHealth/100f), effectContext);
            SequenceManager.Instance.Append(new DrawHealthAction(
                SequenceManager.Instance.UnitViews[effectContext.target],
                effectContext.target.Health));
            SequenceManager.Instance.UnitViews[effectContext.target].DrawMaxCost();
            SequenceManager.Instance.UnitViews[effectContext.target].DrawDamage(effectContext.target.Damage);
            return true;
        }
    }
}