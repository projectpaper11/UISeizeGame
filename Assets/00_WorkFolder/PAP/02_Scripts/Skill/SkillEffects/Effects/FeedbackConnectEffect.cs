using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class FeedbackConnectEffect : AbstractSkillEffect
    {
        public float speed = 1;
        public MMF_Player player;
        public override bool Apply(EffectContext effectContext)
        {
            UnitView view = SequenceManager.Instance.UnitViews[effectContext.caster];
            FeedbackConnectAction effect = new FeedbackConnectAction(player, 
                SequenceManager.Instance.UnitViews[effectContext.target].transform.position,
                view.transform);
            SequenceManager.Instance.Append(effect);
            return true;
        }
    }
}