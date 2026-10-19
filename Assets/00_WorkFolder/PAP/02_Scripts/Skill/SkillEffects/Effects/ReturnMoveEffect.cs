using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class ReturnMoveEffect : AbstractSkillEffect
    {
        public override void Apply(EffectContext effectContext)
        {
            ReturnMoveAction effect = new ReturnMoveAction(SequenceManager.Instance.UnitViews[effectContext.caster], 
                SequenceManager.Instance.UnitViews[effectContext.caster].transform.position);
            SequenceManager.Instance.Append(effect);
        }
    }
}