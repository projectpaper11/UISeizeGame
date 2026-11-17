using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class FeedbackEffect : AbstractSkillEffect
    {
        public float speed = 1;
        public MMF_Player player;
        public bool playOnTarget;
        public bool aimFromCaster;
        public float destroyDelay;

        public override bool Apply(EffectContext effectContext)
        {
            if (playOnTarget)
            {
                var sequence = SequenceManager.Instance;
                if (!sequence.UnitViews.TryGetValue(effectContext.target, out var targetView))
                    return true;

                Transform directionSource = null;
                if (aimFromCaster && sequence.UnitViews.TryGetValue(effectContext.caster, out var casterView))
                    directionSource = casterView.transform;

                sequence.Append(new FeedbackAction(player, targetView.transform, Quaternion.identity,
                    destroyDelay, directionSource));
                return true;
            }

            UnitView view = SequenceManager.Instance.UnitViews[effectContext.caster];
            Vector2 dir = SequenceManager.Instance.UnitViews[effectContext.target].transform.position - view.transform.position;
            dir.Normalize();
            FeedbackAction effect = new FeedbackAction(player, view.transform, 
                Quaternion.Euler(new Vector3(0,0,Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f)), destroyDelay);
            SequenceManager.Instance.Append(effect);
            return true;
        }
    }
}