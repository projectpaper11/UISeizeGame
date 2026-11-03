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
        public bool removeAllDebuffs = false;
        [Range(0f, 1f)]
        public float percent = 1f;
        
        private bool _isFirst = true;
            
        
        public override bool Apply(EffectContext effectContext)
        {
            if (effectContext.target.MaxHealth * percent > effectContext.target.Health && _isFirst)
            {
                _isFirst = false;
                if (removeAllDebuffs)
                {
                    var debuffs =  effectContext.target.StatusInstances.Where(x => x.Data.IsDebuff);
                    foreach (var debuff in debuffs)
                    {
                        effectContext.target.RemoveStatusInstance(debuff);
                    }
                }
                
                effectContext.target.AddStatusInstance(targetStatus, addCount, effectContext.caster);
                RefreshStatusAction action = new RefreshStatusAction(
                    SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                    effectContext.target.StatusInstances);
                SequenceManager.Instance.Append(action);
            }
            return true;
            
        }
    }
}
