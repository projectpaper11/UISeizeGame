using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class StatusEffect : AbstractSkillEffect
    {
        public AbstractStatusSO targetStatus;
        public int addCount;
        public override bool Apply(EffectContext effectContext)
        {
            StatusInstance inst = effectContext.target.AddStatusInstance(targetStatus, addCount, effectContext.caster);
            RefreshStatusAction action = new RefreshStatusAction(
                SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                effectContext.target.StatusInstances);
            SequenceManager.Instance.Append(action);

            PassiveContext passiveCtx = new PassiveContext(
                effectContext.target,
            0,
                inst,
               addCount);
            
            
            effectContext.caster.TriggerPassives(PassiveTrigger.OnInflictStatus, passiveCtx);

            passiveCtx.Other = effectContext.caster;
            effectContext.target.TriggerPassives(PassiveTrigger.OnTakeInflictStatus, passiveCtx);
            return true;
        }
    }
}
