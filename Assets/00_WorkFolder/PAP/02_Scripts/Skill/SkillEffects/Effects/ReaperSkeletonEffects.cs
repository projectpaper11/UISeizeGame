using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.SO;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class SummonFollowUpEffect : AbstractSkillEffect
    {
        public HitData followUp = new() { percent = 40 };

        public override bool Apply(EffectContext context)
        {
            var passive = context.passiveInstance;
            var target = context.skillUse?.FirstLivingHitTarget;
            var turn = TurnManager.Instance;
            if (passive == null || target == null || !turn || passive.LastActivatedRound == turn.CurrentTurn)
                return true;

            var sequence = SequenceManager.Instance;
            if (!sequence.UnitViews.ContainsKey(target) || !sequence.UnitPositions.ContainsKey(target))
                return true;

            var summons = SummonUnitEffect.GetLivingAlliedSummons(context.caster)
                .Where(unit => unit != context.caster && !unit.IsStunt && unit.Damage > 0)
                .ToList();

            foreach (var summon in summons)
            {
                if (target.Health <= 0 || target.IsDead) break;
                if (summon.Health <= 0 || summon.IsDead || summon.IsStunt ||
                    !sequence.UnitPositions.TryGetValue(summon, out var home) ||
                    !sequence.UnitViews.TryGetValue(summon, out var view))
                    continue;

                passive.LastActivatedRound = turn.CurrentTurn;
                var assist = new EffectContext(summon, target);
                new LungeEffect { speed = 3f }.Apply(assist);
                DamageEffect.ApplyFollowUp(assist, followUp);
                sequence.Append(new ReturnMoveAction(view, home, 3.5f, timeTrack: true));
            }

            return true;
        }
    }

    [Serializable]
    public class SacrificeSkeletonEffect : AbstractSkillEffect
    {
        public UnitDataSO skeletonData;
        public HitData burstHit = new() { fixedDamage = 10, percent = 0 };
        public float knockbackSpeed;
        public MMF_Player sacrificeFeedback;
        public Sprite boneFragment;

        public override bool CanUse(Unit.Unit caster) => SelectSacrifice(caster) != null;

        public override bool Apply(EffectContext context)
        {
            var caster = context.caster;
            var skeleton = SelectSacrifice(caster);
            if (skeleton == null) return false;

            var targets = TurnManager.Instance.GetUnits(caster.CurrentTeam, false)
                .FindAll(unit => unit.Health > 0 && !unit.IsDead);
            if (targets.Count == 0) return false;

            skeleton.TakeDamage(skeleton.Health, new EffectContext(caster, skeleton), bypassShield: true);

            var sequence = SequenceManager.Instance;
            if (sequence.UnitViews.TryGetValue(skeleton, out var view))
            {
                sequence.Append(new FeedbackAction(sacrificeFeedback, view.transform, Quaternion.identity));
                sequence.Append(new DrawHealthAction(view, skeleton.Health));
                var destinations = targets.Where(sequence.UnitPositions.ContainsKey)
                    .Select(unit => sequence.UnitPositions[unit]).ToArray();
                sequence.Append(new BoneFragmentsAction(boneFragment, view.transform.position, destinations));
            }

            var knockback = new KnockbackEffect { speed = knockbackSpeed };
            foreach (var target in targets)
            {
                var burst = new EffectContext(caster, target) { skillUse = context.skillUse };
                if (DamageEffect.ApplyFollowUp(burst, burstHit) && knockbackSpeed > 0)
                    knockback.Apply(new EffectContext(skeleton, target));
            }

            return true;
        }

        private Unit.Unit SelectSacrifice(Unit.Unit caster)
        {
            var skeletons = SummonUnitEffect.GetLivingSummons(caster, skeletonData).ToList();
            if (caster?.CurrentTeam == Team.Enemy &&
                (skeletons.Count < 2 || skeletons.Any(unit => TurnManager.Instance.CurrentTurn - unit.SummonedOnTurn < 2)))
                return null;

            return skeletons.OrderBy(unit => unit.Health).FirstOrDefault();
        }
    }

    [Serializable]
    public class BoneRemainsEffect : AbstractSkillEffect
    {
        public int healAmount = 4;
        public Sprite boneFragment;

        public override bool Apply(EffectContext context)
        {
            var lost = context.target;
            var caster = context.caster;
            if (lost?.Summoner == null || caster == null || lost.CurrentTeam != caster.CurrentTeam)
                return false;

            if (caster.Health <= 0 || caster.Health >= caster.MaxHealth || healAmount <= 0)
                return true;

            var sequence = SequenceManager.Instance;
            if (sequence.UnitPositions.TryGetValue(lost, out var origin) &&
                sequence.UnitPositions.TryGetValue(caster, out var destination))
                sequence.Append(new BoneFragmentsAction(boneFragment, origin, new[] { destination }));

            var heal = new HealEffect { amount = healAmount };
            heal.Apply(new EffectContext(caster, caster));
            _ = sequence.Play();
            return true;
        }
    }
}
