using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class ReverseHealth : AbstractSkillEffect
    {

        public override bool Apply(EffectContext effectContext)
        {
            int amount = effectContext.target.MaxHealth - (effectContext.target.Health * 2);
            int curHealth = effectContext.target.TakeHeal(amount,effectContext);

            UnitView view = SequenceManager.Instance.UnitViews[effectContext.target];
            SequenceManager.Instance.Append(
                new DrawHealthAction(view, curHealth));

            SequenceManager.Instance.Append(
                new DamageNumberAction(view.transform.position, amount,view.transform, Color.cyan));
            return true;
        }
    }
}