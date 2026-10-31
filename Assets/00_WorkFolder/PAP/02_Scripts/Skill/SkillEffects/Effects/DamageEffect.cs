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
        public PassiveDataSO certainPassiveData;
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
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.caster,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.ModifierDamage(statusCtx, out damage);
                }
                
                foreach (StatusInstance instance in effectContext.target.StatusInstances)
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.target,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.ModifierTakeDamage(statusCtx, out damage);
                }
                
                foreach (StatusInstance instance in effectContext.caster.StatusInstances)
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.caster,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.ModifierDamageMultiplier(statusCtx, out damage);
                }
                
                foreach (StatusInstance instance in effectContext.target.StatusInstances)
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.target,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.ModifierTakeDamageMultiplier(statusCtx, out damage);
                }
                #endregion

             
                #region 패시브&상태효과 주고 받기 처리
                PassiveContext onDamagedCtx = new PassiveContext(effectContext.target, damage);
                effectContext.caster.TriggerPassives(PassiveTrigger.OnDamaged, onDamagedCtx);
                
                PassiveContext onHitCtx = new PassiveContext(effectContext.caster, damage);
                effectContext.target.TriggerPassives(PassiveTrigger.OnHit, onHitCtx);
                
                foreach (StatusInstance instance in effectContext.caster.StatusInstances)
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.caster,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.OnDamaged(statusCtx);
                }

                foreach (StatusInstance instance in effectContext.target.StatusInstances)
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = effectContext.target,
                        Damage = damage,
                        Instance = instance
                    };
                    instance.Data.OnHit(statusCtx);
                }
                #endregion
                
                //피드백 처리

                
                // bool isLowerThan30Percent = 
                //     effectContext.target.MaxHealth * 0.3 > effectContext.target.Health &&
                //     effectContext.caster.PassiveInstances.Exists(x => x.data == certainPassiveData);
                
                // int currentHealth = effectContext.target.TakeDamage(isLowerThan30Percent ? damage * 2 : damage, effectContext);
                int currentHealth = effectContext.target.TakeDamage(damage, effectContext);
                

                UnitView view = SequenceManager.Instance.UnitViews[effectContext.target];
                
                Vector2 dir = (Vector2)view.transform.position - (Vector2)SequenceManager.Instance.UnitViews[effectContext.caster].transform.position;
                dir.Normalize();
   
                FeedbackAction feedbackAction = new FeedbackAction(info.vfx, view.transform.position, Quaternion.Euler(new Vector3(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90)));
                SequenceManager.Instance.Append(feedbackAction);
                                                           
                if (hit.delay > 0)
                    SequenceManager.Instance.AppendInterval(hit.delay);

                DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, damage, view.transform);
                SequenceManager.Instance.Append(damageAction);

                DrawHealthAction drawHealthAction = new DrawHealthAction(view, currentHealth);
                SequenceManager.Instance.Append(drawHealthAction);
                
                RefreshStatusAction refreshStatusAction = new RefreshStatusAction(view.StatusFrameView, effectContext.target.StatusInstances);
                SequenceManager.Instance.Append(refreshStatusAction);

                
            }
        }
    }
}