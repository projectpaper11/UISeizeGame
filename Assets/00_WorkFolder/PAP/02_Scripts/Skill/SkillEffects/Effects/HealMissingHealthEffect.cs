using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class HealMissingHealthEffect : AbstractSkillEffect
    {
        [Range(0, 100)] public int percent = 50;
        public MMF_Player player;

        public override bool Apply(EffectContext context)
        {
            var target = context.target;
            int previousHealth = target.Health;
            int missing = target.MaxHealth - previousHealth;
            if (previousHealth <= 0 || missing <= 0 || percent <= 0)
                return true;

            int amount = Mathf.CeilToInt(missing * (percent / 100f));
            int health = target.TakeHeal(amount, context);
            var sequence = SequenceManager.Instance;
            if (sequence.UnitViews.TryGetValue(target, out var view))
            {
                if (player != null)
                    sequence.Append(new FeedbackAction(player, view.transform, Quaternion.identity));

                sequence.Append(new DrawHealthAction(view, health));
                sequence.Append(new DamageNumberAction(view.transform.position, health - previousHealth, view.transform, Color.cyan));
            }

            return true;
        }
    }
}
