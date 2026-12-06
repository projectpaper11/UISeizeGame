using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Effect;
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
        public AudioClip impactSound;
        public override bool Apply(EffectContext effectContext)
        {
            Unit.Unit unit = effectContext.target;
            StatusInstance inst = unit.StatusInstances.Find(x => x.Data == targetStatus);
            if (inst == null || inst.Stacks <= 0) return true;
            int damage = inst.Stacks;
            unit.AddStatusInstance(inst.Data, -damage / 2);
            int previousHealth = unit.Health;
            int currentHealth = unit.TakeDamage(damage, effectContext);

            UnitView view = SequenceManager.Instance.UnitViews[unit];
            UnitView casterView = null;
            if (effectContext.caster != null)
                SequenceManager.Instance.UnitViews.TryGetValue(effectContext.caster, out casterView);
            var style = effectContext.skillUse?.SkillData.impactStyle ?? SkillImpactStyle.Arcane;
            if (previousHealth > 0)
                SequenceManager.Instance.Append(new SkillHitAction(view, casterView, vfx, false, style,
                    Mathf.Lerp(0.55f, 1f, damage / (float)Mathf.Max(1, unit.MaxHealth)),
                    guarded: currentHealth == previousHealth, impactSound: impactSound));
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
                
                
            return true;
        }
    }
}
