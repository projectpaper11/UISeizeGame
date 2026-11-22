using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [Serializable]
    public class AddStatusRespectiveDebuffsEffect : AbstractSkillEffect
    {
        [Header("Status1")]
        public AbstractStatusSO targetStatus;
        private int addCount = 0;
            
        
        public override bool Apply(EffectContext effectContext)
        {
            var debuffs = effectContext.target.StatusInstances.Where(x => x.Data.IsDebuff);
            foreach (var debuff in debuffs)
            {
                addCount++;
            }
            
            effectContext.target.AddStatusInstance(targetStatus, addCount, effectContext.caster);
            RefreshStatusAction action = new RefreshStatusAction(
                SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                effectContext.target.StatusInstances);
            SequenceManager.Instance.Append(action);
            return true;
        }
    }
}
