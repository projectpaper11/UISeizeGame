using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using Random = UnityEngine.Random;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class StatusImplantByChanceEffect : AbstractSkillEffect
    {
        public AbstractStatusSO targetStatus;
        public override void Apply(EffectContext effectContext)
        {
            // int chance = Random.Range(0, 10);
            // if (chance < 1)
            // {
            //    effectContext.target.AddStatusInstance(targetStatus, effectContext.target.Damage);
            // }int chance = Random.Range(0, 10);
            effectContext.target.AddStatusInstance(targetStatus, effectContext.target.Damage);
            
            RefreshStatusAction action = new RefreshStatusAction(
                SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                effectContext.target.StatusInstances);
            SequenceManager.Instance.Append(action);
        }
    }
}