using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class StatusImplantByRandomEffect : AbstractSkillEffect
    {
        [Header("Status1")]
        public AbstractStatusSO targetStatus1;
        public int value1 = 0;
        
        [Header("Status2")]
        public AbstractStatusSO targetStatus2;
        public int value2 = 0;
        
        public override bool Apply(EffectContext effectContext)
        {
            int chance = Random.Range(0, 10);
            if (chance < 5)
            {
                int chance2 = Random.Range(0, 2);
                effectContext.target.AddStatusInstance(chance2 == 0 ? targetStatus1 : targetStatus2, chance2 == 0 ? value1 : value2, effectContext.caster);
                RefreshStatusAction action = new RefreshStatusAction(
                    SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                    effectContext.target.StatusInstances);
                SequenceManager.Instance.Append(action);
            }
            return true;
            
        }
    }
}
