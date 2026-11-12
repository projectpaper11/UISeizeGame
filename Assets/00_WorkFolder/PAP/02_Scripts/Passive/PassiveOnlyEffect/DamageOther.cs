using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class DamageOther : AbstractSkillEffect
    {
        public int damage;
        public MMF_Player vfx;

        public override bool Apply(EffectContext effectContext)
        {
            foreach (Unit.Unit unit in TurnManager.Instance.GetUnits(effectContext.caster.CurrentTeam, false))
            {
                int currentHealth = unit.TakeDamage(damage, effectContext);

                UnitView view = SequenceManager.Instance.UnitViews[unit];
                DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, damage, view.transform, Color.red);
                SequenceManager.Instance.Append(damageAction);
                
                                
                                
                foreach (StatusInstance instance in effectContext.target.StatusInstances.ToList())
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.target,
                        Damage = damage,
                        Instance = instance,
                    };
                    instance.Data.OnTakeDamage(statusCtx);
                }
                
                DrawHealthAction drawHealthAction = new DrawHealthAction(view, currentHealth);
                SequenceManager.Instance.Append(drawHealthAction);
                
                
                    FeedbackAction feedbackAction = new FeedbackAction(vfx, view.transform.position,Quaternion.identity);
                    SequenceManager.Instance.Append(feedbackAction);
            }
            return true;
        }
    }
}