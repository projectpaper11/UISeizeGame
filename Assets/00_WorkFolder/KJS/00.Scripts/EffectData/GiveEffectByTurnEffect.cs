using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [Serializable]
    public class GiveEffectByTurnEffect : AbstractSkillEffect
    {
        [Header("Even")]
        public AbstractStatusSO evenStatus;
        public int addEvenCount = 0;
        [Header("Odd")]
        public AbstractStatusSO oddStatus;
        public int addOddCount = 0;
        
        public override bool Apply(EffectContext effectContext)
        {
            if (TurnManager.Instance.CurrentTurn % 2 == 0)
            {
                effectContext.target.AddStatusInstance(evenStatus, addEvenCount, effectContext.caster);
                RefreshStatusAction action = new RefreshStatusAction(
                    SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                    effectContext.target.StatusInstances);
                SequenceManager.Instance.Append(action);
            }
            else
            {
                effectContext.target.AddStatusInstance(oddStatus, addOddCount, effectContext.caster);
                RefreshStatusAction action = new RefreshStatusAction(
                    SequenceManager.Instance.UnitViews[effectContext.target].StatusFrameView,
                    effectContext.target.StatusInstances);
                SequenceManager.Instance.Append(action);
            }
            return true;
        }
    }
}
