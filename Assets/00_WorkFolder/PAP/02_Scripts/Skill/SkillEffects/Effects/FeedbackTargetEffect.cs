using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class FeedbackTargetEffect : AbstractSkillEffect
    {
        public float speed = 1;
        public MMF_Player player;
        public bool playOnCaster;
        public override bool Apply(EffectContext effectContext)
        {
            var recipient = playOnCaster ? effectContext.caster : effectContext.target;
            if (!SequenceManager.Instance.UnitViews.TryGetValue(recipient, out UnitView view))
                return true;
            FeedbackAction effect = new FeedbackAction(player, view.transform, view.transform.rotation);
            SequenceManager.Instance.Append(effect);
            return true;
        }
    }
}
