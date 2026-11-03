using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class ReturnMoveEffect : AbstractSkillEffect
    {
        public float speed = 1;
        public override bool Apply(EffectContext effectContext)
        {
            ReturnMoveAction effect = new ReturnMoveAction(SequenceManager.Instance.UnitViews[effectContext.caster], 
                SequenceManager.Instance.UnitViews[effectContext.caster].transform.position, speed);
            SequenceManager.Instance.Append(effect);
            return true;
        }
    }
}