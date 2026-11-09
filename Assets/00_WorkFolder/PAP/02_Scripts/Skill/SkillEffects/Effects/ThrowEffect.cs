using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class ThrowEffect : AbstractSkillEffect
    {
        public float speed = 1;
        public override bool Apply(EffectContext effectContext)
        {
            Vector2 position = SequenceManager.Instance.UnitPositions[effectContext.caster];
            Vector2 targetPos = SequenceManager.Instance.UnitPositions[effectContext.target];
            Vector2 dir = (targetPos - position).normalized;
            LungeAction effect = new LungeAction(SequenceManager.Instance.UnitViews[effectContext.caster], 
                position + dir * 0.5f,speed * 2);
            SequenceManager.Instance.Append(effect);
            return true;
        }
    }
}