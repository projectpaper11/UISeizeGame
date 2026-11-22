using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class LoseHealthEffect : AbstractSkillEffect
    {
        public int percent = 50;
        public MMF_Player vfx;

        public override bool Apply(EffectContext effectContext)
        {
            Unit.Unit target = effectContext.target;
            int amount = Mathf.Min(target.Health - 1, Mathf.CeilToInt(target.Health * percent / 100f));
            if (amount <= 0) return true;

            int currentHealth = target.TakeDamage(amount, effectContext, bypassShield: true);
            UnitView view = SequenceManager.Instance.UnitViews[target];

            if (vfx != null)
                SequenceManager.Instance.Append(new FeedbackAction(vfx, view.transform.position, Quaternion.identity));
            SequenceManager.Instance.Append(new DrawHealthAction(view, currentHealth));
            SequenceManager.Instance.Append(new DamageNumberAction(view.transform.position, amount, view.transform));
            SequenceManager.Instance.Append(new KnockbackProfileAction(view));
            return true;
        }
    }
}
