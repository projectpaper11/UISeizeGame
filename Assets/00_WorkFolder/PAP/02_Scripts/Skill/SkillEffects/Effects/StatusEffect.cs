using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class StatusEffect : AbstractSkillEffect
    {
        public AbstractStatusSO targetStatus;
        public int addCount;
        public TargetType targetType = TargetType.Opponent;
        public bool onlySummons;
        public bool requiresPreviousHit;
        public override bool Apply(EffectContext effectContext)
        {
            Unit.Unit target = null;
            switch (targetType)
            {
                case TargetType.Self:
                    target = effectContext.caster;
                    break;
                case TargetType.Opponent:
                    target = effectContext.target;
                    break;
            }
            
            if (target == null || targetStatus == null) return false;
            if (onlySummons && target.Summoner == null) return true;
            if (!SequenceManager.Instance.UnitViews.TryGetValue(target, out UnitView view)) return false;
            StatusInstance inst = target.AddStatusInstance(targetStatus, addCount, effectContext.caster);
            if (inst == null) return true;

            RefreshStatusAction action = new RefreshStatusAction(
                view.StatusFrameView,
                target.StatusInstances);
            SequenceManager.Instance.Append(action);

            PassiveContext passiveCtx = new PassiveContext(
                target,
            0,
                inst,
               addCount);
            
            
            effectContext.caster.TriggerPassives(PassiveTrigger.OnInflictStatus, passiveCtx);

            passiveCtx.Other = effectContext.caster;
            target.TriggerPassives(PassiveTrigger.OnTakeInflictStatus, passiveCtx);
            return true;
        }
    }
}
