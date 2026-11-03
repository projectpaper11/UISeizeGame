using System;
using _00_WorkFolder.KJS._00.Scripts.EffectData;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class StatusChangeByStance : AbstractSkillEffect
    {
        public StanceEnum baseStance;
        public AbstractStatusSO targetStatus;
        public override bool Apply(EffectContext effectContext)
        {
            switch (baseStance)
            {
                case StanceEnum.HEALTH:
                    effectContext.target.AddStatusInstance(targetStatus, effectContext.target.Health, effectContext.caster);
                    break;
                case StanceEnum.MAX_HEALTH:
                    effectContext.target.AddStatusInstance(targetStatus, effectContext.target.MaxHealth, effectContext.caster);
                    break;
                case StanceEnum.DAMAGE:
                    effectContext.target.AddStatusInstance(targetStatus, effectContext.target.Damage, effectContext.caster);
                    break;
                case StanceEnum.MAX_COST:
                    effectContext.target.AddStatusInstance(targetStatus, effectContext.target.MaxCost, effectContext.caster);
                    break;
                case StanceEnum.COST:
                    effectContext.target.AddStatusInstance(targetStatus, effectContext.target.Cost, effectContext.caster);
                    break;
            }
            
            RefreshStatusAction action = new RefreshStatusAction(
                SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                effectContext.target.StatusInstances);
            SequenceManager.Instance.Append(action);
            return true;
        }
    }
}
