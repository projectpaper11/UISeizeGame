using System;
using _00_WorkFolder.KJS._00.Scripts.EffectData;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class StanceChangeByStatus : AbstractSkillEffect
    {
        public AbstractStatusSO baseStatus;
        public StanceEnum targetStance;
        public override void Apply(EffectContext effectContext)
        {
            switch (baseStatus)
            {
                // case StanceEnum.HEALTH:
                //     effectContext.target.AddStatusInstance(baseStatus, effectContext.target.Health);
                //     break;
                // case StanceEnum.MAX_HEALTH:
                //     effectContext.target.AddStatusInstance(baseStatus, effectContext.target.MaxHealth);
                //     break;
                // case StanceEnum.DAMAGE:
                //     effectContext.target.AddStatusInstance(baseStatus, effectContext.target.Damage);
                //     break;
                // case StanceEnum.MAX_COST:
                //     effectContext.target.AddStatusInstance(baseStatus, effectContext.target.MaxCost);
                //     break;
                // case StanceEnum.COST:
                //     effectContext.target.AddStatusInstance(baseStatus, effectContext.target.Cost);
                //     break;
            }
            
            RefreshStatusAction action = new RefreshStatusAction(
                SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                effectContext.target.StatusInstances);
            SequenceManager.Instance.Append(action);
        }
    }
}