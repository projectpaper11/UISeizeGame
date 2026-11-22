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
    public class ExplosionStackEffect : AbstractSkillEffect
    {
        public AbstractStatusSO targetStatus;
        public MMF_Player vfx;
        public override bool Apply(EffectContext effectContext)
        {
            Unit.Unit unit = effectContext.target;
            StatusInstance inst = unit.StatusInstances.Find(x => x.Data == targetStatus);
            unit.AddStatusInstance(inst.Data,-inst.Stacks/2);
            int damage = inst.Stacks;
            int currentHealth = unit.TakeDamage(damage, effectContext);

            UnitView view = SequenceManager.Instance.UnitViews[unit];
            DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, damage, view.transform, Color.red);
            SequenceManager.Instance.Append(damageAction);

            SequenceManager.Instance.Append(new RefreshStatusAction(view.StatusFrameView, unit.StatusInstances));
                
                                
                                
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
            return true;
        }
    }
}