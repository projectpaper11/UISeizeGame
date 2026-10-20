using System;
using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Commands;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class DamageEffect : AbstractSkillEffect
    {
        public List<HitData> hits = new List<HitData>();
        public override void Apply(EffectContext effectContext)
        {
            foreach (HitData hit in hits)
            {
                int damage = Mathf.RoundToInt(effectContext.caster.Damage * (hit.percent / 100f));
                HitInfo info = new HitInfo(effectContext.target, damage, hit.delay, hit.vfx);
                                
                
                
                foreach (AbstractDamageModifier modifier in hit.modifiers.ToList())
                {
                    modifier.Apply(damage, out damage);
                }
                
                #region 상태 데미지 뻥튀기 처리
                //상태 효과 처리
                foreach (StatusInstance instance in effectContext.caster.StatusInstances)
                {
                    StatusContext statusCtx = new();
                    statusCtx.Owner = effectContext.caster;
                    statusCtx.Damage = damage;
                    statusCtx.Instance = instance;
                    instance.Data.ModifierDamage(statusCtx, out damage);
                }
                
                foreach (StatusInstance instance in effectContext.target.StatusInstances)
                {
                    StatusContext statusCtx = new();
                    statusCtx.Owner = effectContext.target;
                    statusCtx.Damage = damage;
                    statusCtx.Instance = instance;
                    instance.Data.ModifierTakeDamage(statusCtx, out damage);
                }
                
                foreach (StatusInstance instance in effectContext.caster.StatusInstances)
                {
                    StatusContext statusCtx = new();
                    statusCtx.Owner = effectContext.caster;
                    statusCtx.Damage = damage;
                    statusCtx.Instance = instance;
                    instance.Data.ModifierDamageMultiplier(statusCtx, out damage);
                }
                
                foreach (StatusInstance instance in effectContext.target.StatusInstances)
                {
                    StatusContext statusCtx = new();
                    statusCtx.Owner = effectContext.target;
                    statusCtx.Damage = damage;
                    statusCtx.Instance = instance;
                    instance.Data.ModifierTakeDamageMultiplier(statusCtx, out damage);
                }
                #endregion

                
                int currentHealth = effectContext.target.TakeDamage(damage, effectContext);

                //피드백 처리
                
                UnitView view = SequenceManager.Instance.UnitViews[effectContext.target];
                FeedbackAction feedbackAction = new FeedbackAction(info.vfx, view.transform.position, view.transform.rotation);
                SequenceManager.Instance.Append(feedbackAction);
                
                DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, damage, view.transform);
                SequenceManager.Instance.Append(damageAction);

                DrawHealthAction drawHealthAction = new DrawHealthAction(view, currentHealth);
                SequenceManager.Instance.Append(drawHealthAction);
                
                if (hit.delay > 0)
                    SequenceManager.Instance.AppendInterval(hit.delay);

                //패시브 처리
                
                PassiveContext onDamagedCtx = new PassiveContext(effectContext.target, damage);
                effectContext.caster.TriggerPassives(PassiveTrigger.OnDamaged, onDamagedCtx);
                
                PassiveContext onHitCtx = new PassiveContext(effectContext.caster, damage);
                effectContext.target.TriggerPassives(PassiveTrigger.OnHit, onHitCtx);

            }
        }
    }
}