using System;
using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Effect;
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
        public bool suppressHitPassives;

        public override bool Apply(EffectContext effectContext)
        {
            ApplyWithHitResult(effectContext);
            return true;
        }

        internal bool ApplyWithHitResult(EffectContext effectContext)
        {
            bool landed = false;
            foreach (HitData hit in hits)
                landed |= ApplyHit(effectContext, hit, !suppressHitPassives);
            return landed;
        }

        internal static bool ApplyFollowUp(EffectContext effectContext, HitData hit)
        {
            return ApplyHit(effectContext, hit, false);
        }

        private static bool ApplyHit(EffectContext effectContext, HitData hit, bool triggerHitPassives)
        {
            int attackPercent = GetAttackPercent(effectContext.caster, hit);
            bool opposingTarget = effectContext.caster.CurrentTeam != effectContext.target.CurrentTeam;
            bool isAttack = opposingTarget && (attackPercent > 0 || hit.fixedDamage > 0);
            if (isAttack && (effectContext.caster.Health <= 0 || effectContext.target.Health <= 0))
                return false;

            if (isAttack && RollsMiss(effectContext))
            {
                PlayMiss(effectContext, hit);
                return false;
            }

            int damage = Mathf.RoundToInt(effectContext.caster.Damage * (attackPercent / 100f));
            int finalDamage = damage;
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
                        Owner = effectContext.caster,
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
            if (!triggerHitPassives && finalDamage <= 0)
                return false;

            int previousHealth = effectContext.target.Health;
            int currentHealth = effectContext.target.TakeDamage(finalDamage, effectContext, deferHealthLost: true);
            if (opposingTarget && finalDamage > 0)
                effectContext.skillUse?.RecordLandedHit(effectContext.caster, effectContext.target);

            UnitView view = SequenceManager.Instance.UnitViews[effectContext.target];

            #region 패시브&상태효과 주고 받기 처리
            if (triggerHitPassives)
            {
                PassiveContext onDamagedCtx = new PassiveContext(effectContext.target, finalDamage);
                effectContext.caster.TriggerPassives(PassiveTrigger.OnDamaged, onDamagedCtx);

                PassiveContext onHitCtx = new PassiveContext(effectContext.caster, finalDamage);
                effectContext.target.TriggerPassives(PassiveTrigger.OnHit, onHitCtx);
            }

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

            if (opposingTarget && finalDamage > 0 && previousHealth > 0)
            {
                var sequence = SequenceManager.Instance;
                var style = hit.impactStyle != SkillImpactStyle.Strike ? hit.impactStyle :
                    effectContext.skillUse?.SkillData.impactStyle ?? SkillImpactStyle.Strike;
                sequence.UnitViews.TryGetValue(effectContext.caster, out var casterView);
                float attackStrength = Mathf.InverseLerp(35f, 165f, attackPercent);
                float healthStrength = Mathf.InverseLerp(0.06f, 0.5f,
                    (previousHealth - currentHealth) / (float)Mathf.Max(1, effectContext.target.MaxHealth));
                sequence.Append(new SkillHitAction(view, casterView, hit.vfx, hit.isDirection, style,
                    Mathf.Max(attackStrength, healthStrength), guarded: previousHealth == currentHealth,
                    impactSound: hit.impactSound));
            }
            else if (hit.vfx)
            {
                var sequence = SequenceManager.Instance;
                var source = hit.isDirection ? sequence.UnitViews[effectContext.caster].transform : null;
                sequence.Append(new FeedbackAction(hit.vfx, view.transform, Quaternion.identity, directionSource: source));
            }
            if (hit.delay > 0)
                SequenceManager.Instance.AppendInterval(hit.delay);

            int displayedHealth = triggerHitPassives ? currentHealth : effectContext.target.Health;
            DrawHealthAction drawHealthAction = new DrawHealthAction(view, displayedHealth);
            SequenceManager.Instance.Append(drawHealthAction);

            DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, finalDamage, view.transform);
            SequenceManager.Instance.Append(damageAction);

            KnockbackProfileAction profileAction = new KnockbackProfileAction(view);
            SequenceManager.Instance.Append(profileAction);

            RefreshStatusAction refreshStatusAction = new RefreshStatusAction(view.StatusFrameView, effectContext.target.StatusInstances);
            SequenceManager.Instance.Append(refreshStatusAction);

            if (hit.onHitStatus && hit.onHitStacks > 0 && effectContext.target.Health > 0 &&
                CanApplyHitStatus(effectContext.caster, hit))
                new StatusEffect { targetStatus = hit.onHitStatus, addCount = hit.onHitStacks }.Apply(effectContext);
            if (isAttack && effectContext.caster.Summoner != null && effectContext.target.Health > 0)
            {
                foreach (var ally in TurnManager.Instance.GetUnits(effectContext.caster.CurrentTeam, true).ToList())
                    if (ally.Health > 0 && !ally.IsDead)
                        ally.TriggerPassives(PassiveTrigger.OnAlliedSummonHit, new PassiveContext(effectContext.target, finalDamage));
            }
            effectContext.target.TriggerHealthLost(previousHealth, effectContext.caster);

            if (triggerHitPassives && finalDamage > 0 && effectContext.target.Health > 0 &&
                effectContext.caster.Health > 0 && effectContext.caster.CurrentTeam != effectContext.target.CurrentTeam)
                effectContext.target.TriggerPassives(PassiveTrigger.OnAfterBeingHit,
                    new PassiveContext(effectContext.caster, finalDamage));

            return opposingTarget && (isAttack || finalDamage > 0);
        }

        internal static int GetAttackPercent(Unit.Unit caster, HitData hit)
        {
            if (hit.attackPercentPerAlliedSummon == 0)
                return hit.percent;

            int summonCount = SummonUnitEffect.GetLivingAlliedSummons(caster)
                .Count(summon => !hit.countedSummonType || summon.Data == hit.countedSummonType);
            return hit.percent + hit.attackPercentPerAlliedSummon * summonCount;
        }

        internal static bool CanApplyHitStatus(Unit.Unit caster, HitData hit)
        {
            return !hit.requiredAllyForOnHitStatus ||
                TurnManager.Instance.GetUnits(caster.CurrentTeam, true).Any(ally =>
                    ally != caster && ally.Data == hit.requiredAllyForOnHitStatus && ally.Health > 0 && !ally.IsDead);
        }

        private static bool RollsMiss(EffectContext context)
        {
            return context.caster.PassiveInstances.Any(passive => passive.enableValue &&
                passive.data.dataTrigger.Any(trigger => trigger.Trigger == PassiveTrigger.OnAttackMiss &&
                    trigger.Effects.Any(effect => effect != null && effect.RollAttackMiss())));
        }

        private static void PlayMiss(EffectContext context, HitData hit)
        {
            var sequence = SequenceManager.Instance;
            if (sequence.UnitViews.TryGetValue(context.target, out var target))
            {
                if (hit.missVfx && sequence.UnitViews.TryGetValue(context.caster, out var caster))
                    sequence.Append(new FeedbackAction(hit.missVfx, target.transform, Quaternion.identity,
                        directionSource: caster.transform));
                sequence.Append(new DamageNumberAction(target.transform, "\uBE57\uB098\uAC10", Color.white));
            }

            if (hit.delay > 0)
                sequence.AppendInterval(hit.delay);
            if (hit.freeNextUseOnMiss)
                context.skillUse?.MakeNextUseFree();

            context.caster.TriggerPassives(PassiveTrigger.OnAttackMiss, new PassiveContext(context.target, 0));
        }
    }
}
