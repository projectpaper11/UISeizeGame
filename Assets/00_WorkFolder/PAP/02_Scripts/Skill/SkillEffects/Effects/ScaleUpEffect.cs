using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using DG.Tweening;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class ScaleUpEffect : AbstractSkillEffect
    {
        public float scale = 1.15f;
        public float speed = 1;
        public bool timeTrack = true;

        public override bool Apply(EffectContext effectContext)
        {
            ScaleAction effect = new ScaleAction(SequenceManager.Instance.UnitViews[effectContext.caster],
                scale, 0.25f / speed, Ease.OutBack, timeTrack);
            SequenceManager.Instance.Append(effect);
            return true;
        }
    }
}
