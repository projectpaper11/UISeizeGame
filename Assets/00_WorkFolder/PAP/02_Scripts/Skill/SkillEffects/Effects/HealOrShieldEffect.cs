using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class HealOrShieldEffect : AbstractSkillEffect
    {
        public int amount = 15;
        public Shield shield;
        public MMF_Player healFeedback;
        public MMF_Player shieldFeedback;

        public override bool Apply(EffectContext context)
        {
            var target = context.target;
            if (target.Health <= 0 || amount <= 0)
                return false;

            bool atFullHealth = target.Health >= target.MaxHealth;
            var sequence = SequenceManager.Instance;
            var feedback = atFullHealth ? shieldFeedback : healFeedback;
            if (feedback && sequence.UnitViews.TryGetValue(target, out var view))
                sequence.Append(new FeedbackAction(feedback, view.transform, Quaternion.identity));

            if (!atFullHealth)
                return new HealEffect { amount = amount }.Apply(context);

            return shield && new StatusEffect { targetStatus = shield, addCount = amount }.Apply(context);
        }
    }
}
