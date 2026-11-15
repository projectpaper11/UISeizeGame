using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using DG.Tweening;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class ScaleDownEffect : AbstractSkillEffect
    {
        public float speed = 1;
        public bool timeTrack = true;

        public override bool Apply(EffectContext effectContext)
        {
            ScaleAction effect = new ScaleAction(SequenceManager.Instance.UnitViews[effectContext.caster],
                1f, 0.3f / speed, Ease.OutQuad, timeTrack);
            SequenceManager.Instance.Append(effect);
            return true;
        }
    }
}
