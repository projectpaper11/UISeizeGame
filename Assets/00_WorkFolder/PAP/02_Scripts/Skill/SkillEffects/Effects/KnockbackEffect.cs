using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class KnockbackEffect : AbstractSkillEffect
    {
        public float speed = 1;
        public override bool Apply(EffectContext effectContext)
        {
            if (effectContext.target.Data.knockbackImmune) return true;
            Vector2 position = SequenceManager.Instance.UnitPositions[effectContext.caster];
            Vector2 targetPos = SequenceManager.Instance.UnitPositions[effectContext.target];
            Vector2 dir = (targetPos - position).normalized;
            targetPos += dir * 1f;
            KnockbackAction effect = new KnockbackAction(SequenceManager.Instance.UnitViews[effectContext.target], 
                targetPos, SequenceManager.Instance.UnitPositions[effectContext.target], speed);
            
            SequenceManager.Instance.Append(effect);
            return true;
        }
    }
}