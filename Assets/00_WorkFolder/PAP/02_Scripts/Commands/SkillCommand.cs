using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData;
using Cysharp.Threading.Tasks;
using Seize.Audio;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.PAP._02_Scripts.Commands
{
    public class SkillCommand : ICommand
    {
        private readonly Unit.Unit _caster;
        private readonly List<Unit.Unit> _targets;
        private readonly SkillInstance _skill;
        private readonly List<Unit.Unit> _landedTargets = new();
        private bool _repeated;

        internal SkillDataSO SkillData => _skill.data;
        internal void MakeNextUseFree() => _skill.MakeNextUseFree();

        internal Unit.Unit FirstLivingHitTarget =>
            _landedTargets.Find(target => target.Health > 0 && !target.IsDead);

        internal void RecordLandedHit(Unit.Unit caster, Unit.Unit target)
        {
            if (caster == _caster && !_landedTargets.Contains(target))
                _landedTargets.Add(target);
        }
        
        public SkillCommand(Unit.Unit caster, List<Unit.Unit> targets, SkillInstance skill)
        {
            _caster = caster;
            _targets = targets;
            _skill = skill;
        }
        
        public bool CanExecute() => _skill.CanUse();

        public void Execute()
        {
            int needCost = _skill.ConsumeCurrentCost();
            _skill.battleUseCount++;
            int publicCost = Mathf.Max(0,needCost - _caster.Cost);
            _caster.Cost -= (needCost - publicCost);
            PublicCostManager.Instance.ChangeTeamCost(_caster.CurrentTeam, -publicCost);

            if (_skill.data.skillCooldown <= 0)
            {
                StatusInstance targetInst = _caster.StatusInstances.Find(x => x.Data as Swift);
                if (targetInst != null)
                {
                    _caster.AddStatusInstance(targetInst.Data, -1);
                    
                    if (targetInst.Stacks <= 0)
                        _caster.RemoveStatusInstance(targetInst);
                    
                    RefreshStatusAction action = new RefreshStatusAction(SequenceManager.Instance.UnitViews[_caster].StatusFrameView, _caster.StatusInstances);
                    SequenceManager.Instance.Append(action);
                }
                else
                    _skill.usedThisTurn++;
            }
            else
                _skill.cooldownLeft = _skill.data.skillCooldown;
            SequenceManager.Instance.UnitViews[_caster].DrawChargeCost();
            
            foreach (StatusInstance instance in _caster.StatusInstances.ToArray())
            {
                if (!_caster.StatusInstances.Contains(instance)) continue;

                instance.Data.OnSkillUsed(new StatusContext
                {
                    Owner = _caster,
                    Instance = instance
                });
            }
            
            ApplySkillEffects(_targets);

            if (_caster.Health > 0)
            {
                var survivingEnemy = _targets.Find(target => target != null &&
                    target.CurrentTeam != _caster.CurrentTeam && target.Health > 0);
                _caster.TriggerPassives(PassiveTrigger.OnAfterSkillUsed, new PassiveContext(survivingEnemy, 0)
                {
                    SkillUse = this,
                });
            }

            SequenceManager.Instance.Play().Forget();
        }

        internal bool TryRepeat()
        {
            if (_repeated || _caster.Health <= 0)
                return false;

            var livingTargets = _targets.FindAll(target => target != null && target.Health > 0 && !target.IsDead);
            if (livingTargets.Count == 0 || !_skill.CanUse())
                return false;

            _repeated = true;
            ApplySkillEffects(livingTargets);
            return true;
        }

        private void ApplySkillEffects(IReadOnlyList<Unit.Unit> targets)
        {
            if (_skill.data.castSound)
                SequenceManager.Instance.Append(new CastSoundAction(_skill.data.castSound));

            EffectContext effectContext = new EffectContext(_caster, null) { skillUse = this };
            foreach (AbstractSkillEffect effect in _skill.data.beforeSoloEffects)
            {
                effectContext.target = targets[0];
                effect.Apply(effectContext);
            }
            foreach (Unit.Unit target in targets)
            {
                effectContext.target = target;
                bool? lastAttackLanded = null;
                foreach (AbstractSkillEffect effect in _skill.data.skillEffects)
                {
                    if (effect is DamageEffect attack)
                        lastAttackLanded = attack.ApplyWithHitResult(effectContext);
                    else if (effect is StatusEffect { requiresPreviousHit: true } &&
                             (lastAttackLanded != true || target.Health <= 0 || target.IsDead))
                        continue;
                    else if (effect is not KnockbackEffect || lastAttackLanded != false)
                        effect.Apply(effectContext);
                }
            }
            foreach (AbstractSkillEffect effect in _skill.data.afterSoloEffects)
            {
                effectContext.target = targets[0];
                effect.Apply(effectContext);
            }
            var combo = BattleSetup.Instance ? BattleSetup.Instance.GameData.comboStatus : null;
            if (combo && _caster.Health > 0 && !_caster.IsDead && UsesCombo(_caster, combo))
            {
                var previous = _caster.StatusInstances.Find(status => status.Data == combo);
                if (previous == null || previous.Stacks < Combo.MaximumStacks)
                {
                    new StatusEffect { targetStatus = combo, addCount = 1, targetType = TargetType.Self }.Apply(effectContext);
                    _caster.TriggerPassives(PassiveTrigger.OnComboChanged, new PassiveContext(_caster, 0));
                }
            }
        }

        private sealed class CastSoundAction : PresentAction
        {
            private readonly AudioClip clip;

            internal CastSoundAction(AudioClip clip) => this.clip = clip;

            public override UniTask Play(SequenceManager sequence)
            {
                var audio = SeizeAudio.Instance;
                if (audio)
                    audio.PlaySkillSound(clip, 0.58f);
                return UniTask.CompletedTask;
            }
        }

        private static bool UsesCombo(Unit.Unit unit, Combo combo)
        {
            if (unit.PassiveInstances.Exists(passive => passive.data != null &&
                    passive.data.dataTrigger.Exists(trigger => trigger.Trigger == PassiveTrigger.OnComboChanged)))
                return true;

            return unit.SkillInstances.Exists(skill => skill.data.skillEffects.Exists(effect =>
                effect is DamageEffect damage && damage.hits.Exists(hit =>
                    hit.modifiers.Exists(m => m is StackScaledDamageModifier s && s.targetStatus == combo) ||
                    hit.lastModifiers.Exists(m => m is StackScaledDamageModifier s && s.targetStatus == combo))));
        }
    }
}
