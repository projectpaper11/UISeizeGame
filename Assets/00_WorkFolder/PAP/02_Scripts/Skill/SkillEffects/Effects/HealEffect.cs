using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class HealEffect : AbstractSkillEffect
    {
        private static readonly Color HealColor = new Color(0f, 1f, 0f);

        public int amount = 10;

        public override bool Apply(EffectContext context)
        {
            var target = context.target;
            int previousHealth = target.Health;
            if (previousHealth <= 0 || previousHealth >= target.MaxHealth || amount <= 0)
                return true;

            int health = target.TakeHeal(amount, context);
            var sequence = SequenceManager.Instance;
            if (sequence.UnitViews.TryGetValue(target, out var view))
            {
                sequence.Append(new DrawHealthAction(view, health));
                sequence.Append(new DamageNumberAction(view.transform.position, health - previousHealth, view.transform, HealColor));
            }

            return true;
        }
    }
}
