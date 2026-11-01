using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class IfHealthLowerThanPercentThenGiveAndRemoveDebuffsEffect : AbstractSkillEffect
    {
        [Header("Status1")]
        public AbstractStatusSO targetStatus;
        public int addCount = 0;
        private bool _isFirst = true;
            
        
        public override void Apply(EffectContext effectContext)
        {
            if (effectContext.target.MaxHealth * 0.3 > effectContext.target.Health && _isFirst)
            {
                _isFirst = false;
                var debuffs =  effectContext.target.StatusInstances.Where(x => x.Data.IsDeBuff);
                foreach (var debuff in debuffs)
                {
                    effectContext.target.RemoveStatusInstance(debuff);
                }
                
                effectContext.target.AddStatusInstance(targetStatus, addCount, effectContext.caster);
                RefreshStatusAction action = new RefreshStatusAction(
                    SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                    effectContext.target.StatusInstances);
                SequenceManager.Instance.Append(action);
            }
            
        }
    }
}
