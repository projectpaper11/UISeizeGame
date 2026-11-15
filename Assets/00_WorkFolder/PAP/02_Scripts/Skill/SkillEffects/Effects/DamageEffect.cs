using System;
using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Commands;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class DamageEffect : AbstractSkillEffect
    {
        public List<HitData> hits = new List<HitData>();
        public override bool Apply(EffectContext effectContext)
        {
            foreach (HitData hit in hits)
            {
                int damage = Mathf.RoundToInt(effectContext.caster.Damage * (hit.percent / 100f));
                int finalDamage = damage;
                HitInfo info = new HitInfo(effectContext.target, damage, hit.delay, hit.vfx);
                                
                
                foreach (AbstractDamageModifier modifier in hit.modifiers.ToList())
                {
                    EffectContext statusCtx = new()
                    {
                        caster = effectContext.caster,
                        target = effectContext.target,
                    };
                    modifier.Apply(statusCtx, finalDamage, out finalDamage);
                }
                
                #region 상태 데미지 뻥튀기 처리
                //상태 효과 처리
                foreach (StatusInstance instance in effectContext.caster.StatusInstances)
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.caster,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.ModifierDamage(statusCtx, finalDamage, out finalDamage);
                }
                
                foreach (StatusInstance instance in effectContext.target.StatusInstances)
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.target,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.ModifierTakeDamage(statusCtx, finalDamage, out finalDamage);
                }

                foreach (PassiveInstance instance in effectContext.caster.PassiveInstances)
                foreach (PassiveDataTrigger trig in instance.data.dataTrigger)
                {
                    foreach (AbstractSkillEffect effect in trig.Effects)
                    {
                        PassiveContext ctx = new()
                        {
                            Other = effectContext.target,
                            Damage = damage,
                            AddCountStatus = 0,
                            Status = null,
                        };
                        effect.ApplyModifier(ctx, finalDamage, out finalDamage);
                    }
                }
                
                foreach (PassiveInstance instance in effectContext.target.PassiveInstances)
                foreach (PassiveDataTrigger trig in instance.data.dataTrigger)
                {
                    foreach (AbstractSkillEffect effect in trig.Effects)
                    {
                        PassiveContext ctx = new()
                        {
                            Other = effectContext.caster,
                            Damage = damage,
                            AddCountStatus = 0,
                            Status = null,
                            Owner = effectContext.target,
                        };
                        effect.ApplyTakeModifier(ctx, finalDamage, out finalDamage);
                    }
                }

                foreach (StatusInstance instance in effectContext.caster.StatusInstances)
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.caster,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.AfterModifierDamage(statusCtx, finalDamage, out finalDamage);
                }
                
                foreach (StatusInstance instance in effectContext.target.StatusInstances)
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.caster,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.AfterModifierTakeDamage(statusCtx, finalDamage, out finalDamage);
                }


                #endregion

             

                
                //피드백 처리
                
                foreach (AbstractDamageModifier modifier in hit.lastModifiers.ToList())
                {
                    EffectContext statusCtx = new()
                    {
                        caster = effectContext.caster,
                        target = effectContext.target,
                    };
                    modifier.Apply(statusCtx, finalDamage, out finalDamage);
                }

                finalDamage = hit.fixedDamage != 0 ? hit.fixedDamage : finalDamage;
                   
                int currentHealth = effectContext.target.TakeDamage(finalDamage, effectContext);
                
                UnitView view = SequenceManager.Instance.UnitViews[effectContext.target];

                
                #region 패시브&상태효과 주고 받기 처리
                PassiveContext onDamagedCtx = new PassiveContext(effectContext.target, finalDamage);
                effectContext.caster.TriggerPassives(PassiveTrigger.OnDamaged, onDamagedCtx);
                
                PassiveContext onHitCtx = new PassiveContext(effectContext.caster, finalDamage);
                effectContext.target.TriggerPassives(PassiveTrigger.OnHit, onHitCtx);
                
                foreach (StatusInstance instance in effectContext.caster.StatusInstances.ToList())
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.caster,
                        Damage = finalDamage,
                        Instance = instance
                    };
                    instance.Data.OnDamaged(statusCtx);
                }
                
                foreach (StatusInstance instance in effectContext.target.StatusInstances.ToList())
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.target,
                        Damage = finalDamage,
                        Instance = instance
                    };
                    instance.Data.OnHit(statusCtx);
                }
                
                                
                foreach (StatusInstance instance in effectContext.target.StatusInstances.ToList())
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.target,
                        Damage = finalDamage,
                        Instance = instance,
                    };
                    instance.Data.OnTakeDamage(statusCtx);
                }
                #endregion

                if (info.vfx != null)
                {
                    Vector2 dir = (Vector2)view.transform.position - (Vector2)SequenceManager.Instance.UnitViews[effectContext.caster].transform.position;
                    dir.Normalize();
   
                    Quaternion rot = hit.isDirection ? Quaternion.Euler(new Vector3(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90)) : Quaternion.identity;
                    FeedbackAction feedbackAction = new FeedbackAction(info.vfx, view.transform.position, rot);
                    SequenceManager.Instance.Append(feedbackAction);

                }
                if (hit.delay > 0)
                    SequenceManager.Instance.AppendInterval(hit.delay);
                                
                DrawHealthAction drawHealthAction = new DrawHealthAction(view, currentHealth);
                SequenceManager.Instance.Append(drawHealthAction);
                
                DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, finalDamage, view.transform);
                SequenceManager.Instance.Append(damageAction);

                KnockbackProfileAction profileAction = new KnockbackProfileAction(view);
                SequenceManager.Instance.Append(profileAction);
                
                RefreshStatusAction refreshStatusAction = new RefreshStatusAction(view.StatusFrameView, effectContext.target.StatusInstances);
                SequenceManager.Instance.Append(refreshStatusAction);



                
            }
            return true;
        }
    }
}