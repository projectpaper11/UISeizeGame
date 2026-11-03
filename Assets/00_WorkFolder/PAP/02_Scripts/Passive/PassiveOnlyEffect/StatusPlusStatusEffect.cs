using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class StatusPlusStatusEffect : AbstractSkillEffect
    {
        public AbstractStatusSO targetEffect;
        public bool isProportional = true;
        public int addCount = 0;
        public int percent = 100;
        
        public override bool Apply(EffectContext effectContext)
        {
            if (effectContext.statusEffect.Data != targetEffect) return false;

            int targetCount = isProportional
                ? (int)(effectContext.addCountStatus * percent / 100f)
                : addCount;
            
            effectContext.target.AddStatusInstance(targetEffect,targetCount);
            RefreshStatusAction action = new RefreshStatusAction(
                SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                effectContext.target.StatusInstances);
            SequenceManager.Instance.Append(action);
            return true;
        }
    }
}